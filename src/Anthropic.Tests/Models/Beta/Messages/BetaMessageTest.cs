using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Messages;
using Messages = Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaMessageTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Messages::BetaMessage
        {
            ID = "msg_013Zva2CMHLNnXjNJJKqJ2EF",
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
            Content =
            [
                new Messages::BetaTextBlock() { Citations = null, Text = "Hi! My name is Claude." },
            ],
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Diagnostics = null,
            Model = Model.ClaudeOpus5_5,
            StopDetails = null,
            StopReason = Messages::BetaStopReason.EndTurn,
            StopSequence = null,
            Usage = new()
            {
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InferenceGeo = "global",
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
                ServiceTier = Messages::BetaUsageServiceTier.Standard,
                Speed = Messages::BetaUsageSpeed.Standard,
            },
            IncompleteContent =
            [
                new Messages::BetaIncompleteTextBlock()
                {
                    Citations =
                    [
                        new Messages::BetaCitationCharLocation()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "My Document",
                            EndCharIndex = 36,
                            FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                            StartCharIndex = 0,
                        },
                    ],
                    Text = "text",
                },
            ],
            InputTransformations = [],
        };

        string expectedID = "msg_013Zva2CMHLNnXjNJJKqJ2EF";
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
        List<Messages::BetaContentBlock> expectedContent =
        [
            new Messages::BetaTextBlock() { Citations = null, Text = "Hi! My name is Claude." },
        ];
        Messages::BetaContextManagementResponse expectedContextManagement = new(
            [
                new Messages::BetaClearToolUses20250919EditResponse()
                {
                    ClearedInputTokens = 0,
                    ClearedToolUses = 0,
                },
            ]
        );
        ApiEnum<string, Model> expectedModel = Model.ClaudeOpus5_5;
        JsonElement expectedRole = JsonSerializer.SerializeToElement("assistant");
        ApiEnum<string, Messages::BetaStopReason> expectedStopReason =
            Messages::BetaStopReason.EndTurn;
        JsonElement expectedType = JsonSerializer.SerializeToElement("message");
        Messages::BetaUsage expectedUsage = new()
        {
            CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
            CacheCreationInputTokens = 2051,
            CacheReadInputTokens = 2051,
            FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
            InferenceGeo = "global",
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
            ServiceTier = Messages::BetaUsageServiceTier.Standard,
            Speed = Messages::BetaUsageSpeed.Standard,
        };
        List<Messages::BetaIncompleteContentBlock> expectedIncompleteContent =
        [
            new Messages::BetaIncompleteTextBlock()
            {
                Citations =
                [
                    new Messages::BetaCitationCharLocation()
                    {
                        CitedText = "The grass is green. The sky is blue.",
                        DocumentIndex = 0,
                        DocumentTitle = "My Document",
                        EndCharIndex = 36,
                        FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                        StartCharIndex = 0,
                    },
                ],
                Text = "text",
            },
        ];
        List<Messages::BetaInputTransformation> expectedInputTransformations = [];

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedContainer, model.Container);
        Assert.Equal(expectedContent.Count, model.Content.Count);
        for (int i = 0; i < expectedContent.Count; i++)
        {
            Assert.Equal(expectedContent[i], model.Content[i]);
        }
        Assert.Equal(expectedContextManagement, model.ContextManagement);
        Assert.Null(model.Diagnostics);
        Assert.Equal(expectedModel, model.Model);
        Assert.True(JsonElement.DeepEquals(expectedRole, model.Role));
        Assert.Null(model.StopDetails);
        Assert.Equal(expectedStopReason, model.StopReason);
        Assert.Null(model.StopSequence);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUsage, model.Usage);
        Assert.NotNull(model.IncompleteContent);
        Assert.Equal(expectedIncompleteContent.Count, model.IncompleteContent.Count);
        for (int i = 0; i < expectedIncompleteContent.Count; i++)
        {
            Assert.Equal(expectedIncompleteContent[i], model.IncompleteContent[i]);
        }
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
        var model = new Messages::BetaMessage
        {
            ID = "msg_013Zva2CMHLNnXjNJJKqJ2EF",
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
            Content =
            [
                new Messages::BetaTextBlock() { Citations = null, Text = "Hi! My name is Claude." },
            ],
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Diagnostics = null,
            Model = Model.ClaudeOpus5_5,
            StopDetails = null,
            StopReason = Messages::BetaStopReason.EndTurn,
            StopSequence = null,
            Usage = new()
            {
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InferenceGeo = "global",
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
                ServiceTier = Messages::BetaUsageServiceTier.Standard,
                Speed = Messages::BetaUsageSpeed.Standard,
            },
            IncompleteContent =
            [
                new Messages::BetaIncompleteTextBlock()
                {
                    Citations =
                    [
                        new Messages::BetaCitationCharLocation()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "My Document",
                            EndCharIndex = 36,
                            FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                            StartCharIndex = 0,
                        },
                    ],
                    Text = "text",
                },
            ],
            InputTransformations = [],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Messages::BetaMessage>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Messages::BetaMessage
        {
            ID = "msg_013Zva2CMHLNnXjNJJKqJ2EF",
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
            Content =
            [
                new Messages::BetaTextBlock() { Citations = null, Text = "Hi! My name is Claude." },
            ],
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Diagnostics = null,
            Model = Model.ClaudeOpus5_5,
            StopDetails = null,
            StopReason = Messages::BetaStopReason.EndTurn,
            StopSequence = null,
            Usage = new()
            {
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InferenceGeo = "global",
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
                ServiceTier = Messages::BetaUsageServiceTier.Standard,
                Speed = Messages::BetaUsageSpeed.Standard,
            },
            IncompleteContent =
            [
                new Messages::BetaIncompleteTextBlock()
                {
                    Citations =
                    [
                        new Messages::BetaCitationCharLocation()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "My Document",
                            EndCharIndex = 36,
                            FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                            StartCharIndex = 0,
                        },
                    ],
                    Text = "text",
                },
            ],
            InputTransformations = [],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Messages::BetaMessage>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "msg_013Zva2CMHLNnXjNJJKqJ2EF";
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
        List<Messages::BetaContentBlock> expectedContent =
        [
            new Messages::BetaTextBlock() { Citations = null, Text = "Hi! My name is Claude." },
        ];
        Messages::BetaContextManagementResponse expectedContextManagement = new(
            [
                new Messages::BetaClearToolUses20250919EditResponse()
                {
                    ClearedInputTokens = 0,
                    ClearedToolUses = 0,
                },
            ]
        );
        ApiEnum<string, Model> expectedModel = Model.ClaudeOpus5_5;
        JsonElement expectedRole = JsonSerializer.SerializeToElement("assistant");
        ApiEnum<string, Messages::BetaStopReason> expectedStopReason =
            Messages::BetaStopReason.EndTurn;
        JsonElement expectedType = JsonSerializer.SerializeToElement("message");
        Messages::BetaUsage expectedUsage = new()
        {
            CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
            CacheCreationInputTokens = 2051,
            CacheReadInputTokens = 2051,
            FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
            InferenceGeo = "global",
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
            ServiceTier = Messages::BetaUsageServiceTier.Standard,
            Speed = Messages::BetaUsageSpeed.Standard,
        };
        List<Messages::BetaIncompleteContentBlock> expectedIncompleteContent =
        [
            new Messages::BetaIncompleteTextBlock()
            {
                Citations =
                [
                    new Messages::BetaCitationCharLocation()
                    {
                        CitedText = "The grass is green. The sky is blue.",
                        DocumentIndex = 0,
                        DocumentTitle = "My Document",
                        EndCharIndex = 36,
                        FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                        StartCharIndex = 0,
                    },
                ],
                Text = "text",
            },
        ];
        List<Messages::BetaInputTransformation> expectedInputTransformations = [];

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedContainer, deserialized.Container);
        Assert.Equal(expectedContent.Count, deserialized.Content.Count);
        for (int i = 0; i < expectedContent.Count; i++)
        {
            Assert.Equal(expectedContent[i], deserialized.Content[i]);
        }
        Assert.Equal(expectedContextManagement, deserialized.ContextManagement);
        Assert.Null(deserialized.Diagnostics);
        Assert.Equal(expectedModel, deserialized.Model);
        Assert.True(JsonElement.DeepEquals(expectedRole, deserialized.Role));
        Assert.Null(deserialized.StopDetails);
        Assert.Equal(expectedStopReason, deserialized.StopReason);
        Assert.Null(deserialized.StopSequence);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUsage, deserialized.Usage);
        Assert.NotNull(deserialized.IncompleteContent);
        Assert.Equal(expectedIncompleteContent.Count, deserialized.IncompleteContent.Count);
        for (int i = 0; i < expectedIncompleteContent.Count; i++)
        {
            Assert.Equal(expectedIncompleteContent[i], deserialized.IncompleteContent[i]);
        }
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
        var model = new Messages::BetaMessage
        {
            ID = "msg_013Zva2CMHLNnXjNJJKqJ2EF",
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
            Content =
            [
                new Messages::BetaTextBlock() { Citations = null, Text = "Hi! My name is Claude." },
            ],
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Diagnostics = null,
            Model = Model.ClaudeOpus5_5,
            StopDetails = null,
            StopReason = Messages::BetaStopReason.EndTurn,
            StopSequence = null,
            Usage = new()
            {
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InferenceGeo = "global",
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
                ServiceTier = Messages::BetaUsageServiceTier.Standard,
                Speed = Messages::BetaUsageSpeed.Standard,
            },
            IncompleteContent =
            [
                new Messages::BetaIncompleteTextBlock()
                {
                    Citations =
                    [
                        new Messages::BetaCitationCharLocation()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "My Document",
                            EndCharIndex = 36,
                            FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                            StartCharIndex = 0,
                        },
                    ],
                    Text = "text",
                },
            ],
            InputTransformations = [],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Messages::BetaMessage
        {
            ID = "msg_013Zva2CMHLNnXjNJJKqJ2EF",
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
            Content =
            [
                new Messages::BetaTextBlock() { Citations = null, Text = "Hi! My name is Claude." },
            ],
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Diagnostics = null,
            Model = Model.ClaudeOpus5_5,
            StopDetails = null,
            StopReason = Messages::BetaStopReason.EndTurn,
            StopSequence = null,
            Usage = new()
            {
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InferenceGeo = "global",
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
                ServiceTier = Messages::BetaUsageServiceTier.Standard,
                Speed = Messages::BetaUsageSpeed.Standard,
            },
            InputTransformations = [],
        };

        Assert.Null(model.IncompleteContent);
        Assert.False(model.RawData.ContainsKey("incomplete_content"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Messages::BetaMessage
        {
            ID = "msg_013Zva2CMHLNnXjNJJKqJ2EF",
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
            Content =
            [
                new Messages::BetaTextBlock() { Citations = null, Text = "Hi! My name is Claude." },
            ],
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Diagnostics = null,
            Model = Model.ClaudeOpus5_5,
            StopDetails = null,
            StopReason = Messages::BetaStopReason.EndTurn,
            StopSequence = null,
            Usage = new()
            {
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InferenceGeo = "global",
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
                ServiceTier = Messages::BetaUsageServiceTier.Standard,
                Speed = Messages::BetaUsageSpeed.Standard,
            },
            InputTransformations = [],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Messages::BetaMessage
        {
            ID = "msg_013Zva2CMHLNnXjNJJKqJ2EF",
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
            Content =
            [
                new Messages::BetaTextBlock() { Citations = null, Text = "Hi! My name is Claude." },
            ],
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Diagnostics = null,
            Model = Model.ClaudeOpus5_5,
            StopDetails = null,
            StopReason = Messages::BetaStopReason.EndTurn,
            StopSequence = null,
            Usage = new()
            {
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InferenceGeo = "global",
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
                ServiceTier = Messages::BetaUsageServiceTier.Standard,
                Speed = Messages::BetaUsageSpeed.Standard,
            },
            InputTransformations = [],

            // Null should be interpreted as omitted for these properties
            IncompleteContent = null,
        };

        Assert.Null(model.IncompleteContent);
        Assert.False(model.RawData.ContainsKey("incomplete_content"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullInWithAreUnset_Works()
    {
        var model = new Messages::BetaMessage
        {
            ID = "msg_013Zva2CMHLNnXjNJJKqJ2EF",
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
            Content =
            [
                new Messages::BetaTextBlock() { Citations = null, Text = "Hi! My name is Claude." },
            ],
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Diagnostics = null,
            Model = Model.ClaudeOpus5_5,
            StopDetails = null,
            StopReason = Messages::BetaStopReason.EndTurn,
            StopSequence = null,
            Usage = new()
            {
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InferenceGeo = "global",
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
                ServiceTier = Messages::BetaUsageServiceTier.Standard,
                Speed = Messages::BetaUsageSpeed.Standard,
            },
            IncompleteContent =
            [
                new Messages::BetaIncompleteTextBlock()
                {
                    Citations =
                    [
                        new Messages::BetaCitationCharLocation()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "My Document",
                            EndCharIndex = 36,
                            FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                            StartCharIndex = 0,
                        },
                    ],
                    Text = "text",
                },
            ],
            InputTransformations = [],
        } with
        {
            // Null should be interpreted as omitted for these properties
            IncompleteContent = null,
        };

        Assert.Null(model.IncompleteContent);
        Assert.False(model.RawData.ContainsKey("incomplete_content"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Messages::BetaMessage
        {
            ID = "msg_013Zva2CMHLNnXjNJJKqJ2EF",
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
            Content =
            [
                new Messages::BetaTextBlock() { Citations = null, Text = "Hi! My name is Claude." },
            ],
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Diagnostics = null,
            Model = Model.ClaudeOpus5_5,
            StopDetails = null,
            StopReason = Messages::BetaStopReason.EndTurn,
            StopSequence = null,
            Usage = new()
            {
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InferenceGeo = "global",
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
                ServiceTier = Messages::BetaUsageServiceTier.Standard,
                Speed = Messages::BetaUsageSpeed.Standard,
            },
            InputTransformations = [],

            // Null should be interpreted as omitted for these properties
            IncompleteContent = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Messages::BetaMessage
        {
            ID = "msg_013Zva2CMHLNnXjNJJKqJ2EF",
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
            Content =
            [
                new Messages::BetaTextBlock() { Citations = null, Text = "Hi! My name is Claude." },
            ],
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Diagnostics = null,
            Model = Model.ClaudeOpus5_5,
            StopDetails = null,
            StopReason = Messages::BetaStopReason.EndTurn,
            StopSequence = null,
            Usage = new()
            {
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InferenceGeo = "global",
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
                ServiceTier = Messages::BetaUsageServiceTier.Standard,
                Speed = Messages::BetaUsageSpeed.Standard,
            },
            IncompleteContent =
            [
                new Messages::BetaIncompleteTextBlock()
                {
                    Citations =
                    [
                        new Messages::BetaCitationCharLocation()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "My Document",
                            EndCharIndex = 36,
                            FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                            StartCharIndex = 0,
                        },
                    ],
                    Text = "text",
                },
            ],
        };

        Assert.Null(model.InputTransformations);
        Assert.False(model.RawData.ContainsKey("input_transformations"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Messages::BetaMessage
        {
            ID = "msg_013Zva2CMHLNnXjNJJKqJ2EF",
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
            Content =
            [
                new Messages::BetaTextBlock() { Citations = null, Text = "Hi! My name is Claude." },
            ],
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Diagnostics = null,
            Model = Model.ClaudeOpus5_5,
            StopDetails = null,
            StopReason = Messages::BetaStopReason.EndTurn,
            StopSequence = null,
            Usage = new()
            {
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InferenceGeo = "global",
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
                ServiceTier = Messages::BetaUsageServiceTier.Standard,
                Speed = Messages::BetaUsageSpeed.Standard,
            },
            IncompleteContent =
            [
                new Messages::BetaIncompleteTextBlock()
                {
                    Citations =
                    [
                        new Messages::BetaCitationCharLocation()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "My Document",
                            EndCharIndex = 36,
                            FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                            StartCharIndex = 0,
                        },
                    ],
                    Text = "text",
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Messages::BetaMessage
        {
            ID = "msg_013Zva2CMHLNnXjNJJKqJ2EF",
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
            Content =
            [
                new Messages::BetaTextBlock() { Citations = null, Text = "Hi! My name is Claude." },
            ],
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Diagnostics = null,
            Model = Model.ClaudeOpus5_5,
            StopDetails = null,
            StopReason = Messages::BetaStopReason.EndTurn,
            StopSequence = null,
            Usage = new()
            {
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InferenceGeo = "global",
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
                ServiceTier = Messages::BetaUsageServiceTier.Standard,
                Speed = Messages::BetaUsageSpeed.Standard,
            },
            IncompleteContent =
            [
                new Messages::BetaIncompleteTextBlock()
                {
                    Citations =
                    [
                        new Messages::BetaCitationCharLocation()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "My Document",
                            EndCharIndex = 36,
                            FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                            StartCharIndex = 0,
                        },
                    ],
                    Text = "text",
                },
            ],

            InputTransformations = null,
        };

        Assert.Null(model.InputTransformations);
        Assert.True(model.RawData.ContainsKey("input_transformations"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Messages::BetaMessage
        {
            ID = "msg_013Zva2CMHLNnXjNJJKqJ2EF",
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
            Content =
            [
                new Messages::BetaTextBlock() { Citations = null, Text = "Hi! My name is Claude." },
            ],
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Diagnostics = null,
            Model = Model.ClaudeOpus5_5,
            StopDetails = null,
            StopReason = Messages::BetaStopReason.EndTurn,
            StopSequence = null,
            Usage = new()
            {
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InferenceGeo = "global",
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
                ServiceTier = Messages::BetaUsageServiceTier.Standard,
                Speed = Messages::BetaUsageSpeed.Standard,
            },
            IncompleteContent =
            [
                new Messages::BetaIncompleteTextBlock()
                {
                    Citations =
                    [
                        new Messages::BetaCitationCharLocation()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "My Document",
                            EndCharIndex = 36,
                            FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                            StartCharIndex = 0,
                        },
                    ],
                    Text = "text",
                },
            ],

            InputTransformations = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Messages::BetaMessage
        {
            ID = "msg_013Zva2CMHLNnXjNJJKqJ2EF",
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
            Content =
            [
                new Messages::BetaTextBlock() { Citations = null, Text = "Hi! My name is Claude." },
            ],
            ContextManagement = new(
                [
                    new Messages::BetaClearToolUses20250919EditResponse()
                    {
                        ClearedInputTokens = 0,
                        ClearedToolUses = 0,
                    },
                ]
            ),
            Diagnostics = null,
            Model = Model.ClaudeOpus5_5,
            StopDetails = null,
            StopReason = Messages::BetaStopReason.EndTurn,
            StopSequence = null,
            Usage = new()
            {
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheCreationInputTokens = 2051,
                CacheReadInputTokens = 2051,
                FallbackCredit = new(new Messages::BetaFallbackCreditRedeemed()),
                InferenceGeo = "global",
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
                ServiceTier = Messages::BetaUsageServiceTier.Standard,
                Speed = Messages::BetaUsageSpeed.Standard,
            },
            IncompleteContent =
            [
                new Messages::BetaIncompleteTextBlock()
                {
                    Citations =
                    [
                        new Messages::BetaCitationCharLocation()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "My Document",
                            EndCharIndex = 36,
                            FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                            StartCharIndex = 0,
                        },
                    ],
                    Text = "text",
                },
            ],
            InputTransformations = [],
        };

        Messages::BetaMessage copied = new(model);

        Assert.Equal(model, copied);
    }
}
