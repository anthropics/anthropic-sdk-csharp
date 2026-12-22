using System;
using System.Linq;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Helpers.Fallbacks;
using Anthropic.Helpers.Resumption;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Messages;
using Anthropic.Services.Beta;
using static Anthropic.Core.JsonNodes;

namespace Anthropic.Helpers;

/// <summary>
/// Finishes turns that stop early, so that one call returns the whole turn.
///
/// <code>
/// AnthropicClient client = new() { Handlers = [new BetaAutoResumeHandler(maxResumes: 3)] };
/// </code>
///
/// <para>When a response stops at <c>max_tokens</c>, the server timeout or <c>pause_turn</c>, the
/// handler resumes the turn: it sends another request that continues where the response stopped.
/// You get all the output as one response.</para>
///
/// <para>It applies to <c>Create</c> and <c>CreateStreaming</c> on <c>client.Beta.Messages</c>,
/// unless the request sets <c>Thread</c>. To turn it off for one call, set
/// <c>Resumption = new BetaResumptionDisabled()</c>.</para>
///
/// <para>Other requests, such as <c>CountTokens</c> and batches, do not get the
/// <c>resumption-2026-10-08</c> beta. If they need it, add it to <c>Betas</c>.</para>
///
/// <para>A thread from <c>client.Beta.Messages.Thread()</c> resumes its turns within the same
/// limits. A tool runner stops at a turn that reaches them.</para>
///
/// <para>Add this handler to <c>Handlers</c> directly. If it is inside another handler or your own
/// <c>HttpClient</c>, threads do not resume and tool runners ignore its limits.</para>
///
/// <para><c>MaxTokens</c> and the client's timeout apply to each request, not to the whole turn.
/// <c>Usage</c> is the total of the turn. If more than one model served the turn, <c>Usage</c>
/// covers only the last one, and <c>Usage.Iterations</c> covers them all.</para>
///
/// <para>A turn that cannot be resumed, such as one with a small <c>MaxTokens</c>, is returned as it
/// is, with any block that was cut off in <c>IncompleteContent</c>. If a request that resumes the
/// turn fails, the call throws its exception.</para>
///
/// <para>With <c>Create&lt;T&gt;</c>, an answer that is still cut off has no <c>Parsed()</c> value:
/// its text is in <c>IncompleteContent</c>, and <c>Content</c> can be empty.</para>
///
/// <para>List it first in <c>Handlers</c> for the others to run on each request. If a handler before
/// it retries or clones requests, turns may not be resumed. A handler after it that edits the body
/// has to make the same edit each time, or the API rejects the resume.</para>
///
/// <para>This handler cannot be combined with <see cref="BetaRefusalFallbackHandler"/>. To handle
/// refusals, use the <c>Fallbacks</c> request param, where it is available. Fallbacks are not tried
/// once a turn resumes. With auto-resume on, a fallback model starts the text again instead of
/// continuing it, so text before a <c>fallback</c> block can be repeated after it. To avoid showing
/// it twice, clear the reply's displayed text since the last tool result when that block arrives,
/// and send the history back unchanged.</para>
/// </summary>
public sealed class BetaAutoResumeHandler : DelegatingHandler
{
    static readonly ApiEnum<string, AnthropicBeta> s_beta = AnthropicBeta.Resumption2026_10_08;

    readonly int? _maxResumes;
    readonly Func<BetaAutoResumeContext, bool>? _shouldResume;

    /// <summary>Creates a handler that resumes a turn a limited number of times.</summary>
    /// <param name="maxResumes">The most times to resume one turn.</param>
    /// <param name="shouldResume">Return <c>false</c> to get a stopped turn as it is.</param>
    public BetaAutoResumeHandler(
        int maxResumes,
        Func<BetaAutoResumeContext, bool>? shouldResume = null
    )
    {
        _maxResumes = maxResumes;
        _shouldResume = shouldResume;
    }

    /// <summary>Creates a handler with no limit on the number of resumes.</summary>
    /// <param name="shouldResume">Return <c>false</c> to get a stopped turn as it is.</param>
    public BetaAutoResumeHandler(Func<BetaAutoResumeContext, bool> shouldResume)
    {
        _shouldResume = shouldResume ?? throw new ArgumentNullException(nameof(shouldResume));
    }

