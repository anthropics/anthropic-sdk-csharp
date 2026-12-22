using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Exceptions;
using Anthropic.Helpers;
using Anthropic.Helpers.Beta;
using Anthropic.Helpers.Threads;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Messages;
using Anthropic.Tests.Core.Telemetry;
using static Anthropic.Tests.Helpers.AutoResumeTestSupport;
using static Anthropic.Tests.TestHelpers.ReflectionTripwire;

namespace Anthropic.Tests.Helpers.Beta;

[Collection("console stderr")]
public class BetaMessageThreadResumptionTest
{
    const string Enabled = """{"type":"enabled"}""";

    const string Disabled = """{"type":"disabled"}""";

    const string Resumed = """{"type":"enabled","token":"T"}""";

    static readonly BetaMessageParam s_hi = new BetaUserMessageParam { Content = "hi" };

    static readonly ThreadCreateParams s_fields = new()
    {
        Model = "m",
        MaxTokens = 8000,
        Messages = [],
    };

    static BetaMessageThread Thread(FakeTransport transport, params DelegatingHandler[] handlers) =>
        Client(transport, handlers)
            .Beta.Messages.Thread(s_fields with { Resumption = new BetaResumptionEnabled() });

    static Task<BetaMessage> Send(
        BetaMessageThread thread,
        bool streaming,
        params BetaMessageParam[] messages
    )
    {
        var token = TestContext.Current.CancellationToken;
        return streaming
            ? thread.SendStreaming(messages, null, token).Aggregate()
            : thread.Send(messages, null, token);
    }

    static async Task LeaveAfterFirstBlock(IAsyncEnumerable<BetaRawMessageStreamEvent> stream)
    {
        await foreach (var streamEvent in stream)
        {
            if (streamEvent.TryPickContentBlockStop(out _))
            {
                break;
            }
        }
    }

    static Reply Pause(string? token = null) => new("pause_turn", Text("a")) { Token = token };

    static ThreadSendParams EnableResumption(ThreadSendParams fields) =>
        fields with
        {
            Betas = [AnthropicBeta.Resumption2026_10_08],
            Resumption = new BetaResumptionEnabled(),
        };

    static IEnumerable<string?> Sent(FakeTransport transport, string field) =>
        transport.JsonBodies.Select(body => body[field]?.ToJsonString());

    [Fact]
    public async Task TheSpanOfAStreamThatIsResumedSucceeds()
    {
        using RecordedTrace trace = new();
        var thread = Thread(
            Transport(Timeout("T"), Done()),
            new BetaAutoResumeHandler(maxResumes: 1)
        );

        await Send(thread, true, s_hi);

        Assert.Equal(ActivityStatusCode.Ok, trace.Spans[0].Status);
    }

    [Fact]
    public async Task SendingBackAResumedStreamKeepsTheFieldsOfTheTurn()
    {
        var transport = Transport(Timeout("S"), Timeout("T"), Done());
        var thread = Thread(transport, new BetaAutoResumeHandler(maxResumes: 1));
        var token = TestContext.Current.CancellationToken;

        var stream = thread.SendStreaming([s_hi], f => f with { MaxTokens = 9000 }, token);
        await thread.Send(await stream.Aggregate(), token);

        MessageThreadTestSupport.AssertContinue(transport.JsonBodies[2], "m2");
        Assert.Equal(Resumed, Sent(transport, "resumption").Last());
        Assert.Equal("9000", Sent(transport, "max_tokens").Last());
    }

    [Fact]
    public async Task AResumeDoesNotTakeTheFieldsOfARefusedTurn()
    {
        var transport = Transport(Timeout("R"), Timeout("T"), Timeout("S"), new("refusal"), Done());
        var thread = Thread(transport, new BetaAutoResumeHandler(maxResumes: 1));
        var token = TestContext.Current.CancellationToken;

        await thread.Send([s_hi], f => f with { MaxTokens = 9000 }, token);
        await thread.Send([s_hi], f => f with { MaxTokens = 7000 }, token);
        await Send(thread, false);

        Assert.Equal(Resumed, Sent(transport, "resumption").Last());
        Assert.Equal("9000", Sent(transport, "max_tokens").Last());
    }

