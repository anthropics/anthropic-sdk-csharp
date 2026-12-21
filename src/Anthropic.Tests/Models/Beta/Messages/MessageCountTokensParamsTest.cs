using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Messages;
using Messages = Anthropic.Models.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class MessageCountTokensParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new MessageCountTokensParams
        {
            Messages = [new BetaUserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = BetaBillTo.Self },
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            ContextManagement = new()
            {
                Edits =
                [
                    new BetaClearToolUses20250919Edit()
                    {
                        ClearAtLeast = new(0),
                        ClearToolInputs = true,
                        ExcludeTools = ["string"],
                        Keep = new(0),
                        Trigger = new BetaInputTokensTrigger(1),
                    },
                ],
            },
            McpServers =
            [
                new()
                {
                    Name = "name",
                    Url = "url",
                    AuthorizationToken = "authorization_token",
                    ToolConfiguration = new() { AllowedTools = ["string"], Enabled = true },
                },
            ],
            OutputConfig = new()
            {
                Effort = Effort.Low,
                Format = new()
                {
                    Schema = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                },
                TaskBudget = new() { Total = 1024, Remaining = 0 },
            },
            OutputFormat = new()
            {
                Schema = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            },
            Resumption = new BetaResumptionEnabled() { Token = "token" },
            Speed = MessageCountTokensParamsSpeed.Standard,
            System = new(
                [
                    new BetaTextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Ttl.Ttl5m },
                        Citations =
                        [
                            new BetaCitationCharLocationParam()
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
            Thinking = new BetaThinkingConfigAdaptive()
            {
                BlockBinding = new()
                {
                    PrefixMismatchBehavior = BetaThinkingPrefixMismatchBehavior.Error,
                },
                Display = Display.Summarized,
            },
            ToolChoice = new BetaToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new BetaTool()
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
                    AllowedCallers = [BetaToolAllowedCaller.Direct],
                    CacheControl = new() { Ttl = Ttl.Ttl5m },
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
                    Type = BetaToolType.Custom,
                },
            ],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            UserProfileID = "anthropic-user-profile-id",
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };

        List<BetaMessageParam> expectedMessages = [new BetaUserMessageParam("Hello, world")];
        ApiEnum<string, Messages::Model> expectedModel = Messages::Model.ClaudeOpus5_5;
        BetaBillingPolicy expectedBillingPolicy = new() { BillTo = BetaBillTo.Self };
        BetaCacheControlEphemeral expectedCacheControl = new() { Ttl = Ttl.Ttl5m };
        BetaCompactionConfig expectedCompaction = new() { Instructions = "instructions" };
        BetaContextManagementConfig expectedContextManagement = new()
        {
            Edits =
            [
                new BetaClearToolUses20250919Edit()
                {
                    ClearAtLeast = new(0),
                    ClearToolInputs = true,
                    ExcludeTools = ["string"],
                    Keep = new(0),
                    Trigger = new BetaInputTokensTrigger(1),
                },
            ],
        };
        List<BetaRequestMcpServerUrlDefinition> expectedMcpServers =
        [
            new()
            {
                Name = "name",
                Url = "url",
                AuthorizationToken = "authorization_token",
                ToolConfiguration = new() { AllowedTools = ["string"], Enabled = true },
            },
        ];
        BetaOutputConfig expectedOutputConfig = new()
        {
            Effort = Effort.Low,
            Format = new()
            {
                Schema = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            },
            TaskBudget = new() { Total = 1024, Remaining = 0 },
        };
        BetaJsonOutputFormat expectedOutputFormat = new()
        {
            Schema = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
        };
        BetaResumptionParam expectedResumption = new BetaResumptionEnabled() { Token = "token" };
        ApiEnum<string, MessageCountTokensParamsSpeed> expectedSpeed =
            MessageCountTokensParamsSpeed.Standard;
        MessageCountTokensParamsSystem expectedSystem = new(
            [
                new BetaTextBlockParam()
                {
                    Text = "Today's date is 2024-06-01.",
                    CacheControl = new() { Ttl = Ttl.Ttl5m },
                    Citations =
                    [
                        new BetaCitationCharLocationParam()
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
        BetaThinkingConfigParam expectedThinking = new BetaThinkingConfigAdaptive()
        {
            BlockBinding = new()
            {
                PrefixMismatchBehavior = BetaThinkingPrefixMismatchBehavior.Error,
            },
            Display = Display.Summarized,
        };
        BetaToolChoice expectedToolChoice = new BetaToolChoiceAuto()
        {
            DisableParallelToolUse = true,
        };
        List<Tool> expectedTools =
        [
            new BetaTool()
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
                AllowedCallers = [BetaToolAllowedCaller.Direct],
                CacheControl = new() { Ttl = Ttl.Ttl5m },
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
                Type = BetaToolType.Custom,
            },
        ];
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];
        string expectedUserProfileID = "anthropic-user-profile-id";
        string expectedWorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy";

        Assert.Equal(expectedMessages.Count, parameters.Messages.Count);
        for (int i = 0; i < expectedMessages.Count; i++)
        {
            Assert.Equal(expectedMessages[i], parameters.Messages[i]);
        }
        Assert.Equal(expectedModel, parameters.Model);
        Assert.Equal(expectedBillingPolicy, parameters.BillingPolicy);
        Assert.Equal(expectedCacheControl, parameters.CacheControl);
        Assert.Equal(expectedCompaction, parameters.Compaction);
        Assert.Equal(expectedContextManagement, parameters.ContextManagement);
        Assert.NotNull(parameters.McpServers);
        Assert.Equal(expectedMcpServers.Count, parameters.McpServers.Count);
        for (int i = 0; i < expectedMcpServers.Count; i++)
        {
            Assert.Equal(expectedMcpServers[i], parameters.McpServers[i]);
        }
        Assert.Equal(expectedOutputConfig, parameters.OutputConfig);
        Assert.Equal(expectedOutputFormat, parameters.OutputFormat);
        Assert.Equal(expectedResumption, parameters.Resumption);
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
        Assert.NotNull(parameters.Betas);
        Assert.Equal(expectedBetas.Count, parameters.Betas.Count);
        for (int i = 0; i < expectedBetas.Count; i++)
        {
            Assert.Equal(expectedBetas[i], parameters.Betas[i]);
        }
        Assert.Equal(expectedUserProfileID, parameters.UserProfileID);
        Assert.Equal(expectedWorkspaceID, parameters.WorkspaceID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new MessageCountTokensParams
        {
            Messages = [new BetaUserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = BetaBillTo.Self },
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            ContextManagement = new()
            {
                Edits =
                [
                    new BetaClearToolUses20250919Edit()
                    {
                        ClearAtLeast = new(0),
                        ClearToolInputs = true,
                        ExcludeTools = ["string"],
                        Keep = new(0),
                        Trigger = new BetaInputTokensTrigger(1),
                    },
                ],
            },
            OutputFormat = new()
            {
                Schema = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            },
            Resumption = new BetaResumptionEnabled() { Token = "token" },
            Speed = MessageCountTokensParamsSpeed.Standard,
        };

        Assert.Null(parameters.McpServers);
        Assert.False(parameters.RawBodyData.ContainsKey("mcp_servers"));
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
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
        Assert.Null(parameters.UserProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-user-profile-id"));
        Assert.Null(parameters.WorkspaceID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-workspace-id"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new MessageCountTokensParams
        {
            Messages = [new BetaUserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = BetaBillTo.Self },
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            ContextManagement = new()
            {
                Edits =
                [
                    new BetaClearToolUses20250919Edit()
                    {
                        ClearAtLeast = new(0),
                        ClearToolInputs = true,
                        ExcludeTools = ["string"],
                        Keep = new(0),
                        Trigger = new BetaInputTokensTrigger(1),
                    },
                ],
            },
            OutputFormat = new()
            {
                Schema = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            },
            Resumption = new BetaResumptionEnabled() { Token = "token" },
            Speed = MessageCountTokensParamsSpeed.Standard,

            // Null should be interpreted as omitted for these properties
            McpServers = null,
            OutputConfig = null,
            System = null,
            Thinking = null,
            ToolChoice = null,
            Tools = null,
            Betas = null,
            UserProfileID = null,
            WorkspaceID = null,
        };

        Assert.Null(parameters.McpServers);
        Assert.False(parameters.RawBodyData.ContainsKey("mcp_servers"));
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
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
        Assert.Null(parameters.UserProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-user-profile-id"));
        Assert.Null(parameters.WorkspaceID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-workspace-id"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new MessageCountTokensParams
        {
            Messages = [new BetaUserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = BetaBillTo.Self },
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            ContextManagement = new()
            {
                Edits =
                [
                    new BetaClearToolUses20250919Edit()
                    {
                        ClearAtLeast = new(0),
                        ClearToolInputs = true,
                        ExcludeTools = ["string"],
                        Keep = new(0),
                        Trigger = new BetaInputTokensTrigger(1),
                    },
                ],
            },
            McpServers =
            [
                new()
                {
                    Name = "name",
                    Url = "url",
                    AuthorizationToken = "authorization_token",
                    ToolConfiguration = new() { AllowedTools = ["string"], Enabled = true },
                },
            ],
            OutputConfig = new()
            {
                Effort = Effort.Low,
                Format = new()
                {
                    Schema = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                },
                TaskBudget = new() { Total = 1024, Remaining = 0 },
            },
            OutputFormat = new()
            {
                Schema = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            },
            Resumption = new BetaResumptionEnabled() { Token = "token" },
            Speed = MessageCountTokensParamsSpeed.Standard,
            System = new(
                [
                    new BetaTextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Ttl.Ttl5m },
                        Citations =
                        [
                            new BetaCitationCharLocationParam()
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
            Thinking = new BetaThinkingConfigAdaptive()
            {
                BlockBinding = new()
                {
                    PrefixMismatchBehavior = BetaThinkingPrefixMismatchBehavior.Error,
                },
                Display = Display.Summarized,
            },
            ToolChoice = new BetaToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new BetaTool()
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
                    AllowedCallers = [BetaToolAllowedCaller.Direct],
                    CacheControl = new() { Ttl = Ttl.Ttl5m },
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
                    Type = BetaToolType.Custom,
                },
            ],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            UserProfileID = "anthropic-user-profile-id",
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        } with
        {
            // Null should be interpreted as omitted for these properties
            McpServers = null,
            OutputConfig = null,
            System = null,
            Thinking = null,
            ToolChoice = null,
            Tools = null,
            Betas = null,
            UserProfileID = null,
            WorkspaceID = null,
        };

        Assert.Null(parameters.McpServers);
        Assert.False(parameters.RawBodyData.ContainsKey("mcp_servers"));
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
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
        Assert.Null(parameters.UserProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-user-profile-id"));
        Assert.Null(parameters.WorkspaceID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-workspace-id"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new MessageCountTokensParams
        {
            Messages = [new BetaUserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            McpServers =
            [
                new()
                {
                    Name = "name",
                    Url = "url",
                    AuthorizationToken = "authorization_token",
                    ToolConfiguration = new() { AllowedTools = ["string"], Enabled = true },
                },
            ],
            OutputConfig = new()
            {
                Effort = Effort.Low,
                Format = new()
                {
                    Schema = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                },
                TaskBudget = new() { Total = 1024, Remaining = 0 },
            },
            System = new(
                [
                    new BetaTextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Ttl.Ttl5m },
                        Citations =
                        [
                            new BetaCitationCharLocationParam()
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
            Thinking = new BetaThinkingConfigAdaptive()
            {
                BlockBinding = new()
                {
                    PrefixMismatchBehavior = BetaThinkingPrefixMismatchBehavior.Error,
                },
                Display = Display.Summarized,
            },
            ToolChoice = new BetaToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new BetaTool()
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
                    AllowedCallers = [BetaToolAllowedCaller.Direct],
                    CacheControl = new() { Ttl = Ttl.Ttl5m },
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
                    Type = BetaToolType.Custom,
                },
            ],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            UserProfileID = "anthropic-user-profile-id",
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };

        Assert.Null(parameters.BillingPolicy);
        Assert.False(parameters.RawBodyData.ContainsKey("billing_policy"));
        Assert.Null(parameters.CacheControl);
        Assert.False(parameters.RawBodyData.ContainsKey("cache_control"));
        Assert.Null(parameters.Compaction);
        Assert.False(parameters.RawBodyData.ContainsKey("compaction"));
        Assert.Null(parameters.ContextManagement);
        Assert.False(parameters.RawBodyData.ContainsKey("context_management"));
        Assert.Null(parameters.OutputFormat);
        Assert.False(parameters.RawBodyData.ContainsKey("output_format"));
        Assert.Null(parameters.Resumption);
        Assert.False(parameters.RawBodyData.ContainsKey("resumption"));
        Assert.Null(parameters.Speed);
        Assert.False(parameters.RawBodyData.ContainsKey("speed"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new MessageCountTokensParams
        {
            Messages = [new BetaUserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            McpServers =
            [
                new()
                {
                    Name = "name",
                    Url = "url",
                    AuthorizationToken = "authorization_token",
                    ToolConfiguration = new() { AllowedTools = ["string"], Enabled = true },
                },
            ],
            OutputConfig = new()
            {
                Effort = Effort.Low,
                Format = new()
                {
                    Schema = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                },
                TaskBudget = new() { Total = 1024, Remaining = 0 },
            },
            System = new(
                [
                    new BetaTextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Ttl.Ttl5m },
                        Citations =
                        [
                            new BetaCitationCharLocationParam()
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
            Thinking = new BetaThinkingConfigAdaptive()
            {
                BlockBinding = new()
                {
                    PrefixMismatchBehavior = BetaThinkingPrefixMismatchBehavior.Error,
                },
                Display = Display.Summarized,
            },
            ToolChoice = new BetaToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new BetaTool()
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
                    AllowedCallers = [BetaToolAllowedCaller.Direct],
                    CacheControl = new() { Ttl = Ttl.Ttl5m },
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
                    Type = BetaToolType.Custom,
                },
            ],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            UserProfileID = "anthropic-user-profile-id",
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",

            BillingPolicy = null,
            CacheControl = null,
            Compaction = null,
            ContextManagement = null,
            OutputFormat = null,
            Resumption = null,
            Speed = null,
        };

        Assert.Null(parameters.BillingPolicy);
        Assert.True(parameters.RawBodyData.ContainsKey("billing_policy"));
        Assert.Null(parameters.CacheControl);
        Assert.True(parameters.RawBodyData.ContainsKey("cache_control"));
        Assert.Null(parameters.Compaction);
        Assert.True(parameters.RawBodyData.ContainsKey("compaction"));
        Assert.Null(parameters.ContextManagement);
        Assert.True(parameters.RawBodyData.ContainsKey("context_management"));
        Assert.Null(parameters.OutputFormat);
        Assert.True(parameters.RawBodyData.ContainsKey("output_format"));
        Assert.Null(parameters.Resumption);
        Assert.True(parameters.RawBodyData.ContainsKey("resumption"));
        Assert.Null(parameters.Speed);
        Assert.True(parameters.RawBodyData.ContainsKey("speed"));
    }

    [Fact]
    public void Url_Works()
    {
        MessageCountTokensParams parameters = new()
        {
            Messages = [new BetaUserMessageParam("Hello, world")],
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
        MessageCountTokensParams parameters = new()
        {
            Messages = [new BetaUserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            UserProfileID = "anthropic-user-profile-id",
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "my-anthropic-api-key" });

        Assert.Equal(
            ["computer-use-2024-10-22"],
            requestMessage.Headers.GetValues("anthropic-beta")
        );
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
        var parameters = new MessageCountTokensParams
        {
            Messages = [new BetaUserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = BetaBillTo.Self },
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            ContextManagement = new()
            {
                Edits =
                [
                    new BetaClearToolUses20250919Edit()
                    {
                        ClearAtLeast = new(0),
                        ClearToolInputs = true,
                        ExcludeTools = ["string"],
                        Keep = new(0),
                        Trigger = new BetaInputTokensTrigger(1),
                    },
                ],
            },
            McpServers =
            [
                new()
                {
                    Name = "name",
                    Url = "url",
                    AuthorizationToken = "authorization_token",
                    ToolConfiguration = new() { AllowedTools = ["string"], Enabled = true },
                },
            ],
            OutputConfig = new()
            {
                Effort = Effort.Low,
                Format = new()
                {
                    Schema = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                },
                TaskBudget = new() { Total = 1024, Remaining = 0 },
            },
            OutputFormat = new()
            {
                Schema = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            },
            Resumption = new BetaResumptionEnabled() { Token = "token" },
            Speed = MessageCountTokensParamsSpeed.Standard,
            System = new(
                [
                    new BetaTextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Ttl.Ttl5m },
                        Citations =
                        [
                            new BetaCitationCharLocationParam()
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
            Thinking = new BetaThinkingConfigAdaptive()
            {
                BlockBinding = new()
                {
                    PrefixMismatchBehavior = BetaThinkingPrefixMismatchBehavior.Error,
                },
                Display = Display.Summarized,
            },
            ToolChoice = new BetaToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new BetaTool()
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
                    AllowedCallers = [BetaToolAllowedCaller.Direct],
                    CacheControl = new() { Ttl = Ttl.Ttl5m },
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
                    Type = BetaToolType.Custom,
                },
            ],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            UserProfileID = "anthropic-user-profile-id",
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };

        MessageCountTokensParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class MessageCountTokensParamsSpeedTest : TestBase
{
    [Theory]
    [InlineData(MessageCountTokensParamsSpeed.Standard)]
    [InlineData(MessageCountTokensParamsSpeed.Fast)]
    public void Validation_Works(MessageCountTokensParamsSpeed rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MessageCountTokensParamsSpeed> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MessageCountTokensParamsSpeed>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(MessageCountTokensParamsSpeed.Standard, 0, "standard")]
    [InlineData(MessageCountTokensParamsSpeed.Fast, 1, "fast")]
    public void EnumMemberSerializationRoundtrip_Works(
        MessageCountTokensParamsSpeed rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MessageCountTokensParamsSpeed> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, MessageCountTokensParamsSpeed>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MessageCountTokensParamsSpeed>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, MessageCountTokensParamsSpeed>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class MessageCountTokensParamsSystemTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        MessageCountTokensParamsSystem value = "string";
        value.Validate();
    }

    [Fact]
    public void BetaTextBlockParamsValidationWorks()
    {
        MessageCountTokensParamsSystem value = new(
            [
                new BetaTextBlockParam()
                {
                    Text = "x",
                    CacheControl = new() { Ttl = Ttl.Ttl5m },
                    Citations =
                    [
                        new BetaCitationCharLocationParam()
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
        MessageCountTokensParamsSystem value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensParamsSystem>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaTextBlockParamsSerializationRoundtripWorks()
    {
        MessageCountTokensParamsSystem value = new(
            [
                new BetaTextBlockParam()
                {
                    Text = "x",
                    CacheControl = new() { Ttl = Ttl.Ttl5m },
                    Citations =
                    [
                        new BetaCitationCharLocationParam()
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
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensParamsSystem>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ToolTest : TestBase
{
    [Fact]
    public void BetaValidationWorks()
    {
        Tool value = new BetaTool()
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
            AllowedCallers = [BetaToolAllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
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
            Type = BetaToolType.Custom,
        };
        value.Validate();
    }

    [Fact]
    public void BetaToolBash20241022ValidationWorks()
    {
        Tool value = new BetaToolBash20241022()
        {
            AllowedCallers = [BetaToolBash20241022AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void BetaToolBash20250124ValidationWorks()
    {
        Tool value = new BetaToolBash20250124()
        {
            AllowedCallers = [BetaToolBash20250124AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void BetaCodeExecutionTool20250522ValidationWorks()
    {
        Tool value = new BetaCodeExecutionTool20250522()
        {
            AllowedCallers = [BetaCodeExecutionTool20250522AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void BetaCodeExecutionTool20250825ValidationWorks()
    {
        Tool value = new BetaCodeExecutionTool20250825()
        {
            AllowedCallers = [BetaCodeExecutionTool20250825AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void BetaCodeExecutionTool20260120ValidationWorks()
    {
        Tool value = new BetaCodeExecutionTool20260120()
        {
            AllowedCallers = [BetaCodeExecutionTool20260120AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void BetaCodeExecutionTool20260521ValidationWorks()
    {
        Tool value = new BetaCodeExecutionTool20260521()
        {
            AllowedCallers = [BetaCodeExecutionTool20260521AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void BetaBrowserToolset20260801ValidationWorks()
    {
        Tool value = new BetaBrowserToolset20260801()
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Configs = new()
            {
                CloseTab = new() { DeferLoading = true, Enabled = true },
                DoubleClick = new() { DeferLoading = true, Enabled = true },
                FileUpload = new() { DeferLoading = true, Enabled = true },
                Find = new() { DeferLoading = true, Enabled = true },
                FormInput = new() { DeferLoading = true, Enabled = true },
                GetPageText = new() { DeferLoading = true, Enabled = true },
                HoldKey = new() { DeferLoading = true, Enabled = true },
                Hover = new() { DeferLoading = true, Enabled = true },
                JavascriptExec = new() { DeferLoading = true, Enabled = true },
                Key = new() { DeferLoading = true, Enabled = true },
                LeftClick = new() { DeferLoading = true, Enabled = true },
                LeftClickDrag = new() { DeferLoading = true, Enabled = true },
                LeftMouseDown = new() { DeferLoading = true, Enabled = true },
                LeftMouseUp = new() { DeferLoading = true, Enabled = true },
                ListTabs = new() { DeferLoading = true, Enabled = true },
                MiddleClick = new() { DeferLoading = true, Enabled = true },
                MouseMove = new() { DeferLoading = true, Enabled = true },
                Navigate = new() { DeferLoading = true, Enabled = true },
                NewTab = new() { DeferLoading = true, Enabled = true },
                ReadConsole = new() { DeferLoading = true, Enabled = true },
                ReadNetwork = new() { DeferLoading = true, Enabled = true },
                ReadPage = new() { DeferLoading = true, Enabled = true },
                RightClick = new() { DeferLoading = true, Enabled = true },
                Screenshot = new() { DeferLoading = true, Enabled = true },
                Scroll = new() { DeferLoading = true, Enabled = true },
                ScrollTo = new() { DeferLoading = true, Enabled = true },
                SwitchTab = new() { DeferLoading = true, Enabled = true },
                TripleClick = new() { DeferLoading = true, Enabled = true },
                Type = new() { DeferLoading = true, Enabled = true },
                Wait = new() { DeferLoading = true, Enabled = true },
                Zoom = new() { DeferLoading = true, Enabled = true },
            },
        };
        value.Validate();
    }

    [Fact]
    public void BetaToolComputerUse20241022ValidationWorks()
    {
        Tool value = new BetaToolComputerUse20241022()
        {
            DisplayHeightPx = 1,
            DisplayWidthPx = 1,
            AllowedCallers = [BetaToolComputerUse20241022AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            DisplayNumber = 0,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void BetaMemoryTool20250818ValidationWorks()
    {
        Tool value = new BetaMemoryTool20250818()
        {
            AllowedCallers = [BetaMemoryTool20250818AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void BetaToolComputerUse20250124ValidationWorks()
    {
        Tool value = new BetaToolComputerUse20250124()
        {
            DisplayHeightPx = 1,
            DisplayWidthPx = 1,
            AllowedCallers = [BetaToolComputerUse20250124AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            DisplayNumber = 0,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void BetaToolTextEditor20241022ValidationWorks()
    {
        Tool value = new BetaToolTextEditor20241022()
        {
            AllowedCallers = [BetaToolTextEditor20241022AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void BetaToolComputerUse20251124ValidationWorks()
    {
        Tool value = new BetaToolComputerUse20251124()
        {
            DisplayHeightPx = 1,
            DisplayWidthPx = 1,
            AllowedCallers = [BetaToolComputerUse20251124AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            DisplayNumber = 0,
            EnableZoom = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void BetaComputerToolset20260801ValidationWorks()
    {
        Tool value = new BetaComputerToolset20260801()
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Configs = new()
            {
                CursorPosition = new() { DeferLoading = true, Enabled = true },
                DoubleClick = new() { DeferLoading = true, Enabled = true },
                HoldKey = new() { DeferLoading = true, Enabled = true },
                Key = new() { DeferLoading = true, Enabled = true },
                LeftClick = new() { DeferLoading = true, Enabled = true },
                LeftClickDrag = new() { DeferLoading = true, Enabled = true },
                LeftMouseDown = new() { DeferLoading = true, Enabled = true },
                LeftMouseUp = new() { DeferLoading = true, Enabled = true },
                MiddleClick = new() { DeferLoading = true, Enabled = true },
                MouseMove = new() { DeferLoading = true, Enabled = true },
                RightClick = new() { DeferLoading = true, Enabled = true },
                Screenshot = new() { DeferLoading = true, Enabled = true },
                Scroll = new() { DeferLoading = true, Enabled = true },
                TripleClick = new() { DeferLoading = true, Enabled = true },
                Type = new() { DeferLoading = true, Enabled = true },
                Wait = new() { DeferLoading = true, Enabled = true },
                Zoom = new() { DeferLoading = true, Enabled = true },
            },
        };
        value.Validate();
    }

    [Fact]
    public void BetaToolTextEditor20250124ValidationWorks()
    {
        Tool value = new BetaToolTextEditor20250124()
        {
            AllowedCallers = [BetaToolTextEditor20250124AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void BetaToolTextEditor20250429ValidationWorks()
    {
        Tool value = new BetaToolTextEditor20250429()
        {
            AllowedCallers = [BetaToolTextEditor20250429AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void BetaToolTextEditor20250728ValidationWorks()
    {
        Tool value = new BetaToolTextEditor20250728()
        {
            AllowedCallers = [BetaToolTextEditor20250728AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            MaxCharacters = 1,
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void BetaWebSearchTool20250305ValidationWorks()
    {
        Tool value = new BetaWebSearchTool20250305()
        {
            AllowedCallers = [BetaWebSearchTool20250305AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            MaxUses = 1,
            Strict = true,
            UserLocation = new()
            {
                City = "New York",
                Country = "US",
                Region = "California",
                Timezone = "America/New_York",
            },
        };
        value.Validate();
    }

    [Fact]
    public void BetaWebFetchTool20250910ValidationWorks()
    {
        Tool value = new BetaWebFetchTool20250910()
        {
            AllowedCallers = [BetaWebFetchTool20250910AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            DeferLoading = true,
            MaxContentTokens = 1,
            MaxUses = 1,
            Strict = true,
            UrlSources = new()
            {
                ClientToolResults = new BetaWebFetchUrlSourceAll(),
                ServerToolResults = new BetaWebFetchUrlSourceAll(),
                UserInput = new BetaWebFetchUrlSourceAll(),
            },
        };
        value.Validate();
    }

    [Fact]
    public void BetaWebSearchTool20260209ValidationWorks()
    {
        Tool value = new BetaWebSearchTool20260209()
        {
            AllowedCallers = [BetaWebSearchTool20260209AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            MaxUses = 1,
            Strict = true,
            UserLocation = new()
            {
                City = "New York",
                Country = "US",
                Region = "California",
                Timezone = "America/New_York",
            },
        };
        value.Validate();
    }

    [Fact]
    public void BetaWebFetchTool20260209ValidationWorks()
    {
        Tool value = new BetaWebFetchTool20260209()
        {
            AllowedCallers = [BetaWebFetchTool20260209AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            DeferLoading = true,
            MaxContentTokens = 1,
            MaxUses = 1,
            Strict = true,
            UrlSources = new()
            {
                ClientToolResults = new BetaWebFetchUrlSourceAll(),
                ServerToolResults = new BetaWebFetchUrlSourceAll(),
                UserInput = new BetaWebFetchUrlSourceAll(),
            },
        };
        value.Validate();
    }

    [Fact]
    public void BetaWebFetchTool20260309ValidationWorks()
    {
        Tool value = new BetaWebFetchTool20260309()
        {
            AllowedCallers = [BetaWebFetchTool20260309AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            DeferLoading = true,
            MaxContentTokens = 1,
            MaxUses = 1,
            Strict = true,
            UrlSources = new()
            {
                ClientToolResults = new BetaWebFetchUrlSourceAll(),
                ServerToolResults = new BetaWebFetchUrlSourceAll(),
                UserInput = new BetaWebFetchUrlSourceAll(),
            },
            UseCache = true,
        };
        value.Validate();
    }

    [Fact]
    public void BetaWebSearchTool20260318ValidationWorks()
    {
        Tool value = new BetaWebSearchTool20260318()
        {
            AllowedCallers = [BetaWebSearchTool20260318AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            MaxUses = 1,
            ResponseInclusion = BetaWebSearchTool20260318ResponseInclusion.Full,
            Strict = true,
            UserLocation = new()
            {
                City = "New York",
                Country = "US",
                Region = "California",
                Timezone = "America/New_York",
            },
        };
        value.Validate();
    }

    [Fact]
    public void BetaWebFetchTool20260318ValidationWorks()
    {
        Tool value = new BetaWebFetchTool20260318()
        {
            AllowedCallers = [BetaWebFetchTool20260318AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            DeferLoading = true,
            MaxContentTokens = 1,
            MaxUses = 1,
            ResponseInclusion = ResponseInclusion.Full,
            Strict = true,
            UrlSources = new()
            {
                ClientToolResults = new BetaWebFetchUrlSourceAll(),
                ServerToolResults = new BetaWebFetchUrlSourceAll(),
                UserInput = new BetaWebFetchUrlSourceAll(),
            },
            UseCache = true,
        };
        value.Validate();
    }

    [Fact]
    public void BetaAdvisorTool20260301ValidationWorks()
    {
        Tool value = new BetaAdvisorTool20260301()
        {
            Model = Messages::Model.ClaudeOpus5_6,
            AllowedCallers = [AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Caching = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            MaxTokens = 1024,
            MaxUses = 1,
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void BetaToolSearchToolBm25_20251119ValidationWorks()
    {
        Tool value = new BetaToolSearchToolBm25_20251119()
        {
            Type = BetaToolSearchToolBm25_20251119Type.ToolSearchToolBm25_20251119,
            AllowedCallers = [BetaToolSearchToolBm25_20251119AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void BetaToolSearchToolRegex20251119ValidationWorks()
    {
        Tool value = new BetaToolSearchToolRegex20251119()
        {
            Type = BetaToolSearchToolRegex20251119Type.ToolSearchToolRegex20251119,
            AllowedCallers = [BetaToolSearchToolRegex20251119AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void BetaMcpToolsetValidationWorks()
    {
        Tool value = new BetaMcpToolset()
        {
            McpServerName = "x",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Configs = new Dictionary<string, BetaMcpToolConfig>()
            {
                {
                    "foo",
                    new() { DeferLoading = true, Enabled = true }
                },
            },
            DefaultConfig = new() { DeferLoading = true, Enabled = true },
            Tools =
            [
                new()
                {
                    InputSchema = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Name = "x",
                    Description = "description",
                },
            ],
        };
        value.Validate();
    }

    [Fact]
    public void BetaWaitTool20261101ValidationWorks()
    {
        Tool value = new BetaWaitTool20261101()
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            MaxWaitSeconds = 1,
        };
        value.Validate();
    }

    [Fact]
    public void BetaSerializationRoundtripWorks()
    {
        Tool value = new BetaTool()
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
            AllowedCallers = [BetaToolAllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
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
            Type = BetaToolType.Custom,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaToolBash20241022SerializationRoundtripWorks()
    {
        Tool value = new BetaToolBash20241022()
        {
            AllowedCallers = [BetaToolBash20241022AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaToolBash20250124SerializationRoundtripWorks()
    {
        Tool value = new BetaToolBash20250124()
        {
            AllowedCallers = [BetaToolBash20250124AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCodeExecutionTool20250522SerializationRoundtripWorks()
    {
        Tool value = new BetaCodeExecutionTool20250522()
        {
            AllowedCallers = [BetaCodeExecutionTool20250522AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCodeExecutionTool20250825SerializationRoundtripWorks()
    {
        Tool value = new BetaCodeExecutionTool20250825()
        {
            AllowedCallers = [BetaCodeExecutionTool20250825AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCodeExecutionTool20260120SerializationRoundtripWorks()
    {
        Tool value = new BetaCodeExecutionTool20260120()
        {
            AllowedCallers = [BetaCodeExecutionTool20260120AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCodeExecutionTool20260521SerializationRoundtripWorks()
    {
        Tool value = new BetaCodeExecutionTool20260521()
        {
            AllowedCallers = [BetaCodeExecutionTool20260521AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaBrowserToolset20260801SerializationRoundtripWorks()
    {
        Tool value = new BetaBrowserToolset20260801()
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Configs = new()
            {
                CloseTab = new() { DeferLoading = true, Enabled = true },
                DoubleClick = new() { DeferLoading = true, Enabled = true },
                FileUpload = new() { DeferLoading = true, Enabled = true },
                Find = new() { DeferLoading = true, Enabled = true },
                FormInput = new() { DeferLoading = true, Enabled = true },
                GetPageText = new() { DeferLoading = true, Enabled = true },
                HoldKey = new() { DeferLoading = true, Enabled = true },
                Hover = new() { DeferLoading = true, Enabled = true },
                JavascriptExec = new() { DeferLoading = true, Enabled = true },
                Key = new() { DeferLoading = true, Enabled = true },
                LeftClick = new() { DeferLoading = true, Enabled = true },
                LeftClickDrag = new() { DeferLoading = true, Enabled = true },
                LeftMouseDown = new() { DeferLoading = true, Enabled = true },
                LeftMouseUp = new() { DeferLoading = true, Enabled = true },
                ListTabs = new() { DeferLoading = true, Enabled = true },
                MiddleClick = new() { DeferLoading = true, Enabled = true },
                MouseMove = new() { DeferLoading = true, Enabled = true },
                Navigate = new() { DeferLoading = true, Enabled = true },
                NewTab = new() { DeferLoading = true, Enabled = true },
                ReadConsole = new() { DeferLoading = true, Enabled = true },
                ReadNetwork = new() { DeferLoading = true, Enabled = true },
                ReadPage = new() { DeferLoading = true, Enabled = true },
                RightClick = new() { DeferLoading = true, Enabled = true },
                Screenshot = new() { DeferLoading = true, Enabled = true },
                Scroll = new() { DeferLoading = true, Enabled = true },
                ScrollTo = new() { DeferLoading = true, Enabled = true },
                SwitchTab = new() { DeferLoading = true, Enabled = true },
                TripleClick = new() { DeferLoading = true, Enabled = true },
                Type = new() { DeferLoading = true, Enabled = true },
                Wait = new() { DeferLoading = true, Enabled = true },
                Zoom = new() { DeferLoading = true, Enabled = true },
            },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaToolComputerUse20241022SerializationRoundtripWorks()
    {
        Tool value = new BetaToolComputerUse20241022()
        {
            DisplayHeightPx = 1,
            DisplayWidthPx = 1,
            AllowedCallers = [BetaToolComputerUse20241022AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            DisplayNumber = 0,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaMemoryTool20250818SerializationRoundtripWorks()
    {
        Tool value = new BetaMemoryTool20250818()
        {
            AllowedCallers = [BetaMemoryTool20250818AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaToolComputerUse20250124SerializationRoundtripWorks()
    {
        Tool value = new BetaToolComputerUse20250124()
        {
            DisplayHeightPx = 1,
            DisplayWidthPx = 1,
            AllowedCallers = [BetaToolComputerUse20250124AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            DisplayNumber = 0,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaToolTextEditor20241022SerializationRoundtripWorks()
    {
        Tool value = new BetaToolTextEditor20241022()
        {
            AllowedCallers = [BetaToolTextEditor20241022AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaToolComputerUse20251124SerializationRoundtripWorks()
    {
        Tool value = new BetaToolComputerUse20251124()
        {
            DisplayHeightPx = 1,
            DisplayWidthPx = 1,
            AllowedCallers = [BetaToolComputerUse20251124AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            DisplayNumber = 0,
            EnableZoom = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaComputerToolset20260801SerializationRoundtripWorks()
    {
        Tool value = new BetaComputerToolset20260801()
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Configs = new()
            {
                CursorPosition = new() { DeferLoading = true, Enabled = true },
                DoubleClick = new() { DeferLoading = true, Enabled = true },
                HoldKey = new() { DeferLoading = true, Enabled = true },
                Key = new() { DeferLoading = true, Enabled = true },
                LeftClick = new() { DeferLoading = true, Enabled = true },
                LeftClickDrag = new() { DeferLoading = true, Enabled = true },
                LeftMouseDown = new() { DeferLoading = true, Enabled = true },
                LeftMouseUp = new() { DeferLoading = true, Enabled = true },
                MiddleClick = new() { DeferLoading = true, Enabled = true },
                MouseMove = new() { DeferLoading = true, Enabled = true },
                RightClick = new() { DeferLoading = true, Enabled = true },
                Screenshot = new() { DeferLoading = true, Enabled = true },
                Scroll = new() { DeferLoading = true, Enabled = true },
                TripleClick = new() { DeferLoading = true, Enabled = true },
                Type = new() { DeferLoading = true, Enabled = true },
                Wait = new() { DeferLoading = true, Enabled = true },
                Zoom = new() { DeferLoading = true, Enabled = true },
            },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaToolTextEditor20250124SerializationRoundtripWorks()
    {
        Tool value = new BetaToolTextEditor20250124()
        {
            AllowedCallers = [BetaToolTextEditor20250124AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaToolTextEditor20250429SerializationRoundtripWorks()
    {
        Tool value = new BetaToolTextEditor20250429()
        {
            AllowedCallers = [BetaToolTextEditor20250429AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaToolTextEditor20250728SerializationRoundtripWorks()
    {
        Tool value = new BetaToolTextEditor20250728()
        {
            AllowedCallers = [BetaToolTextEditor20250728AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            MaxCharacters = 1,
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaWebSearchTool20250305SerializationRoundtripWorks()
    {
        Tool value = new BetaWebSearchTool20250305()
        {
            AllowedCallers = [BetaWebSearchTool20250305AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            MaxUses = 1,
            Strict = true,
            UserLocation = new()
            {
                City = "New York",
                Country = "US",
                Region = "California",
                Timezone = "America/New_York",
            },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaWebFetchTool20250910SerializationRoundtripWorks()
    {
        Tool value = new BetaWebFetchTool20250910()
        {
            AllowedCallers = [BetaWebFetchTool20250910AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            DeferLoading = true,
            MaxContentTokens = 1,
            MaxUses = 1,
            Strict = true,
            UrlSources = new()
            {
                ClientToolResults = new BetaWebFetchUrlSourceAll(),
                ServerToolResults = new BetaWebFetchUrlSourceAll(),
                UserInput = new BetaWebFetchUrlSourceAll(),
            },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaWebSearchTool20260209SerializationRoundtripWorks()
    {
        Tool value = new BetaWebSearchTool20260209()
        {
            AllowedCallers = [BetaWebSearchTool20260209AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            MaxUses = 1,
            Strict = true,
            UserLocation = new()
            {
                City = "New York",
                Country = "US",
                Region = "California",
                Timezone = "America/New_York",
            },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaWebFetchTool20260209SerializationRoundtripWorks()
    {
        Tool value = new BetaWebFetchTool20260209()
        {
            AllowedCallers = [BetaWebFetchTool20260209AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            DeferLoading = true,
            MaxContentTokens = 1,
            MaxUses = 1,
            Strict = true,
            UrlSources = new()
            {
                ClientToolResults = new BetaWebFetchUrlSourceAll(),
                ServerToolResults = new BetaWebFetchUrlSourceAll(),
                UserInput = new BetaWebFetchUrlSourceAll(),
            },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaWebFetchTool20260309SerializationRoundtripWorks()
    {
        Tool value = new BetaWebFetchTool20260309()
        {
            AllowedCallers = [BetaWebFetchTool20260309AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            DeferLoading = true,
            MaxContentTokens = 1,
            MaxUses = 1,
            Strict = true,
            UrlSources = new()
            {
                ClientToolResults = new BetaWebFetchUrlSourceAll(),
                ServerToolResults = new BetaWebFetchUrlSourceAll(),
                UserInput = new BetaWebFetchUrlSourceAll(),
            },
            UseCache = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaWebSearchTool20260318SerializationRoundtripWorks()
    {
        Tool value = new BetaWebSearchTool20260318()
        {
            AllowedCallers = [BetaWebSearchTool20260318AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            MaxUses = 1,
            ResponseInclusion = BetaWebSearchTool20260318ResponseInclusion.Full,
            Strict = true,
            UserLocation = new()
            {
                City = "New York",
                Country = "US",
                Region = "California",
                Timezone = "America/New_York",
            },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaWebFetchTool20260318SerializationRoundtripWorks()
    {
        Tool value = new BetaWebFetchTool20260318()
        {
            AllowedCallers = [BetaWebFetchTool20260318AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            DeferLoading = true,
            MaxContentTokens = 1,
            MaxUses = 1,
            ResponseInclusion = ResponseInclusion.Full,
            Strict = true,
            UrlSources = new()
            {
                ClientToolResults = new BetaWebFetchUrlSourceAll(),
                ServerToolResults = new BetaWebFetchUrlSourceAll(),
                UserInput = new BetaWebFetchUrlSourceAll(),
            },
            UseCache = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaAdvisorTool20260301SerializationRoundtripWorks()
    {
        Tool value = new BetaAdvisorTool20260301()
        {
            Model = Messages::Model.ClaudeOpus5_6,
            AllowedCallers = [AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Caching = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            MaxTokens = 1024,
            MaxUses = 1,
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaToolSearchToolBm25_20251119SerializationRoundtripWorks()
    {
        Tool value = new BetaToolSearchToolBm25_20251119()
        {
            Type = BetaToolSearchToolBm25_20251119Type.ToolSearchToolBm25_20251119,
            AllowedCallers = [BetaToolSearchToolBm25_20251119AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaToolSearchToolRegex20251119SerializationRoundtripWorks()
    {
        Tool value = new BetaToolSearchToolRegex20251119()
        {
            Type = BetaToolSearchToolRegex20251119Type.ToolSearchToolRegex20251119,
            AllowedCallers = [BetaToolSearchToolRegex20251119AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaMcpToolsetSerializationRoundtripWorks()
    {
        Tool value = new BetaMcpToolset()
        {
            McpServerName = "x",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Configs = new Dictionary<string, BetaMcpToolConfig>()
            {
                {
                    "foo",
                    new() { DeferLoading = true, Enabled = true }
                },
            },
            DefaultConfig = new() { DeferLoading = true, Enabled = true },
            Tools =
            [
                new()
                {
                    InputSchema = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Name = "x",
                    Description = "description",
                },
            ],
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaWaitTool20261101SerializationRoundtripWorks()
    {
        Tool value = new BetaWaitTool20261101()
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            MaxWaitSeconds = 1,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tool>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        Tool value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "cache_control": {
                    "type": "ephemeral",
                    "ttl": "5m"
                  },
                  "defer_loading": true,
                  "strict": true,
                  "display_height_px": 1,
                  "display_width_px": 1,
                  "display_number": 0,
                  "allowed_domains": [
                    "string"
                  ],
                  "blocked_domains": [
                    "string"
                  ],
                  "max_uses": 1,
                  "user_location": {
                    "type": "approximate",
                    "city": "New York",
                    "country": "US",
                    "region": "California",
                    "timezone": "America/New_York"
                  },
                  "citations": {
                    "enabled": true
                  },
                  "max_content_tokens": 1,
                  "url_sources": {
                    "client_tool_results": {
                      "type": "all"
                    },
                    "server_tool_results": {
                      "type": "all"
                    },
                    "user_input": {
                      "type": "all"
                    }
                  },
                  "use_cache": true
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        BetaCacheControlEphemeral expectedCacheControl = new() { Ttl = Ttl.Ttl5m };
        bool expectedDeferLoading = true;
        bool expectedStrict = true;
        long expectedDisplayHeightPx = 1;
        long expectedDisplayWidthPx = 1;
        long expectedDisplayNumber = 0;
        List<string> expectedAllowedDomains = ["string"];
        List<string> expectedBlockedDomains = ["string"];
        long expectedMaxUses = 1;
        BetaUserLocation expectedUserLocation = new()
        {
            City = "New York",
            Country = "US",
            Region = "California",
            Timezone = "America/New_York",
        };
        BetaCitationsConfigParam expectedCitations = new() { Enabled = true };
        long expectedMaxContentTokens = 1;
        BetaWebFetchUrlSources expectedUrlSources = new()
        {
            ClientToolResults = new BetaWebFetchUrlSourceAll(),
            ServerToolResults = new BetaWebFetchUrlSourceAll(),
            UserInput = new BetaWebFetchUrlSourceAll(),
        };
        bool expectedUseCache = true;

        Assert.Equal(expectedCacheControl, value.CacheControl);
        Assert.Equal(expectedDeferLoading, value.DeferLoading);
        Assert.Equal(expectedStrict, value.Strict);
        Assert.Equal(expectedDisplayHeightPx, value.DisplayHeightPx);
        Assert.Equal(expectedDisplayWidthPx, value.DisplayWidthPx);
        Assert.Equal(expectedDisplayNumber, value.DisplayNumber);
        Assert.NotNull(value.AllowedDomains);
        Assert.Equal(expectedAllowedDomains.Count, value.AllowedDomains.Count);
        for (int i = 0; i < expectedAllowedDomains.Count; i++)
        {
            Assert.Equal(expectedAllowedDomains[i], value.AllowedDomains[i]);
        }
        Assert.NotNull(value.BlockedDomains);
        Assert.Equal(expectedBlockedDomains.Count, value.BlockedDomains.Count);
        for (int i = 0; i < expectedBlockedDomains.Count; i++)
        {
            Assert.Equal(expectedBlockedDomains[i], value.BlockedDomains[i]);
        }
        Assert.Equal(expectedMaxUses, value.MaxUses);
        Assert.Equal(expectedUserLocation, value.UserLocation);
        Assert.Equal(expectedCitations, value.Citations);
        Assert.Equal(expectedMaxContentTokens, value.MaxContentTokens);
        Assert.Equal(expectedUrlSources, value.UrlSources);
        Assert.Equal(expectedUseCache, value.UseCache);

        Tool emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Null(emptyValue.CacheControl);
        Assert.Null(emptyValue.DeferLoading);
        Assert.Null(emptyValue.Strict);
        Assert.Null(emptyValue.DisplayHeightPx);
        Assert.Null(emptyValue.DisplayWidthPx);
        Assert.Null(emptyValue.DisplayNumber);
        Assert.Null(emptyValue.AllowedDomains);
        Assert.Null(emptyValue.BlockedDomains);
        Assert.Null(emptyValue.MaxUses);
        Assert.Null(emptyValue.UserLocation);
        Assert.Null(emptyValue.Citations);
        Assert.Null(emptyValue.MaxContentTokens);
        Assert.Null(emptyValue.UrlSources);
        Assert.Null(emptyValue.UseCache);

        Tool mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "cache_control": [
                    "invalid"
                  ],
                  "defer_loading": [
                    "invalid"
                  ],
                  "strict": [
                    "invalid"
                  ],
                  "display_height_px": [
                    "invalid"
                  ],
                  "display_width_px": [
                    "invalid"
                  ],
                  "display_number": [
                    "invalid"
                  ],
                  "max_uses": [
                    "invalid"
                  ],
                  "user_location": [
                    "invalid"
                  ],
                  "citations": [
                    "invalid"
                  ],
                  "max_content_tokens": [
                    "invalid"
                  ],
                  "url_sources": [
                    "invalid"
                  ],
                  "use_cache": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Null(mismatchedValue.CacheControl);
        Assert.Null(mismatchedValue.DeferLoading);
        Assert.Null(mismatchedValue.Strict);
        Assert.Null(mismatchedValue.DisplayHeightPx);
        Assert.Null(mismatchedValue.DisplayWidthPx);
        Assert.Null(mismatchedValue.DisplayNumber);
        Assert.Null(mismatchedValue.MaxUses);
        Assert.Null(mismatchedValue.UserLocation);
        Assert.Null(mismatchedValue.Citations);
        Assert.Null(mismatchedValue.MaxContentTokens);
        Assert.Null(mismatchedValue.UrlSources);
        Assert.Null(mismatchedValue.UseCache);
    }
}
