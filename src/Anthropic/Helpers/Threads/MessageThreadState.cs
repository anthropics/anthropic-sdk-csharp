using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Helpers.Beta;
using Anthropic.Helpers.Resumption;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Messages;
using Anthropic.Services.Beta;

namespace Anthropic.Helpers.Threads;

/// <summary>How the next request names the thread.</summary>
internal abstract record ThreadAnchor
{
    ThreadAnchor() { }

    /// <summary>
    /// It starts a new thread with the whole history, which may replace a thread that the API did
    /// not find.
    /// </summary>
    internal sealed record Create(bool ReplacesThreadNotFound = false) : ThreadAnchor;

    /// <summary>
    /// It continues from a reply, on a thread created with this <c>system</c> and <c>tools</c>.
    /// When it is the first to continue a thread that replaced one the API did not find, it holds
    /// the request fields that thread was created with.
    /// </summary>
    internal sealed record Continue(
        string PreviousMessageID,
        JsonElement? System,
        JsonElement? Tools,
        MessageCreateParams? ReplacedThreadNotFoundWith
    ) : ThreadAnchor;

    /// <summary>It names none and sends the whole history, and so does every later one.</summary>
    internal sealed record Unthreaded : ThreadAnchor;
}

/// <summary>
/// A reply as the API sent it: all of it, or the part that arrived before its stream ended.
/// </summary>
internal sealed record ReceivedReply(BetaMessage Message, bool Whole, bool ResumesTurn)
{
    internal bool CutOffWithResumption { get; init; }
}

/// <summary>One message of a thread's history, with the reply it records if the API sent it.</summary>
internal sealed class ThreadEntry(BetaMessageParam param, ReceivedReply? reply = null)
{
    internal BetaMessageParam Param { get; } = param;

    /// <summary>The message as a request carries it.</summary>
    internal JsonElement Wire { get; } =
        JsonSerializer.SerializeToElement(param, ModelBase.SerializerOptions);

    internal ReceivedReply? Reply { get; } = reply;
}

/// <summary>
/// The state of a message thread: the history, what the next turn sends, and whether it
/// continues the thread.
/// </summary>
internal sealed class MessageThreadState
{
    const string UnsupportedRequestCode = "thread_unsupported_request";
    const string NotFoundCode = "thread_not_found";

    // A `continue` rejected with one of these is sent again as a `create`.
    static readonly string[] s_replayCodes =
    [
        NotFoundCode,
        "thread_already_continued",
        "thread_continue_in_flight",
    ];

    // Where a message holds what can have a `cache_control` of its own. Any other value may be
    // free-form, with a key of that name.
    static readonly string[] s_keysThatHoldBlocks =
    [
        "content",
        "source",
        "tool",
        "definition",
        "tool_references",
    ];

    // The clients whose APIs have no message threads. They are told by name because their
    // packages have versions of their own: one released before message threads says nothing
    // about them.
    static readonly string[] s_clientsWithoutThreads =
    [
        "Anthropic.Bedrock.AnthropicBedrockClient",
        "Anthropic.Bedrock.AnthropicBedrockMantleClient",
        "Anthropic.Vertex.AnthropicVertexClient",
    ];

    // What the API holds, and what the next turn adds to it.
    readonly List<ThreadEntry> _stored = [];
    readonly List<ThreadEntry> _staged = [];

    MessageCreateParams _fields;
    FieldChanges? _lastChanges;
    (string Token, int MessageCount)? _cutOffResume;
    ThreadAnchor _anchor = new ThreadAnchor.Create();
    Turn? _turn;

    sealed record FieldChanges(MessageCreateParams Before, MessageCreateParams After);

    sealed class Turn(MessageCreateParams fields, int stagedBefore)
    {
        /// <summary>What the turn's requests send beside their messages.</summary>
        internal MessageCreateParams Fields { get; set; } = fields with { Messages = [] };

        internal required FieldChanges Changes { get; set; }

        internal required FieldChanges? EarlierChanges { get; init; }

        internal bool ResumesTurn { get; } = ResumptionToken.IsSentBy(fields);

        internal string? ThreadToken { get; set; }

        internal required int StoredBefore { get; init; }

