using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Helpers;
using Anthropic.Models.Beta.Messages;
using Anthropic.Tests.Core.Telemetry;
using Anthropic.Tests.Credentials;
using Anthropic.Tests.TestHelpers;
using Microsoft.Extensions.AI;
using static Anthropic.Tests.Helpers.AutoResumeTestSupport;
using Messages = Anthropic.Models.Messages;

namespace Anthropic.Tests.Helpers;

public class BetaAutoResumeHandlerTest
{
    static Task<BetaMessage> Send(
        FakeTransport transport,
        bool streaming = false,
        string fields = "{}",
        BetaAutoResumeHandler? handler = null
    ) => Send(Client(transport, handler ?? new(maxResumes: 3)), streaming, fields);

    static Task<BetaMessage> Send(
        IAnthropicClient client,
        bool streaming = false,
        string fields = "{}"
    )
    {
        var token = TestContext.Current.CancellationToken;
        return streaming
            ? client.Beta.Messages.CreateStreaming(Params(fields), token).Aggregate()
            : client.Beta.Messages.Create(Params(fields), token);
    }

    static AnthropicClient TokenClient(
        FakeTransport transport,
        params DelegatingHandler[] handlers
    ) =>
        new(
            new ClientOptions
            {
                HttpClient = new HttpClient(transport),
                Credentials = new AnthropicClientCredentialsTests.FakeCredentials(
                    (count, _) => new($"t{count}")
                ),
                BaseUrl = "http://localhost",
                Handlers = handlers,
            }
        );

    static IEnumerable<string> Headers(FakeTransport transport, string name) =>
        transport.RequestHeaders.Select(headers =>
            headers.Single(header => header.Key == name).Value.Single()
        );

    [Fact]
    public void RejectsANullShouldResume() =>
        Assert.Throws<ArgumentNullException>(() => new BetaAutoResumeHandler(null!));

    [Fact]
    public async Task JoinsTextThatWasCutTwice()
    {
        var text = Text("Take three steps.");
        var transport = Transport(
            Timeout("T1", text) with
            {
                CutAfter = 6,
            },
            new("max_tokens", text)
            {
                Token = "T2",
                CutAfter = 12,
                ReplayedLength = 6,
            },
            Done(text) with
            {
                ReplayedLength = 12,
            }
        );
        List<string> seen = [];

        var message = await Send(
            transport,
            streaming: true,
            handler: new(context =>
            {
                var taken = context.ResumesTaken.Select(resumes =>
                    $"{resumes.Key.Raw()}:{resumes.Value}"
                );
                seen.Add($"{context.RequestId} {context.Message.ID} {string.Join(" ", taken)}");
                return true;
            })
        );

        Assert.Equal(text.ToJsonString(), Assert.Single(message.Content).Json.GetRawText());
        Assert.Equal(["r1 m1 server_timeout:0", "r2 m2 server_timeout:1 max_tokens:0"], seen);
    }

    [Fact]
    public async Task KeepsABlockThatFollowsACutBlockInOneResponse()
    {
        var events = ResumptionStream.Events(
            "end_turn",
            ResumptionStream.Thinking("cut").Cut(),
            ResumptionStream.Text("answer")
        );
        var transport = new FakeTransport().EnqueueSse(ResumptionStream.Sse(events));

        var message = await Send(transport, streaming: true);

        Assert.Equal(Text("answer").ToJsonString(), message.Content.Single().Json.GetRawText());
    }

    static FakeTransport ResumeThatArrivesWhole()
    {
        var program = Json(
            """{"type":"server_tool_use","id":"s","name":"code_execution","input":{}}"""
        );
        var call = Json("""{"type":"tool_use","id":"a","name":"f","input":{"n":1}}""");
        var whole = new Reply("tool_use", call) { Container = "c1" }.Message(2);
        string[] events =
        [
            $$"""{"type":"message_start","message":{{whole.ToJsonString()}}}""",
            """{"type":"message_stop"}""",
        ];
        return Transport(new Reply("pause_turn", program) { Token = "T1" })
            .EnqueueSse(ResumptionStream.Sse(events));
    }

