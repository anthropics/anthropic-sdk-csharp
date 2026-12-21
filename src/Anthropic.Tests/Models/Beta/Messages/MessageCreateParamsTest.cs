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

public class MessageCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new MessageCreateParams
        {
            MaxTokens = 1024,
            Messages = [new BetaUserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = BetaBillTo.Self },
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            Container = new BetaContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = BetaSkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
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
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            FallbackCreditToken = "x",
            Fallbacks = new Default(),
            InferenceGeo = "inference_geo",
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
            Metadata = new() { UserID = "13803d75-b4b5-4c3e-b2a2-6f21399b021b" },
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
            ServerTimeoutMinutes = 15,
            ServiceTier = ServiceTier.Auto,
            Speed = Speed.Standard,
            StopSequences = ["string"],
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
            Thread = new BetaThreadCreateParams(),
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

        long expectedMaxTokens = 1024;
        List<BetaMessageParam> expectedMessages = [new BetaUserMessageParam("Hello, world")];
        ApiEnum<string, Messages::Model> expectedModel = Messages::Model.ClaudeOpus5_5;
        BetaBillingPolicy expectedBillingPolicy = new() { BillTo = BetaBillTo.Self };
        BetaCacheControlEphemeral expectedCacheControl = new() { Ttl = Ttl.Ttl5m };
        BetaCompactionConfig expectedCompaction = new() { Instructions = "instructions" };
        Container expectedContainer = new BetaContainerParams()
        {
            ID = "id",
            Skills =
            [
                new()
                {
                    SkillID = "pdf",
                    Type = BetaSkillParamsType.Anthropic,
                    Version = "latest",
                },
            ],
        };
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
        BetaDiagnosticsParam expectedDiagnostics = new()
        {
            PreviousMessageID = "previous_message_id",
        };
        FallbackCreditToken expectedFallbackCreditToken = "x";
        BetaFallbacksParam expectedFallbacks = new Default();
        string expectedInferenceGeo = "inference_geo";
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
        BetaMetadata expectedMetadata = new() { UserID = "13803d75-b4b5-4c3e-b2a2-6f21399b021b" };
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
        long expectedServerTimeoutMinutes = 15;
        ApiEnum<string, ServiceTier> expectedServiceTier = ServiceTier.Auto;
        ApiEnum<string, Speed> expectedSpeed = Speed.Standard;
        List<string> expectedStopSequences = ["string"];
        MessageCreateParamsSystem expectedSystem = new(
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
        BetaMessageThreadParam expectedThread = new BetaThreadCreateParams();
        BetaToolChoice expectedToolChoice = new BetaToolChoiceAuto()
        {
            DisableParallelToolUse = true,
        };
        List<BetaToolUnion> expectedTools =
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

        Assert.Equal(expectedMaxTokens, parameters.MaxTokens);
        Assert.Equal(expectedMessages.Count, parameters.Messages.Count);
        for (int i = 0; i < expectedMessages.Count; i++)
        {
            Assert.Equal(expectedMessages[i], parameters.Messages[i]);
        }
        Assert.Equal(expectedModel, parameters.Model);
        Assert.Equal(expectedBillingPolicy, parameters.BillingPolicy);
        Assert.Equal(expectedCacheControl, parameters.CacheControl);
        Assert.Equal(expectedCompaction, parameters.Compaction);
        Assert.Equal(expectedContainer, parameters.Container);
        Assert.Equal(expectedContextManagement, parameters.ContextManagement);
        Assert.Equal(expectedDiagnostics, parameters.Diagnostics);
        Assert.Equal(expectedFallbackCreditToken, parameters.FallbackCreditToken);
        Assert.Equal(expectedFallbacks, parameters.Fallbacks);
        Assert.Equal(expectedInferenceGeo, parameters.InferenceGeo);
        Assert.NotNull(parameters.McpServers);
        Assert.Equal(expectedMcpServers.Count, parameters.McpServers.Count);
        for (int i = 0; i < expectedMcpServers.Count; i++)
        {
            Assert.Equal(expectedMcpServers[i], parameters.McpServers[i]);
        }
        Assert.Equal(expectedMetadata, parameters.Metadata);
        Assert.Equal(expectedOutputConfig, parameters.OutputConfig);
        Assert.Equal(expectedOutputFormat, parameters.OutputFormat);
        Assert.Equal(expectedResumption, parameters.Resumption);
        Assert.Equal(expectedServerTimeoutMinutes, parameters.ServerTimeoutMinutes);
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
        Assert.Equal(expectedThread, parameters.Thread);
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
        var parameters = new MessageCreateParams
        {
            MaxTokens = 1024,
            Messages = [new BetaUserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = BetaBillTo.Self },
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            Container = new BetaContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = BetaSkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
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
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            FallbackCreditToken = "x",
            Fallbacks = new Default(),
            InferenceGeo = "inference_geo",
            OutputFormat = new()
            {
                Schema = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            },
            Resumption = new BetaResumptionEnabled() { Token = "token" },
            ServerTimeoutMinutes = 15,
            Speed = Speed.Standard,
            Thread = new BetaThreadCreateParams(),
        };

        Assert.Null(parameters.McpServers);
        Assert.False(parameters.RawBodyData.ContainsKey("mcp_servers"));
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
        var parameters = new MessageCreateParams
        {
            MaxTokens = 1024,
            Messages = [new BetaUserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = BetaBillTo.Self },
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            Container = new BetaContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = BetaSkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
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
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            FallbackCreditToken = "x",
            Fallbacks = new Default(),
            InferenceGeo = "inference_geo",
            OutputFormat = new()
            {
                Schema = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            },
            Resumption = new BetaResumptionEnabled() { Token = "token" },
            ServerTimeoutMinutes = 15,
            Speed = Speed.Standard,
            Thread = new BetaThreadCreateParams(),

            // Null should be interpreted as omitted for these properties
            McpServers = null,
            Metadata = null,
            OutputConfig = null,
            ServiceTier = null,
            StopSequences = null,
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
        var parameters = new MessageCreateParams
        {
            MaxTokens = 1024,
            Messages = [new BetaUserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = BetaBillTo.Self },
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            Container = new BetaContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = BetaSkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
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
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            FallbackCreditToken = "x",
            Fallbacks = new Default(),
            InferenceGeo = "inference_geo",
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
            Metadata = new() { UserID = "13803d75-b4b5-4c3e-b2a2-6f21399b021b" },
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
            ServerTimeoutMinutes = 15,
            ServiceTier = ServiceTier.Auto,
            Speed = Speed.Standard,
            StopSequences = ["string"],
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
            Thread = new BetaThreadCreateParams(),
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
            Metadata = null,
            OutputConfig = null,
            ServiceTier = null,
            StopSequences = null,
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
        var parameters = new MessageCreateParams
        {
            MaxTokens = 1024,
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
            Metadata = new() { UserID = "13803d75-b4b5-4c3e-b2a2-6f21399b021b" },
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
            ServiceTier = ServiceTier.Auto,
            StopSequences = ["string"],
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
        Assert.Null(parameters.Container);
        Assert.False(parameters.RawBodyData.ContainsKey("container"));
        Assert.Null(parameters.ContextManagement);
        Assert.False(parameters.RawBodyData.ContainsKey("context_management"));
        Assert.Null(parameters.Diagnostics);
        Assert.False(parameters.RawBodyData.ContainsKey("diagnostics"));
        Assert.Null(parameters.FallbackCreditToken);
        Assert.False(parameters.RawBodyData.ContainsKey("fallback_credit_token"));
        Assert.Null(parameters.Fallbacks);
        Assert.False(parameters.RawBodyData.ContainsKey("fallbacks"));
        Assert.Null(parameters.InferenceGeo);
        Assert.False(parameters.RawBodyData.ContainsKey("inference_geo"));
        Assert.Null(parameters.OutputFormat);
        Assert.False(parameters.RawBodyData.ContainsKey("output_format"));
        Assert.Null(parameters.Resumption);
        Assert.False(parameters.RawBodyData.ContainsKey("resumption"));
        Assert.Null(parameters.ServerTimeoutMinutes);
        Assert.False(parameters.RawBodyData.ContainsKey("server_timeout_minutes"));
        Assert.Null(parameters.Speed);
        Assert.False(parameters.RawBodyData.ContainsKey("speed"));
        Assert.Null(parameters.Thread);
        Assert.False(parameters.RawBodyData.ContainsKey("thread"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new MessageCreateParams
        {
            MaxTokens = 1024,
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
            Metadata = new() { UserID = "13803d75-b4b5-4c3e-b2a2-6f21399b021b" },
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
            ServiceTier = ServiceTier.Auto,
            StopSequences = ["string"],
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
            Container = null,
            ContextManagement = null,
            Diagnostics = null,
            FallbackCreditToken = null,
            Fallbacks = null,
            InferenceGeo = null,
            OutputFormat = null,
            Resumption = null,
            ServerTimeoutMinutes = null,
            Speed = null,
            Thread = null,
        };

        Assert.Null(parameters.BillingPolicy);
        Assert.True(parameters.RawBodyData.ContainsKey("billing_policy"));
        Assert.Null(parameters.CacheControl);
        Assert.True(parameters.RawBodyData.ContainsKey("cache_control"));
        Assert.Null(parameters.Compaction);
        Assert.True(parameters.RawBodyData.ContainsKey("compaction"));
        Assert.Null(parameters.Container);
        Assert.True(parameters.RawBodyData.ContainsKey("container"));
        Assert.Null(parameters.ContextManagement);
        Assert.True(parameters.RawBodyData.ContainsKey("context_management"));
        Assert.Null(parameters.Diagnostics);
        Assert.True(parameters.RawBodyData.ContainsKey("diagnostics"));
        Assert.Null(parameters.FallbackCreditToken);
        Assert.True(parameters.RawBodyData.ContainsKey("fallback_credit_token"));
        Assert.Null(parameters.Fallbacks);
        Assert.True(parameters.RawBodyData.ContainsKey("fallbacks"));
        Assert.Null(parameters.InferenceGeo);
        Assert.True(parameters.RawBodyData.ContainsKey("inference_geo"));
        Assert.Null(parameters.OutputFormat);
        Assert.True(parameters.RawBodyData.ContainsKey("output_format"));
        Assert.Null(parameters.Resumption);
        Assert.True(parameters.RawBodyData.ContainsKey("resumption"));
        Assert.Null(parameters.ServerTimeoutMinutes);
        Assert.True(parameters.RawBodyData.ContainsKey("server_timeout_minutes"));
        Assert.Null(parameters.Speed);
        Assert.True(parameters.RawBodyData.ContainsKey("speed"));
        Assert.Null(parameters.Thread);
        Assert.True(parameters.RawBodyData.ContainsKey("thread"));
    }

    [Fact]
    public void Url_Works()
    {
        MessageCreateParams parameters = new()
        {
            MaxTokens = 1024,
            Messages = [new BetaUserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(TestBase.UrisEqual(new Uri("https://api.anthropic.com/v1/messages"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        MessageCreateParams parameters = new()
        {
            MaxTokens = 1024,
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
        var parameters = new MessageCreateParams
        {
            MaxTokens = 1024,
            Messages = [new BetaUserMessageParam("Hello, world")],
            Model = Messages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = BetaBillTo.Self },
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            Container = new BetaContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = BetaSkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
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
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            FallbackCreditToken = "x",
            Fallbacks = new Default(),
            InferenceGeo = "inference_geo",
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
            Metadata = new() { UserID = "13803d75-b4b5-4c3e-b2a2-6f21399b021b" },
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
            ServerTimeoutMinutes = 15,
            ServiceTier = ServiceTier.Auto,
            Speed = Speed.Standard,
            StopSequences = ["string"],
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
            Thread = new BetaThreadCreateParams(),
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

        MessageCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class ContainerTest : TestBase
{
    [Fact]
    public void BetaContainerParamsValidationWorks()
    {
        Container value = new BetaContainerParams()
        {
            ID = "id",
            Skills =
            [
                new()
                {
                    SkillID = "pdf",
                    Type = BetaSkillParamsType.Anthropic,
                    Version = "latest",
                },
            ],
        };
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Container value = "string";
        value.Validate();
    }

    [Fact]
    public void BetaContainerParamsSerializationRoundtripWorks()
    {
        Container value = new BetaContainerParams()
        {
            ID = "id",
            Skills =
            [
                new()
                {
                    SkillID = "pdf",
                    Type = BetaSkillParamsType.Anthropic,
                    Version = "latest",
                },
            ],
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Container>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Container value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Container>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class FallbackCreditTokenTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        FallbackCreditToken value = "x";
        value.Validate();
    }

    [Fact]
    public void BetaFallbackCreditTokenParamValidationWorks()
    {
        FallbackCreditToken value = new BetaFallbackCreditTokenParam()
        {
            Token = "x",
            Mode = Mode.Strict,
        };
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        FallbackCreditToken value = "x";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<FallbackCreditToken>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaFallbackCreditTokenParamSerializationRoundtripWorks()
    {
        FallbackCreditToken value = new BetaFallbackCreditTokenParam()
        {
            Token = "x",
            Mode = Mode.Strict,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<FallbackCreditToken>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ServiceTierTest : TestBase
{
    [Theory]
    [InlineData(ServiceTier.Auto)]
    [InlineData(ServiceTier.StandardOnly)]
    public void Validation_Works(ServiceTier rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ServiceTier> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ServiceTier>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ServiceTier.Auto, 0, "auto")]
    [InlineData(ServiceTier.StandardOnly, 1, "standard_only")]
    public void EnumMemberSerializationRoundtrip_Works(
        ServiceTier rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ServiceTier> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ServiceTier>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, ServiceTier>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ServiceTier>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class SpeedTest : TestBase
{
    [Theory]
    [InlineData(Speed.Standard)]
    [InlineData(Speed.Fast)]
    public void Validation_Works(Speed rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Speed> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Speed>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Speed.Standard, 0, "standard")]
    [InlineData(Speed.Fast, 1, "fast")]
    public void EnumMemberSerializationRoundtrip_Works(Speed rawValue, int number, string apiValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Speed> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Speed>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, Speed>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Speed>>(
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
        MessageCreateParamsSystem value = "string";
        value.Validate();
    }

    [Fact]
    public void BetaTextBlockParamsValidationWorks()
    {
        MessageCreateParamsSystem value = new(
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
        MessageCreateParamsSystem value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCreateParamsSystem>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaTextBlockParamsSerializationRoundtripWorks()
    {
        MessageCreateParamsSystem value = new(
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
        var deserialized = JsonSerializer.Deserialize<MessageCreateParamsSystem>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