        /// <summary>How many messages were staged before the turn staged those it was given.</summary>
        internal int StagedBefore { get; } = stagedBefore;

        /// <summary>What was appended since the turn started. It is staged when the turn ends.</summary>
        internal List<BetaMessageParam> Appended { get; } = [];
    }

    internal MessageThreadState(
        IMessageService service,
        MessageCreateParams parameters,
        BetaUnsupportedRequestBehavior unsupportedRequestBehavior
    )
    {
        Service = service;
        UnsupportedRequestBehavior = unsupportedRequestBehavior;
        _fields = Without(parameters, "thread");
        if (parameters.RawBodyData.ContainsKey("messages"))
        {
            Stage(parameters.Messages);
        }
    }

    internal IMessageService Service { get; }

    internal BetaUnsupportedRequestBehavior UnsupportedRequestBehavior { get; }

    /// <summary>
    /// Whether <paramref name="service"/> may take a thread: any service but that of a client
    /// whose API has no message threads, or of a class derived from such a client.
    /// </summary>
    internal static bool SupportsThreads(IMessageService service)
    {
        var client = (service as MessageService)?._client.GetType();
        for (; client != null; client = client.BaseType)
        {
            if (s_clientsWithoutThreads.Contains(client.FullName))
            {
                return false;
            }
        }

        return true;
    }

    internal IReadOnlyList<BetaMessageParam> Messages =>
        [.. _stored.Concat(_staged).Select(entry => entry.Param), .. _turn?.Appended ?? []];

    internal string? PreviousMessageID => (_anchor as ThreadAnchor.Continue)?.PreviousMessageID;

    internal ReceivedReply? LastReply => _stored.LastOrDefault(entry => entry.Reply != null)?.Reply;

    internal BetaMessage? ReplyToContinue =>
        _staged.Count == 0
            ? _stored.LastOrDefault(entry => entry.Reply is not { Whole: false })?.Reply?.Message
            : null;

    FieldChanges? ChangesToResume =>
        ReplyToContinue is { StopDetails: not null } reply
        && (
            ResumptionToken.Of(reply) != null
            || reply.StopReason?.Value() == BetaStopReason.PauseTurn
        )
            ? _lastChanges
            : null;

    internal MessageCreateParams Params => _fields with { Messages = Messages };

    /// <summary>
    /// What was appended since the history held <paramref name="count"/> messages: the messages
    /// after them, but for the last reply and any copy of it.
    /// </summary>
    internal IReadOnlyList<BetaMessageParam> AppendedSince(int count)
    {
        var reply = _stored.LastOrDefault(entry => entry.Reply != null);
        return
        [
            .. _stored
                .Concat(_staged)
                .Skip(count)
                .Where(entry => reply == null || !SameMessage(entry, reply))
                .Select(entry => entry.Param),
        ];
    }

    /// <summary>A reply as a request carries it, with its blocks as the API sent them.</summary>
    internal static BetaMessageParam ToAssistantParam(BetaMessage reply) =>
        new BetaAssistantMessageParam
        {
            Content = new BetaMessageContentParam(
                JsonSerializer.SerializeToElement(
                    reply.Content.Select(block => block.Json).ToArray()
                )
            ),
        };

    internal static bool EndIn(IReadOnlyList<BetaMessageParam> messages, BetaMessage reply) =>
        messages.Count > 0
        && JsonElement.DeepEquals(messages[messages.Count - 1].Json, ToAssistantParam(reply).Json);

    /// <summary>
    /// Replies as the messages to stage for them: none for the last reply, which the history
    /// already holds.
    /// </summary>
    internal IEnumerable<BetaMessageParam> ToAssistantParams(IEnumerable<BetaMessage> replies) =>
        replies.Where(reply => reply.ID != LastReply?.Message.ID).Select(ToAssistantParam);

    internal void Append(IEnumerable<BetaMessageParam> messages)
    {
        if (_turn == null)
        {
            Stage(messages);
        }
        else
        {
            _turn.Appended.AddRange(messages);
        }
    }

    internal Func<MessageCreateParams, MessageCreateParams> ChangesTo(
        MessageCreateParams parameters,
        MessageCreateParams? previous
    )
    {
        var before = _fields;
        return fields =>
            parameters.Compaction != null || ChangesToResume == null
                ? parameters
                : WithStoppedContainer(
                    WithChanges(
                        WithChanges(fields, previous ?? before, parameters),
                        before,
                        parameters
                    )
                );
    }