    [Fact]
    public async Task KeepsAResumeThatArrivesWholeInMessageStart()
    {
        var message = await Send(ResumeThatArrivesWhole(), streaming: true);

        Assert.Equal(2, message.Content.Count);
        Assert.Equal("""{"n":1}""", message.Content[1].Json.GetProperty("input").GetRawText());
        Assert.Equal("tool_use", message.StopReason!.Raw());
        Assert.Equal("c1", message.Container!.ID);
        Assert.Equal(20, message.Usage.InputTokens);
    }

    [Fact]
    public async Task AChatClientGetsTheArgumentsOfACallThatArrivesWhole()
    {
        var token = TestContext.Current.CancellationToken;
        var client = Client(ResumeThatArrivesWhole(), new BetaAutoResumeHandler(maxResumes: 1));
        using var chat = client.Beta.AsIChatClient("m");

        var response = await chat.GetStreamingResponseAsync("hi", cancellationToken: token)
            .ToChatResponseAsync(token);

        var call = Assert.Single(response.Messages[0].Contents.OfType<FunctionCallContent>());
        Assert.Equal("1", call.Arguments?["n"]?.ToString());
    }

    [Fact]
    public async Task ReturnsATurnThatShouldNotResume()
    {
        var transport = Transport(Timeout("T1"));

        await Send(transport, handler: new(maxResumes: 3, _ => false));

        Assert.Equal(1, transport.RequestCount);
    }

    [Theory]
    [InlineData(
        """{"messages":[{"role":"user","content":[{"type":"tool_result","tool_use_id":"a"}]}]}""",
        """{"type":"enabled"}"""
    )]
    [InlineData(
        """{"messages":[{"role":"assistant","content":[{"type":"server_tool_use"}]}]}""",
        null
    )]
    [InlineData("""{"resumption":{"type":"disabled"}}""", """{"type":"disabled"}""")]
    public async Task EnablesResumptionWhereTheApiAcceptsIt(string fields, string? resumption)
    {
        var transport = Transport(Done());

        await Send(transport, fields: fields);

        Assert.Equal(resumption, transport.JsonBodies[0]["resumption"]?.ToJsonString());
    }

    [Fact]
    public async Task TagsEachRequest()
    {
        var transport = Transport(Timeout("T1"), Done());

        await Send(transport);

        Assert.Equal(
            ["auto-resume-middleware", "auto-resume-middleware"],
            Headers(transport, "x-stainless-helper")
        );
    }

    [Fact]
    public async Task LeavesOtherOperationsAlone()
    {
        var transport = Transport(Done()).EnqueueJson(200, """{"input_tokens":1}""");
        using var client = Client(transport, new BetaAutoResumeHandler(maxResumes: 3));

        await client.Messages.Create(
            new()
            {
                Model = "m",
                MaxTokens = 8000,
                Messages = [new Messages::UserMessageParam { Content = "hi" }],
            },
            TestContext.Current.CancellationToken
        );
        await client.Beta.Messages.CountTokens(
            new() { Model = "m", Messages = [new BetaUserMessageParam { Content = "hi" }] },
            TestContext.Current.CancellationToken
        );

        Assert.All(transport.JsonBodies, body => Assert.False(body.ContainsKey("resumption")));
    }

    [Fact]
    public async Task KeepsTheSkillsOfTheContainer()
    {
        var transport = Transport(Timeout("T1") with { Container = "c1" }, Done());

        await Send(transport, fields: """{"container":{"skills":[]}}""");

        Assert.Equal(
            """{"skills":[],"id":"c1"}""",
            transport.JsonBodies[1]["container"]!.ToJsonString()
        );
    }

