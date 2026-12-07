using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Messages = Anthropic.Models.Messages;

namespace Anthropic.Tests.Models.Messages;

public class MessageCountTokensParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new Messages::MessageCountTokensParams
        {
            Messages = [new Messages::UserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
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
            Speed = Messages::MessageCountTokensParamsSpeed.Standard,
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

        List<Messages::MessageParam> expectedMessages =
        [
            new Messages::UserMessageParam("Hello, world"),
        ];
        ApiEnum<string, Messages::Model> expectedModel = Messages::Model.ClaudeOpus5_5;
        Messages::CacheControlEphemeral expectedCacheControl = new() { Ttl = Messages::Ttl.Ttl5m };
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
        ApiEnum<string, Messages::MessageCountTokensParamsSpeed> expectedSpeed =
            Messages::MessageCountTokensParamsSpeed.Standard;
        Messages::MessageCountTokensParamsSystem expectedSystem = new(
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
        List<Messages::MessageCountTokensTool> expectedTools =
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

        Assert.Equal(expectedMessages.Count, parameters.Messages.Count);
        for (int i = 0; i < expectedMessages.Count; i++)
        {
            Assert.Equal(expectedMessages[i], parameters.Messages[i]);
        }
        Assert.Equal(expectedModel, parameters.Model);
        Assert.Equal(expectedCacheControl, parameters.CacheControl);
        Assert.Equal(expectedOutputConfig, parameters.OutputConfig);
        Assert.Equal(expectedSpeed, parameters.Speed);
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
        var parameters = new Messages::MessageCountTokensParams
        {
            Messages = [new Messages::UserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
            Speed = Messages::MessageCountTokensParamsSpeed.Standard,
        };

        Assert.Null(parameters.OutputConfig);
        Assert.False(parameters.RawBodyData.ContainsKey("output_config"));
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
        var parameters = new Messages::MessageCountTokensParams
        {
            Messages = [new Messages::UserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
            Speed = Messages::MessageCountTokensParamsSpeed.Standard,

            // Null should be interpreted as omitted for these properties
            OutputConfig = null,
            System = null,
            Thinking = null,
            ToolChoice = null,
            Tools = null,
            UserProfileID = null,
            WorkspaceID = null,
        };

        Assert.Null(parameters.OutputConfig);
        Assert.False(parameters.RawBodyData.ContainsKey("output_config"));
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
        var parameters = new Messages::MessageCountTokensParams
        {
            Messages = [new Messages::UserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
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
            Speed = Messages::MessageCountTokensParamsSpeed.Standard,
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
            OutputConfig = null,
            System = null,
            Thinking = null,
            ToolChoice = null,
            Tools = null,
            UserProfileID = null,
            WorkspaceID = null,
        };

        Assert.Null(parameters.OutputConfig);
        Assert.False(parameters.RawBodyData.ContainsKey("output_config"));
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
        var parameters = new Messages::MessageCountTokensParams
        {
            Messages = [new Messages::UserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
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
        Assert.Null(parameters.Speed);
        Assert.False(parameters.RawBodyData.ContainsKey("speed"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new Messages::MessageCountTokensParams
        {
            Messages = [new Messages::UserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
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
            Speed = null,
        };

        Assert.Null(parameters.CacheControl);
        Assert.True(parameters.RawBodyData.ContainsKey("cache_control"));
        Assert.Null(parameters.Speed);
        Assert.True(parameters.RawBodyData.ContainsKey("speed"));
    }

    [Fact]
    public void Url_Works()
    {
        Messages::MessageCountTokensParams parameters = new()
        {
            Messages = [new Messages::UserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://api.anthropic.com/v1/messages/count_tokens"), url)
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        Messages::MessageCountTokensParams parameters = new()
        {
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
        var parameters = new Messages::MessageCountTokensParams
        {
            Messages = [new Messages::UserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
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
            Speed = Messages::MessageCountTokensParamsSpeed.Standard,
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

        Messages::MessageCountTokensParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class MessageCountTokensParamsSpeedTest : TestBase
{
    [Theory]
    [InlineData(Messages::MessageCountTokensParamsSpeed.Standard)]
    [InlineData(Messages::MessageCountTokensParamsSpeed.Fast)]
    public void Validation_Works(Messages::MessageCountTokensParamsSpeed rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Messages::MessageCountTokensParamsSpeed> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Messages::MessageCountTokensParamsSpeed>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Messages::MessageCountTokensParamsSpeed.Standard, 0, "standard")]
    [InlineData(Messages::MessageCountTokensParamsSpeed.Fast, 1, "fast")]
    public void EnumMemberSerializationRoundtrip_Works(
        Messages::MessageCountTokensParamsSpeed rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Messages::MessageCountTokensParamsSpeed> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Messages::MessageCountTokensParamsSpeed>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Messages::MessageCountTokensParamsSpeed>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Messages::MessageCountTokensParamsSpeed>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class MessageCountTokensParamsSystemTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        Messages::MessageCountTokensParamsSystem value = "string";
        value.Validate();
    }

    [Fact]
    public void TextBlockParamsValidationWorks()
    {
        Messages::MessageCountTokensParamsSystem value = new(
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
        Messages::MessageCountTokensParamsSystem value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Messages::MessageCountTokensParamsSystem>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TextBlockParamsSerializationRoundtripWorks()
    {
        Messages::MessageCountTokensParamsSystem value = new(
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
        var deserialized = JsonSerializer.Deserialize<Messages::MessageCountTokensParamsSystem>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