    MessageCreateParams WithStoppedContainer(MessageCreateParams fields) =>
        ChangesToResume is { After.Container.Value: BetaContainerParams container } stopped
        && stopped.After.Container != stopped.Before.Container
        && ReplyToContinue?.Container is { ID: var id }
        && (
            fields.Container is not { Value: var named }
            || Equals(named, id)
            || Equals(named, new BetaContainerParams { ID = id })
        )
            ? fields with
            {
                Container = container with { ID = id },
            }
            : fields;

    internal void Update(Func<MessageCreateParams, MessageCreateParams> configure) =>
        _fields = Without(configure(Params), "thread");

    /// <summary>A thread with a copy of this one's history, whose first turn sends all of it.</summary>
    internal MessageThreadState Fork()
    {
        var fork = new MessageThreadState(
            Service,
            _fields with
            {
                Messages = [],
            },
            UnsupportedRequestBehavior
        )
        {
            _anchor = _anchor,
            _lastChanges = _lastChanges,
            _cutOffResume = _cutOffResume,
        };
        fork._stored.AddRange(_stored);
        fork._staged.AddRange(_staged);
        fork._staged.AddRange((_turn?.Appended ?? []).Select(message => new ThreadEntry(message)));
        fork.StartNewThread();
        return fork;
    }

    /// <summary>
    /// Makes the next turn start a new thread with the whole history, unless the thread no longer
    /// uses one.
    /// </summary>
    internal void StartNewThread()
    {
        if (_anchor is not ThreadAnchor.Unthreaded)
        {
            _anchor = new ThreadAnchor.Create();
        }
    }

    /// <summary>
    /// Takes the history from <paramref name="messages"/>. A list that begins with what the API
    /// holds keeps the thread and stages the rest. Any other list replaces the history, and the
    /// next turn starts a new thread with it.
    /// </summary>
    internal void ReplaceMessages(IReadOnlyList<BetaMessageParam> messages)
    {
        ThrowIfTurnInProgress();

        var given = messages.Select(message => new ThreadEntry(message)).ToList();
        if (given.Count < _stored.Count || !_stored.Zip(given, SameMessage).All(same => same))
        {
            _stored.Clear();
            StartNewThread();
        }

        _staged.Clear();
        _staged.AddRange(given.Skip(_stored.Count));
    }

    internal async Task<BetaMessage> Send(
        IEnumerable<BetaMessageParam>? messages,
        Func<MessageCreateParams, MessageCreateParams>? configure,
        CancellationToken cancellationToken,
        MessageCreateParams? inherited = null
    )
    {
        var turn = StartTurn(messages, configure, inherited);
        try
        {
            var resumed = BetaAutoResumeHandler.Of(Service)?.StartTurn(Request(turn));
            try
            {
                var reply = resumed is not null
                    ? await ResumedReply(resumed, turn, cancellationToken).ConfigureAwait(false)
                    : await Create(turn, request => Service.Create(request, cancellationToken))
                        .ConfigureAwait(false);
                RecordReply(turn, reply);
                return reply;
            }
            catch when (resumed is { Resumed: true })
            {
                TakeBackStop(turn);
                if (_staged.Count == turn.StagedBefore)
                {
                    RestoreThreadToken(turn);
                }
                StartNewThread();
                throw;
            }
        }
        finally
        {
            EndTurn(turn);
        }
    }

    async Task<T> Create<T>(Turn turn, Func<MessageCreateParams, Task<T>> create)
    {
        while (true)
        {
            try
            {
                return await create(Request(turn)).ConfigureAwait(false);
            }
            catch (AnthropicApiException e) when (RecoversFrom(turn, e)) { }
        }
    }