    [Fact]
    public async Task ATokenSetOnTheThreadIsSentOnce()
    {
        var transport = Transport(Done(), Done());
        var thread = Thread(transport);
        thread.Update(f => f with { Resumption = new BetaResumptionEnabled { Token = "T" } });

        await Send(thread, false, s_hi);
        await Send(thread, false, s_hi);

        Assert.Equal([Resumed, Enabled], Sent(transport, "resumption"));
    }

    [Fact]
    public async Task AMessageAfterAStreamThatWasLeftGoesWithoutTheToken()
    {
        var transport = Transport(Done(), Done(), Done());
        var thread = Thread(transport);
        thread.Update(f => f with { Resumption = new BetaResumptionEnabled { Token = "T" } });
        thread.Append(s_hi);

        await LeaveAfterFirstBlock(thread.SendStreaming(TestContext.Current.CancellationToken));
        await LeaveAfterFirstBlock(thread.SendStreaming(TestContext.Current.CancellationToken));
        await Send(thread, false, s_hi);

        Assert.Equal([Resumed, Resumed, Enabled], Sent(transport, "resumption"));
    }

    [Fact]
    public async Task AResumeJoinsAPrefillWithTheReply()
    {
        var transport = Transport(Timeout("T", Text("b")), Done());
        var thread = Thread(transport);

        await Send(thread, false, s_hi, new BetaAssistantMessageParam { Content = "a" });
        await Send(thread.Fork(), false);

        Assert.Equal(
            """[{"type":"text","text":"a"},{"type":"text","text":"b"}]""",
            transport.JsonBodies[1]["messages"]![1]!["content"]!.ToJsonString()
        );
    }

    [Fact]
    public async Task APausedTurnWithoutATokenKeepsItsBetas()
    {
        var transport = Transport(Pause(), Done(), Done());
        var thread = Client(transport).Beta.Messages.Thread(s_fields);

        await thread.Send([s_hi], EnableResumption, TestContext.Current.CancellationToken);
        await Send(thread, false);
        await Send(thread, false);

        Assert.Equal([Enabled, Disabled, null], Sent(transport, "resumption"));
        Assert.Contains("resumption-2026-10-08", transport.BetaHeaderValues(1).Single());
        Assert.DoesNotContain("resumption-2026-10-08", transport.BetaHeaderValues(2).Single());
    }

