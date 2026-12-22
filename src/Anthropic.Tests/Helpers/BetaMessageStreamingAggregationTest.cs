using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Helpers;
using Anthropic.Models.Beta.Messages;
using Anthropic.Services.Beta;
using Anthropic.Tests.TestHelpers;
using Moq;
using static Anthropic.Tests.TestHelpers.ReflectionTripwire;
using Messages = Anthropic.Models.Messages;

namespace Anthropic.Tests.Helpers;

public class BetaMessageStreamingAggregationTest
{
    private static BetaMessage GenerateStartMessage =>
        new()
        {
            ID = "Test",
            Content = [],
            Model = Messages::Model.ClaudeOpus4_6,
            StopDetails = null,
            StopReason = BetaStopReason.ToolUse,
            StopSequence = "",
            Usage = new()
            {
                CacheCreation = null,
                CacheCreationInputTokens = null,
                CacheReadInputTokens = null,
                FallbackCredit = null,
                InputTokens = 25,
                OutputTokens = 25,
                OutputTokensDetails = new(0),
                ServerToolUse = null,
                ServiceTier = BetaUsageServiceTier.Standard,
                Speed = null,
                InferenceGeo = "inference_geo",
                Iterations =
                [
                    new BetaMessageIterationUsage()
                    {
                        CacheCreation = new()
                        {
                            Ephemeral1hInputTokens = 0,
                            Ephemeral5mInputTokens = 0,
                        },
                        CacheCreationInputTokens = 0,
                        CacheReadInputTokens = 0,
                        InputTokens = 0,
                        Model = Messages::Model.ClaudeOpus4_6,
                        OutputTokens = 0,
                    },
                ],
            },
            Container = null,
            ContextManagement = null,
            Diagnostics = null,
        };

    private static BetaThinkingDroppedInputTransformation StartInputTransformation =>
        new()
        {
            Path = "messages.1.content.0",
            Reason = BetaThinkingDroppedInputTransformationReason.PrefixBindingMismatch,
        };

    private static BetaThinkingDroppedInputTransformation DeltaInputTransformation =>
        new()
        {
            Path = "messages.3.content.0",
            Reason = BetaThinkingDroppedInputTransformationReason.ModelBindingMismatch,
        };

    private static BetaMessage StartMessageWithInputTransformation =>
        GenerateStartMessage with
        {
            InputTransformations = [StartInputTransformation],
        };

    private static MessageCreateParams StreamingParam =>
        new()
        {
            MaxTokens = 1024,
            Messages = [new BetaUserMessageParam { Content = new("") }],
            Model = Messages::Model.ClaudeOpus4_6,
        };