    async Task<BetaMessage> ResumedReply(
        ResumedTurn resumed,
        Turn turn,
        CancellationToken cancellationToken
    )
    {
        while (true)
        {
            using var response = await Create(
                    turn,
                    request => Service.WithRawResponse.Create(request, cancellationToken)
                )
                .ConfigureAwait(false);
            var message = await response.Deserialize(cancellationToken).ConfigureAwait(false);
            var joined = resumed.Join(JsonNodes.ToObject(message));
            if (!resumed.StartResume(joined, response.RequestID))
            {
                return resumed.Resumed
                    ? joined.Deserialize<BetaMessage>(ModelBase.SerializerOptions)!
                    : message;
            }
            ResumeFrom(turn, resumed.LastStop!);
        }
    }

    async IAsyncEnumerable<BetaRawMessageStreamEvent> ResumedEvents(
        ResumedTurn resumed,
        Turn turn,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        var first = await Open().ConfigureAwait(false);
        await foreach (var streamEvent in first.ResumeWith(resumed, Next).ConfigureAwait(false))
        {
            yield return streamEvent.Deserialize<BetaRawMessageStreamEvent>(
                ModelBase.SerializerOptions
            )!;
        }

        async Task<StreamedResponse?> Next()
        {
            ResumeFrom(turn, resumed.LastStop!);
            return await Open().ConfigureAwait(false);
        }

        async Task<StreamedResponse> Open()
        {
            var response = await Create(
                    turn,
                    request => Service.WithRawResponse.CreateStreaming(request, cancellationToken)
                )
                .ConfigureAwait(false);
            return new(response.RequestID, Read(response, cancellationToken));
        }

        static async IAsyncEnumerable<JsonObject> Read(
            StreamingHttpResponse<BetaRawMessageStreamEvent> response,
            [EnumeratorCancellation] CancellationToken token
        )
        {
            using (response)
            {
                await foreach (var streamEvent in response.Enumerate(token).ConfigureAwait(false))
                {
                    if (streamEvent.Value is BetaRawMessageStopEvent)
                    {
                        response.Span?.SetStatus(ActivityStatusCode.Ok);
                    }
                    yield return JsonNodes.ToObject(streamEvent);
                }
            }
        }
    }

    /// <summary>One streamed turn, which starts when the result is first read.</summary>
    internal async IAsyncEnumerable<BetaRawMessageStreamEvent> Stream(
        IEnumerable<BetaMessageParam>? messages,
        Func<MessageCreateParams, MessageCreateParams>? configure,
        [EnumeratorCancellation] CancellationToken cancellationToken,
        MessageCreateParams? inherited = null
    )
    {
        // Null once the turn has ended.
        Turn? turn = StartTurn(messages, configure, inherited);
        StreamedReply? reply = null;
        IAsyncEnumerator<BetaRawMessageStreamEvent>? events = null;
        try
        {
            var resumed = BetaAutoResumeHandler.Of(Service)?.StartTurn(Request(turn));
            bool more;
            while (true)
            {
                events = (
                    resumed == null
                        ? Service.CreateStreaming(Request(turn), cancellationToken)
                        : ResumedEvents(resumed, turn, cancellationToken)
                ).GetAsyncEnumerator(cancellationToken);
                try
                {
                    more = await events.MoveNextAsync().ConfigureAwait(false);
                    break;
                }
                catch (AnthropicApiException e) when (RecoversFrom(turn, e))
                {
                    await events.DisposeAsync().ConfigureAwait(false);
                    events = null;
                }
            }

            while (more)
            {
                var streamEvent = events.Current;
                if (streamEvent.Value is BetaRawMessageStartEvent start)
                {
                    reply ??= new StreamedReply(start);
                }
                else if (turn != null && reply?.Add(streamEvent) is { } whole)
                {
                    RecordReply(turn, whole with { ID = resumed?.LastMessageID ?? whole.ID });
                    EndTurn(turn);
                    turn = null;
                }

                yield return streamEvent;

                more = await events.MoveNextAsync().ConfigureAwait(false);
            }
        }
        finally
        {
            if (turn != null)
            {
                if (reply != null)
                {
                    TakeBackStop(turn);
                    if (ThreadTokenSentBy(turn) is { } token)
                    {
                        _cutOffResume = (token, _stored.Count + _staged.Count);
                    }
                    // The API holds either the whole reply or none of it. A refused turn is not
                    // recorded, whether or not all of its stream was read.
                    if (!reply.IsRefusal)
                    {
                        RestoreThreadToken(turn);
                        Store(
                            reply.Partial() is { } part
                                ? new ReceivedReply(part, Whole: false, turn.ResumesTurn)
                                {
                                    CutOffWithResumption = UsesResumption(turn.Fields),
                                }
                                : null
                        );
                    }
                    StartNewThread();
                }
                EndTurn(turn);
            }
            if (events != null)
            {
                await events.DisposeAsync().ConfigureAwait(false);
            }
        }
    }

