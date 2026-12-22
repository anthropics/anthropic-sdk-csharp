using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Helpers;
using Anthropic.Models.Messages;
using Anthropic.Services;
using Moq;
using static Anthropic.Tests.TestHelpers.ReflectionTripwire;

namespace Anthropic.Tests.Helpers;

public class MessageStreamingAggregationTest
{
    private static Message GenerateStartMessage =>
        new()
        {
            Container = null,
            ID = "Test",
            Content = [],
            Diagnostics = null,
            Model = Model.ClaudeOpus4_6,
            StopDetails = null,
            StopReason = StopReason.ToolUse,
            StopSequence = "",
            Usage = new()
            {
                CacheCreation = null,
                CacheCreationInputTokens = null,
                CacheReadInputTokens = null,
                InputTokens = 25,
                OutputTokens = 25,
                OutputTokensDetails = new(0),
                ServerToolUse = null,
                ServiceTier = UsageServiceTier.Standard,
                Speed = null,
                InferenceGeo = "inference_geo",
            },
        };

    private static Anthropic.Models.Messages.MessageCreateParams StreamingParam =>
        new()
        {
            MaxTokens = 1024,
            Messages = [new UserMessageParam { Content = new("") }],
            Model = Model.ClaudeSonnet5_5,
        };

    [Fact]
    public async Task CreateStreamingAggregation_WorksNoContent_RawMessageStartEvent()
    {
        // arrange

        var messagesServiceMock = new Mock<IMessageService>();
        static async IAsyncEnumerable<RawMessageStreamEvent> GetTestValues()
        {
            yield return new(new RawMessageStartEvent(GenerateStartMessage));
            yield return new(new RawMessageStopEvent());
            await Task.CompletedTask;
        }
        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(
                    It.IsAny<Anthropic.Models.Messages.MessageCreateParams>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .Returns(GetTestValues);

        // act

        var stream = await messagesServiceMock
            .Object.CreateStreaming(StreamingParam, TestContext.Current.CancellationToken)
            .Aggregate();

        // assert

        Assert.NotNull(stream);
        Assert.Empty(stream.Content);
        stream.Validate();
    }

    [Fact]
    public async Task CreateStreamingAggregation_HandlesNoEndMessageInterrupt()
    {
        // arrange

        var messagesServiceMock = new Mock<IMessageService>();
        static async IAsyncEnumerable<RawMessageStreamEvent> GetTestValues()
        {
            yield return new(new RawMessageStartEvent(GenerateStartMessage));
            await Task.CompletedTask;
        }
        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(
                    It.IsAny<Anthropic.Models.Messages.MessageCreateParams>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .Returns(GetTestValues);

        // act

        // assert

        await Assert.ThrowsAsync<Exceptions.AnthropicInvalidDataException>(async () =>
            await messagesServiceMock
                .Object.CreateStreaming(StreamingParam, TestContext.Current.CancellationToken)
                .Aggregate()
        );
    }

    [Fact]
    public async Task CreateStreamingAggregation_WorksNoContent_RawContentBlockStartEvent()
    {
        // arrange

        var messagesServiceMock = new Mock<IMessageService>();
        static async IAsyncEnumerable<RawMessageStreamEvent> GetTestValues()
        {
            yield return new(new RawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new RawContentBlockStartEvent()
                {
                    Index = 0,
                    ContentBlock = new(new TextBlock() { Citations = [], Text = "Test Output" }),
                }
            );
            yield return new(new RawContentBlockStopEvent() { Index = 0 });
            yield return new(new RawMessageStopEvent());
            await Task.CompletedTask;
        }

        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(
                    It.IsAny<Anthropic.Models.Messages.MessageCreateParams>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .Returns(GetTestValues);

        // act

        var stream = await messagesServiceMock
            .Object.CreateStreaming(StreamingParam, TestContext.Current.CancellationToken)
            .Aggregate();

        // assert

        Assert.NotNull(stream);
        stream.Validate();
        Assert.NotEmpty(stream.Content);
        Assert.Single(stream.Content);
        Assert.IsType<TextBlock>(stream.Content[0].Value);
        Assert.Equal("Test Output", ((TextBlock)stream.Content[0].Value!).Text);
    }

    [Fact]
    public async Task CreateStreamingAggregation_WorksStopEndEvent()
    {
        // arrange

        var messagesServiceMock = new Mock<IMessageService>();
        static async IAsyncEnumerable<RawMessageStreamEvent> GetTestValues()
        {
            yield return new(new RawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new RawContentBlockStartEvent()
                {
                    Index = 0,
                    ContentBlock = new TextBlock() { Citations = [], Text = "this is a " },
                }
            );
            yield return new(new RawContentBlockStopEvent() { Index = 0 });
            yield return new(
                new RawContentBlockDeltaEvent() { Index = 0, Delta = new(new TextDelta("Test")) }
            );
            yield return new(new RawMessageStopEvent());
            await Task.CompletedTask;
        }
        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(
                    It.IsAny<Anthropic.Models.Messages.MessageCreateParams>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .Returns(GetTestValues);

        // act

        var stream = await messagesServiceMock
            .Object.CreateStreaming(StreamingParam, TestContext.Current.CancellationToken)
            .Aggregate();

        // assert

        Assert.NotNull(stream);
        stream.Validate();
        Assert.NotEmpty(stream.Content);
        Assert.Single(stream.Content);
        Assert.IsType<TextBlock>(stream.Content[0].Value);
        Assert.Equal("this is a Test", ((TextBlock)stream.Content[0].Value!).Text);
    }

    [Fact]
    public async Task CollectAsync_ReadsTheSourceToItsEnd_AndPassesNothingOnAfterTheEndMessage()
    {
        var readToTheEnd = false;
        async IAsyncEnumerable<RawMessageStreamEvent> GetTestValues()
        {
            yield return new(new RawMessageStartEvent(GenerateStartMessage));
            yield return new(new RawMessageStopEvent());
            // Nothing follows `message_stop`. An event that did is read and left out.
            yield return new(new RawContentBlockStopEvent() { Index = 0 });
            await Task.CompletedTask;
            readToTheEnd = true;
        }
        MessageContentAggregator aggregator = new();

        List<RawMessageStreamEvent> passedOn = [];
        await foreach (var streamEvent in GetTestValues().CollectAsync(aggregator))
        {
            passedOn.Add(streamEvent);
        }

        Assert.True(readToTheEnd);
        Assert.Equal(2, passedOn.Count);
        Assert.IsType<RawMessageStopEvent>(passedOn[1].Value);
        Assert.Empty(aggregator.Message().Content);
    }

    [Fact]
    public async Task CollectAsync_ForwardsTheTokenFromWithCancellationToTheSource()
    {
        using var cts = new CancellationTokenSource();
        CancellationToken? received = null;
        async IAsyncEnumerable<RawMessageStreamEvent> GetTestValues(
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken token = default
        )
        {
            received = token;
            yield return new(new RawMessageStartEvent(GenerateStartMessage));
            await Task.CompletedTask;
            yield return new(new RawMessageStopEvent());
        }
        MessageContentAggregator aggregator = new();

#pragma warning disable xUnit1051
        await foreach (
            var _ in GetTestValues()
                .CollectAsync(aggregator)
                .WithCancellation(cts.Token)
        ) { }
#pragma warning restore xUnit1051

        Assert.Equal(cts.Token, received);
    }

    [Fact]
    public async Task CollectAsync_StopsWhenTheTokenIsCancelledBeforeTheFirstMove()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        async IAsyncEnumerable<RawMessageStreamEvent> GetTestValues(
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken token = default
        )
        {
            token.ThrowIfCancellationRequested();
            yield return new(new RawMessageStartEvent(GenerateStartMessage));
            await Task.CompletedTask;
        }
        MessageContentAggregator aggregator = new();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
        {
#pragma warning disable xUnit1051
            await foreach (
                var _ in GetTestValues()
                    .CollectAsync(aggregator)
                    .WithCancellation(cts.Token)
            ) { }
#pragma warning restore xUnit1051
        });
    }

    [Fact]
    public async Task CreateStreamingAggregationPartialAggregation_Throws()
    {
        // arrange

        var messagesServiceMock = new Mock<IMessageService>();
        static async IAsyncEnumerable<RawMessageStreamEvent> GetTestValues()
        {
            yield return new(new RawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new RawContentBlockStartEvent()
                {
                    Index = 0,
                    ContentBlock = new(new TextBlock() { Citations = [], Text = "This is a " }),
                }
            );
            yield return new(
                new RawContentBlockDeltaEvent() { Index = 0, Delta = new(new TextDelta("Test")) }
            );
            yield return new(
                new RawContentBlockDeltaEvent()
                {
                    Index = 0,
                    Delta = new(
                        new CitationsDelta(
                            new Anthropic.Models.Messages.Citation(
                                new CitationsWebSearchResultLocation()
                                {
                                    CitedText = "Somewhere",
                                    EncryptedIndex = "0",
                                    Title = "Over",
                                    Url = "the://rainbow",
                                }
                            )
                        )
                    ),
                }
            );
            yield return new(new RawContentBlockStopEvent() { Index = 0 });
            yield return new(
                new RawContentBlockStartEvent()
                {
                    Index = 1,
                    ContentBlock = new(
                        new ThinkingBlock() { Signature = "", Thinking = "Other Test" }
                    ),
                }
            );
            yield return new(new RawContentBlockStopEvent() { Index = 1 });
            yield return new(new RawMessageStopEvent());
            await Task.CompletedTask;
        }
        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(
                    It.IsAny<Anthropic.Models.Messages.MessageCreateParams>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .Returns(GetTestValues);

        // act

        var aggregator = new MessageContentAggregator();
        var stream = messagesServiceMock
            .Object.CreateStreaming(StreamingParam, TestContext.Current.CancellationToken)
            .CollectAsync(aggregator);
        await foreach (var _ in stream)
        {
            // don't iterate entirely
            break;
        }

        // assert

        var exception = Assert.Throws<Exceptions.AnthropicInvalidDataException>(() =>
            aggregator.Message()
        );
        Assert.Equal("stop message not yet received", exception.Message);
    }

    [Fact]
    public async Task CreateStreamingAggregation_Works()
    {
        // arrange

        var messagesServiceMock = new Mock<IMessageService>();
        static async IAsyncEnumerable<RawMessageStreamEvent> GetTestValues()
        {
            yield return new(new RawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new RawContentBlockStartEvent()
                {
                    Index = 0,
                    ContentBlock = new(new TextBlock() { Citations = [], Text = "This is a " }),
                }
            );
            yield return new(
                new RawContentBlockDeltaEvent() { Index = 0, Delta = new(new TextDelta("Test")) }
            );
            yield return new(
                new RawContentBlockDeltaEvent()
                {
                    Index = 0,
                    Delta = new(
                        new CitationsDelta(
                            new Anthropic.Models.Messages.Citation(
                                new CitationsWebSearchResultLocation()
                                {
                                    CitedText = "Somewhere",
                                    EncryptedIndex = "0",
                                    Title = "Over",
                                    Url = "the://rainbow",
                                }
                            )
                        )
                    ),
                }
            );
            yield return new(new RawContentBlockStopEvent() { Index = 0 });
            yield return new(
                new RawContentBlockStartEvent()
                {
                    Index = 1,
                    ContentBlock = new(
                        new ThinkingBlock() { Signature = "", Thinking = "Other Test" }
                    ),
                }
            );
            yield return new(new RawContentBlockStopEvent() { Index = 1 });
            yield return new(new RawMessageStopEvent());
            await Task.CompletedTask;
        }
        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(
                    It.IsAny<Anthropic.Models.Messages.MessageCreateParams>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .Returns(GetTestValues);

        // act

        var stream = await messagesServiceMock
            .Object.CreateStreaming(StreamingParam, TestContext.Current.CancellationToken)
            .Aggregate();

        // assert

        Assert.NotNull(stream);
        stream.Validate();
        Assert.NotEmpty(stream.Content);
        Assert.Equal(2, stream.Content.Count);
        Assert.IsType<TextBlock>(stream.Content[0].Value);
        Assert.IsType<ThinkingBlock>(stream.Content[1].Value);
        Assert.Equal("This is a Test", ((TextBlock)stream.Content[0].Value!).Text);
        Assert.NotNull(((TextBlock)stream.Content[0].Value!).Citations);
        Assert.NotEmpty(((TextBlock)stream.Content[0].Value!).Citations!);
        Assert.Equal("Other Test", ((ThinkingBlock)stream.Content[1].Value!).Thinking);
    }

    [Fact]
    public async Task Add_BuildsTheSameMessageAsCollectAsync()
    {
        // arrange

        RawMessageStreamEvent[] events =
        [
            // Not part of the Message: before its start.
            new(new RawContentBlockStopEvent() { Index = 9 }),
            new(new RawMessageStartEvent(GenerateStartMessage)),
            new(
                new RawContentBlockStartEvent()
                {
                    Index = 0,
                    ContentBlock = new(new TextBlock() { Citations = null, Text = "This is a " }),
                }
            ),
            new(new RawContentBlockDeltaEvent() { Index = 0, Delta = new(new TextDelta("Test")) }),
            new(new RawContentBlockStopEvent() { Index = 0 }),
            new(
                new RawContentBlockStartEvent()
                {
                    Index = 1,
                    ContentBlock = new(
                        new ToolUseBlock()
                        {
                            ID = "toolu_1",
                            Name = "lookup",
                            Input = new Dictionary<string, JsonElement>(),
                            Caller = new DirectCaller(),
                        }
                    ),
                }
            ),
            new(
                new RawContentBlockDeltaEvent()
                {
                    Index = 1,
                    Delta = new(new InputJsonDelta("{\"q\":")),
                }
            ),
            new(
                new RawContentBlockDeltaEvent()
                {
                    Index = 1,
                    Delta = new(new InputJsonDelta("\"x\"}")),
                }
            ),
            new(new RawContentBlockStopEvent() { Index = 1 }),
            new(new RawMessageStopEvent()),
        ];
        static async IAsyncEnumerable<RawMessageStreamEvent> Stream(
            IEnumerable<RawMessageStreamEvent> events
        )
        {
            foreach (var streamEvent in events)
            {
                yield return streamEvent;
            }
            await Task.CompletedTask;
        }

        // act

        var collected = await Stream(events).Aggregate();
        var aggregator = new MessageContentAggregator();
        foreach (var streamEvent in events.Take(events.Length - 1))
        {
            aggregator.Add(streamEvent);
        }

        // assert

        // As after a stream that `CollectAsync` read to the same point.
        Assert.Throws<Exceptions.AnthropicInvalidDataException>(() => aggregator.Message());
        aggregator.Add(events[^1]);
        // Not part of the Message: after its end.
        aggregator.Add(
            new(new RawContentBlockDeltaEvent() { Index = 0, Delta = new(new TextDelta("late")) })
        );
        var pushed = aggregator.Message();
        pushed.Validate();
        Assert.Equal("This is a Test", ((TextBlock)pushed.Content[0].Value!).Text);
        Assert.Equal(
            JsonSerializer.Serialize(collected, ModelBase.SerializerOptions),
            JsonSerializer.Serialize(pushed, ModelBase.SerializerOptions)
        );
    }

    [Fact]
    public async Task CreateStreamingAggregation_ReassemblesToolUseInputFromInputJsonDeltas()
    {
        // Arrange

        var messagesServiceMock = new Mock<IMessageService>();
        static async IAsyncEnumerable<RawMessageStreamEvent> GetTestValues()
        {
            yield return new(new RawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new RawContentBlockStartEvent()
                {
                    Index = 0,
                    ContentBlock = new(
                        new ToolUseBlock()
                        {
                            ID = "toolu_01",
                            Caller = new DirectCaller(),
                            Input = new Dictionary<string, JsonElement>(),
                            Name = "get_weather",
                        }
                    ),
                }
            );
            yield return new(
                new RawContentBlockDeltaEvent()
                {
                    Index = 0,
                    Delta = new(new InputJsonDelta("{\"location\":\"Pa")),
                }
            );
            yield return new(
                new RawContentBlockDeltaEvent()
                {
                    Index = 0,
                    Delta = new(new InputJsonDelta("ris\"}")),
                }
            );
            yield return new(new RawContentBlockStopEvent() { Index = 0 });
            yield return new(new RawMessageStopEvent());
            await Task.CompletedTask;
        }
        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(
                    It.IsAny<Anthropic.Models.Messages.MessageCreateParams>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .Returns(GetTestValues);

        // Act

        var stream = await messagesServiceMock
            .Object.CreateStreaming(StreamingParam, TestContext.Current.CancellationToken)
            .Aggregate();

        // Assert

        Assert.NotNull(stream);
        stream.Validate();
        Assert.Single(stream.Content);
        var toolUse = Assert.IsType<ToolUseBlock>(stream.Content[0].Value);
        Assert.Equal("toolu_01", toolUse.ID);
        Assert.Equal("get_weather", toolUse.Name);
        Assert.Equal("Paris", toolUse.Input["location"].GetString());
        Assert.IsType<DirectCaller>(toolUse.Caller.Value);
    }

    private static Message GenerateStartMessageWithFullUsage =>
        new()
        {
            Container = null,
            ID = "Test",
            Content = [],
            Diagnostics = null,
            Model = Model.ClaudeOpus4_6,
            StopDetails = null,
            StopReason = null,
            StopSequence = null,
            Usage = new()
            {
                CacheCreation = new() { Ephemeral1hInputTokens = 2, Ephemeral5mInputTokens = 5 },
                CacheCreationInputTokens = 7,
                CacheReadInputTokens = 3,
                InputTokens = 25,
                OutputTokens = 1,
                OutputTokensDetails = new(11),
                ServerToolUse = new() { WebFetchRequests = 1, WebSearchRequests = 1 },
                ServiceTier = UsageServiceTier.Standard,
                Speed = UsageSpeed.Fast,
                InferenceGeo = "inference_geo",
            },
        };

    [Fact]
    public async Task CreateStreamingAggregation_AppliesContainerAndUsageFromMessageDelta()
    {
        // arrange

        var messagesServiceMock = new Mock<IMessageService>();
        static async IAsyncEnumerable<RawMessageStreamEvent> GetTestValues()
        {
            yield return new(new RawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new RawMessageDeltaEvent()
                {
                    Delta = new()
                    {
                        Container = new()
                        {
                            ID = "container_01",
                            ExpiresAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
                            Skills = null,
                        },
                        StopDetails = null,
                        StopReason = StopReason.EndTurn,
                        StopSequence = null,
                    },
                    Usage = new()
                    {
                        CacheCreationInputTokens = 10,
                        CacheReadInputTokens = 5,
                        InputTokens = 100,
                        OutputTokens = 50,
                        OutputTokensDetails = new(30),
                        ServerToolUse = new() { WebFetchRequests = 1, WebSearchRequests = 2 },
                    },
                }
            );
            yield return new(new RawMessageStopEvent());
            await Task.CompletedTask;
        }
        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(
                    It.IsAny<Anthropic.Models.Messages.MessageCreateParams>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .Returns(GetTestValues);

        // act

        var stream = await messagesServiceMock
            .Object.CreateStreaming(StreamingParam, TestContext.Current.CancellationToken)
            .Aggregate();

        // assert

        Assert.NotNull(stream);
        stream.Validate();
        Assert.NotNull(stream.Container);
        Assert.Equal("container_01", stream.Container!.ID);
        Assert.Equal(StopReason.EndTurn, stream.StopReason!.Value());
        Assert.Equal(100, stream.Usage.InputTokens);
        Assert.Equal(50, stream.Usage.OutputTokens);
        Assert.Equal(10, stream.Usage.CacheCreationInputTokens);
        Assert.Equal(5, stream.Usage.CacheReadInputTokens);
        Assert.NotNull(stream.Usage.OutputTokensDetails);
        Assert.Equal(30, stream.Usage.OutputTokensDetails!.ThinkingTokens);
        Assert.NotNull(stream.Usage.ServerToolUse);
        Assert.Equal(2, stream.Usage.ServerToolUse!.WebSearchRequests);
    }

    [Fact]
    public async Task CreateStreamingAggregation_KeepsStartUsageWhenMessageDeltaOmitsOptionalKeys()
    {
        // arrange

        var messagesServiceMock = new Mock<IMessageService>();
        static async IAsyncEnumerable<RawMessageStreamEvent> GetTestValues()
        {
            yield return new(new RawMessageStartEvent(GenerateStartMessageWithFullUsage));
            yield return new(
                new RawMessageDeltaEvent()
                {
                    Delta = new()
                    {
                        Container = null,
                        StopDetails = null,
                        StopReason = StopReason.EndTurn,
                        StopSequence = null,
                    },
                    Usage = new()
                    {
                        CacheCreationInputTokens = null,
                        CacheReadInputTokens = null,
                        InputTokens = null,
                        OutputTokens = 99,
                        OutputTokensDetails = null,
                        ServerToolUse = null,
                    },
                }
            );
            yield return new(new RawMessageStopEvent());
            await Task.CompletedTask;
        }
        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(
                    It.IsAny<Anthropic.Models.Messages.MessageCreateParams>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .Returns(GetTestValues);

        // act

        var stream = await messagesServiceMock
            .Object.CreateStreaming(StreamingParam, TestContext.Current.CancellationToken)
            .Aggregate();

        // assert

        Assert.NotNull(stream);
        stream.Validate();
        Assert.Equal(99, stream.Usage.OutputTokens);
        Assert.Equal(25, stream.Usage.InputTokens);
        Assert.Equal(7, stream.Usage.CacheCreationInputTokens);
        Assert.Equal(3, stream.Usage.CacheReadInputTokens);
        Assert.NotNull(stream.Usage.OutputTokensDetails);
        Assert.Equal(11, stream.Usage.OutputTokensDetails!.ThinkingTokens);
        Assert.NotNull(stream.Usage.ServerToolUse);
        Assert.Equal(1, stream.Usage.ServerToolUse!.WebSearchRequests);

        // never re-sent on message_delta, so they must survive from message_start
        Assert.NotNull(stream.Usage.CacheCreation);
        Assert.Equal(5, stream.Usage.CacheCreation!.Ephemeral5mInputTokens);
        Assert.Equal(UsageServiceTier.Standard, stream.Usage.ServiceTier!.Value());
        Assert.Equal(UsageSpeed.Fast, stream.Usage.Speed!.Value());
        Assert.Equal("inference_geo", stream.Usage.InferenceGeo);
        Assert.Null(stream.Container);
    }

    [Fact]
    public async Task CreateStreamingAggregation_ReassemblesServerToolUseInputFromInputJsonDeltas()
    {
        static async IAsyncEnumerable<RawMessageStreamEvent> GetTestValues()
        {
            yield return new(new RawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new RawContentBlockStartEvent()
                {
                    Index = 0,
                    ContentBlock = new(
                        new ServerToolUseBlock()
                        {
                            ID = "srvtoolu_01",
                            Caller = new DirectCaller(),
                            Input = new Dictionary<string, JsonElement>(),
                            Name = Name.WebSearch,
                        }
                    ),
                }
            );
            yield return new(
                new RawContentBlockDeltaEvent()
                {
                    Index = 0,
                    Delta = new(new InputJsonDelta("{\"query\":\"latest")),
                }
            );
            yield return new(
                new RawContentBlockDeltaEvent()
                {
                    Index = 0,
                    Delta = new(new InputJsonDelta(" AI news\"}")),
                }
            );
            yield return new(new RawContentBlockStopEvent() { Index = 0 });
            yield return new(new RawMessageStopEvent());
            await Task.CompletedTask;
        }

        var stream = await GetTestValues().Aggregate();

        stream.Validate();
        var serverToolUse = Assert.IsType<ServerToolUseBlock>(Assert.Single(stream.Content).Value);
        Assert.Equal("srvtoolu_01", serverToolUse.ID);
        Assert.Equal(Name.WebSearch, serverToolUse.Name.Value());
        Assert.Equal("latest AI news", serverToolUse.Input["query"].GetString());
        Assert.IsType<DirectCaller>(serverToolUse.Caller.Value);
    }

    [Fact]
    public async Task CreateStreamingAggregation_KeepsStartInputWhenInputJsonDeltasAreTruncated()
    {
        // A stream cut by max_tokens mid-delta is legal; the block must survive with the start
        // event's input rather than failing the whole aggregation.
        static async IAsyncEnumerable<RawMessageStreamEvent> GetTestValues()
        {
            yield return new(new RawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new RawContentBlockStartEvent()
                {
                    Index = 0,
                    ContentBlock = new(
                        new ToolUseBlock()
                        {
                            ID = "toolu_01",
                            Caller = new DirectCaller(),
                            Input = new Dictionary<string, JsonElement>(),
                            Name = "get_weather",
                        }
                    ),
                }
            );
            yield return new(
                new RawContentBlockDeltaEvent()
                {
                    Index = 0,
                    Delta = new(new InputJsonDelta("{\"location\":\"Pa")),
                }
            );
            yield return new(new RawContentBlockStopEvent() { Index = 0 });
            yield return new(new RawMessageStopEvent());
            await Task.CompletedTask;
        }

        var stream = await GetTestValues().Aggregate();

        stream.Validate();
        var toolUse = Assert.IsType<ToolUseBlock>(Assert.Single(stream.Content).Value);
        Assert.Equal("toolu_01", toolUse.ID);
        Assert.Empty(toolUse.Input);
    }

    [Fact]
    public async Task CreateStreamingAggregation_PassesThroughBlocksWithoutDeltaVariants()
    {
        static async IAsyncEnumerable<RawMessageStreamEvent> GetTestValues()
        {
            yield return new(new RawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new RawContentBlockStartEvent()
                {
                    Index = 0,
                    ContentBlock = new(new RedactedThinkingBlock() { Data = "redacted" }),
                }
            );
            yield return new(new RawContentBlockStopEvent() { Index = 0 });
            yield return new(
                new RawContentBlockStartEvent()
                {
                    Index = 1,
                    ContentBlock = new(
                        new WebSearchToolResultBlock()
                        {
                            ToolUseID = "srvtoolu_01",
                            Caller = new DirectCaller(),
                            Content = new(
                                [
                                    new WebSearchResultBlock()
                                    {
                                        EncryptedContent = "encrypted",
                                        PageAge = null,
                                        Title = "Result",
                                        Url = "https://example.com",
                                    },
                                ]
                            ),
                        }
                    ),
                }
            );
            yield return new(new RawContentBlockStopEvent() { Index = 1 });
            yield return new(
                new RawContentBlockStartEvent()
                {
                    Index = 2,
                    ContentBlock = new(new ContainerUploadBlock() { FileID = "file_01" }),
                }
            );
            yield return new(new RawContentBlockStopEvent() { Index = 2 });
            yield return new(new RawMessageStopEvent());
            await Task.CompletedTask;
        }

        var stream = await GetTestValues().Aggregate();

        stream.Validate();
        Assert.Equal(3, stream.Content.Count);
        var redacted = Assert.IsType<RedactedThinkingBlock>(stream.Content[0].Value);
        Assert.Equal("redacted", redacted.Data);
        var webSearch = Assert.IsType<WebSearchToolResultBlock>(stream.Content[1].Value);
        Assert.Equal("srvtoolu_01", webSearch.ToolUseID);
        Assert.True(webSearch.Content.TryPickWebSearchResultBlocks(out var results));
        Assert.Equal("https://example.com", Assert.Single(results).Url);
        var upload = Assert.IsType<ContainerUploadBlock>(stream.Content[2].Value);
        Assert.Equal("file_01", upload.FileID);
    }

    [Fact]
    public async Task CreateStreamingAggregation_PassesThroughUnmodelledBlockTypes()
    {
        // A block type this SDK version doesn't know must survive aggregation as raw JSON, the
        // same way it survives a non-streaming response.
        var unknownBlock = JsonSerializer.Deserialize<JsonElement>(
            "{\"type\":\"shiny_new_block\",\"payload\":42}"
        );
        async IAsyncEnumerable<RawMessageStreamEvent> GetTestValues()
        {
            yield return new(new RawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new RawContentBlockStartEvent() { Index = 0, ContentBlock = new(unknownBlock) }
            );
            yield return JsonSerializer.Deserialize<RawMessageStreamEvent>(
                """{"type":"content_block_delta","index":0,"delta":{"type":"new_delta","payload":1}}"""
            )!;
            yield return new(new RawContentBlockStopEvent() { Index = 0 });
            yield return new(new RawMessageStopEvent());
            await Task.CompletedTask;
        }

        var stream = await GetTestValues().Aggregate();

        var block = Assert.Single(stream.Content);
        Assert.Null(block.Value);
        Assert.True(JsonElement.DeepEquals(unknownBlock, block.Json));
    }

    [Fact]
    public async Task CreateStreamingAggregation_TextBlockWithoutCitationDeltasKeepsWireShape()
    {
        // The wire text block carries no `citations` key; aggregation must not add one, or a
        // turn re-sent from the aggregate differs from what the server produced.
        static async IAsyncEnumerable<RawMessageStreamEvent> GetTestValues()
        {
            yield return new(new RawMessageStartEvent(GenerateStartMessage));
            yield return JsonSerializer.Deserialize<RawMessageStreamEvent>(
                """{"type":"content_block_start","index":0,"content_block":{"type":"text","text":""}}"""
            )!;
            yield return new(
                new RawContentBlockDeltaEvent() { Index = 0, Delta = new(new TextDelta("Hello")) }
            );
            yield return new(new RawContentBlockStopEvent() { Index = 0 });
            yield return new(new RawMessageStopEvent());
            await Task.CompletedTask;
        }

        var stream = await GetTestValues().Aggregate();

        stream.Validate();
        var block = Assert.Single(stream.Content);
        var text = Assert.IsType<TextBlock>(block.Value);
        Assert.Equal("Hello", text.Text);
        Assert.Null(text.Citations);
        Assert.False(block.Json.TryGetProperty("citations", out _));
    }

    [Fact]
    public async Task CreateStreamingAggregation_TextBlockWithEmptyCitationsKeepsEmptyArray()
    {
        // With citations enabled the server opens the block with `"citations": []`; that key
        // must survive aggregation even when no citation deltas follow.
        static async IAsyncEnumerable<RawMessageStreamEvent> GetTestValues()
        {
            yield return new(new RawMessageStartEvent(GenerateStartMessage));
            yield return JsonSerializer.Deserialize<RawMessageStreamEvent>(
                """{"type":"content_block_start","index":0,"content_block":{"type":"text","text":"","citations":[]}}"""
            )!;
            yield return new(
                new RawContentBlockDeltaEvent() { Index = 0, Delta = new(new TextDelta("Hello")) }
            );
            yield return new(new RawContentBlockStopEvent() { Index = 0 });
            yield return new(new RawMessageStopEvent());
            await Task.CompletedTask;
        }

        var stream = await GetTestValues().Aggregate();

        stream.Validate();
        var block = Assert.Single(stream.Content);
        var text = Assert.IsType<TextBlock>(block.Value);
        Assert.Equal("Hello", text.Text);
        Assert.NotNull(text.Citations);
        Assert.Empty(text.Citations);
        Assert.Equal(0, block.Json.GetProperty("citations").GetArrayLength());
    }

    [Theory]
    [InlineData("""{"type":"text","text":""}""")]
    [InlineData("""{"type":"text","text":"","citations":[]}""")]
    public async Task CreateStreamingAggregation_TextBlockAccumulatesCitationDeltasInOrder(
        string startBlock
    )
    {
        async IAsyncEnumerable<RawMessageStreamEvent> GetTestValues()
        {
            yield return new(new RawMessageStartEvent(GenerateStartMessage));
            yield return JsonSerializer.Deserialize<RawMessageStreamEvent>(
                $$"""{"type":"content_block_start","index":0,"content_block":{{startBlock}}}"""
            )!;
            yield return JsonSerializer.Deserialize<RawMessageStreamEvent>(
                """{"type":"content_block_delta","index":0,"delta":{"type":"citations_delta","citation":{"type":"char_location","cited_text":"The grass is green. ","document_index":0,"document_title":"Nature Facts","file_id":null,"start_char_index":0,"end_char_index":20}}}"""
            )!;
            yield return new(
                new RawContentBlockDeltaEvent() { Index = 0, Delta = new(new TextDelta("Hello")) }
            );
            yield return JsonSerializer.Deserialize<RawMessageStreamEvent>(
                """{"type":"content_block_delta","index":0,"delta":{"type":"citations_delta","citation":{"type":"web_search_result_location","cited_text":"Mild summers.","encrypted_index":"Eo8B","title":"Paris climate","url":"https://example.com/paris"}}}"""
            )!;
            yield return new(new RawContentBlockStopEvent() { Index = 0 });
            yield return new(new RawMessageStopEvent());
            await Task.CompletedTask;
        }

        var stream = await GetTestValues().Aggregate();

        stream.Validate();
        var block = Assert.Single(stream.Content);
        var text = Assert.IsType<TextBlock>(block.Value);
        Assert.Equal("Hello", text.Text);
        Assert.NotNull(text.Citations);
        Assert.Equal(2, text.Citations.Count);
        Assert.True(text.Citations[0].TryPickCitationCharLocation(out var charLocation));
        Assert.Equal("The grass is green. ", charLocation.CitedText);
        Assert.True(text.Citations[1].TryPickCitationsWebSearchResultLocation(out var webSearch));
        Assert.Equal("https://example.com/paris", webSearch.Url);
        var citations = block.Json.GetProperty("citations");
        Assert.Equal(2, citations.GetArrayLength());
        Assert.Equal("char_location", citations[0].GetProperty("type").GetString());
        Assert.Equal("web_search_result_location", citations[1].GetProperty("type").GetString());
    }

    [Fact]
    public void MessageDeltaEventFields_AreAllHandledByAggregator()
    {
        // tripwire: handle a new field in MessageContentAggregator, then list it here
        Assert.Equal(
            ["Delta", "Type", "Usage"],
            DeclaredPropertyNames(typeof(RawMessageDeltaEvent))
        );
        Assert.Equal(
            ["Container", "StopDetails", "StopReason", "StopSequence"],
            DeclaredPropertyNames(typeof(RawMessageDeltaEvent).GetProperty("Delta")!.PropertyType)
        );
        Assert.Equal(
            [
                "CacheCreationInputTokens",
                "CacheReadInputTokens",
                "InputTokens",
                "OutputTokens",
                "OutputTokensDetails",
                "ServerToolUse",
            ],
            DeclaredPropertyNames(typeof(MessageDeltaUsage))
        );
    }
}