    [Fact]
    public async Task SaysWhichModelUsedTheTokens()
    {
        var first = Timeout("T1").Message(1);
        first["usage"]!["iterations"] = JsonNode.Parse("""[{"type":"message"},{"type":"new"}]""");
        var last = Done().Message(2);
        last["model"] = "other";
        last["usage"]!["iterations"] = JsonNode.Parse(
            """[{"type":"message","model":null},{"type":"message","model":"m"},{"type":"fallback_message","model":"other"}]"""
        );
        var transport = new FakeTransport()
            .EnqueueJson(200, first.ToJsonString())
            .EnqueueJson(200, last.ToJsonString());

        var message = await Send(transport);

        Assert.Equal(
            """[{"type":"message","model":"m"},{"type":"new"},{"type":"message","model":"m"},{"type":"message","model":"m"},{"type":"fallback_message","model":"other"}]""",
            message.Usage.RawData["iterations"].GetRawText()
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task EachResumeHasTheRetriesOfTheClient(bool streaming)
    {
        var transport = Transport(Timeout("T1"))
            .EnqueueError(529)
            .EnqueueError(529)
            .Enqueue(Timeout("T2"))
            .EnqueueFailure(new HttpRequestException("x"))
            .EnqueueFailure(new HttpRequestException("x"))
            .EnqueueFailure(new HttpRequestException("x"));

        await Assert.ThrowsAsync<AnthropicIOException>(() => Send(transport, streaming));

        Assert.Equal(
            ["0", "0", "1", "2", "0", "1", "2"],
            Headers(transport, "x-stainless-retry-count")
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RetriesAResponseWhoseBodyTimesOut(bool onResume)
    {
        HttpResponseMessage stalled = new() { Content = new RetriesTest.StalledContent() };
        var transport = onResume ? Transport(Timeout("T1")) : new FakeTransport();
        transport.Enqueue(() => Task.FromResult(stalled)).Enqueue(Done());
        using var client = Client(transport, new BetaAutoResumeHandler(maxResumes: 3));

        await Send(client.WithOptions(o => o with { Timeout = TimeSpan.FromSeconds(2) }));

        Assert.Equal("1", Headers(transport, "x-stainless-retry-count").Last());
    }

    [Fact]
    public async Task RetriesAResponseWhoseBodyWasDropped()
    {
        ThrowingStream first = new();
        ThrowingStream resumed = new();
        var transport = new FakeTransport()
            .EnqueueStreaming(first)
            .Enqueue(Timeout("T1"))
            .EnqueueStreaming(resumed)
            .Enqueue(Done());

        await Send(transport);

        Assert.Equal(["0", "1", "0", "1"], Headers(transport, "x-stainless-retry-count"));
        Assert.True(first.Disposed && resumed.Disposed);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DoesNotRetryADroppedBodyWhenTheResponseSaysNotTo(bool onResume)
    {
        HttpResponseMessage dropped = new() { Content = new StreamContent(new ThrowingStream()) };
        dropped.Headers.Add("x-should-retry", "false");
        var transport = onResume ? Transport(Timeout("T1")) : new FakeTransport();
        transport.Enqueue(() => Task.FromResult(dropped)).Enqueue(Done());

        await Assert.ThrowsAsync<AnthropicIOException>(() => Send(transport));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task EachRequestHasTheTimeoutOfTheClient(bool streaming)
    {
        var transport = Transport(Timeout("T1"), Timeout("T2"), Done());
        using var client = Client(
            transport,
            new BetaAutoResumeHandler(maxResumes: 3),
            Handler.Create(
                async (request, next, cancellationToken) =>
                {
                    await Task.Delay(TimeSpan.FromSeconds(0.8), cancellationToken);
                    return await next(request, cancellationToken);
                }
            )
        );

        await Send(
            client.WithOptions(o => o with { Timeout = TimeSpan.FromSeconds(2) }),
            streaming
        );

        Assert.Equal(["0", "0", "0"], Headers(transport, "x-stainless-retry-count"));
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{"resumption":{"type":"disabled"}}""")]
    public async Task AnEarlierHandlerStillTimesOut(string fields)
    {
        using var client = Client(
            Transport(Timeout("T1"), Done()),
            Handler.Create(
                async (request, next, cancellationToken) =>
                {
                    var response = await next(request, cancellationToken);
                    await Task.Delay(TimeSpan.FromSeconds(30), cancellationToken);
                    return response;
                }
            ),
            new BetaAutoResumeHandler(maxResumes: 3)
        );
        var timeout = TimeSpan.FromSeconds(2);
        var timed = client.WithOptions(o => o with { Timeout = timeout, MaxRetries = 0 });

        await Assert.ThrowsAsync<TaskCanceledException>(() => Send(timed, fields: fields));
    }

    [Fact]
    public async Task EachResponseHasTheIdleTimeoutOfTheClient()
    {
        RetriesTest.StubStream stalled = new(async token =>
        {
            await Task.Delay(TimeSpan.FromSeconds(30), token);
            return 0;
        });
        var transport = Transport(Timeout("T1"))
            .EnqueueError(429, retryAfterMs: 1000)
            .EnqueueStreaming(stalled);
        using var client = Client(transport, new BetaAutoResumeHandler(maxResumes: 3));
        var idleTimeout = TimeSpan.FromMilliseconds(100);
        var timed = client.WithOptions(o => o with { StreamIdleTimeout = idleTimeout });

        await Assert.ThrowsAsync<TaskCanceledException>(() => Send(timed, streaming: true));

        Assert.Equal(3, transport.RequestCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AConnectionThatDropsBeforeMessageStopKeepsTheBufferedEvents(bool onResume)
    {
        var reply = Timeout("T2", Text("hello")) with { CutAfter = 3 };
        var sse = reply.Sse(onResume ? 2 : 1);
        var prefix = sse.Substring(0, sse.IndexOf("event: message_stop", StringComparison.Ordinal));
        var transport = onResume ? Transport(Timeout("T1")) : new FakeTransport();
        transport.EnqueueStreaming(new TornStream(Encoding.UTF8.GetBytes(prefix)));
        using var client = Client(transport, new BetaAutoResumeHandler(maxResumes: 3));
        var stream = client.Beta.Messages.CreateStreaming(
            Params(),
            TestContext.Current.CancellationToken
        );
        List<BetaRawMessageStreamEvent> tail = [];

        await Assert.ThrowsAsync<AnthropicIOException>(async () =>
        {
            await foreach (var item in stream)
            {
                if (
                    item.Value
                    is BetaRawContentBlockStopEvent { Incomplete: true }
                        or BetaRawMessageDeltaEvent
                        or BetaRawMessageStopEvent
                )
                {
                    tail.Add(item);
                }
            }
        });

        Assert.Equal(onResume ? 2 : 1, transport.RequestCount);
        Assert.Collection(
            tail,
            stop =>
                Assert.Equal(
                    onResume ? 1 : 0,
                    Assert.IsType<BetaRawContentBlockStopEvent>(stop.Value).Index
                ),
            delta =>
            {
                var received = Assert.IsType<BetaRawMessageDeltaEvent>(delta.Value);
                Assert.Equal("server_timeout", received.Delta.StopReason!.Raw());
                Assert.Equal(1, received.Usage.OutputTokens);
            }
        );
    }

    [Fact]
    public async Task AConnectionThatDropsAfterMessageStopLosesNothing()
    {
        var transport = new FakeTransport()
            .EnqueueStreaming(new TornStream(Encoding.UTF8.GetBytes(Timeout("T1").Sse(1))))
            .EnqueueStreaming(new TornStream(Encoding.UTF8.GetBytes(Done().Sse(2))));
        using var client = Client(transport, new BetaAutoResumeHandler(maxResumes: 3));
        var stream = client.Beta.Messages.CreateStreaming(
            Params(),
            TestContext.Current.CancellationToken
        );
        BetaMessageContentAggregator aggregator = new();

        await Assert.ThrowsAsync<AnthropicIOException>(() =>
            aggregator.CollectAsync(stream).Aggregate()
        );

        Assert.Equal("end_turn", aggregator.Message().StopReason!.Raw());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TheSpanNamesTheResumeThatFailed(bool streaming)
    {
        using RecordedTrace trace = new();
        var transport = Transport(Timeout("T1")).EnqueueError(400);

        await Assert.ThrowsAsync<AnthropicBadRequestException>(() => Send(transport, streaming));

        var span = Assert.Single(trace.Spans);
        Assert.Equal(400, span.GetTagItem("http.response.status_code"));
        Assert.Equal("r2", span.GetTagItem("anthropic.request.id"));
    }

    [Fact]
    public async Task AResumeSendsRefreshedCredentials()
    {
        var transport = Transport(Timeout("T1")).EnqueueError(401).Enqueue(Done());
        using var client = TokenClient(transport, new BetaAutoResumeHandler(maxResumes: 3));

        await Send(client);

        Assert.Equal(["Bearer t1", "Bearer t1", "Bearer t2"], Headers(transport, "Authorization"));
    }

    [Fact]
    public async Task AResumeKeepsTheCredentialsThatAHandlerSet()
    {
        var transport = Transport(Timeout("T1")).EnqueueError(529).Enqueue(Done());
        using var client = TokenClient(
            transport,
            Handler.Create(
                (request, next, cancellationToken) =>
                {
                    request.RequestUri = new("http://other/v1/messages?beta=true");
                    request.Headers.Authorization = new("Bearer", "other");
                    return next(request, cancellationToken);
                }
            ),
            new BetaAutoResumeHandler(maxResumes: 3)
        );

        await Send(client);

        Assert.Equal(
            ["other Bearer other", "other Bearer other", "other Bearer other"],
            transport.Uris.Zip(
                Headers(transport, "Authorization"),
                (uri, value) => $"{uri!.Host} {value}"
            )
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task CannotBeCombinedWithTheFallbackHandler(bool isInner)
    {
        FakeTransport transport = new();
        DelegatingHandler resume = new BetaAutoResumeHandler(maxResumes: 3);
        DelegatingHandler fallback = new BetaRefusalFallbackHandler { Fallbacks = [new("n")] };
        var client = isInner
            ? Client(transport, fallback, resume)
            : Client(transport, resume, fallback);

        await Assert.ThrowsAsync<AnthropicException>(() => Send(client));

        Assert.Equal(0, transport.RequestCount);
    }

    [Fact]
    public async Task AStreamedResumeSendsBackDataThatTheSdkDoesNotKnow()
    {
        var stream = ResumptionStream
            .Sse(
                ResumptionStream.Events(
                    "server_timeout",
                    new(
                        """{"type":"thinking","thinking":"","signature":"","new":1}""",
                        ["""{"type":"thinking_delta","thinking":"a"}"""]
                    ),
                    new(
                        """{"type":"text","text":""}""",
                        ["""{"type":"citations_delta","citation":{"type":"new"}}"""]
                    ),
                    new(
                        """{"type":"new_text","new_text":"","signature":""}""",
                        [
                            """{"type":"new_text_delta","new_text":"a"}""",
                            """{"type":"text_delta","text":"b"}""",
                            """{"type":"thinking_delta","thinking":"c"}""",
                            """{"type":"compaction_delta","content":"d"}""",
                            """{"type":"citations_delta","citation":{}}""",
                            """{"type":"signature_delta","signature":"s"}""",
                        ]
                    ),
                    new(
                        """{"type":"new_tool_use","id":"i","input":{}}""",
                        [
                            """{"type":"input_json_delta","partial_json":"{\"a\":"}""",
                            """{"type":"input_json_delta","partial_json":"1}"}""",
                        ]
                    )
                )
            )
            .Replace("model-a", "m")
            .Replace(
                @"""stop_sequence"":null},""usage"":{",
                @"""stop_sequence"":null,""stop_details"":{""type"":""server_timeout"",""resumption"":{""type"":""available"",""token"":""T""}}},""usage"":{""new"":2,"
            );
        var transport = new FakeTransport().EnqueueSse(stream).Enqueue(Done());

        var message = await Send(transport, streaming: true);

        Assert.Equal(
            """[{"type":"thinking","thinking":"a","signature":"","new":1},{"type":"text","text":"","citations":[{"type":"new"}]},{"type":"new_text","new_text":"","signature":"s","text":"b","thinking":"c","content":"d","citations":[{}]},{"type":"new_tool_use","id":"i","input":{"a":1}}]""",
            transport.JsonBodies[1]["messages"]![1]!["content"]!.ToJsonString()
        );
        Assert.Equal(2, message.Usage.RawData["new"].GetInt32());
    }

    [Theory]
    [InlineData("data: [DONE]\n\n")]
    [InlineData("event: ping\ndata: alive\n\n")]
    public async Task DoesNotParseAnEventThatTheClientSkips(string skipped)
    {
        var transport = new FakeTransport().EnqueueSse(Done().Sse(1) + skipped);

        var message = await Send(transport, streaming: true);

        Assert.Equal("end_turn", message.StopReason!.Raw());
    }

    [Fact]
    public async Task DoesNotAggregateAStreamWithoutAToken()
    {
        var tooDeepForAMessage = new string('[', 61) + new string(']', 61);
        var call = Json(
            $$$"""{"type":"tool_use","id":"i","name":"n","input":{"a":{{{tooDeepForAMessage}}}}}"""
        );
        var transport = Transport(new Reply("tool_use", call));
        using var client = Client(transport, new BetaAutoResumeHandler(maxResumes: 3));
        var token = TestContext.Current.CancellationToken;

        using var response = await client.Beta.Messages.WithRawResponse.CreateStreaming(
            Params(),
            token
        );

        Assert.Contains("event: message_stop", await response.ReadAsString(token));
    }

    [Fact]
    public async Task PassesOnThePingsOfEachResponse()
    {
        const string Ping = "event: ping\ndata: {\"type\":\"ping\"}\n\n";
        var transport = new FakeTransport()
            .EnqueueSse(Ping + Timeout("T1").Sse(1))
            .EnqueueSse(Ping + Done().Sse(2));
        using var client = Client(transport, new BetaAutoResumeHandler(maxResumes: 3));
        var token = TestContext.Current.CancellationToken;

        using var response = await client.Beta.Messages.WithRawResponse.CreateStreaming(
            Params(),
            token
        );
        var body = await response.ReadAsString(token);

        Assert.Equal(2, Regex.Matches(body, "event: ping").Count);
    }

    [Fact]
    public async Task ClosingTheStreamClosesTheResponse()
    {
        var transport = Transport(Timeout("T1"));
        using var client = Client(transport, new BetaAutoResumeHandler(maxResumes: 3));

        var response = await client.Beta.Messages.WithRawResponse.CreateStreaming(
            Params(),
            TestContext.Current.CancellationToken
        );
        response.Dispose();

        Assert.True(transport.Issued.Single().Disposed);
    }

    [Fact]
    public async Task ClosingTheStreamStopsTheRetriesOfAResume()
    {
        var transport = Transport(Timeout("T1"));
        using var client = Client(transport, new BetaAutoResumeHandler(maxResumes: 3));
        var token = TestContext.Current.CancellationToken;
        var response = await client.Beta.Messages.WithRawResponse.CreateStreaming(Params(), token);
        transport.Enqueue(() =>
        {
            response.Dispose();
            return Task.FromResult(transport.Response(529, "{}", "application/json"));
        });

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            response.Enumerate(token).Aggregate()
        );

        Assert.Equal(2, transport.RequestCount);
    }
}