    /// <summary>
    /// Refuses <paramref name="fields"/> as the fields of the next turn when that turn continues
    /// the thread with another <c>system</c> or <c>tools</c> than the thread was created with. A
    /// continue leaves both out, so the API could not reject the change itself.
    /// </summary>
    internal void ThrowIfCreateOnlyChanged(MessageCreateParams fields)
    {
        if (_anchor is not ThreadAnchor.Continue created)
        {
            return;
        }

        var changed = new List<string>();
        if (!SameValue(Field(fields, "system"), created.System))
        {
            changed.Add("`System`");
        }
        var toolsChanged = !SameValue(Field(fields, "tools"), created.Tools);
        if (toolsChanged)
        {
            changed.Add("`Tools`");
        }
        if (changed.Count > 0)
        {
            throw new InvalidOperationException(
                $"Cannot change {string.Join(" and ", changed)} on a thread: the server keeps "
                    + "the `System` and `Tools` the thread was created with. To change them, "
                    + "start a new thread from `thread.Params`."
                    + (
                        toolsChanged
                            ? " To add or remove tools on this thread, send `tool_addition` or "
                                + "`tool_removal` blocks in a `system` message."
                            : ""
                    )
            );
        }
    }

    void ThrowIfTurnInProgress()
    {
        if (_turn != null)
        {
            throw new InvalidOperationException(
                "Another turn is in progress on this message thread. Wait for it to end, or "
                    + "dispose its stream."
            );
        }
    }

    void Stage(IEnumerable<BetaMessageParam> messages)
    {
        foreach (var entry in messages.Select(message => new ThreadEntry(message)))
        {
            // The history already holds the last reply, so a copy directly after it adds nothing.
            if (!RepeatsLastReply(entry))
            {
                _staged.Add(entry);
            }
        }
    }

    bool RepeatsLastReply(ThreadEntry entry) =>
        _staged.Count == 0
        && _stored.LastOrDefault() is { Reply: not null } last
        && SameMessage(last, entry);

    internal void DropPartialReply()
    {
        if (_staged.Count == 0 && _stored.LastOrDefault() is { Reply.Whole: false })
        {
            _stored.RemoveAt(_stored.Count - 1);
        }
    }

    Turn StartTurn(
        IEnumerable<BetaMessageParam>? messages,
        Func<MessageCreateParams, MessageCreateParams>? configure,
        MessageCreateParams? inherited
    )
    {
        ThrowIfTurnInProgress();

        List<BetaMessageParam> given = [.. messages ?? []];
        var before = configure == null ? _fields : Params;
        var fields = before;
        if (ChangesToResume is { } stopped && given.All(message => RepeatsLastReply(new(message))))
        {
            fields = ResumptionToken.Drop(WithChanges(stopped.After, stopped.Before, before));
            fields = WithStoppedContainer(fields);
        }
        var after = configure == null ? fields : configure(fields);
        ThrowIfCreateOnlyChanged(after);

        var stagedBefore = _staged.Count;
        Stage(given);

        // With nothing new to send, a turn whose stream ended early is sent again, in place of the
        // part of its reply that arrived.
        DropPartialReply();

        after = WithoutStaleToken(after, _stored.Count + _staged.Count);
        fields = ResumptionToken.Continue(after, ReplyToContinue, _lastChanges?.After.Container);
        return _turn = new Turn(fields, stagedBefore)
        {
            Changes = new(
                Without(before, "fallback_credit_token"),
                Without(WithCredentialsUpdatedSince(inherited, after), "fallback_credit_token")
            ),
            EarlierChanges = _lastChanges,
            StoredBefore = _stored.Count,
        };
    }

    void EndTurn(Turn turn)
    {
        _turn = null;

        // What the turn was given is still staged only when the turn was not recorded. It is taken
        // back, so that making the same call again sends it once.
        if (_staged.Count > turn.StagedBefore)
        {
            _staged.RemoveRange(turn.StagedBefore, _staged.Count - turn.StagedBefore);
        }

        Stage(turn.Appended);
    }

