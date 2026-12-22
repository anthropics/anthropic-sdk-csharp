using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Messages;
using Messages = Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaRawMessageDeltaEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Messages::BetaRawMessageDeltaEvent
        {
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Delta = new()
            {
                Container = new()
                {
                    ID = "container_011CpZohnwH4vuy7gazohgSP",
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Skills =
                    [
                        new()
                        {
                            SkillID = "pdf",
                            Type = Messages::Type.Anthropic,
                            Version = "latest",
                        },
                    ],
                },
                StopDetails = new Messages::BetaRefusalStopDetails()
                {
                    Category = Messages::Category.Cyber,
                    Explanation =
                        "This request was declined because it conflicts with Anthropic's Usage Policy.",
                    FallbackCreditToken = "QW50aHJvcGljL0NsYXVkZQ==",
                    FallbackHasPrefillClaim = true,
                    RecommendedModel = "claude-opus-4-8",
                    Resumption = new Messages::BetaResumptionAvailableOnOtherModel("token"),
                },
                StopReason = Messages::BetaStopReason.EndTurn,
                StopSequence = "stop_sequence",
            },
            Usage = new()
            {
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InputTokens = 2095,
                Iterations =
                [
                    new Messages::BetaMessageIterationUsage()
                    {
                        CacheCreation = new()
                        {
                            Ephemeral1hInputTokens = 0,
                            Ephemeral5mInputTokens = 0,
                        },
                        CacheCreationInputTokens = 0,
                        CacheReadInputTokens = 0,
                        InputTokens = 0,
                        Model = Model.ClaudeOpus5_6,
                        OutputTokens = 0,
                    },
                ],
                OutputTokens = 503,
                OutputTokensDetails = new(0),
                ServerToolUse = new() { WebFetchRequests = 2, WebSearchRequests = 0 },
            },
            InputTransformations =
            [
                new Messages::BetaThinkingDroppedInputTransformation()
                {
                    Path = "path",
                    Reason =
                        Messages::BetaThinkingDroppedInputTransformationReason.ModelBindingMismatch,
                },
            ],
        };

        Messages::BetaContextManagementResponse expectedContextManagement = new(
            [
                new Messages::BetaClearToolUses20250919EditResponse()
                {
                    ClearedInputTokens = 0,
                    ClearedToolUses = 0,
                },
            ]
        );
        Messages::Delta expectedDelta = new()
        {
            Container = new()
            {
                ID = "container_011CpZohnwH4vuy7gazohgSP",
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::Type.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            StopDetails = new Messages::BetaRefusalStopDetails()
            {
                Category = Messages::Category.Cyber,
                Explanation =
                    "This request was declined because it conflicts with Anthropic's Usage Policy.",
                FallbackCreditToken = "QW50aHJvcGljL0NsYXVkZQ==",
                FallbackHasPrefillClaim = true,
                RecommendedModel = "claude-opus-4-8",
                Resumption = new Messages::BetaResumptionAvailableOnOtherModel("token"),
            },
            StopReason = Messages::BetaStopReason.EndTurn,
            StopSequence = "stop_sequence",
        };
        JsonElement expectedType = JsonSerializer.SerializeToElement("message_delta");
        Messages::BetaMessageDeltaUsage expectedUsage = new()
        {
            CacheCreationInputTokens = 2051,
            CacheReadInputTokens = 2051,
            FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
            InputTokens = 2095,
            Iterations =
            [
                new Messages::BetaMessageIterationUsage()
                {
                    CacheCreation = new()
                    {
                        Ephemeral1hInputTokens = 0,
                        Ephemeral5mInputTokens = 0,
                    },
                    CacheCreationInputTokens = 0,
                    CacheReadInputTokens = 0,
                    InputTokens = 0,
                    Model = Model.ClaudeOpus5_6,
                    OutputTokens = 0,
                },
            ],
            OutputTokens = 503,
            OutputTokensDetails = new(0),
            ServerToolUse = new() { WebFetchRequests = 2, WebSearchRequests = 0 },
        };
        List<Messages::BetaInputTransformation> expectedInputTransformations =
        [
            new Messages::BetaThinkingDroppedInputTransformation()
            {
                Path = "path",
                Reason =
                    Messages::BetaThinkingDroppedInputTransformationReason.ModelBindingMismatch,
            },
        ];

        Assert.Equal(expectedContextManagement, model.ContextManagement);
        Assert.Equal(expectedDelta, model.Delta);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUsage, model.Usage);
        Assert.NotNull(model.InputTransformations);
        Assert.Equal(expectedInputTransformations.Count, model.InputTransformations.Count);
        for (int i = 0; i < expectedInputTransformations.Count; i++)
        {
            Assert.Equal(expectedInputTransformations[i], model.InputTransformations[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Messages::BetaRawMessageDeltaEvent
        {
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Delta = new()
            {
                Container = new()
                {
                    ID = "container_011CpZohnwH4vuy7gazohgSP",
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Skills =
                    [
                        new()
                        {
                            SkillID = "pdf",
                            Type = Messages::Type.Anthropic,
                            Version = "latest",
                        },
                    ],
                },
                StopDetails = new Messages::BetaRefusalStopDetails()
                {
                    Category = Messages::Category.Cyber,
                    Explanation =
                        "This request was declined because it conflicts with Anthropic's Usage Policy.",
                    FallbackCreditToken = "QW50aHJvcGljL0NsYXVkZQ==",
                    FallbackHasPrefillClaim = true,
                    RecommendedModel = "claude-opus-4-8",
                    Resumption = new Messages::BetaResumptionAvailableOnOtherModel("token"),
                },
                StopReason = Messages::BetaStopReason.EndTurn,
                StopSequence = "stop_sequence",
            },
            Usage = new()
            {
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InputTokens = 2095,
                Iterations =
                [
                    new Messages::BetaMessageIterationUsage()
                    {
                        CacheCreation = new()
                        {
                            Ephemeral1hInputTokens = 0,
                            Ephemeral5mInputTokens = 0,
                        },
                        CacheCreationInputTokens = 0,
                        CacheReadInputTokens = 0,
                        InputTokens = 0,
                        Model = Model.ClaudeOpus5_6,
                        OutputTokens = 0,
                    },
                ],
                OutputTokens = 503,
                OutputTokensDetails = new(0),
                ServerToolUse = new() { WebFetchRequests = 2, WebSearchRequests = 0 },
            },
            InputTransformations =
            [
                new Messages::BetaThinkingDroppedInputTransformation()
                {
                    Path = "path",
                    Reason =
                        Messages::BetaThinkingDroppedInputTransformationReason.ModelBindingMismatch,
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Messages::BetaRawMessageDeltaEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Messages::BetaRawMessageDeltaEvent
        {
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Delta = new()
            {
                Container = new()
                {
                    ID = "container_011CpZohnwH4vuy7gazohgSP",
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Skills =
                    [
                        new()
                        {
                            SkillID = "pdf",
                            Type = Messages::Type.Anthropic,
                            Version = "latest",
                        },
                    ],
                },
                StopDetails = new Messages::BetaRefusalStopDetails()
                {
                    Category = Messages::Category.Cyber,
                    Explanation =
                        "This request was declined because it conflicts with Anthropic's Usage Policy.",
                    FallbackCreditToken = "QW50aHJvcGljL0NsYXVkZQ==",
                    FallbackHasPrefillClaim = true,
                    RecommendedModel = "claude-opus-4-8",
                    Resumption = new Messages::BetaResumptionAvailableOnOtherModel("token"),
                },
                StopReason = Messages::BetaStopReason.EndTurn,
                StopSequence = "stop_sequence",
            },
            Usage = new()
            {
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InputTokens = 2095,
                Iterations =
                [
                    new Messages::BetaMessageIterationUsage()
                    {
                        CacheCreation = new()
                        {
                            Ephemeral1hInputTokens = 0,
                            Ephemeral5mInputTokens = 0,
                        },
                        CacheCreationInputTokens = 0,
                        CacheReadInputTokens = 0,
                        InputTokens = 0,
                        Model = Model.ClaudeOpus5_6,
                        OutputTokens = 0,
                    },
                ],
                OutputTokens = 503,
                OutputTokensDetails = new(0),
                ServerToolUse = new() { WebFetchRequests = 2, WebSearchRequests = 0 },
            },
            InputTransformations =
            [
                new Messages::BetaThinkingDroppedInputTransformation()
                {
                    Path = "path",
                    Reason =
                        Messages::BetaThinkingDroppedInputTransformationReason.ModelBindingMismatch,
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Messages::BetaRawMessageDeltaEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Messages::BetaContextManagementResponse expectedContextManagement = new(
            [
                new Messages::BetaClearToolUses20250919EditResponse()
                {
                    ClearedInputTokens = 0,
                    ClearedToolUses = 0,
                },
            ]
        );
        Messages::Delta expectedDelta = new()
        {
            Container = new()
            {
                ID = "container_011CpZohnwH4vuy7gazohgSP",
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::Type.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            StopDetails = new Messages::BetaRefusalStopDetails()
            {
                Category = Messages::Category.Cyber,
                Explanation =
                    "This request was declined because it conflicts with Anthropic's Usage Policy.",
                FallbackCreditToken = "QW50aHJvcGljL0NsYXVkZQ==",
                FallbackHasPrefillClaim = true,
                RecommendedModel = "claude-opus-4-8",
                Resumption = new Messages::BetaResumptionAvailableOnOtherModel("token"),
            },
            StopReason = Messages::BetaStopReason.EndTurn,
            StopSequence = "stop_sequence",
        };
        JsonElement expectedType = JsonSerializer.SerializeToElement("message_delta");
        Messages::BetaMessageDeltaUsage expectedUsage = new()
        {
            CacheCreationInputTokens = 2051,
            CacheReadInputTokens = 2051,
            FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
            InputTokens = 2095,
            Iterations =
            [
                new Messages::BetaMessageIterationUsage()
                {
                    CacheCreation = new()
                    {
                        Ephemeral1hInputTokens = 0,
                        Ephemeral5mInputTokens = 0,
                    },
                    CacheCreationInputTokens = 0,
                    CacheReadInputTokens = 0,
                    InputTokens = 0,
                    Model = Model.ClaudeOpus5_6,
                    OutputTokens = 0,
                },
            ],
            OutputTokens = 503,
            OutputTokensDetails = new(0),
            ServerToolUse = new() { WebFetchRequests = 2, WebSearchRequests = 0 },
        };
        List<Messages::BetaInputTransformation> expectedInputTransformations =
        [
            new Messages::BetaThinkingDroppedInputTransformation()
            {
                Path = "path",
                Reason =
                    Messages::BetaThinkingDroppedInputTransformationReason.ModelBindingMismatch,
            },
        ];

        Assert.Equal(expectedContextManagement, deserialized.ContextManagement);
        Assert.Equal(expectedDelta, deserialized.Delta);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUsage, deserialized.Usage);
        Assert.NotNull(deserialized.InputTransformations);
        Assert.Equal(expectedInputTransformations.Count, deserialized.InputTransformations.Count);
        for (int i = 0; i < expectedInputTransformations.Count; i++)
        {
            Assert.Equal(expectedInputTransformations[i], deserialized.InputTransformations[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Messages::BetaRawMessageDeltaEvent
        {
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Delta = new()
            {
                Container = new()
                {
                    ID = "container_011CpZohnwH4vuy7gazohgSP",
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Skills =
                    [
                        new()
                        {
                            SkillID = "pdf",
                            Type = Messages::Type.Anthropic,
                            Version = "latest",
                        },
                    ],
                },
                StopDetails = new Messages::BetaRefusalStopDetails()
                {
                    Category = Messages::Category.Cyber,
                    Explanation =
                        "This request was declined because it conflicts with Anthropic's Usage Policy.",
                    FallbackCreditToken = "QW50aHJvcGljL0NsYXVkZQ==",
                    FallbackHasPrefillClaim = true,
                    RecommendedModel = "claude-opus-4-8",
                    Resumption = new Messages::BetaResumptionAvailableOnOtherModel("token"),
                },
                StopReason = Messages::BetaStopReason.EndTurn,
                StopSequence = "stop_sequence",
            },
            Usage = new()
            {
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InputTokens = 2095,
                Iterations =
                [
                    new Messages::BetaMessageIterationUsage()
                    {
                        CacheCreation = new()
                        {
                            Ephemeral1hInputTokens = 0,
                            Ephemeral5mInputTokens = 0,
                        },
                        CacheCreationInputTokens = 0,
                        CacheReadInputTokens = 0,
                        InputTokens = 0,
                        Model = Model.ClaudeOpus5_6,
                        OutputTokens = 0,
                    },
                ],
                OutputTokens = 503,
                OutputTokensDetails = new(0),
                ServerToolUse = new() { WebFetchRequests = 2, WebSearchRequests = 0 },
            },
            InputTransformations =
            [
                new Messages::BetaThinkingDroppedInputTransformation()
                {
                    Path = "path",
                    Reason =
                        Messages::BetaThinkingDroppedInputTransformationReason.ModelBindingMismatch,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Messages::BetaRawMessageDeltaEvent
        {
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Delta = new()
            {
                Container = new()
                {
                    ID = "container_011CpZohnwH4vuy7gazohgSP",
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Skills =
                    [
                        new()
                        {
                            SkillID = "pdf",
                            Type = Messages::Type.Anthropic,
                            Version = "latest",
                        },
                    ],
                },
                StopDetails = new Messages::BetaRefusalStopDetails()
                {
                    Category = Messages::Category.Cyber,
                    Explanation =
                        "This request was declined because it conflicts with Anthropic's Usage Policy.",
                    FallbackCreditToken = "QW50aHJvcGljL0NsYXVkZQ==",
                    FallbackHasPrefillClaim = true,
                    RecommendedModel = "claude-opus-4-8",
                    Resumption = new Messages::BetaResumptionAvailableOnOtherModel("token"),
                },
                StopReason = Messages::BetaStopReason.EndTurn,
                StopSequence = "stop_sequence",
            },
            Usage = new()
            {
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InputTokens = 2095,
                Iterations =
                [
                    new Messages::BetaMessageIterationUsage()
                    {
                        CacheCreation = new()
                        {
                            Ephemeral1hInputTokens = 0,
                            Ephemeral5mInputTokens = 0,
                        },
                        CacheCreationInputTokens = 0,
                        CacheReadInputTokens = 0,
                        InputTokens = 0,
                        Model = Model.ClaudeOpus5_6,
                        OutputTokens = 0,
                    },
                ],
                OutputTokens = 503,
                OutputTokensDetails = new(0),
                ServerToolUse = new() { WebFetchRequests = 2, WebSearchRequests = 0 },
            },
        };

        Assert.Null(model.InputTransformations);
        Assert.False(model.RawData.ContainsKey("input_transformations"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Messages::BetaRawMessageDeltaEvent
        {
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Delta = new()
            {
                Container = new()
                {
                    ID = "container_011CpZohnwH4vuy7gazohgSP",
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Skills =
                    [
                        new()
                        {
                            SkillID = "pdf",
                            Type = Messages::Type.Anthropic,
                            Version = "latest",
                        },
                    ],
                },
                StopDetails = new Messages::BetaRefusalStopDetails()
                {
                    Category = Messages::Category.Cyber,
                    Explanation =
                        "This request was declined because it conflicts with Anthropic's Usage Policy.",
                    FallbackCreditToken = "QW50aHJvcGljL0NsYXVkZQ==",
                    FallbackHasPrefillClaim = true,
                    RecommendedModel = "claude-opus-4-8",
                    Resumption = new Messages::BetaResumptionAvailableOnOtherModel("token"),
                },
                StopReason = Messages::BetaStopReason.EndTurn,
                StopSequence = "stop_sequence",
            },
            Usage = new()
            {
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InputTokens = 2095,
                Iterations =
                [
                    new Messages::BetaMessageIterationUsage()
                    {
                        CacheCreation = new()
                        {
                            Ephemeral1hInputTokens = 0,
                            Ephemeral5mInputTokens = 0,
                        },
                        CacheCreationInputTokens = 0,
                        CacheReadInputTokens = 0,
                        InputTokens = 0,
                        Model = Model.ClaudeOpus5_6,
                        OutputTokens = 0,
                    },
                ],
                OutputTokens = 503,
                OutputTokensDetails = new(0),
                ServerToolUse = new() { WebFetchRequests = 2, WebSearchRequests = 0 },
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Messages::BetaRawMessageDeltaEvent
        {
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Delta = new()
            {
                Container = new()
                {
                    ID = "container_011CpZohnwH4vuy7gazohgSP",
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Skills =
                    [
                        new()
                        {
                            SkillID = "pdf",
                            Type = Messages::Type.Anthropic,
                            Version = "latest",
                        },
                    ],
                },
                StopDetails = new Messages::BetaRefusalStopDetails()
                {
                    Category = Messages::Category.Cyber,
                    Explanation =
                        "This request was declined because it conflicts with Anthropic's Usage Policy.",
                    FallbackCreditToken = "QW50aHJvcGljL0NsYXVkZQ==",
                    FallbackHasPrefillClaim = true,
                    RecommendedModel = "claude-opus-4-8",
                    Resumption = new Messages::BetaResumptionAvailableOnOtherModel("token"),
                },
                StopReason = Messages::BetaStopReason.EndTurn,
                StopSequence = "stop_sequence",
            },
            Usage = new()
            {
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InputTokens = 2095,
                Iterations =
                [
                    new Messages::BetaMessageIterationUsage()
                    {
                        CacheCreation = new()
                        {
                            Ephemeral1hInputTokens = 0,
                            Ephemeral5mInputTokens = 0,
                        },
                        CacheCreationInputTokens = 0,
                        CacheReadInputTokens = 0,
                        InputTokens = 0,
                        Model = Model.ClaudeOpus5_6,
                        OutputTokens = 0,
                    },
                ],
                OutputTokens = 503,
                OutputTokensDetails = new(0),
                ServerToolUse = new() { WebFetchRequests = 2, WebSearchRequests = 0 },
            },

            InputTransformations = null,
        };

        Assert.Null(model.InputTransformations);
        Assert.True(model.RawData.ContainsKey("input_transformations"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Messages::BetaRawMessageDeltaEvent
        {
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Delta = new()
            {
                Container = new()
                {
                    ID = "container_011CpZohnwH4vuy7gazohgSP",
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Skills =
                    [
                        new()
                        {
                            SkillID = "pdf",
                            Type = Messages::Type.Anthropic,
                            Version = "latest",
                        },
                    ],
                },
                StopDetails = new Messages::BetaRefusalStopDetails()
                {
                    Category = Messages::Category.Cyber,
                    Explanation =
                        "This request was declined because it conflicts with Anthropic's Usage Policy.",
                    FallbackCreditToken = "QW50aHJvcGljL0NsYXVkZQ==",
                    FallbackHasPrefillClaim = true,
                    RecommendedModel = "claude-opus-4-8",
                    Resumption = new Messages::BetaResumptionAvailableOnOtherModel("token"),
                },
                StopReason = Messages::BetaStopReason.EndTurn,
                StopSequence = "stop_sequence",
            },
            Usage = new()
            {
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InputTokens = 2095,
                Iterations =
                [
                    new Messages::BetaMessageIterationUsage()
                    {
                        CacheCreation = new()
                        {
                            Ephemeral1hInputTokens = 0,
                            Ephemeral5mInputTokens = 0,
                        },
                        CacheCreationInputTokens = 0,
                        CacheReadInputTokens = 0,
                        InputTokens = 0,
                        Model = Model.ClaudeOpus5_6,
                        OutputTokens = 0,
                    },
                ],
                OutputTokens = 503,
                OutputTokensDetails = new(0),
                ServerToolUse = new() { WebFetchRequests = 2, WebSearchRequests = 0 },
            },

            InputTransformations = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Messages::BetaRawMessageDeltaEvent
        {
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Delta = new()
            {
                Container = new()
                {
                    ID = "container_011CpZohnwH4vuy7gazohgSP",
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Skills =
                    [
                        new()
                        {
                            SkillID = "pdf",
                            Type = Messages::Type.Anthropic,
                            Version = "latest",
                        },
                    ],
                },
                StopDetails = new Messages::BetaRefusalStopDetails()
                {
                    Category = Messages::Category.Cyber,
                    Explanation =
                        "This request was declined because it conflicts with Anthropic's Usage Policy.",
                    FallbackCreditToken = "QW50aHJvcGljL0NsYXVkZQ==",
                    FallbackHasPrefillClaim = true,
                    RecommendedModel = "claude-opus-4-8",
                    Resumption = new Messages::BetaResumptionAvailableOnOtherModel("token"),
                },
                StopReason = Messages::BetaStopReason.EndTurn,
                StopSequence = "stop_sequence",
            },
            Usage = new()
            {
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InputTokens = 2095,
                Iterations =
                [
                    new Messages::BetaMessageIterationUsage()
                    {
                        CacheCreation = new()
                        {
                            Ephemeral1hInputTokens = 0,
                            Ephemeral5mInputTokens = 0,
                        },
                        CacheCreationInputTokens = 0,
                        CacheReadInputTokens = 0,
                        InputTokens = 0,
                        Model = Model.ClaudeOpus5_6,
                        OutputTokens = 0,
                    },
                ],
                OutputTokens = 503,
                OutputTokensDetails = new(0),
                ServerToolUse = new() { WebFetchRequests = 2, WebSearchRequests = 0 },
            },
            InputTransformations =
            [
                new Messages::BetaThinkingDroppedInputTransformation()
                {
                    Path = "path",
                    Reason =
                        Messages::BetaThinkingDroppedInputTransformationReason.ModelBindingMismatch,
                },
            ],
        };

        Messages::BetaRawMessageDeltaEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DeltaTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Messages::Delta
        {
            Container = new()
            {
                ID = "container_011CpZohnwH4vuy7gazohgSP",
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::Type.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            StopDetails = new Messages::BetaRefusalStopDetails()
            {
                Category = Messages::Category.Cyber,
                Explanation =
                    "This request was declined because it conflicts with Anthropic's Usage Policy.",
                FallbackCreditToken = "QW50aHJvcGljL0NsYXVkZQ==",
                FallbackHasPrefillClaim = true,
                RecommendedModel = "claude-opus-4-8",
                Resumption = new Messages::BetaResumptionAvailableOnOtherModel("token"),
            },
            StopReason = Messages::BetaStopReason.EndTurn,
            StopSequence = "stop_sequence",
        };

        Messages::BetaContainer expectedContainer = new()
        {
            ID = "container_011CpZohnwH4vuy7gazohgSP",
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Skills =
            [
                new()
                {
                    SkillID = "pdf",
                    Type = Messages::Type.Anthropic,
                    Version = "latest",
                },
            ],
        };
        Messages::BetaStopDetails expectedStopDetails = new Messages::BetaRefusalStopDetails()
        {
            Category = Messages::Category.Cyber,
            Explanation =
                "This request was declined because it conflicts with Anthropic's Usage Policy.",
            FallbackCreditToken = "QW50aHJvcGljL0NsYXVkZQ==",
            FallbackHasPrefillClaim = true,
            RecommendedModel = "claude-opus-4-8",
            Resumption = new Messages::BetaResumptionAvailableOnOtherModel("token"),
        };
        ApiEnum<string, Messages::BetaStopReason> expectedStopReason =
            Messages::BetaStopReason.EndTurn;
        string expectedStopSequence = "stop_sequence";

        Assert.Equal(expectedContainer, model.Container);
        Assert.Equal(expectedStopDetails, model.StopDetails);
        Assert.Equal(expectedStopReason, model.StopReason);
        Assert.Equal(expectedStopSequence, model.StopSequence);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Messages::Delta
        {
            Container = new()
            {
                ID = "container_011CpZohnwH4vuy7gazohgSP",
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::Type.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            StopDetails = new Messages::BetaRefusalStopDetails()
            {
                Category = Messages::Category.Cyber,
                Explanation =
                    "This request was declined because it conflicts with Anthropic's Usage Policy.",
                FallbackCreditToken = "QW50aHJvcGljL0NsYXVkZQ==",
                FallbackHasPrefillClaim = true,
                RecommendedModel = "claude-opus-4-8",
                Resumption = new Messages::BetaResumptionAvailableOnOtherModel("token"),
            },
            StopReason = Messages::BetaStopReason.EndTurn,
            StopSequence = "stop_sequence",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Messages::Delta>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Messages::Delta
        {
            Container = new()
            {
                ID = "container_011CpZohnwH4vuy7gazohgSP",
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::Type.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            StopDetails = new Messages::BetaRefusalStopDetails()
            {
                Category = Messages::Category.Cyber,
                Explanation =
                    "This request was declined because it conflicts with Anthropic's Usage Policy.",
                FallbackCreditToken = "QW50aHJvcGljL0NsYXVkZQ==",
                FallbackHasPrefillClaim = true,
                RecommendedModel = "claude-opus-4-8",
                Resumption = new Messages::BetaResumptionAvailableOnOtherModel("token"),
            },
            StopReason = Messages::BetaStopReason.EndTurn,
            StopSequence = "stop_sequence",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Messages::Delta>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Messages::BetaContainer expectedContainer = new()
        {
            ID = "container_011CpZohnwH4vuy7gazohgSP",
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Skills =
            [
                new()
                {
                    SkillID = "pdf",
                    Type = Messages::Type.Anthropic,
                    Version = "latest",
                },
            ],
        };
        Messages::BetaStopDetails expectedStopDetails = new Messages::BetaRefusalStopDetails()
        {
            Category = Messages::Category.Cyber,
            Explanation =
                "This request was declined because it conflicts with Anthropic's Usage Policy.",
            FallbackCreditToken = "QW50aHJvcGljL0NsYXVkZQ==",
            FallbackHasPrefillClaim = true,
            RecommendedModel = "claude-opus-4-8",
            Resumption = new Messages::BetaResumptionAvailableOnOtherModel("token"),
        };
        ApiEnum<string, Messages::BetaStopReason> expectedStopReason =
            Messages::BetaStopReason.EndTurn;
        string expectedStopSequence = "stop_sequence";

        Assert.Equal(expectedContainer, deserialized.Container);
        Assert.Equal(expectedStopDetails, deserialized.StopDetails);
        Assert.Equal(expectedStopReason, deserialized.StopReason);
        Assert.Equal(expectedStopSequence, deserialized.StopSequence);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Messages::Delta
        {
            Container = new()
            {
                ID = "container_011CpZohnwH4vuy7gazohgSP",
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::Type.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            StopDetails = new Messages::BetaRefusalStopDetails()
            {
                Category = Messages::Category.Cyber,
                Explanation =
                    "This request was declined because it conflicts with Anthropic's Usage Policy.",
                FallbackCreditToken = "QW50aHJvcGljL0NsYXVkZQ==",
                FallbackHasPrefillClaim = true,
                RecommendedModel = "claude-opus-4-8",
                Resumption = new Messages::BetaResumptionAvailableOnOtherModel("token"),
            },
            StopReason = Messages::BetaStopReason.EndTurn,
            StopSequence = "stop_sequence",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Messages::Delta
        {
            Container = new()
            {
                ID = "container_011CpZohnwH4vuy7gazohgSP",
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::Type.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            StopDetails = new Messages::BetaRefusalStopDetails()
            {
                Category = Messages::Category.Cyber,
                Explanation =
                    "This request was declined because it conflicts with Anthropic's Usage Policy.",
                FallbackCreditToken = "QW50aHJvcGljL0NsYXVkZQ==",
                FallbackHasPrefillClaim = true,
                RecommendedModel = "claude-opus-4-8",
                Resumption = new Messages::BetaResumptionAvailableOnOtherModel("token"),
            },
            StopReason = Messages::BetaStopReason.EndTurn,
            StopSequence = "stop_sequence",
        };

        Messages::Delta copied = new(model);

        Assert.Equal(model, copied);
    }
}
