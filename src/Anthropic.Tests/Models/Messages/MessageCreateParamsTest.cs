using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Messages = Anthropic.Models.Messages;

namespace Anthropic.Tests.Models.Messages;

public class MessageCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new Messages::MessageCreateParams
        {
            MaxTokens = 1024,
            Messages = [new Messages::UserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
            Container = new Messages::ContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::SkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            InferenceGeo = "inference_geo",
            Metadata = new() { UserID = "13803d75-b4b5-4c3e-b2a2-6f21399b021b" },
            OutputConfig = new()
            {
                Effort = Messages::Effort.Low,
                Format = new()
                {
                    Schema = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                },
            },
            ServiceTier = Messages::ServiceTier.Auto,
            Speed = Messages::Speed.Standard,
            StopSequences = ["string"],
            System = new(
                [
                    new Messages::TextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Citations =
                        [
                            new Messages::CitationCharLocationParam()
                            {
                                CitedText = "The grass is green. The sky is blue.",
                                DocumentIndex = 0,
                                DocumentTitle = "x",
                                EndCharIndex = 0,
                                StartCharIndex = 0,
                            },
                        ],
                    },
                ]
            ),
            Thinking = new Messages::ThinkingConfigAdaptive()
            {
                Display = Messages::Display.Summarized,
            },
            ToolChoice = new Messages::ToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new Messages::Tool()
                {
                    InputSchema = new()
                    {
                        Properties = new Dictionary<string, JsonElement>()
                        {
                            {
                                "location",
                                JsonSerializer.Deserialize<JsonElement>(
                                    """
                                    {
                                      "description": "The city and state, e.g. San Francisco, CA",
                                      "type": "string"
                                    }
                                    """
                                )
                            },
                            {
                                "unit",
                                JsonSerializer.Deserialize<JsonElement>(
                                    """
                                    {
                                      "description": "Unit for the output - one of (celsius, fahrenheit)",
                                      "type": "string"
                                    }
                                    """
                                )
                            },
                        },
                        Required = ["location"],
                    },
                    Name = "name",
                    AllowedCallers = [Messages::ToolAllowedCaller.Direct],
                    CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                    DeferLoading = true,
                    Description = "Get the current weather in a given location",
                    EagerInputStreaming = true,
                    InputExamples =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Strict = true,
                    Type = Messages::Type.Custom,
                },
            ],
            UserProfileID = "anthropic-user-profile-id",
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };

        long expectedMaxTokens = 1024;
        List<Messages::MessageParam> expectedMessages =
        [
            new Messages::UserMessageParam("Hello, world"),
        ];
        ApiEnum<string, Messages::Model> expectedModel = Messages::Model.ClaudeOpus5_5;
        Messages::CacheControlEphemeral expectedCacheControl = new() { Ttl = Messages::Ttl.Ttl5m };
        Messages::MessageCreateParamsContainer expectedContainer = new Messages::ContainerParams()
        {
            ID = "id",
            Skills =
            [
                new()
                {
                    SkillID = "pdf",
                    Type = Messages::SkillParamsType.Anthropic,
                    Version = "latest",
                },
            ],
        };
        Messages::DiagnosticsParam expectedDiagnostics = new()
        {
            PreviousMessageID = "previous_message_id",
        };
        string expectedInferenceGeo = "inference_geo";
        Messages::Metadata expectedMetadata = new()
        {
            UserID = "13803d75-b4b5-4c3e-b2a2-6f21399b021b",
        };
        Messages::OutputConfig expectedOutputConfig = new()
        {
            Effort = Messages::Effort.Low,
            Format = new()
            {
                Schema = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            },
        };
        ApiEnum<string, Messages::ServiceTier> expectedServiceTier = Messages::ServiceTier.Auto;
        ApiEnum<string, Messages::Speed> expectedSpeed = Messages::Speed.Standard;
        List<string> expectedStopSequences = ["string"];
        Messages::MessageCreateParamsSystem expectedSystem = new(
            [
                new Messages::TextBlockParam()
                {
                    Text = "Today's date is 2024-06-01.",
                    CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                    Citations =
                    [
                        new Messages::CitationCharLocationParam()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "x",
                            EndCharIndex = 0,
                            StartCharIndex = 0,
                        },
                    ],
                },
            ]
        );
        Messages::ThinkingConfigParam expectedThinking = new Messages::ThinkingConfigAdaptive()
        {
            Display = Messages::Display.Summarized,
        };
        Messages::ToolChoice expectedToolChoice = new Messages::ToolChoiceAuto()
        {
            DisableParallelToolUse = true,
        };
        List<Messages::ToolUnion> expectedTools =
        [
            new Messages::Tool()
            {
                InputSchema = new()
                {
                    Properties = new Dictionary<string, JsonElement>()
                    {
                        {
                            "location",
                            JsonSerializer.Deserialize<JsonElement>(
                                """
                                {
                                  "description": "The city and state, e.g. San Francisco, CA",
                                  "type": "string"
                                }
                                """
                            )
                        },
                        {
                            "unit",
                            JsonSerializer.Deserialize<JsonElement>(
                                """
                                {
                                  "description": "Unit for the output - one of (celsius, fahrenheit)",
                                  "type": "string"
                                }
                                """
                            )
                        },
                    },
                    Required = ["location"],
                },
                Name = "name",
                AllowedCallers = [Messages::ToolAllowedCaller.Direct],
                CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                DeferLoading = true,
                Description = "Get the current weather in a given location",
                EagerInputStreaming = true,
                InputExamples =
                [
                    new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                ],
                Strict = true,
                Type = Messages::Type.Custom,
            },
        ];
        string expectedUserProfileID = "anthropic-user-profile-id";
        string expectedWorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy";

        Assert.Equal(expectedMaxTokens, parameters.MaxTokens);
        Assert.Equal(expectedMessages.Count, parameters.Messages.Count);
        for (int i = 0; i < expectedMessages.Count; i++)
        {
            Assert.Equal(expectedMessages[i], parameters.Messages[i]);
        }
        Assert.Equal(expectedModel, parameters.Model);
        Assert.Equal(expectedCacheControl, parameters.CacheControl);
        Assert.Equal(expectedContainer, parameters.Container);
        Assert.Equal(expectedDiagnostics, parameters.Diagnostics);
        Assert.Equal(expectedInferenceGeo, parameters.InferenceGeo);
        Assert.Equal(expectedMetadata, parameters.Metadata);
        Assert.Equal(expectedOutputConfig, parameters.OutputConfig);
        Assert.Equal(expectedServiceTier, parameters.ServiceTier);
        Assert.Equal(expectedSpeed, parameters.Speed);
        Assert.NotNull(parameters.StopSequences);
        Assert.Equal(expectedStopSequences.Count, parameters.StopSequences.Count);
        for (int i = 0; i < expectedStopSequences.Count; i++)
        {
            Assert.Equal(expectedStopSequences[i], parameters.StopSequences[i]);
        }
        Assert.Equal(expectedSystem, parameters.System);
        Assert.Equal(expectedThinking, parameters.Thinking);
        Assert.Equal(expectedToolChoice, parameters.ToolChoice);
        Assert.NotNull(parameters.Tools);
        Assert.Equal(expectedTools.Count, parameters.Tools.Count);
        for (int i = 0; i < expectedTools.Count; i++)
        {
            Assert.Equal(expectedTools[i], parameters.Tools[i]);
        }
        Assert.Equal(expectedUserProfileID, parameters.UserProfileID);
        Assert.Equal(expectedWorkspaceID, parameters.WorkspaceID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new Messages::MessageCreateParams
        {
            MaxTokens = 1024,
            Messages = [new Messages::UserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
            Container = new Messages::ContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::SkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            InferenceGeo = "inference_geo",
            Speed = Messages::Speed.Standard,
        };

        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.OutputConfig);
        Assert.False(parameters.RawBodyData.ContainsKey("output_config"));
        Assert.Null(parameters.ServiceTier);
        Assert.False(parameters.RawBodyData.ContainsKey("service_tier"));
        Assert.Null(parameters.StopSequences);
        Assert.False(parameters.RawBodyData.ContainsKey("stop_sequences"));
        Assert.Null(parameters.System);
        Assert.False(parameters.RawBodyData.ContainsKey("system"));
        Assert.Null(parameters.Thinking);
        Assert.False(parameters.RawBodyData.ContainsKey("thinking"));
        Assert.Null(parameters.ToolChoice);
        Assert.False(parameters.RawBodyData.ContainsKey("tool_choice"));
        Assert.Null(parameters.Tools);
        Assert.False(parameters.RawBodyData.ContainsKey("tools"));
        Assert.Null(parameters.UserProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-user-profile-id"));
        Assert.Null(parameters.WorkspaceID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-workspace-id"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new Messages::MessageCreateParams
        {
            MaxTokens = 1024,
            Messages = [new Messages::UserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
            Container = new Messages::ContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::SkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            InferenceGeo = "inference_geo",
            Speed = Messages::Speed.Standard,

            // Null should be interpreted as omitted for these properties
            Metadata = null,
            OutputConfig = null,
            ServiceTier = null,
            StopSequences = null,
            System = null,
            Thinking = null,
            ToolChoice = null,
            Tools = null,
            UserProfileID = null,
            WorkspaceID = null,
        };

        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.OutputConfig);
        Assert.False(parameters.RawBodyData.ContainsKey("output_config"));
        Assert.Null(parameters.ServiceTier);
        Assert.False(parameters.RawBodyData.ContainsKey("service_tier"));
        Assert.Null(parameters.StopSequences);
        Assert.False(parameters.RawBodyData.ContainsKey("stop_sequences"));
        Assert.Null(parameters.System);
        Assert.False(parameters.RawBodyData.ContainsKey("system"));
        Assert.Null(parameters.Thinking);
        Assert.False(parameters.RawBodyData.ContainsKey("thinking"));
        Assert.Null(parameters.ToolChoice);
        Assert.False(parameters.RawBodyData.ContainsKey("tool_choice"));
        Assert.Null(parameters.Tools);
        Assert.False(parameters.RawBodyData.ContainsKey("tools"));
        Assert.Null(parameters.UserProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-user-profile-id"));
        Assert.Null(parameters.WorkspaceID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-workspace-id"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new Messages::MessageCreateParams
        {
            MaxTokens = 1024,
            Messages = [new Messages::UserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
            Container = new Messages::ContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::SkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            InferenceGeo = "inference_geo",
            Metadata = new() { UserID = "13803d75-b4b5-4c3e-b2a2-6f21399b021b" },
            OutputConfig = new()
            {
                Effort = Messages::Effort.Low,
                Format = new()
                {
                    Schema = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                },
            },
            ServiceTier = Messages::ServiceTier.Auto,
            Speed = Messages::Speed.Standard,
            StopSequences = ["string"],
            System = new(
                [
                    new Messages::TextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Citations =
                        [
                            new Messages::CitationCharLocationParam()
                            {
                                CitedText = "The grass is green. The sky is blue.",
                                DocumentIndex = 0,
                                DocumentTitle = "x",
                                EndCharIndex = 0,
                                StartCharIndex = 0,
                            },
                        ],
                    },
                ]
            ),
            Thinking = new Messages::ThinkingConfigAdaptive()
            {
                Display = Messages::Display.Summarized,
            },
            ToolChoice = new Messages::ToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new Messages::Tool()
                {
                    InputSchema = new()
                    {
                        Properties = new Dictionary<string, JsonElement>()
                        {
                            {
                                "location",
                                JsonSerializer.Deserialize<JsonElement>(
                                    """
                                    {
                                      "description": "The city and state, e.g. San Francisco, CA",
                                      "type": "string"
                                    }
                                    """
                                )
                            },
                            {
                                "unit",
                                JsonSerializer.Deserialize<JsonElement>(
                                    """
                                    {
                                      "description": "Unit for the output - one of (celsius, fahrenheit)",
                                      "type": "string"
                                    }
                                    """
                                )
                            },
                        },
                        Required = ["location"],
                    },
                    Name = "name",
                    AllowedCallers = [Messages::ToolAllowedCaller.Direct],
                    CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                    DeferLoading = true,
                    Description = "Get the current weather in a given location",
                    EagerInputStreaming = true,
                    InputExamples =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Strict = true,
                    Type = Messages::Type.Custom,
                },
            ],
            UserProfileID = "anthropic-user-profile-id",
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        } with
        {
            // Null should be interpreted as omitted for these properties
            Metadata = null,
            OutputConfig = null,
            ServiceTier = null,
            StopSequences = null,
            System = null,
            Thinking = null,
            ToolChoice = null,
            Tools = null,
            UserProfileID = null,
            WorkspaceID = null,
        };

        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.OutputConfig);
        Assert.False(parameters.RawBodyData.ContainsKey("output_config"));
        Assert.Null(parameters.ServiceTier);
        Assert.False(parameters.RawBodyData.ContainsKey("service_tier"));
        Assert.Null(parameters.StopSequences);
        Assert.False(parameters.RawBodyData.ContainsKey("stop_sequences"));
        Assert.Null(parameters.System);
        Assert.False(parameters.RawBodyData.ContainsKey("system"));
        Assert.Null(parameters.Thinking);
        Assert.False(parameters.RawBodyData.ContainsKey("thinking"));
        Assert.Null(parameters.ToolChoice);
        Assert.False(parameters.RawBodyData.ContainsKey("tool_choice"));
        Assert.Null(parameters.Tools);
        Assert.False(parameters.RawBodyData.ContainsKey("tools"));
        Assert.Null(parameters.UserProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-user-profile-id"));
        Assert.Null(parameters.WorkspaceID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-workspace-id"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new Messages::MessageCreateParams
        {
            MaxTokens = 1024,
            Messages = [new Messages::UserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            Metadata = new() { UserID = "13803d75-b4b5-4c3e-b2a2-6f21399b021b" },
            OutputConfig = new()
            {
                Effort = Messages::Effort.Low,
                Format = new()
                {
                    Schema = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                },
            },
            ServiceTier = Messages::ServiceTier.Auto,
            StopSequences = ["string"],
            System = new(
                [
                    new Messages::TextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Citations =
                        [
                            new Messages::CitationCharLocationParam()
                            {
                                CitedText = "The grass is green. The sky is blue.",
                                DocumentIndex = 0,
                                DocumentTitle = "x",
                                EndCharIndex = 0,
                                StartCharIndex = 0,
                            },
                        ],
                    },
                ]
            ),
            Thinking = new Messages::ThinkingConfigAdaptive()
            {
                Display = Messages::Display.Summarized,
            },
            ToolChoice = new Messages::ToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new Messages::Tool()
                {
                    InputSchema = new()
                    {
                        Properties = new Dictionary<string, JsonElement>()
                        {
                            {
                                "location",
                                JsonSerializer.Deserialize<JsonElement>(
                                    """
                                    {
                                      "description": "The city and state, e.g. San Francisco, CA",
                                      "type": "string"
                                    }
                                    """
                                )
                            },
                            {
                                "unit",
                                JsonSerializer.Deserialize<JsonElement>(
                                    """
                                    {
                                      "description": "Unit for the output - one of (celsius, fahrenheit)",
                                      "type": "string"
                                    }
                                    """
                                )
                            },
                        },
                        Required = ["location"],
                    },
                    Name = "name",
                    AllowedCallers = [Messages::ToolAllowedCaller.Direct],
                    CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                    DeferLoading = true,
                    Description = "Get the current weather in a given location",
                    EagerInputStreaming = true,
                    InputExamples =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Strict = true,
                    Type = Messages::Type.Custom,
                },
            ],
            UserProfileID = "anthropic-user-profile-id",
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };

        Assert.Null(parameters.CacheControl);
        Assert.False(parameters.RawBodyData.ContainsKey("cache_control"));
        Assert.Null(parameters.Container);
        Assert.False(parameters.RawBodyData.ContainsKey("container"));
        Assert.Null(parameters.Diagnostics);
        Assert.False(parameters.RawBodyData.ContainsKey("diagnostics"));
        Assert.Null(parameters.InferenceGeo);
        Assert.False(parameters.RawBodyData.ContainsKey("inference_geo"));
        Assert.Null(parameters.Speed);
        Assert.False(parameters.RawBodyData.ContainsKey("speed"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new Messages::MessageCreateParams
        {
            MaxTokens = 1024,
            Messages = [new Messages::UserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            Metadata = new() { UserID = "13803d75-b4b5-4c3e-b2a2-6f21399b021b" },
            OutputConfig = new()
            {
                Effort = Messages::Effort.Low,
                Format = new()
                {
                    Schema = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                },
            },
            ServiceTier = Messages::ServiceTier.Auto,
            StopSequences = ["string"],
            System = new(
                [
                    new Messages::TextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Citations =
                        [
                            new Messages::CitationCharLocationParam()
                            {
                                CitedText = "The grass is green. The sky is blue.",
                                DocumentIndex = 0,
                                DocumentTitle = "x",
                                EndCharIndex = 0,
                                StartCharIndex = 0,
                            },
                        ],
                    },
                ]
            ),
            Thinking = new Messages::ThinkingConfigAdaptive()
            {
                Display = Messages::Display.Summarized,
            },
            ToolChoice = new Messages::ToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new Messages::Tool()
                {
                    InputSchema = new()
                    {
                        Properties = new Dictionary<string, JsonElement>()
                        {
                            {
                                "location",
                                JsonSerializer.Deserialize<JsonElement>(
                                    """
                                    {
                                      "description": "The city and state, e.g. San Francisco, CA",
                                      "type": "string"
                                    }
                                    """
                                )
                            },
                            {
                                "unit",
                                JsonSerializer.Deserialize<JsonElement>(
                                    """
                                    {
                                      "description": "Unit for the output - one of (celsius, fahrenheit)",
                                      "type": "string"
                                    }
                                    """
                                )
                            },
                        },
                        Required = ["location"],
                    },
                    Name = "name",
                    AllowedCallers = [Messages::ToolAllowedCaller.Direct],
                    CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                    DeferLoading = true,
                    Description = "Get the current weather in a given location",
                    EagerInputStreaming = true,
                    InputExamples =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Strict = true,
                    Type = Messages::Type.Custom,
                },
            ],
            UserProfileID = "anthropic-user-profile-id",
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",

            CacheControl = null,
            Container = null,
            Diagnostics = null,
            InferenceGeo = null,
            Speed = null,
        };

        Assert.Null(parameters.CacheControl);
        Assert.True(parameters.RawBodyData.ContainsKey("cache_control"));
        Assert.Null(parameters.Container);
        Assert.True(parameters.RawBodyData.ContainsKey("container"));
        Assert.Null(parameters.Diagnostics);
        Assert.True(parameters.RawBodyData.ContainsKey("diagnostics"));
        Assert.Null(parameters.InferenceGeo);
        Assert.True(parameters.RawBodyData.ContainsKey("inference_geo"));
        Assert.Null(parameters.Speed);
        Assert.True(parameters.RawBodyData.ContainsKey("speed"));
    }

    [Fact]
    public void Url_Works()
    {
        Messages::MessageCreateParams parameters = new()
        {
            MaxTokens = 1024,
            Messages = [new Messages::UserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(TestBase.UrisEqual(new Uri("https://api.anthropic.com/v1/messages"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        Messages::MessageCreateParams parameters = new()
        {
            MaxTokens = 1024,
            Messages = [new Messages::UserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            UserProfileID = "anthropic-user-profile-id",
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "my-anthropic-api-key" });

        Assert.Equal(
            ["anthropic-user-profile-id"],
            requestMessage.Headers.GetValues("anthropic-user-profile-id")
        );
        Assert.Equal(
            ["wrkspc_011CZkZaBF1tNoB5wlCeusgy"],
            requestMessage.Headers.GetValues("anthropic-workspace-id")
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new Messages::MessageCreateParams
        {
            MaxTokens = 1024,
            Messages = [new Messages::UserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
            Container = new Messages::ContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::SkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            InferenceGeo = "inference_geo",
            Metadata = new() { UserID = "13803d75-b4b5-4c3e-b2a2-6f21399b021b" },
            OutputConfig = new()
            {
                Effort = Messages::Effort.Low,
                Format = new()
                {
                    Schema = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                },
            },
            ServiceTier = Messages::ServiceTier.Auto,
            Speed = Messages::Speed.Standard,
            StopSequences = ["string"],
            System = new(
                [
                    new Messages::TextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Citations =
                        [
                            new Messages::CitationCharLocationParam()
                            {
                                CitedText = "The grass is green. The sky is blue.",
                                DocumentIndex = 0,
                                DocumentTitle = "x",
                                EndCharIndex = 0,
                                StartCharIndex = 0,
                            },
                        ],
                    },
                ]
            ),
            Thinking = new Messages::ThinkingConfigAdaptive()
            {
                Display = Messages::Display.Summarized,
            },
            ToolChoice = new Messages::ToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new Messages::Tool()
                {
                    InputSchema = new()
                    {
                        Properties = new Dictionary<string, JsonElement>()
                        {
                            {
                                "location",
                                JsonSerializer.Deserialize<JsonElement>(
                                    """
                                    {
                                      "description": "The city and state, e.g. San Francisco, CA",
                                      "type": "string"
                                    }
                                    """
                                )
                            },
                            {
                                "unit",
                                JsonSerializer.Deserialize<JsonElement>(
                                    """
                                    {
                                      "description": "Unit for the output - one of (celsius, fahrenheit)",
                                      "type": "string"
                                    }
                                    """
                                )
                            },
                        },
                        Required = ["location"],
                    },
                    Name = "name",
                    AllowedCallers = [Messages::ToolAllowedCaller.Direct],
                    CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                    DeferLoading = true,
                    Description = "Get the current weather in a given location",
                    EagerInputStreaming = true,
                    InputExamples =
                    [
                        new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    ],
                    Strict = true,
                    Type = Messages::Type.Custom,
                },
            ],
            UserProfileID = "anthropic-user-profile-id",
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };

        Messages::MessageCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class ServiceTierTest : TestBase
{
    [Theory]
    [InlineData(Messages::ServiceTier.Auto)]
    [InlineData(Messages::ServiceTier.StandardOnly)]
    public void Validation_Works(Messages::ServiceTier rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Messages::ServiceTier> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Messages::ServiceTier>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Messages::ServiceTier.Auto, 0, "auto")]
    [InlineData(Messages::ServiceTier.StandardOnly, 1, "standard_only")]
    public void EnumMemberSerializationRoundtrip_Works(
        Messages::ServiceTier rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Messages::ServiceTier> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Messages::ServiceTier>>(
            apiJson,
            ModelBase.SerializerOptions
        );

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Messages::ServiceTier>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Messages::ServiceTier>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class SpeedTest : TestBase
{
    [Theory]
    [InlineData(Messages::Speed.Standard)]
    [InlineData(Messages::Speed.Fast)]
    public void Validation_Works(Messages::Speed rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Messages::Speed> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Messages::Speed>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Messages::Speed.Standard, 0, "standard")]
    [InlineData(Messages::Speed.Fast, 1, "fast")]
    public void EnumMemberSerializationRoundtrip_Works(
        Messages::Speed rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Messages::Speed> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Messages::Speed>>(
            apiJson,
            ModelBase.SerializerOptions
        );

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Messages::Speed>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Messages::Speed>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class MessageCreateParamsSystemTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        Messages::MessageCreateParamsSystem value = "string";
        value.Validate();
    }

    [Fact]
    public void TextBlockParamsValidationWorks()
    {
        Messages::MessageCreateParamsSystem value = new(
            [
                new Messages::TextBlockParam()
                {
                    Text = "x",
                    CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                    Citations =
                    [
                        new Messages::CitationCharLocationParam()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "x",
                            EndCharIndex = 0,
                            StartCharIndex = 0,
                        },
                    ],
                },
            ]
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Messages::MessageCreateParamsSystem value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Messages::MessageCreateParamsSystem>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TextBlockParamsSerializationRoundtripWorks()
    {
        Messages::MessageCreateParamsSystem value = new(
            [
                new Messages::TextBlockParam()
                {
                    Text = "x",
                    CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                    Citations =
                    [
                        new Messages::CitationCharLocationParam()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "x",
                            EndCharIndex = 0,
                            StartCharIndex = 0,
                        },
                    ],
                },
            ]
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Messages::MessageCreateParamsSystem>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