    MessageCreateParams Request(Turn turn)
    {
        var request = MessageCreateParams.FromRawUnchecked(
            StainlessHelperHeader.Tagged(
                turn.Fields.RawHeaderData,
                StainlessHelperHeader.MessageThread
            ),
            turn.Fields.RawQueryData,
            turn.Fields.RawBodyData
        ) with
        {
            Messages =
            [
                .. _anchor is ThreadAnchor.Continue ? [] : StoredToSendAgain(turn),
                .. _staged.Select(entry => entry.Param),
            ],
        };
        request = ResumptionToken.JoinUnfinishedTurn(request);
        if (_anchor is ThreadAnchor.Unthreaded)
        {
            return Without(request, "thread");
        }

        ApiEnum<string, AnthropicBeta> threads = AnthropicBeta.MessageThreads2026_08_12;
        var betas = request.Betas ?? [];
        request = request with { Betas = betas.Contains(threads) ? betas : [.. betas, threads] };
        return _anchor is ThreadAnchor.Continue { PreviousMessageID: var previousMessageID }
            ? Without(
                request with
                {
                    Thread = new BetaThreadContinueParams { PreviousMessageID = previousMessageID },
                },
                "system",
                "tools"
            )
            : request with
            {
                Thread = new BetaThreadCreateParams(),
            };
    }

    /// <summary>
    /// What the API held, as a request that sends it again carries it. The messages up to the last
    /// reply go without the <c>cache_control</c> of their content blocks, each of which was set
    /// for the request that first sent it. The messages after it were never answered.
    /// </summary>
    IEnumerable<BetaMessageParam> StoredToSendAgain(Turn turn)
    {
        var end =
            ResumptionToken.IsSentBy(turn.Fields) && _staged.Count == 0
                ? _stored.FindLastIndex(entry => entry.Reply == null) + 1
                : _stored.Count;
        var answered = _stored.GetRange(0, end).FindLastIndex(entry => entry.Reply != null) + 1;
        return _stored.Select(
            (entry, index) => index < answered ? WithoutCacheControl(entry) : entry.Param
        );
    }

    static BetaMessageParam WithoutCacheControl(ThreadEntry entry)
    {
        var message = JsonSerializer.SerializeToNode(entry.Wire);
        RemoveCacheControl(message);
        return new BetaMessageParam(JsonSerializer.SerializeToElement(message));
    }

    static void RemoveCacheControl(JsonNode? node)
    {
        switch (node)
        {
            case JsonArray items:
                foreach (var item in items.OfType<JsonObject>())
                {
                    RemoveCacheControl(item);
                }
                break;
            case JsonObject fields:
                fields.Remove("cache_control");
                foreach (var key in s_keysThatHoldBlocks)
                {
                    RemoveCacheControl(fields[key]);
                }
                break;
        }
    }

    bool UsesResumption(MessageCreateParams fields) =>
        fields.RawBodyData.ContainsKey("resumption")
            ? fields.Resumption?.Value is BetaResumptionEnabled
            : BetaAutoResumeHandler.Of(Service) != null;

    string? ThreadTokenSentBy(Turn turn) =>
        ResumptionToken.SentBy(turn.Fields) is { } token && token == ResumptionToken.SentBy(_fields)
            ? token
            : null;

    void RestoreThreadToken(Turn turn)
    {
        if (
            turn.ThreadToken is { } token
            && _fields.Resumption?.Value is BetaResumptionEnabled { Token: null }
        )
        {
            _fields = _fields with { Resumption = new BetaResumptionEnabled { Token = token } };
            _cutOffResume = (token, _stored.Count + _staged.Count);
        }
    }

    internal MessageCreateParams WithoutStaleToken(MessageCreateParams fields, int messageCount) =>
        _cutOffResume is { } cutOff
        && cutOff.Token == ResumptionToken.SentBy(fields)
        && messageCount > cutOff.MessageCount
            ? ResumptionToken.Drop(fields)
            : fields;