    internal static BetaAutoResumeHandler? Of(IMessageService service) =>
        (service as MessageService)
            ?.ClientOptions?.Handlers.OfType<BetaAutoResumeHandler>()
            .LastOrDefault();

    internal ResumedTurn StartTurn(MessageCreateParams request) =>
        new(request, _maxResumes, _shouldResume);

    /// <inheritdoc/>
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        if (
            ApiCall.From(request) is not { Params: MessageCreateParams parameters } call
            || request is not { RequestUri: { } uri, Content: { } content }
        )
        {
            return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        var body = JsonNode
            .Parse(await content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false))!
            .AsObject();
        var isFromThread = StainlessHelperHeader.Has(request, StainlessHelperHeader.MessageThread);
        if (body["thread"] != null && !isFromThread)
        {
            return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        AnthropicClientWithRawResponse.AppendBetaHeader(request, s_beta.Raw());
        StainlessHelperHeader.Append(request, StainlessHelperHeader.AutoResumeMiddleware);
        if (!body.ContainsKey("resumption") && !ContinuesPausedTurn(body["messages"]!.AsArray()))
        {
            body["resumption"] = new JsonObject { ["type"] = "enabled" };
        }
        var isEnabled = GetString(body["resumption"]?["type"]) == "enabled";
        if (
            isEnabled
            && StainlessHelperHeader.Has(request, StainlessHelperHeader.FallbackRefusalMiddleware)
        )
        {
            throw BetaRefusalFallbackHandler.ResumptionNotSupported();
        }

        RequestTemplate template = new(uri, request)
        {
            Headers = RequestTemplate.Copy(request.Headers),
            ContentHeaders = RequestTemplate.Copy(content.Headers),
        };
        var isStreaming = GetBool(body["stream"]);
        call.ResumedBy = this;
        HttpResponse first = new()
        {
            RawMessage = await Send(template.Build(body), cancellationToken).ConfigureAwait(false),
        };
        if (!isEnabled || isFromThread || call.ResumedBy != this || !first.IsSuccessStatusCode)
        {
            return first.RawMessage;
        }

        call.StopRetries();
        var turn = StartTurn(parameters);
        if (isStreaming)
        {
            return new ResumedStream(turn, first, Resume).Response();
        }

        call.PauseTimeout();
        try
        {
            var response = first;
            while (true)
            {
                var json = await response.ReadAsString(cancellationToken).ConfigureAwait(false);
                var joined = turn.Join(JsonNode.Parse(json)!.AsObject());
                if (!turn.StartResume(joined, response.RequestID))
                {
                    if (turn.Resumed)
                    {
                        WireShape.ReplaceBody(response.RawMessage, joined);
                    }
                    return response.RawMessage;
                }
                response.Dispose();
                response = await Resume(cancellationToken).ConfigureAwait(false);
            }
        }
        finally
        {
            call.RestartTimeout();
        }

        Task<HttpResponse> Resume(CancellationToken token) =>
            call.Send(() => template.Build(turn.NextBody(body)), Send, token);

        // Reads the body as a part of the attempt, so that a dropped one is retried.
        async Task<HttpResponseMessage> Send(HttpRequestMessage attempt, CancellationToken token)
        {
            var response = await base.SendAsync(attempt, token).ConfigureAwait(false);
            if (isStreaming || !response.IsSuccessStatusCode)
            {
                return response;
            }

            try
            {
                await new HttpResponse { RawMessage = response }
                    .ReadAsString(token)
                    .ConfigureAwait(false);
                return response;
            }
            catch
            {
                if (
                    response.Headers.TryGetValues("x-should-retry", out var shouldRetry)
                    && shouldRetry.Contains("false", StringComparer.OrdinalIgnoreCase)
                )
                {
                    ApiCall.From(attempt)?.StopRetries();
                }
                response.Dispose();
                throw;
            }
        }
    }

    // With resumption enabled, the API only continues a paused turn from a token.
    static bool ContinuesPausedTurn(JsonArray messages)
    {
        if (messages.Count == 0)
        {
            return true;
        }
        var type = GetString((messages.Last()!["content"] as JsonArray)?.LastOrDefault()?["type"]);
        return type != null
            && (
                type.EndsWith("_tool_use", StringComparison.Ordinal)
                || type.EndsWith("_tool_result", StringComparison.Ordinal)
            );
    }
}