    [Fact]
    public async Task AResumeWhoseStreamWasLeftKeepsItsBetas()
    {
        var transport = Transport(Timeout("T"), Done(), Done());
        var thread = Client(transport).Beta.Messages.Thread(s_fields);

        await thread.Send([s_hi], EnableResumption, TestContext.Current.CancellationToken);
        await LeaveAfterFirstBlock(thread.SendStreaming(TestContext.Current.CancellationToken));
        await Send(thread, false);

        Assert.Equal([Enabled, Resumed, Resumed], Sent(transport, "resumption"));
        Assert.Contains("resumption-2026-10-08", transport.BetaHeaderValues(2).Single());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ACallStartsOverAfterAFailedResume(bool streaming)
    {
        var stop = Timeout("T") with { Container = "c1" };
        var transport = Transport(stop).EnqueueError(401).Enqueue(Done());
        var thread = Thread(transport, new BetaAutoResumeHandler(maxResumes: 3));
        var token = TestContext.Current.CancellationToken;
        static ThreadSendParams Configure(ThreadSendParams fields) =>
            fields with
            {
                System = "s",
                Tools = [new BetaTool { Name = "a", InputSchema = new() }],
            };

        await Assert.ThrowsAsync<AnthropicUnauthorizedException>(() =>
            streaming
                ? thread.SendStreaming([s_hi], Configure, token).Aggregate()
                : thread.Send([s_hi], Configure, token)
        );
        await Send(thread, streaming, streaming ? [] : [s_hi]);

        Assert.All(
            ["thread", "messages", "resumption", "system", "tools"],
            field => Assert.Equal(Sent(transport, field).First(), Sent(transport, field).Last())
        );
        Assert.Equal("\"c1\"", Sent(transport, "container").Last());
    }

    [Theory]
    [InlineData(false, 0, 0, Resumed)]
    [InlineData(true, 0, 0, Resumed)]
    [InlineData(false, 0, 1, Enabled)]
    [InlineData(true, 0, 1, Enabled)]
    [InlineData(false, 1, 1, Enabled)]
    public async Task TheTokenOfTheThreadGoesWithNoNewMessageAfterAFailedResume(
        bool streaming,
        int failedMessages,
        int nextMessages,
        string sent
    )
    {
        var transport = Transport(Timeout("S")).EnqueueError(401).Enqueue(Done());
        var thread = Thread(transport, new BetaAutoResumeHandler(maxResumes: 1));
        thread.Update(f => f with { Resumption = new BetaResumptionEnabled { Token = "T" } });
        thread.Append(s_hi);
        await Assert.ThrowsAsync<AnthropicUnauthorizedException>(() =>
            Send(thread, streaming, [.. Enumerable.Repeat(s_hi, failedMessages)])
        );

        await Send(thread, streaming, [.. Enumerable.Repeat(s_hi, nextMessages)]);

        Assert.Equal(sent, Sent(transport, "resumption").Last());
    }

    [Fact]
    public async Task AToolRunnerIgnoresTheTokenOfTheThreadAfterANewMessage()
    {
        Reply compaction = new("compaction", Json("""{"type":"compaction","content":"c"}"""));
        var transport = Transport(Done(), compaction, Done());
        var thread = Thread(transport);
        thread.Update(f => f with { Resumption = new BetaResumptionEnabled { Token = "T" } });
        var token = TestContext.Current.CancellationToken;
        await LeaveAfterFirstBlock(thread.SendStreaming(s_hi, token));

        thread.Append(s_hi);
        var runner = thread.ToolRunner([]);
        runner.RemoveTools("a");
        runner.CompactBeforeNextTurn();
        await runner.RunUntilDoneAsync(token);

        Assert.Equal([Resumed, Enabled, Enabled], Sent(transport, "resumption"));
        Assert.Contains("tool_removal", Sent(transport, "messages").ElementAt(1));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AToolChangeAfterAFailedResumeGoesWithoutThePartialReply(bool leavesRetry)
    {
        var transport = Transport(Timeout("T")).EnqueueError(401).Enqueue(Done()).Enqueue(Done());
        var thread = Client(transport, new BetaAutoResumeHandler(maxResumes: 1))
            .Beta.Messages.Thread(s_fields);
        await Assert.ThrowsAsync<AnthropicUnauthorizedException>(() => Send(thread, true, s_hi));
        if (leavesRetry)
        {
            await LeaveAfterFirstBlock(thread.SendStreaming(TestContext.Current.CancellationToken));
        }

        var runner = thread.ToolRunner([]);
        runner.AddTools(new BetaTool { Name = "a", InputSchema = new() });
        await runner.RunUntilDoneAsync(TestContext.Current.CancellationToken);

        Assert.Equal(
            ["user", "system"],
            transport.JsonBodies.Last()["messages"]!.AsArray().Select(m => (string?)m!["role"])
        );
    }

    [Fact]
    public async Task AToolRunnerDoesNotRestoreThePartialReplyOfAFailedResume()
    {
        var transport = Transport(Timeout("T")).EnqueueError(401).Enqueue(Pause()).Enqueue(Done());
        var thread = Thread(transport, new BetaAutoResumeHandler(maxResumes: 1));
        await Assert.ThrowsAsync<AnthropicUnauthorizedException>(() => Send(thread, true, s_hi));
        var runner = thread.ToolRunner([]);

        await foreach (var reply in runner.WithCancellation(TestContext.Current.CancellationToken))
        {
            runner.PushMessages(MessageThreadState.ToAssistantParam(reply));
        }

        Assert.Equal("[]", Sent(transport, "messages").Last());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AResumeGoesUnthreadedWhenTheNewThreadIsNotFoundEither(bool streaming)
    {
        const string NotFound =
            """{"type":"error","error":{"type":"not_found_error","message":"x","details":{"error_code":"thread_not_found"}}}""";
        var transport = Transport(Done())
            .EnqueueJson(404, NotFound)
            .Enqueue(Timeout("T"))
            .EnqueueJson(404, NotFound)
            .Enqueue(Done());
        var fields = s_fields with
        {
            UnsupportedRequestBehavior = BetaUnsupportedRequestBehavior.ContinueUnthreaded,
        };
        var thread = Client(transport, new BetaAutoResumeHandler(maxResumes: 3))
            .Beta.Messages.Thread(fields);

        await Send(thread, streaming, s_hi);
        await Send(thread, streaming, s_hi);

        Assert.Equal(Resumed, Sent(transport, "resumption").Last());
        Assert.Null(Sent(transport, "thread").Last());
    }

    [Fact]
    public async Task AThreadRetriesAResponseWhoseBodyWasDropped()
    {
        var transport = new FakeTransport()
            .EnqueueStreaming(new ThrowingStream())
            .Enqueue(Timeout("T"))
            .EnqueueStreaming(new ThrowingStream())
            .Enqueue(Done());

        await Send(Thread(transport, new BetaAutoResumeHandler(maxResumes: 3)), false, s_hi);

        Assert.Equal(4, transport.RequestCount);
    }

    [Fact]
    public async Task CancellingAResumedStreamKeepsTheTextSoFar()
    {
        // The last block takes more than one read, which a cancelled stream does not start.
        var transport = Transport(Timeout("T"), Done(Text("b"), Text(new string('c', 5000))));
        var thread = Thread(transport, new BetaAutoResumeHandler(maxResumes: 3));
        using CancellationTokenSource stopButton = new();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
        {
            await foreach (var streamEvent in thread.SendStreaming(s_hi, stopButton.Token))
            {
                if (streamEvent.TryPickContentBlockStop(out var stop) && stop.Index == 1)
                {
                    stopButton.Cancel();
                }
            }
        });

        Assert.Equal(
            [Text("a").ToJsonString(), Text("b").ToJsonString()],
            thread.LastMessage!.Content.Select(block => block.Json.GetRawText())
        );
    }

    [Fact]
    public async Task AnUpdateDuringATurnAppliesFromTheNextTurn()
    {
        var transport = Transport(Timeout("T"), Done(), Done());
        var thread = Thread(transport, new BetaAutoResumeHandler(maxResumes: 3));

        await foreach (var _ in thread.SendStreaming(s_hi, TestContext.Current.CancellationToken))
        {
            thread.Update(fields => fields with { Model = "n" });
        }
        await Send(thread, false, s_hi);

        Assert.Equal(["\"m\"", "\"m\"", "\"n\""], Sent(transport, "model"));
    }

    static Task<BetaMessage> Resume(BetaMessageThread thread, string by) =>
        by == "tool runner"
            ? thread.ToolRunner([]).RunUntilDoneAsync(TestContext.Current.CancellationToken)
            : Send(by == "fork" ? thread.Fork() : thread, false);

    static BetaRequestMcpServerUrlDefinition McpServer(string token) =>
        new()
        {
            Name = "docs",
            Url = "https://example.com/mcp",
            AuthorizationToken = token,
        };

    static ThreadSendParams OnBehalfOf(string user, ThreadSendParams fields)
    {
        Dictionary<string, JsonElement> raw = new()
        {
            ["x-user"] = JsonSerializer.SerializeToElement(user),
        };
        return ThreadSendParams.FromRawUnchecked(raw, raw, fields.RawBodyData) with
        {
            McpServers = [McpServer(user)],
            UserProfileID = user,
            WorkspaceID = user,
        };
    }

    [Theory]
    [InlineData("thread")]
    [InlineData("fork")]
    [InlineData("tool runner")]
    public async Task CredentialsLastForOneTurn(string resumedBy)
    {
        var transport = Transport(Timeout("S"), Timeout("T"), Done(), Done());
        var thread = Thread(transport, new BetaAutoResumeHandler(maxResumes: 1));
        thread.Update(fields => OnBehalfOf("bob", fields));

        await thread.Send(
            [s_hi],
            fields => OnBehalfOf("alice", fields),
            TestContext.Current.CancellationToken
        );
        await Resume(thread, resumedBy);
        await Send(thread, false, s_hi);

        Assert.Equal(Resumed, Sent(transport, "resumption").ElementAt(2));
        string[] users = ["alice", "alice", "alice", "bob"];
        Assert.Equal(
            users,
            transport.JsonBodies.Select(body =>
                (string)body["mcp_servers"]![0]!["authorization_token"]!
            )
        );
        Assert.All(
            ["anthropic-user-profile-id", "anthropic-workspace-id", "x-user"],
            name =>
                Assert.Equal(
                    users,
                    transport.Requests.SelectMany(request => request.Headers.GetValues(name))
                )
        );
        Assert.Contains("x-user=alice", transport.Uris.ElementAt(2)!.Query);
    }

    [Fact]
    public async Task AResumeKeepsTheBillingPolicyButNotTheFallbackCreditToken()
    {
        var transport = Transport(Pause(), Done());
        var thread = Thread(transport);

        await thread.Send(
            [s_hi],
            fields =>
                fields with
                {
                    BillingPolicy = new(),
                    FallbackCreditToken = "credit",
                    Resumption = null,
                },
            TestContext.Current.CancellationToken
        );
        await Send(thread, false);

        Assert.NotNull(Sent(transport, "billing_policy").Last());
        Assert.Null(Sent(transport, "fallback_credit_token").Last());
    }

    [Fact]
    public async Task AResumeKeepsTheHelperHeaderOfTheToolRunnerThatStopped()
    {
        var transport = Transport(Timeout("T"), Done(), Done());
        var thread = Thread(transport);
        thread.Append(s_hi);

        await thread.ToolRunner([], 1).RunUntilDoneAsync(TestContext.Current.CancellationToken);
        await Send(thread, false);
        await Send(thread, false, s_hi);

        Assert.Equal(["BetaToolRunner, message-thread"], transport.HelperHeaderValues(1));
        Assert.Equal(["message-thread"], transport.HelperHeaderValues(2));
    }

    [Fact]
    public void TheFieldsThatAResumeSendsAgainAreUpToDate()
    {
        // tripwire: may a new field be sent again on a resume? If not, leave it out in
        // MessageThreadState.StartTurn. Add a credential to MessageThreadState.Credentials.
        // Then list it here
        const string Known = """
            Betas BillingPolicy CacheControl Compaction Container ContextManagement Diagnostics
            FallbackCreditToken Fallbacks InferenceGeo MaxTokens McpServers Metadata Model
            RawBodyData Resumption ServerTimeoutMinutes ServiceTier Speed StopSequences System
            Thinking ToolChoice Tools UserProfileID WorkspaceID
            """;

        Assert.Empty(DeclaredPropertyNames(typeof(ThreadSendParams)).Except(Known.Split()));
    }

    [Theory]
    [InlineData("thread")]
    [InlineData("fork")]
    [InlineData("tool runner")]
    public async Task AnUpdateAfterAStopReplacesTheFieldsItChanges(string resumedBy)
    {
        var transport = Transport(Timeout("T"), Done());
        var thread = Thread(transport);
        await thread.Send(
            [s_hi],
            fields => OnBehalfOf("alice", fields) with { Model = "n", MaxTokens = 9000 },
            TestContext.Current.CancellationToken
        );

        thread.Update(fields => fields with { McpServers = [McpServer("new")], MaxTokens = 10000 });
        await Resume(thread, resumedBy);

        Assert.Equal(["9000", "10000"], Sent(transport, "max_tokens"));
        Assert.Equal(["n", "n"], transport.Models);
        Assert.Contains("new", Sent(transport, "mcp_servers").Last());
        Assert.Equal(["alice"], transport.Requests[1].Headers.GetValues("anthropic-workspace-id"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SettingAFieldToTheValueOfTheThreadReplacesItOnAResume(bool byRunner)
    {
        var transport = Transport(Timeout("T"), Done());
        var thread = Thread(transport);
        var token = TestContext.Current.CancellationToken;
        thread.Update(fields => OnBehalfOf("bob", fields));
        await thread.Send([s_hi], fields => OnBehalfOf("alice", fields), token);

        if (byRunner)
        {
            var runner = thread.ToolRunner([]);
            runner.SetParams(fields => fields with { McpServers = [McpServer("bob")] });
            await runner.RunUntilDoneAsync(token);
        }
        else
        {
            thread.Update(fields => fields with { McpServers = [McpServer("bob")] });
            await Send(thread, false);
        }

        Assert.Equal(["alice"], transport.Requests[1].Headers.GetValues("anthropic-workspace-id"));
        Assert.Contains("bob", Sent(transport, "mcp_servers").Last());
    }

    [Theory]
    [InlineData(false, null)]
    [InlineData(true, null)]
    [InlineData(false, "own")]
    public async Task AResumeTakesCredentialsUpdatedDuringARunUnlessTheRunnerSetItsOwn(
        bool streaming,
        string? own
    )
    {
        var transport = Transport(new("tool_use", Call("a")), Timeout("T"), Done());
        var thread = Thread(transport);
        var token = TestContext.Current.CancellationToken;
        thread.Update(fields => fields with { McpServers = [McpServer("old")] });
        thread.Append(s_hi);
        var runner = thread.ToolRunner([]);
        if (own != null)
        {
            runner.SetParams(fields => fields with { McpServers = [McpServer(own)] });
        }

        if (streaming)
        {
            await foreach (var stream in runner.Streaming(token))
            {
                Refresh();
                await stream.Aggregate();
            }
        }
        else
        {
            await foreach (var message in runner.WithCancellation(token))
            {
                if (message.StopReason?.Value() == BetaStopReason.ToolUse)
                {
                    Refresh();
                }
            }
        }
        await Send(thread, false);

        Assert.Contains(own ?? "new", Sent(transport, "mcp_servers").Last());
        Assert.Equal(["8000", "8000", "8000"], Sent(transport, "max_tokens"));

        void Refresh() =>
            thread.Update(f => f with { McpServers = [McpServer("new")], MaxTokens = 9000 });
    }

    [Fact]
    public async Task SetParamsAtAPauseCanGoBackToTheFieldsOfTheThread()
    {
        var transport = Transport(Pause("T"), Done());
        var thread = Thread(transport);
        thread.Append(s_hi);
        var runner = thread.ToolRunner([]);
        runner.SetParams(fields => fields with { MaxTokens = 9000 });

        await foreach (var _ in runner.WithCancellation(TestContext.Current.CancellationToken))
        {
            runner.SetParams(fields =>
                fields with
                {
                    MaxTokens = 8000,
                    Messages = thread.Messages,
                }
            );
        }

        Assert.Equal(["9000", "8000"], Sent(transport, "max_tokens"));
    }

    [Theory]
    [InlineData("T", "\"mine\"", "\"mine\"")]
    [InlineData("T", """{"id":"mine"}""", """{"id":"mine"}""")]
    [InlineData("T", "\"earlier\"", "\"c1\"")]
    [InlineData(null, "{}", """{"id":"c1"}""")]
    public async Task AResumeKeepsAContainerNamedAfterTheStop(
        string? token,
        string named,
        string sent
    )
    {
        var transport = Transport(Pause(token) with { Container = "c1" }, Done());
        var thread = Thread(transport);
        thread.Update(fields => fields with { Container = "earlier" });
        await Send(thread, false, s_hi);

        thread.Update(fields =>
            fields with
            {
                Container = Params($$"""{"container":{{named}}}""").Container,
            }
        );
        await Send(thread, false);

        Assert.Equal(sent, Sent(transport, "container").Last());
    }

    [Theory]
    [InlineData(false, "\"c1\"", true)]
    [InlineData(false, """{"id":"c1"}""", true)]
    [InlineData(false, """{"id":"c1","skills":[]}""", false)]
    [InlineData(true, "null", true)]
    [InlineData(true, "\"mine\"", false)]
    public async Task AResumeKeepsItsSkillsUnlessTheContainerChanges(
        bool byRunner,
        string named,
        bool kept
    )
    {
        var transport = Transport(Timeout("T") with { Container = "c1" }, Done());
        var thread = Thread(transport);
        var token = TestContext.Current.CancellationToken;
        var skills = Params("""{"container":{"skills":[{"type":"anthropic","skill_id":"pdf"}]}}""");
        var container = Params($$"""{"container":{{named}}}""").Container;
        thread.Update(fields => fields with { Container = "earlier" });
        await thread.Send([s_hi], fields => fields with { Container = skills.Container }, token);

        if (byRunner)
        {
            var runner = thread.ToolRunner([]);
            runner.SetParams(fields => fields with { Container = container });
            await runner.RunUntilDoneAsync(token);
        }
        else
        {
            thread.Update(fields => fields with { Container = container });
            await Send(thread, false);
        }

        Assert.Equal(kept, Sent(transport, "container").Last()!.Contains("pdf"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AToolRunnerKeepsAContainerNamedAtAPause(bool threads)
    {
        var pause = Pause("T") with { Container = "c1" };
        var transport = Transport(pause, pause, Done());
        var runner = Client(transport).Beta.Messages.ToolRunner(Params(), [], thread: threads);

        await foreach (var reply in runner.WithCancellation(TestContext.Current.CancellationToken))
        {
            runner.PushMessages(MessageThreadState.ToAssistantParam(reply));
            runner.SetParams(fields => fields with { Container = "mine" });
        }

        Assert.Equal([null, "\"mine\"", "\"c1\""], Sent(transport, "container"));
    }

    [Fact]
    public async Task AResumeDoesNotRepeatWhatConfigureAdded()
    {
        var transport = Transport(Timeout("T"), Done());
        var thread = Thread(transport);

        await thread.Send(
            [s_hi],
            fields =>
                fields with
                {
                    Tools =
                    [
                        .. fields.Tools ?? [],
                        new BetaTool { Name = "a", InputSchema = new() },
                    ],
                },
            TestContext.Current.CancellationToken
        );
        await Send(thread, false);

        Assert.Equal([Enabled, Resumed], Sent(transport, "resumption"));
    }

    [Fact]
    public async Task AResumeWithTheWholeHistoryKeepsTheCacheControlOfItsTurn()
    {
        var transport = Transport(Done(), Timeout("T"), Done());
        var thread = Thread(transport);
        BetaUserMessageParam cached = new()
        {
            Content = new([new BetaTextBlockParam("hi") { CacheControl = new() }]),
        };

        await Send(thread, false, cached);
        await Send(thread, false, cached);
        await Send(thread.Fork(), false);

        Assert.Equal(
            [false, false, true, false],
            transport.JsonBodies[2]["messages"]!
                .AsArray()
                .Select(message => message!["content"]![0]!["cache_control"] != null)
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AToolRunnerIgnoresAResumeThatWasLeftInsideItsLoop(bool pushesPause)
    {
        var transport = Transport(
            Pause("T"),
            new("tool_use", Call("a")),
            new("tool_use", Call("b")),
            Done()
        );
        var thread = Thread(transport);
        var token = TestContext.Current.CancellationToken;
        thread.Append(s_hi);
        var runner = thread.ToolRunner([]);

        await foreach (var reply in runner.WithCancellation(token))
        {
            if (reply.StopReason?.Value() == BetaStopReason.PauseTurn)
            {
                if (pushesPause)
                {
                    runner.PushMessages(thread.Messages[1]);
                }
                await LeaveAfterFirstBlock(thread.SendStreaming(token));
            }
        }

        Assert.Equal([Enabled, Resumed, Resumed, Enabled], Sent(transport, "resumption"));
        Assert.Contains(
            """[{"type":"tool_result","tool_use_id":"b",""",
            Sent(transport, "messages").Last()
        );
    }

    [Fact]
    public async Task ANewToolRunnerResumesBeforeItCompactsAfterAResumeWasLeft()
    {
        var transport = Transport(
            Timeout("T"),
            new("tool_use", Call("a")),
            new("tool_use", Call("b")),
            new("compaction", Json("""{"type":"compaction","content":"c"}""")),
            Done()
        );
        var thread = Thread(transport);
        var token = TestContext.Current.CancellationToken;
        await Send(thread, false, s_hi);
        await LeaveAfterFirstBlock(thread.SendStreaming(token));

        var runner = thread.ToolRunner([]);
        runner.CompactBeforeNextTurn();
        await runner.RunUntilDoneAsync(token);

        Assert.Equal([Enabled, Resumed, Resumed], Sent(transport, "resumption").Take(3));
        Assert.Contains(
            """[{"type":"tool_result","tool_use_id":"b",""",
            Sent(transport, "messages").ElementAt(3)
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ANewToolRunnerResumesWithTheFieldsOfTheTurn(bool streaming)
    {
        var transport = Transport(Timeout("T"), Pause(), Pause(), Done(), Done());
        var thread = Client(transport).Beta.Messages.Thread(s_fields);
        var token = TestContext.Current.CancellationToken;
        await thread.Send([s_hi], fields => EnableResumption(fields) with { MaxTokens = 9 }, token);

        var runner = thread.ToolRunner([]);
        if (streaming)
        {
            await foreach (var stream in runner.Streaming(token))
            {
                await stream.Aggregate();
            }
        }
        else
        {
            await runner.RunUntilDoneAsync(token);
        }
        await Send(thread, false, s_hi);

        Assert.Equal(["9", "9", "9", "9", "8000"], Sent(transport, "max_tokens"));
        Assert.Equal(
            [true, true, true, true, false],
            Enumerable
                .Range(0, 5)
                .Select(i => transport.BetaHeaderValues(i).Any(beta => beta.Contains("resumption")))
        );
    }

    [Theory]
    [InlineData("server_timeout", "T", Resumed)]
    [InlineData("pause_turn", null, Disabled)]
    public async Task ANewToolRunnerResumesBeforeItSendsToolChanges(
        string stop,
        string? token,
        string sent
    )
    {
        var transport = Transport(
            new(stop, Text("a")) { Token = token },
            new("tool_use", Call("a")),
            Done()
        );
        var thread = Thread(transport);
        await Send(thread, false, s_hi);

        var runner = thread.ToolRunner([]);
        runner.AddTools(new BetaTool { Name = "write", InputSchema = new() });
        await runner.RunUntilDoneAsync(TestContext.Current.CancellationToken);

        Assert.Equal([Enabled, sent, Enabled], Sent(transport, "resumption"));
        Assert.Contains("tool_addition", Sent(transport, "messages").Last());
    }

    static async Task<List<string>> RunTools(
        FakeTransport transport,
        bool threads,
        string fields,
        params DelegatingHandler[] handlers
    )
    {
        List<string> ran = [];
        BetaRunnableTool tool = new()
        {
            Name = "read",
            Definition = new BetaTool { Name = "read", InputSchema = new() },
            Run = (call, _) =>
            {
                ran.Add(call.ID);
                return Task.FromResult<BetaToolResultBlockParamContent>("ok");
            },
        };
        await Client(transport, handlers)
            .Beta.Messages.ToolRunner(Params(fields), [tool], thread: threads)
            .RunUntilDoneAsync(TestContext.Current.CancellationToken);
        return ran;
    }

    static JsonObject Call(string id) =>
        Json($$$"""{"type":"tool_use","id":"{{{id}}}","name":"read","input":{"path":"a"}}""");

    [Theory]
    [InlineData("T", Resumed)]
    [InlineData(null, Disabled)]
    public async Task AToolRunnerWithoutAThreadContinuesAPause(string? token, string sent)
    {
        var transport = Transport(Pause(token), Pause(token), Done());

        await RunTools(transport, threads: false, $$"""{"resumption":{{Enabled}}}""");

        Assert.Equal([Enabled, sent, sent], Sent(transport, "resumption"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AToolRunnerDoesNotCompactAResumedTurnWithAnUnansweredCall(bool threads)
    {
        var transport = Transport(
            new("pause_turn", Call("a")) { Token = "T" },
            Timeout(null),
            Done()
        );
        var runner = Client(transport).Beta.Messages.ToolRunner(Params(), [], thread: threads);

        await foreach (var _ in runner.WithCancellation(TestContext.Current.CancellationToken))
        {
            runner.CompactBeforeNextTurn();
        }

        Assert.Equal([null, null], Sent(transport, "compaction"));
    }

    [Fact]
    public async Task AToolRunnerWithoutAThreadStopsAtTheLimitOfTheHandler()
    {
        var transport = Transport(Pause("T"), Pause("T"), Pause("T"));

        await RunTools(transport, threads: false, "{}", new BetaAutoResumeHandler(maxResumes: 1));

        Assert.Equal(2, transport.RequestCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TheToolRunnerRunsTheCallsOfAResumedTurn(bool threads)
    {
        var transport = Transport(new("tool_use", Call("b")), Done());
        var paused = $$"""{"role":"assistant","content":[{{Call("a").ToJsonString()}}]}""";

        var ran = await RunTools(
            transport,
            threads,
            $$"""{"resumption":{{Resumed}},"messages":[{"role":"user","content":"hi"},{{paused}}]}"""
        );

        Assert.Equal(["a", "b"], ran);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TheToolRunnerRunsTheCallsOfTheWholeTurn(bool threads)
    {
        var transport = Transport(
            Timeout("T", Call("a"), Call("b")) with
            {
                CutAfter = 5,
            },
            new("tool_use", Call("b")),
            Done()
        );

        var ran = await RunTools(
            transport,
            threads,
            "{}",
            new BetaAutoResumeHandler(maxResumes: 3)
        );

        Assert.Equal(["a", "b"], ran);
    }
}