    void ResumeFrom(Turn turn, BetaMessage stop)
    {
        turn.ThreadToken ??= ThreadTokenSentBy(turn);
        RecordReply(turn, stop);
        turn.Fields = ResumptionToken.Resume(turn.Fields, stop, turn.Fields.Container);
    }

    bool IsResumed(Turn turn) => _stored.Count > turn.StoredBefore;

    void TakeBackStop(Turn turn)
    {
        if (IsResumed(turn))
        {
            _staged.AddRange(_stored.Skip(turn.StoredBefore));
            _staged.RemoveAt(_staged.Count - 1);
            _stored.RemoveRange(turn.StoredBefore, _stored.Count - turn.StoredBefore);
            _lastChanges = turn.EarlierChanges;
        }
    }

    void RecordReply(Turn turn, BetaMessage reply)
    {
        TakeBackStop(turn);
        _fields = ResumptionToken.Drop(_fields);
        if (IsRefusal(reply))
        {
            // The API may hold the refused turn, and a continue cannot leave it out.
            StartNewThread();
            return;
        }

        Store(new ReceivedReply(reply, Whole: true, turn.ResumesTurn));
        _lastChanges = turn.Changes = new(
            WithContainerOf(turn.Changes.Before, reply),
            WithContainerOf(turn.Changes.After, reply)
        );
        if (_anchor is ThreadAnchor.Create)
        {
            // What creates the thread is the thread's from then on, also when it was given for
            // that turn only.
            _fields = Without(_fields, "system", "tools") with
            {
                System = turn.Fields.System,
                Tools = turn.Fields.Tools,
            };
        }
        _anchor = _anchor switch
        {
            ThreadAnchor.Create create => new ThreadAnchor.Continue(
                reply.ID,
                Field(turn.Fields, "system"),
                Field(turn.Fields, "tools"),
                create.ReplacesThreadNotFound ? Without(turn.Fields, "resumption") : null
            ),
            ThreadAnchor.Continue created => created with
            {
                PreviousMessageID = reply.ID,
                ReplacedThreadNotFoundWith = null,
            },
            _ => _anchor,
        };
        _fields = WithContainerOf(_fields, reply);

        // A thread keeps one model, so the API does not hold a turn that a fallback model wrote.
        var iterations = reply.Usage.Iterations ?? [];
        if (iterations.Any(iteration => iteration.Value is BetaFallbackMessageIterationUsage))
        {
            StartNewThread();
        }
    }

    /// <summary>
    /// Container-bound server tools reject a request that leaves out the container the turn before
    /// it ran in, so its id is sent on later requests unless the caller named one.
    /// </summary>
    internal static MessageCreateParams WithContainerOf(
        MessageCreateParams fields,
        BetaMessage reply
    ) =>
        (reply.Container, fields.Container) switch
        {
            ({ } container, null) => fields with { Container = container.ID },
            ({ } container, { Value: BetaContainerParams { ID: null } named }) => fields with
            {
                Container = named with { ID = container.ID },
            },
            _ => fields,
        };

    /// <summary>Moves what was staged to what the API holds, followed by the reply to it.</summary>
    void Store(ReceivedReply? reply)
    {
        _stored.AddRange(_staged);
        _staged.Clear();
        if (reply != null)
        {
            _stored.Add(new ThreadEntry(ToAssistantParam(reply.Message), reply));
        }
    }

    /// <summary>
    /// Whether the turn should be sent again because the API rejected its thread in a way the
    /// thread has now adjusted for. The error code decides, never the message. The anchor only
    /// moves from continue to create to unthreaded, so a turn sends at most three requests.
    /// </summary>
    bool RecoversFrom(Turn turn, AnthropicApiException error)
    {
        var code = ErrorCode(error.ResponseBody);
        if (_anchor is ThreadAnchor.Continue continued && s_replayCodes.Contains(code))
        {
            // An API that finds neither a thread nor the one that replaced it may be unable to
            // store the conversation, unless the request fields changed in between.
            var notFound = code == NotFoundCode;
            _anchor =
                notFound
                && Without(turn.Fields, "resumption").Equals(continued.ReplacedThreadNotFoundWith)
                && UnsupportedRequestBehavior == BetaUnsupportedRequestBehavior.ContinueUnthreaded
                    ? new ThreadAnchor.Unthreaded()
                    : new ThreadAnchor.Create(ReplacesThreadNotFound: notFound);
            return true;
        }

        if (
            _anchor is not ThreadAnchor.Unthreaded
            && code == UnsupportedRequestCode
            && UnsupportedRequestBehavior == BetaUnsupportedRequestBehavior.ContinueUnthreaded
        )
        {
            _anchor = new ThreadAnchor.Unthreaded();
            return true;
        }

        return false;
    }