    [Fact]
    public async Task CreateStreamingAggregation_WorksNoContent_RawMessageStartEvent()
    {
        // arrange

        var messagesServiceMock = new Mock<IMessageService>();
        static async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(GenerateStartMessage));
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }
        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(It.IsAny<MessageCreateParams>(), It.IsAny<CancellationToken>())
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
        static async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(GenerateStartMessage));
            await Task.CompletedTask;
        }
        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(It.IsAny<MessageCreateParams>(), It.IsAny<CancellationToken>())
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
        static async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new BetaRawContentBlockStartEvent()
                {
                    Index = 0,
                    ContentBlock = new(
                        new BetaTextBlock() { Citations = [], Text = "Test Output" }
                    ),
                }
            );
            yield return new(new BetaRawContentBlockStopEvent() { Index = 0 });
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }

        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(It.IsAny<MessageCreateParams>(), It.IsAny<CancellationToken>())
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
        Assert.IsType<BetaTextBlock>(stream.Content[0].Value);
        Assert.Equal("Test Output", ((BetaTextBlock)stream.Content[0].Value!).Text);
    }

    [Fact]
    public async Task CreateStreamingAggregation_WorksStopEndEvent()
    {
        // arrange

        var messagesServiceMock = new Mock<IMessageService>();
        static async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new BetaRawContentBlockStartEvent()
                {
                    Index = 0,
                    ContentBlock = new BetaTextBlock() { Citations = [], Text = "this is a " },
                }
            );
            yield return new(new BetaRawContentBlockStopEvent() { Index = 0 });
            yield return new(
                new BetaRawContentBlockDeltaEvent()
                {
                    Index = 0,
                    Delta = new(new BetaTextDelta("Test")),
                }
            );
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }
        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(It.IsAny<MessageCreateParams>(), It.IsAny<CancellationToken>())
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
        Assert.IsType<BetaTextBlock>(stream.Content[0].Value);
        Assert.Equal("this is a Test", ((BetaTextBlock)stream.Content[0].Value!).Text);
    }

    [Fact]
    public async Task CollectAsync_ReadsTheSourceToItsEnd_AndPassesNothingOnAfterTheEndMessage()
    {
        var readToTheEnd = false;
        async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(GenerateStartMessage));
            yield return new(new BetaRawMessageStopEvent());
            // Nothing follows `message_stop`. An event that did is read and left out.
            yield return new(new BetaRawContentBlockStopEvent() { Index = 0 });
            await Task.CompletedTask;
            readToTheEnd = true;
        }
        BetaMessageContentAggregator aggregator = new();

        List<BetaRawMessageStreamEvent> passedOn = [];
        await foreach (var streamEvent in GetTestValues().CollectAsync(aggregator))
        {
            passedOn.Add(streamEvent);
        }

        Assert.True(readToTheEnd);
        Assert.Equal(2, passedOn.Count);
        Assert.IsType<BetaRawMessageStopEvent>(passedOn[1].Value);
        Assert.Empty(aggregator.Message().Content);
    }

    [Fact]
    public async Task CreateStreamingAggregationPartialAggregation_Throws()
    {
        // arrange

        var messagesServiceMock = new Mock<IMessageService>();
        static async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new BetaRawContentBlockStartEvent()
                {
                    Index = 0,
                    ContentBlock = new(new BetaTextBlock() { Citations = [], Text = "This is a " }),
                }
            );
            yield return new(
                new BetaRawContentBlockDeltaEvent()
                {
                    Index = 0,
                    Delta = new(new BetaTextDelta("Test")),
                }
            );
            yield return new(
                new BetaRawContentBlockDeltaEvent()
                {
                    Index = 0,
                    Delta = new(
                        new BetaCitationsDelta(
                            new Citation(
                                new BetaCitationsWebSearchResultLocation()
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
            yield return new(new BetaRawContentBlockStopEvent() { Index = 0 });
            yield return new(
                new BetaRawContentBlockStartEvent()
                {
                    Index = 1,
                    ContentBlock = new(
                        new BetaThinkingBlock() { Signature = "", Thinking = "Other Test" }
                    ),
                }
            );
            yield return new(new BetaRawContentBlockStopEvent() { Index = 1 });
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }
        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(It.IsAny<MessageCreateParams>(), It.IsAny<CancellationToken>())
            )
            .Returns(GetTestValues);

        // act

        var aggregator = new BetaMessageContentAggregator();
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
    public async Task CreateStreamingAggregation_RelabelsModelFromFallbackBlock()
    {
        // arrange

        var messagesServiceMock = new Mock<IMessageService>();
        static async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new BetaRawContentBlockStartEvent()
                {
                    Index = 0,
                    ContentBlock = new(
                        new BetaFallbackBlock()
                        {
                            From = new(Messages::Model.ClaudeOpus4_6),
                            To = new(Messages::Model.ClaudeSonnet4_6),
                            Trigger = new BetaFallbackRefusalTrigger { Category = null },
                        }
                    ),
                }
            );
            yield return new(new BetaRawContentBlockStopEvent() { Index = 0 });
            yield return new(
                new BetaRawContentBlockStartEvent()
                {
                    Index = 1,
                    ContentBlock = new(
                        new BetaTextBlock() { Citations = [], Text = "Fallback Output" }
                    ),
                }
            );
            yield return new(new BetaRawContentBlockStopEvent() { Index = 1 });
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }
        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(It.IsAny<MessageCreateParams>(), It.IsAny<CancellationToken>())
            )
            .Returns(GetTestValues);

        // act

        var stream = await messagesServiceMock
            .Object.CreateStreaming(StreamingParam, TestContext.Current.CancellationToken)
            .Aggregate();

        // assert

        Assert.NotNull(stream);
        stream.Validate();
        Assert.Equal(2, stream.Content.Count);
        Assert.IsType<BetaFallbackBlock>(stream.Content[0].Value);
        Assert.Equal(Messages::Model.ClaudeSonnet4_6, stream.Model.Value());
    }

    [Fact]
    public async Task CreateStreamingAggregation_PropagatesIterationsFromMessageDelta()
    {
        // arrange

        var messagesServiceMock = new Mock<IMessageService>();
        static async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new BetaRawMessageDeltaEvent()
                {
                    ContextManagement = null,
                    Delta = new()
                    {
                        Container = null,
                        StopDetails = null,
                        StopReason = BetaStopReason.EndTurn,
                        StopSequence = null,
                    },
                    Usage = new()
                    {
                        CacheCreationInputTokens = null,
                        CacheReadInputTokens = null,
                        FallbackCredit = null,
                        InputTokens = null,
                        Iterations =
                        [
                            new BetaMessageIterationUsage()
                            {
                                CacheCreation = new()
                                {
                                    Ephemeral1hInputTokens = 0,
                                    Ephemeral5mInputTokens = 0,
                                },
                                CacheCreationInputTokens = 0,
                                CacheReadInputTokens = 0,
                                InputTokens = 75,
                                Model = Messages::Model.ClaudeOpus4_6,
                                OutputTokens = 10,
                            },
                            new BetaFallbackMessageIterationUsage()
                            {
                                CacheCreation = new()
                                {
                                    Ephemeral1hInputTokens = 0,
                                    Ephemeral5mInputTokens = 0,
                                },
                                CacheCreationInputTokens = 0,
                                CacheReadInputTokens = 0,
                                InputTokens = 75,
                                Model = Messages::Model.ClaudeOpus4_6,
                                OutputTokens = 40,
                            },
                        ],
                        OutputTokens = 50,
                        OutputTokensDetails = null,
                        ServerToolUse = null,
                    },
                }
            );
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }
        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(It.IsAny<MessageCreateParams>(), It.IsAny<CancellationToken>())
            )
            .Returns(GetTestValues);

        // act

        var stream = await messagesServiceMock
            .Object.CreateStreaming(StreamingParam, TestContext.Current.CancellationToken)
            .Aggregate();

        // assert

        Assert.NotNull(stream);
        stream.Validate();
        Assert.NotNull(stream.Usage.Iterations);
        Assert.Equal(2, stream.Usage.Iterations!.Count);
        var first = Assert.IsType<BetaMessageIterationUsage>(stream.Usage.Iterations[0].Value);
        Assert.Equal(75, first.InputTokens);
        Assert.Equal(10, first.OutputTokens);
        var second = Assert.IsType<BetaFallbackMessageIterationUsage>(
            stream.Usage.Iterations[1].Value
        );
        Assert.Equal(75, second.InputTokens);
        Assert.Equal(40, second.OutputTokens);
    }

    [Fact]
    public async Task CreateStreamingAggregation_PropagatesFallbackCreditFromMessageDelta()
    {
        // arrange

        var messagesServiceMock = new Mock<IMessageService>();
        static async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new BetaRawMessageDeltaEvent()
                {
                    ContextManagement = null,
                    Delta = new()
                    {
                        Container = null,
                        StopDetails = null,
                        StopReason = BetaStopReason.EndTurn,
                        StopSequence = null,
                    },
                    Usage = new()
                    {
                        CacheCreationInputTokens = null,
                        CacheReadInputTokens = null,
                        FallbackCredit = new BetaFallbackCreditUsage
                        {
                            Status = new BetaFallbackCreditRedeemed(),
                        },
                        InputTokens = null,
                        Iterations = null,
                        OutputTokens = 50,
                        OutputTokensDetails = null,
                        ServerToolUse = null,
                    },
                }
            );
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }
        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(It.IsAny<MessageCreateParams>(), It.IsAny<CancellationToken>())
            )
            .Returns(GetTestValues);

        // act

        var stream = await messagesServiceMock
            .Object.CreateStreaming(StreamingParam, TestContext.Current.CancellationToken)
            .Aggregate();

        // assert

        Assert.NotNull(stream);
        stream.Validate();
        Assert.NotNull(stream.Usage.FallbackCredit);
        Assert.IsType<BetaFallbackCreditRedeemed>(stream.Usage.FallbackCredit!.Status.Value);
    }

    [Fact]
    public async Task Add_BuildsTheSameMessageAsCollectAsync()
    {
        // arrange

        BetaRawMessageStreamEvent[] events =
        [
            new(new BetaRawMessageStartEvent(GenerateStartMessage)),
            new(
                new BetaRawContentBlockStartEvent()
                {
                    Index = 0,
                    ContentBlock = new(
                        new BetaTextBlock() { Citations = null, Text = "This is a " }
                    ),
                }
            ),
            new(
                new BetaRawContentBlockDeltaEvent()
                {
                    Index = 0,
                    Delta = new(new BetaTextDelta("Test")),
                }
            ),
            new(new BetaRawContentBlockStopEvent() { Index = 0 }),
            new(new BetaRawMessageStopEvent()),
        ];
        static async IAsyncEnumerable<BetaRawMessageStreamEvent> Stream(
            IEnumerable<BetaRawMessageStreamEvent> events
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
        var aggregator = new BetaMessageContentAggregator();
        foreach (var streamEvent in events)
        {
            aggregator.Add(streamEvent);
        }
        var pushed = aggregator.Message();

        // assert

        pushed.Validate();
        Assert.Equal("This is a Test", ((BetaTextBlock)pushed.Content[0].Value!).Text);
        Assert.Equal(
            JsonSerializer.Serialize(collected, ModelBase.SerializerOptions),
            JsonSerializer.Serialize(pushed, ModelBase.SerializerOptions)
        );
    }

    [Fact]
    public async Task CreateStreamingAggregation_Works()
    {
        // arrange

        var messagesServiceMock = new Mock<IMessageService>();
        static async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new BetaRawContentBlockStartEvent()
                {
                    Index = 0,
                    ContentBlock = new(new BetaTextBlock() { Citations = [], Text = "This is a " }),
                }
            );
            yield return new(
                new BetaRawContentBlockDeltaEvent()
                {
                    Index = 0,
                    Delta = new(new BetaTextDelta("Test")),
                }
            );
            yield return new(
                new BetaRawContentBlockDeltaEvent()
                {
                    Index = 0,
                    Delta = new(
                        new BetaCitationsDelta(
                            new Citation(
                                new BetaCitationsWebSearchResultLocation()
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
            yield return new(new BetaRawContentBlockStopEvent() { Index = 0 });
            yield return new(
                new BetaRawContentBlockStartEvent()
                {
                    Index = 1,
                    ContentBlock = new(
                        new BetaThinkingBlock() { Signature = "", Thinking = "Other Test" }
                    ),
                }
            );
            yield return new(new BetaRawContentBlockStopEvent() { Index = 1 });
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }
        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(It.IsAny<MessageCreateParams>(), It.IsAny<CancellationToken>())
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
        Assert.IsType<BetaTextBlock>(stream.Content[0].Value);
        Assert.IsType<BetaThinkingBlock>(stream.Content[1].Value);
        Assert.Equal("This is a Test", ((BetaTextBlock)stream.Content[0].Value!).Text);
        Assert.NotNull(((BetaTextBlock)stream.Content[0].Value!).Citations);
        Assert.NotEmpty(((BetaTextBlock)stream.Content[0].Value!).Citations!);
        Assert.Equal("Other Test", ((BetaThinkingBlock)stream.Content[1].Value!).Thinking);
        Assert.Equal(Messages::Model.ClaudeOpus4_6, stream.Model.Value());
    }

    [Fact]
    public async Task CreateStreamingAggregation_ReassemblesToolUseInputFromInputJsonDeltas()
    {
        // Arrange

        var messagesServiceMock = new Mock<IMessageService>();
        static async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new BetaRawContentBlockStartEvent()
                {
                    Index = 0,
                    ContentBlock = new(
                        new BetaToolUseBlock()
                        {
                            ID = "toolu_01",
                            Input = new Dictionary<string, JsonElement>(),
                            Name = "get_weather",
                        }
                    ),
                }
            );
            yield return new(
                new BetaRawContentBlockDeltaEvent()
                {
                    Index = 0,
                    Delta = new(new BetaInputJsonDelta("{\"location\":\"Pa")),
                }
            );
            yield return new(
                new BetaRawContentBlockDeltaEvent()
                {
                    Index = 0,
                    Delta = new(new BetaInputJsonDelta("ris\"}")),
                }
            );
            yield return new(new BetaRawContentBlockStopEvent() { Index = 0 });
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }
        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(It.IsAny<MessageCreateParams>(), It.IsAny<CancellationToken>())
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
        var toolUse = Assert.IsType<BetaToolUseBlock>(stream.Content[0].Value);
        Assert.Equal("toolu_01", toolUse.ID);
        Assert.Equal("get_weather", toolUse.Name);
        Assert.Equal("Paris", toolUse.Input["location"].GetString());
    }

    [Fact]
    public async Task CreateStreamingAggregation_PropagatesContextManagementFromMessageDelta()
    {
        // arrange

        var messagesServiceMock = new Mock<IMessageService>();
        static async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new BetaRawMessageDeltaEvent()
                {
                    ContextManagement = new()
                    {
                        AppliedEdits =
                        [
                            new BetaClearToolUses20250919EditResponse()
                            {
                                ClearedInputTokens = 1234,
                                ClearedToolUses = 2,
                            },
                        ],
                    },
                    Delta = new()
                    {
                        Container = null,
                        StopDetails = null,
                        StopReason = BetaStopReason.EndTurn,
                        StopSequence = null,
                    },
                    Usage = new()
                    {
                        CacheCreationInputTokens = null,
                        CacheReadInputTokens = null,
                        FallbackCredit = null,
                        InputTokens = null,
                        Iterations = null,
                        OutputTokens = 50,
                        OutputTokensDetails = null,
                        ServerToolUse = null,
                    },
                }
            );
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }
        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(It.IsAny<MessageCreateParams>(), It.IsAny<CancellationToken>())
            )
            .Returns(GetTestValues);

        // act

        var stream = await messagesServiceMock
            .Object.CreateStreaming(StreamingParam, TestContext.Current.CancellationToken)
            .Aggregate();

        // assert

        Assert.NotNull(stream);
        stream.Validate();
        Assert.NotNull(stream.ContextManagement);
        var appliedEdit = Assert.Single(stream.ContextManagement!.AppliedEdits);
        Assert.Equal(1234, appliedEdit.ClearedInputTokens);

        // never re-sent on message_delta, so they must survive from message_start
        Assert.Equal(25, stream.Usage.InputTokens);
        Assert.Equal(BetaUsageServiceTier.Standard, stream.Usage.ServiceTier!.Value());
        Assert.Equal("inference_geo", stream.Usage.InferenceGeo);

        // never streamed (beta off), so the key must stay absent rather than become null
        Assert.Null(stream.InputTransformations);
        Assert.False(stream.RawData.ContainsKey("input_transformations"));
    }

    [Fact]
    public async Task CreateStreamingAggregation_ReplacesInputTransformationsFromMessageDelta()
    {
        // arrange

        var messagesServiceMock = new Mock<IMessageService>();
        static async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(StartMessageWithInputTransformation));
            yield return new(
                new BetaRawMessageDeltaEvent()
                {
                    ContextManagement = null,
                    Delta = new()
                    {
                        Container = null,
                        StopDetails = null,
                        StopReason = BetaStopReason.EndTurn,
                        StopSequence = null,
                    },
                    InputTransformations = [DeltaInputTransformation],
                    Usage = new()
                    {
                        CacheCreationInputTokens = null,
                        CacheReadInputTokens = null,
                        FallbackCredit = null,
                        InputTokens = null,
                        Iterations = null,
                        OutputTokens = 50,
                        OutputTokensDetails = null,
                        ServerToolUse = null,
                    },
                }
            );
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }
        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(It.IsAny<MessageCreateParams>(), It.IsAny<CancellationToken>())
            )
            .Returns(GetTestValues);

        // act

        var stream = await messagesServiceMock
            .Object.CreateStreaming(StreamingParam, TestContext.Current.CancellationToken)
            .Aggregate();

        // assert

        Assert.NotNull(stream);
        stream.Validate();
        // the list on message_delta (a mid-stream fallback) replaces the message_start one
        Assert.NotNull(stream.InputTransformations);
        var transformation = Assert.Single(stream.InputTransformations!);
        Assert.Equal("messages.3.content.0", transformation.Path);
        Assert.True(transformation.TryPickThinkingDropped(out var dropped));
        Assert.Equal(
            BetaThinkingDroppedInputTransformationReason.ModelBindingMismatch,
            dropped!.Reason.Value()
        );
    }

    [Fact]
    public async Task CreateStreamingAggregation_KeepsInputTransformationsWhenMessageDeltaOmitsThem()
    {
        // arrange

        var messagesServiceMock = new Mock<IMessageService>();
        static async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(StartMessageWithInputTransformation));
            yield return new(
                new BetaRawMessageDeltaEvent()
                {
                    ContextManagement = null,
                    Delta = new()
                    {
                        Container = null,
                        StopDetails = null,
                        StopReason = BetaStopReason.EndTurn,
                        StopSequence = null,
                    },
                    Usage = new()
                    {
                        CacheCreationInputTokens = null,
                        CacheReadInputTokens = null,
                        FallbackCredit = null,
                        InputTokens = null,
                        Iterations = null,
                        OutputTokens = 50,
                        OutputTokensDetails = null,
                        ServerToolUse = null,
                    },
                }
            );
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }
        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(It.IsAny<MessageCreateParams>(), It.IsAny<CancellationToken>())
            )
            .Returns(GetTestValues);

        // act

        var stream = await messagesServiceMock
            .Object.CreateStreaming(StreamingParam, TestContext.Current.CancellationToken)
            .Aggregate();

        // assert

        Assert.NotNull(stream);
        stream.Validate();
        // not re-sent on this message_delta, so the message_start list must survive
        Assert.NotNull(stream.InputTransformations);
        var transformation = Assert.Single(stream.InputTransformations!);
        Assert.Equal("messages.1.content.0", transformation.Path);
        Assert.True(transformation.TryPickThinkingDropped(out var dropped));
        Assert.Equal(
            BetaThinkingDroppedInputTransformationReason.PrefixBindingMismatch,
            dropped!.Reason.Value()
        );
    }

    [Fact]
    public async Task CreateStreamingAggregation_ClearsInputTransformationsWhenMessageDeltaReportsEmptyList()
    {
        // arrange

        var messagesServiceMock = new Mock<IMessageService>();
        static async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(StartMessageWithInputTransformation));
            yield return new(
                new BetaRawMessageDeltaEvent()
                {
                    ContextManagement = null,
                    Delta = new()
                    {
                        Container = null,
                        StopDetails = null,
                        StopReason = BetaStopReason.EndTurn,
                        StopSequence = null,
                    },
                    InputTransformations = [],
                    Usage = new()
                    {
                        CacheCreationInputTokens = null,
                        CacheReadInputTokens = null,
                        FallbackCredit = null,
                        InputTokens = null,
                        Iterations = null,
                        OutputTokens = 50,
                        OutputTokensDetails = null,
                        ServerToolUse = null,
                    },
                }
            );
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }
        messagesServiceMock
            .Setup(e =>
                e.CreateStreaming(It.IsAny<MessageCreateParams>(), It.IsAny<CancellationToken>())
            )
            .Returns(GetTestValues);

        // act

        var stream = await messagesServiceMock
            .Object.CreateStreaming(StreamingParam, TestContext.Current.CancellationToken)
            .Aggregate();

        // assert

        Assert.NotNull(stream);
        stream.Validate();
        // an empty list on message_delta still replaces the non-empty message_start one
        Assert.NotNull(stream.InputTransformations);
        Assert.Empty(stream.InputTransformations);
    }

    [Fact]
    public void MessageDeltaEventFields_AreAllHandledByAggregator()
    {
        // tripwire: handle a new field in BetaMessageContentAggregator, then list it here
        Assert.Equal(
            ["ContextManagement", "Delta", "InputTransformations", "Type", "Usage"],
            DeclaredPropertyNames(typeof(BetaRawMessageDeltaEvent))
        );
        Assert.Equal(
            ["Container", "StopDetails", "StopReason", "StopSequence"],
            DeclaredPropertyNames(
                typeof(BetaRawMessageDeltaEvent).GetProperty("Delta")!.PropertyType
            )
        );
        Assert.Equal(
            [
                "CacheCreationInputTokens",
                "CacheReadInputTokens",
                "FallbackCredit",
                "InputTokens",
                "Iterations",
                "OutputTokens",
                "OutputTokensDetails",
                "ServerToolUse",
            ],
            DeclaredPropertyNames(typeof(BetaMessageDeltaUsage))
        );
    }

    [Fact]
    public void IncompleteContentBlockTypes_AreAllHandledByAggregator()
    {
        // tripwire: handle a new type in ToIncompleteContent, then list it here
        Assert.Equal(
            [
                "IncompleteMcpToolUse",
                "IncompleteServerToolUse",
                "IncompleteText",
                "IncompleteThinking",
                "IncompleteToolUse",
            ],
            typeof(BetaIncompleteContentBlockType).GetEnumNames().OrderBy(name => name)
        );
    }

    [Fact]
    public async Task CreateStreamingAggregation_ReassemblesServerAndMcpToolUseInputFromInputJsonDeltas()
    {
        static async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new BetaRawContentBlockStartEvent()
                {
                    Index = 0,
                    ContentBlock = new(
                        new BetaServerToolUseBlock()
                        {
                            ID = "srvtoolu_01",
                            Caller = new BetaDirectCaller(),
                            Input = new Dictionary<string, JsonElement>(),
                            Name = Name.WebSearch,
                        }
                    ),
                }
            );
            yield return new(
                new BetaRawContentBlockDeltaEvent()
                {
                    Index = 0,
                    Delta = new(new BetaInputJsonDelta("{\"query\":\"latest")),
                }
            );
            yield return new(
                new BetaRawContentBlockDeltaEvent()
                {
                    Index = 0,
                    Delta = new(new BetaInputJsonDelta(" AI news\"}")),
                }
            );
            yield return new(new BetaRawContentBlockStopEvent() { Index = 0 });
            yield return new(
                new BetaRawContentBlockStartEvent()
                {
                    Index = 1,
                    ContentBlock = new(
                        new BetaMcpToolUseBlock()
                        {
                            ID = "mcptoolu_01",
                            Input = new Dictionary<string, JsonElement>(),
                            Name = "echo",
                            ServerName = "example",
                        }
                    ),
                }
            );
            yield return new(
                new BetaRawContentBlockDeltaEvent()
                {
                    Index = 1,
                    Delta = new(new BetaInputJsonDelta("{\"text\":\"hi\"}")),
                }
            );
            yield return new(new BetaRawContentBlockStopEvent() { Index = 1 });
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }

        var stream = await GetTestValues().Aggregate();

        stream.Validate();
        Assert.Equal(2, stream.Content.Count);
        var serverToolUse = Assert.IsType<BetaServerToolUseBlock>(stream.Content[0].Value);
        Assert.Equal("srvtoolu_01", serverToolUse.ID);
        Assert.Equal(Name.WebSearch, serverToolUse.Name.Value());
        Assert.Equal("latest AI news", serverToolUse.Input["query"].GetString());
        Assert.IsType<BetaDirectCaller>(serverToolUse.Caller?.Value);
        var mcpToolUse = Assert.IsType<BetaMcpToolUseBlock>(stream.Content[1].Value);
        Assert.Equal("mcptoolu_01", mcpToolUse.ID);
        Assert.Equal("example", mcpToolUse.ServerName);
        Assert.Equal("hi", mcpToolUse.Input["text"].GetString());
    }

    [Fact]
    public async Task CreateStreamingAggregation_KeepsStartInputWhenInputJsonDeltasAreTruncated()
    {
        // A stream cut by max_tokens mid-delta is legal; the block must survive with the start
        // event's input rather than failing the whole aggregation.
        static async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new BetaRawContentBlockStartEvent()
                {
                    Index = 0,
                    ContentBlock = new(
                        new BetaServerToolUseBlock()
                        {
                            ID = "srvtoolu_01",
                            Input = new Dictionary<string, JsonElement>(),
                            Name = Name.WebSearch,
                        }
                    ),
                }
            );
            yield return new(
                new BetaRawContentBlockDeltaEvent()
                {
                    Index = 0,
                    Delta = new(new BetaInputJsonDelta("{\"query\":\"lat")),
                }
            );
            yield return new(new BetaRawContentBlockStopEvent() { Index = 0 });
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }

        var stream = await GetTestValues().Aggregate();

        stream.Validate();
        var serverToolUse = Assert.IsType<BetaServerToolUseBlock>(
            Assert.Single(stream.Content).Value
        );
        Assert.Equal("srvtoolu_01", serverToolUse.ID);
        Assert.Empty(serverToolUse.Input);
    }

    [Fact]
    public async Task CreateStreamingAggregation_CompactionBlockKeepsStartBlockFields()
    {
        // The block arrives whole on content_block_start and has to be sent back unchanged;
        // the deltas only fill in content and encrypted_content.
        const string ToolChanges =
            """[{"type":"tool_removal","tool":{"type":"tool_reference","name":"get_tides"}},{"type":"tool_addition","tool":{"type":"tool_definition","definition":{"name":"get_time","description":"Get the local time.","input_schema":{"type":"object","properties":{"zone":{"type":"string"},"city":{"type":"string"}},"required":["zone"]}}}}]""";
        static BetaRawMessageStreamEvent Event(string json) =>
            JsonSerializer.Deserialize<BetaRawMessageStreamEvent>(json)!;
        static async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(GenerateStartMessage));
            yield return Event(
                """{"type":"content_block_start","index":0,"content_block":{"type":"compaction","content":null,"encrypted_content":null,"signature":"sig_01","tool_changes":"""
                    + ToolChanges
                    + "}}"
            );
            yield return Event(
                """{"type":"content_block_delta","index":0,"delta":{"type":"compaction_delta","content":"Summary.","encrypted_content":"opaque"}}"""
            );
            yield return new(new BetaRawContentBlockStopEvent() { Index = 0 });
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }

        var stream = await GetTestValues().Aggregate();

        stream.Validate();
        var block = Assert.Single(stream.Content);
        var compaction = Assert.IsType<BetaCompactionBlock>(block.Value);
        Assert.Equal("Summary.", compaction.Content);
        Assert.Equal("opaque", compaction.EncryptedContent);
        Assert.Equal("sig_01", compaction.Signature);
        Assert.Equal(ToolChanges, block.Json.GetProperty("tool_changes").GetRawText());
    }

    [Fact]
    public async Task CreateStreamingAggregation_CompactionBlockDoesNotAddAbsentEncryptedContent()
    {
        var stream = await CompactionStream(
            """{"type":"compaction","content":null,"signature":"sig_01"}""",
            """{"type":"compaction_delta","content":"Summary."}"""
        );

        var compaction = Assert.IsType<BetaCompactionBlock>(Assert.Single(stream.Content).Value);
        Assert.Equal("Summary.", compaction.Content);
        Assert.False(compaction.RawData.ContainsKey("encrypted_content"));
        Assert.Equal("sig_01", compaction.Signature);
    }

    [Fact]
    public async Task CreateStreamingAggregation_CompactionBlockAddsEncryptedContentFromDelta()
    {
        var stream = await CompactionStream(
            """{"type":"compaction","content":null,"signature":"sig_01"}""",
            """{"type":"compaction_delta","content":"Summary.","encrypted_content":"opaque"}"""
        );

        var compaction = Assert.IsType<BetaCompactionBlock>(Assert.Single(stream.Content).Value);
        Assert.Equal("opaque", compaction.EncryptedContent);
        Assert.True(compaction.RawData.ContainsKey("encrypted_content"));
    }

    private static async Task<BetaMessage> CompactionStream(string startBlockJson, string deltaJson)
    {
        static BetaRawMessageStreamEvent Event(string json) =>
            JsonSerializer.Deserialize<BetaRawMessageStreamEvent>(json)!;
        async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(GenerateStartMessage));
            yield return Event(
                $$"""{"type":"content_block_start","index":0,"content_block":{{startBlockJson}}}"""
            );
            yield return Event(
                $$"""{"type":"content_block_delta","index":0,"delta":{{deltaJson}}}"""
            );
            yield return new(new BetaRawContentBlockStopEvent() { Index = 0 });
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }

        return await GetTestValues().Aggregate();
    }

    [Fact]
    public async Task CreateStreamingAggregation_PassesThroughBlocksWithoutDeltaVariants()
    {
        static async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new BetaRawContentBlockStartEvent()
                {
                    Index = 0,
                    ContentBlock = new(new BetaRedactedThinkingBlock() { Data = "redacted" }),
                }
            );
            yield return new(new BetaRawContentBlockStopEvent() { Index = 0 });
            yield return new(
                new BetaRawContentBlockStartEvent()
                {
                    Index = 1,
                    ContentBlock = new(
                        new BetaWebSearchToolResultBlock()
                        {
                            ToolUseID = "srvtoolu_01",
                            Content = new(
                                [
                                    new BetaWebSearchResultBlock()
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
            yield return new(new BetaRawContentBlockStopEvent() { Index = 1 });
            yield return new(
                new BetaRawContentBlockStartEvent()
                {
                    Index = 2,
                    ContentBlock = new(
                        new BetaMcpToolResultBlock()
                        {
                            ToolUseID = "mcptoolu_01",
                            IsError = false,
                            Content = new("hi"),
                        }
                    ),
                }
            );
            yield return new(new BetaRawContentBlockStopEvent() { Index = 2 });
            yield return new(
                new BetaRawContentBlockStartEvent()
                {
                    Index = 3,
                    ContentBlock = new(new BetaContainerUploadBlock() { FileID = "file_01" }),
                }
            );
            yield return new(new BetaRawContentBlockStopEvent() { Index = 3 });
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }

        var stream = await GetTestValues().Aggregate();

        stream.Validate();
        Assert.Equal(4, stream.Content.Count);
        var redacted = Assert.IsType<BetaRedactedThinkingBlock>(stream.Content[0].Value);
        Assert.Equal("redacted", redacted.Data);
        var webSearch = Assert.IsType<BetaWebSearchToolResultBlock>(stream.Content[1].Value);
        Assert.Equal("srvtoolu_01", webSearch.ToolUseID);
        Assert.True(webSearch.Content.TryPickBetaWebSearchResultBlocks(out var results));
        Assert.Equal("https://example.com", Assert.Single(results).Url);
        var mcpResult = Assert.IsType<BetaMcpToolResultBlock>(stream.Content[2].Value);
        Assert.Equal("mcptoolu_01", mcpResult.ToolUseID);
        var upload = Assert.IsType<BetaContainerUploadBlock>(stream.Content[3].Value);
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
        async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(GenerateStartMessage));
            yield return new(
                new BetaRawContentBlockStartEvent() { Index = 0, ContentBlock = new(unknownBlock) }
            );
            yield return new(new BetaRawContentBlockStopEvent() { Index = 0 });
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }

        var stream = await GetTestValues().Aggregate();

        var block = Assert.Single(stream.Content);
        Assert.Null(block.Value);
        Assert.True(JsonElement.DeepEquals(unknownBlock, block.Json));
    }

    [Fact]
    public void Aggregation_LeavesOutACutBlockOfAnUnmodelledType()
    {
        BetaMessageContentAggregator aggregator = new();
        var block = new ResumptionStream.StreamedBlock("""{"type":"shiny_new_block"}""", []);
        foreach (var streamEvent in ResumptionStream.Events("max_tokens", block.Cut()))
        {
            aggregator.Add(JsonSerializer.Deserialize<BetaRawMessageStreamEvent>(streamEvent)!);
        }

        var message = aggregator.Message();

        Assert.Empty(message.Content);
        Assert.Empty(message.IncompleteContent!);
    }

    [Fact]
    public void Aggregation_MovesTheIDOfACutCallToToolUseID()
    {
        BetaMessageContentAggregator aggregator = new();
        var call = ResumptionStream.Call("toolu_cut", """{"location":""");
        foreach (var streamEvent in ResumptionStream.Events("max_tokens", call.Cut()))
        {
            aggregator.Add(JsonSerializer.Deserialize<BetaRawMessageStreamEvent>(streamEvent)!);
        }

        var block = Assert.Single(aggregator.Message().IncompleteContent!);

        Assert.Equal("toolu_cut", block.ToolUseID);
        Assert.False(block.Json.TryGetProperty("id", out _));
    }

    [Fact]
    public async Task CreateStreamingAggregation_TextBlockWithoutCitationDeltasKeepsWireShape()
    {
        // The wire text block carries no `citations` key; aggregation must not add one, or a
        // turn re-sent from the aggregate differs from what the server produced.
        static async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(GenerateStartMessage));
            yield return JsonSerializer.Deserialize<BetaRawMessageStreamEvent>(
                """{"type":"content_block_start","index":0,"content_block":{"type":"text","text":""}}"""
            )!;
            yield return new(
                new BetaRawContentBlockDeltaEvent()
                {
                    Index = 0,
                    Delta = new(new BetaTextDelta("Hello")),
                }
            );
            yield return new(new BetaRawContentBlockStopEvent() { Index = 0 });
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }

        var stream = await GetTestValues().Aggregate();

        stream.Validate();
        var block = Assert.Single(stream.Content);
        var text = Assert.IsType<BetaTextBlock>(block.Value);
        Assert.Equal("Hello", text.Text);
        Assert.Null(text.Citations);
        Assert.False(block.Json.TryGetProperty("citations", out _));
        Assert.False(stream.RawData.ContainsKey("incomplete_content"));
    }

    [Fact]
    public async Task CreateStreamingAggregation_TextBlockWithEmptyCitationsKeepsEmptyArray()
    {
        // With citations enabled the server opens the block with `"citations": []`; that key
        // must survive aggregation even when no citation deltas follow.
        static async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(GenerateStartMessage));
            yield return JsonSerializer.Deserialize<BetaRawMessageStreamEvent>(
                """{"type":"content_block_start","index":0,"content_block":{"type":"text","text":"","citations":[]}}"""
            )!;
            yield return new(
                new BetaRawContentBlockDeltaEvent()
                {
                    Index = 0,
                    Delta = new(new BetaTextDelta("Hello")),
                }
            );
            yield return new(new BetaRawContentBlockStopEvent() { Index = 0 });
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }

        var stream = await GetTestValues().Aggregate();

        stream.Validate();
        var block = Assert.Single(stream.Content);
        var text = Assert.IsType<BetaTextBlock>(block.Value);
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
        async IAsyncEnumerable<BetaRawMessageStreamEvent> GetTestValues()
        {
            yield return new(new BetaRawMessageStartEvent(GenerateStartMessage));
            yield return JsonSerializer.Deserialize<BetaRawMessageStreamEvent>(
                $$"""{"type":"content_block_start","index":0,"content_block":{{startBlock}}}"""
            )!;
            yield return JsonSerializer.Deserialize<BetaRawMessageStreamEvent>(
                """{"type":"content_block_delta","index":0,"delta":{"type":"citations_delta","citation":{"type":"char_location","cited_text":"The grass is green. ","document_index":0,"document_title":"Nature Facts","file_id":null,"start_char_index":0,"end_char_index":20}}}"""
            )!;
            yield return new(
                new BetaRawContentBlockDeltaEvent()
                {
                    Index = 0,
                    Delta = new(new BetaTextDelta("Hello")),
                }
            );
            yield return JsonSerializer.Deserialize<BetaRawMessageStreamEvent>(
                """{"type":"content_block_delta","index":0,"delta":{"type":"citations_delta","citation":{"type":"web_search_result_location","cited_text":"Mild summers.","encrypted_index":"Eo8B","title":"Paris climate","url":"https://example.com/paris"}}}"""
            )!;
            yield return new(new BetaRawContentBlockStopEvent() { Index = 0 });
            yield return new(new BetaRawMessageStopEvent());
            await Task.CompletedTask;
        }

        var stream = await GetTestValues().Aggregate();

        stream.Validate();
        var block = Assert.Single(stream.Content);
        var text = Assert.IsType<BetaTextBlock>(block.Value);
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
}