    static bool IsRefusal(BetaMessage reply) => reply.StopReason?.Value() == BetaStopReason.Refusal;

    static string? ErrorCode(string responseBody)
    {
        try
        {
            return JsonNode
                .Parse(responseBody)
                ?["error"]?["details"]?["error_code"]?.GetValue<string>();
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException)
        {
            return null;
        }
    }

    static bool SameMessage(ThreadEntry a, ThreadEntry b) => JsonElement.DeepEquals(a.Wire, b.Wire);

    static bool SameValue(JsonElement? a, JsonElement? b) =>
        a is { } left ? b is { } right && JsonElement.DeepEquals(left, right) : b == null;

    /// <summary>A body field, or <c>null</c> when it says nothing: unset, null or an empty list.</summary>
    static JsonElement? Field(MessageCreateParams fields, string name) =>
        fields.RawBodyData.TryGetValue(name, out var value)
        && value.ValueKind != JsonValueKind.Null
        && !(value.ValueKind == JsonValueKind.Array && value.GetArrayLength() == 0)
            ? value
            : null;

    static MessageCreateParams WithChanges(
        MessageCreateParams fields,
        MessageCreateParams before,
        MessageCreateParams after
    )
    {
        return MessageCreateParams.FromRawUnchecked(
            Merge(fields.RawHeaderData, before.RawHeaderData, after.RawHeaderData),
            Merge(fields.RawQueryData, before.RawQueryData, after.RawQueryData),
            Merge(fields.RawBodyData, before.RawBodyData, after.RawBodyData)
        );

        static Dictionary<string, JsonElement> Merge(
            IReadOnlyDictionary<string, JsonElement> fields,
            IReadOnlyDictionary<string, JsonElement> before,
            IReadOnlyDictionary<string, JsonElement> after
        )
        {
            var merged = fields
                .Where(field => after.ContainsKey(field.Key) || !before.ContainsKey(field.Key))
                .ToDictionary(field => field.Key, field => field.Value);
            foreach (var field in after)
            {
                if (!before.TryGetValue(field.Key, out var old) || WasSet(field, old))
                {
                    merged[field.Key] = field.Value;
                }
            }
            return merged;
        }

        // Setting a field makes a new element, even for the same value. The thread and the runner
        // set `container` and `tools` themselves, so those are compared by value.
        static bool WasSet(KeyValuePair<string, JsonElement> field, JsonElement old) =>
            field.Key is "container" or "tools"
                ? !SameValue(old, field.Value)
                : !old.Equals(field.Value);
    }

    MessageCreateParams WithCredentialsUpdatedSince(
        MessageCreateParams? inherited,
        MessageCreateParams fields
    )
    {
        if (inherited == null)
        {
            return fields;
        }

        var before = Credentials(inherited);
        var updated = WithChanges(fields, before, Credentials(_fields));
        return WithChanges(updated, before, Credentials(fields));
    }

    static MessageCreateParams Credentials(MessageCreateParams fields) =>
        MessageCreateParams.FromRawUnchecked(
            fields
                .RawHeaderData.Where(header => header.Key != "anthropic-beta")
                .ToDictionary(header => header.Key, header => header.Value),
            fields.RawQueryData,
            fields
                .RawBodyData.Where(field => field.Key is "mcp_servers" or "billing_policy")
                .ToDictionary(field => field.Key, field => field.Value)
        );

    // The keys are removed because setting a param to null would send a null.
    static MessageCreateParams Without(MessageCreateParams parameters, params string[] names) =>
        MessageCreateParams.FromRawUnchecked(
            parameters.RawHeaderData,
            parameters.RawQueryData,
            parameters
                .RawBodyData.Where(field => !names.Contains(field.Key))
                .ToDictionary(field => field.Key, field => field.Value)
        );
}
