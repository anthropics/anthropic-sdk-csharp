using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Messages.Batches;
using Messages = Anthropic.Models.Beta.Messages;
using ModelsMessages = Anthropic.Models.Messages;

namespace Anthropic.Tests.Models.Beta.Messages.Batches;

public class BatchCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new BatchCreateParams
        {
            Requests =
            [
                new()
                {
                    CustomID = "my-custom-id-1",
                    Params = new()
                    {
                        MaxTokens = 1024,
                        Messages = [new Messages::BetaUserMessageParam("Hello, world")],
                        Model = ModelsMessages::Model.ClaudeOpus5_5,
                        BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Compaction = new() { Instructions = "instructions" },
                        Container = new Messages::BetaContainerParams()
                        {
                            ID = "id",
                            Skills =
                            [
                                new()
                                {
                                    SkillID = "pdf",
                                    Type = Messages::BetaSkillParamsType.Anthropic,
                                    Version = "latest",
                                },
                            ],
                        },
                        ContextManagement = new()
                        {
                            Edits =
                            [
                                new Messages::BetaClearToolUses20250919Edit()
                                {
                                    ClearAtLeast = new(0),
                                    ClearToolInputs = true,
                                    ExcludeTools = ["string"],
                                    Keep = new(0),
                                    Trigger = new Messages::BetaInputTokensTrigger(1),
                                },
                            ],
                        },
                        Diagnostics = new() { PreviousMessageID = "previous_message_id" },
                        FallbackCreditToken = "x",
                        Fallbacks = new Messages::Default(),
                        InferenceGeo = "inference_geo",
                        McpServers =
                        [
                            new()
                            {
                                Name = "name",
                                Url = "url",
                                AuthorizationToken = "authorization_token",
                                ToolConfiguration = new()
                                {
                                    AllowedTools = ["string"],
                                    Enabled = true,
                                },
                            },
                        ],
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
                            TaskBudget = new() { Total = 1024, Remaining = 0 },
                        },
                        OutputFormat = new()
                        {
                            Schema = new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            },
                        },
                        Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
                        ServerTimeoutMinutes = 15,
                        ServiceTier = ServiceTier.Auto,
                        Speed = Speed.Standard,
                        StopSequences = ["string"],
                        Stream = false,
                        System = new(
                            [
                                new Messages::BetaTextBlockParam()
                                {
                                    Text = "Today's date is 2024-06-01.",
                                    CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                                    Citations =
                                    [
                                        new Messages::BetaCitationCharLocationParam()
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
                        Thinking = new Messages::BetaThinkingConfigAdaptive()
                        {
                            BlockBinding = new()
                            {
                                PrefixMismatchBehavior =
                                    Messages::BetaThinkingPrefixMismatchBehavior.Error,
                            },
                            Display = Messages::Display.Summarized,
                        },
                        Thread = new Messages::BetaThreadCreateParams(),
                        ToolChoice = new Messages::BetaToolChoiceAuto()
                        {
                            DisableParallelToolUse = true,
                        },
                        Tools =
                        [
                            new Messages::BetaTool()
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
                                AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                                Type = Messages::BetaToolType.Custom,
                            },
                        ],
                    },
                },
            ],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            UserProfileID = "anthropic-user-profile-id",
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };

        List<Request> expectedRequests =
        [
            new()
            {
                CustomID = "my-custom-id-1",
                Params = new()
                {
                    MaxTokens = 1024,
                    Messages = [new Messages::BetaUserMessageParam("Hello, world")],
                    Model = ModelsMessages::Model.ClaudeOpus5_5,
                    BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
                    CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                    Compaction = new() { Instructions = "instructions" },
                    Container = new Messages::BetaContainerParams()
                    {
                        ID = "id",
                        Skills =
                        [
                            new()
                            {
                                SkillID = "pdf",
                                Type = Messages::BetaSkillParamsType.Anthropic,
                                Version = "latest",
                            },
                        ],
                    },
                    ContextManagement = new()
                    {
                        Edits =
                        [
                            new Messages::BetaClearToolUses20250919Edit()
                            {
                                ClearAtLeast = new(0),
                                ClearToolInputs = true,
                                ExcludeTools = ["string"],
                                Keep = new(0),
                                Trigger = new Messages::BetaInputTokensTrigger(1),
                            },
                        ],
                    },
                    Diagnostics = new() { PreviousMessageID = "previous_message_id" },
                    FallbackCreditToken = "x",
                    Fallbacks = new Messages::Default(),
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
                        Effort = Messages::Effort.Low,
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
                    Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
                    ServerTimeoutMinutes = 15,
                    ServiceTier = ServiceTier.Auto,
                    Speed = Speed.Standard,
                    StopSequences = ["string"],
                    Stream = false,
                    System = new(
                        [
                            new Messages::BetaTextBlockParam()
                            {
                                Text = "Today's date is 2024-06-01.",
                                CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                                Citations =
                                [
                                    new Messages::BetaCitationCharLocationParam()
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
                    Thinking = new Messages::BetaThinkingConfigAdaptive()
                    {
                        BlockBinding = new()
                        {
                            PrefixMismatchBehavior =
                                Messages::BetaThinkingPrefixMismatchBehavior.Error,
                        },
                        Display = Messages::Display.Summarized,
                    },
                    Thread = new Messages::BetaThreadCreateParams(),
                    ToolChoice = new Messages::BetaToolChoiceAuto()
                    {
                        DisableParallelToolUse = true,
                    },
                    Tools =
                    [
                        new Messages::BetaTool()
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
                            AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                            Type = Messages::BetaToolType.Custom,
                        },
                    ],
                },
            },
        ];
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];
        string expectedUserProfileID = "anthropic-user-profile-id";
        string expectedWorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy";

        Assert.Equal(expectedRequests.Count, parameters.Requests.Count);
        for (int i = 0; i < expectedRequests.Count; i++)
        {
            Assert.Equal(expectedRequests[i], parameters.Requests[i]);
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
        var parameters = new BatchCreateParams
        {
            Requests =
            [
                new()
                {
                    CustomID = "my-custom-id-1",
                    Params = new()
                    {
                        MaxTokens = 1024,
                        Messages = [new Messages::BetaUserMessageParam("Hello, world")],
                        Model = ModelsMessages::Model.ClaudeOpus5_5,
                        BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Compaction = new() { Instructions = "instructions" },
                        Container = new Messages::BetaContainerParams()
                        {
                            ID = "id",
                            Skills =
                            [
                                new()
                                {
                                    SkillID = "pdf",
                                    Type = Messages::BetaSkillParamsType.Anthropic,
                                    Version = "latest",
                                },
                            ],
                        },
                        ContextManagement = new()
                        {
                            Edits =
                            [
                                new Messages::BetaClearToolUses20250919Edit()
                                {
                                    ClearAtLeast = new(0),
                                    ClearToolInputs = true,
                                    ExcludeTools = ["string"],
                                    Keep = new(0),
                                    Trigger = new Messages::BetaInputTokensTrigger(1),
                                },
                            ],
                        },
                        Diagnostics = new() { PreviousMessageID = "previous_message_id" },
                        FallbackCreditToken = "x",
                        Fallbacks = new Messages::Default(),
                        InferenceGeo = "inference_geo",
                        McpServers =
                        [
                            new()
                            {
                                Name = "name",
                                Url = "url",
                                AuthorizationToken = "authorization_token",
                                ToolConfiguration = new()
                                {
                                    AllowedTools = ["string"],
                                    Enabled = true,
                                },
                            },
                        ],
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
                            TaskBudget = new() { Total = 1024, Remaining = 0 },
                        },
                        OutputFormat = new()
                        {
                            Schema = new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            },
                        },
                        Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
                        ServerTimeoutMinutes = 15,
                        ServiceTier = ServiceTier.Auto,
                        Speed = Speed.Standard,
                        StopSequences = ["string"],
                        Stream = false,
                        System = new(
                            [
                                new Messages::BetaTextBlockParam()
                                {
                                    Text = "Today's date is 2024-06-01.",
                                    CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                                    Citations =
                                    [
                                        new Messages::BetaCitationCharLocationParam()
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
                        Thinking = new Messages::BetaThinkingConfigAdaptive()
                        {
                            BlockBinding = new()
                            {
                                PrefixMismatchBehavior =
                                    Messages::BetaThinkingPrefixMismatchBehavior.Error,
                            },
                            Display = Messages::Display.Summarized,
                        },
                        Thread = new Messages::BetaThreadCreateParams(),
                        ToolChoice = new Messages::BetaToolChoiceAuto()
                        {
                            DisableParallelToolUse = true,
                        },
                        Tools =
                        [
                            new Messages::BetaTool()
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
                                AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                                Type = Messages::BetaToolType.Custom,
                            },
                        ],
                    },
                },
            ],
        };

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
        var parameters = new BatchCreateParams
        {
            Requests =
            [
                new()
                {
                    CustomID = "my-custom-id-1",
                    Params = new()
                    {
                        MaxTokens = 1024,
                        Messages = [new Messages::BetaUserMessageParam("Hello, world")],
                        Model = ModelsMessages::Model.ClaudeOpus5_5,
                        BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Compaction = new() { Instructions = "instructions" },
                        Container = new Messages::BetaContainerParams()
                        {
                            ID = "id",
                            Skills =
                            [
                                new()
                                {
                                    SkillID = "pdf",
                                    Type = Messages::BetaSkillParamsType.Anthropic,
                                    Version = "latest",
                                },
                            ],
                        },
                        ContextManagement = new()
                        {
                            Edits =
                            [
                                new Messages::BetaClearToolUses20250919Edit()
                                {
                                    ClearAtLeast = new(0),
                                    ClearToolInputs = true,
                                    ExcludeTools = ["string"],
                                    Keep = new(0),
                                    Trigger = new Messages::BetaInputTokensTrigger(1),
                                },
                            ],
                        },
                        Diagnostics = new() { PreviousMessageID = "previous_message_id" },
                        FallbackCreditToken = "x",
                        Fallbacks = new Messages::Default(),
                        InferenceGeo = "inference_geo",
                        McpServers =
                        [
                            new()
                            {
                                Name = "name",
                                Url = "url",
                                AuthorizationToken = "authorization_token",
                                ToolConfiguration = new()
                                {
                                    AllowedTools = ["string"],
                                    Enabled = true,
                                },
                            },
                        ],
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
                            TaskBudget = new() { Total = 1024, Remaining = 0 },
                        },
                        OutputFormat = new()
                        {
                            Schema = new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            },
                        },
                        Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
                        ServerTimeoutMinutes = 15,
                        ServiceTier = ServiceTier.Auto,
                        Speed = Speed.Standard,
                        StopSequences = ["string"],
                        Stream = false,
                        System = new(
                            [
                                new Messages::BetaTextBlockParam()
                                {
                                    Text = "Today's date is 2024-06-01.",
                                    CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                                    Citations =
                                    [
                                        new Messages::BetaCitationCharLocationParam()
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
                        Thinking = new Messages::BetaThinkingConfigAdaptive()
                        {
                            BlockBinding = new()
                            {
                                PrefixMismatchBehavior =
                                    Messages::BetaThinkingPrefixMismatchBehavior.Error,
                            },
                            Display = Messages::Display.Summarized,
                        },
                        Thread = new Messages::BetaThreadCreateParams(),
                        ToolChoice = new Messages::BetaToolChoiceAuto()
                        {
                            DisableParallelToolUse = true,
                        },
                        Tools =
                        [
                            new Messages::BetaTool()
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
                                AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                                Type = Messages::BetaToolType.Custom,
                            },
                        ],
                    },
                },
            ],

            // Null should be interpreted as omitted for these properties
            Betas = null,
            UserProfileID = null,
            WorkspaceID = null,
        };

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
        var parameters = new BatchCreateParams
        {
            Requests =
            [
                new()
                {
                    CustomID = "my-custom-id-1",
                    Params = new()
                    {
                        MaxTokens = 1024,
                        Messages = [new Messages::BetaUserMessageParam("Hello, world")],
                        Model = ModelsMessages::Model.ClaudeOpus5_5,
                        BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Compaction = new() { Instructions = "instructions" },
                        Container = new Messages::BetaContainerParams()
                        {
                            ID = "id",
                            Skills =
                            [
                                new()
                                {
                                    SkillID = "pdf",
                                    Type = Messages::BetaSkillParamsType.Anthropic,
                                    Version = "latest",
                                },
                            ],
                        },
                        ContextManagement = new()
                        {
                            Edits =
                            [
                                new Messages::BetaClearToolUses20250919Edit()
                                {
                                    ClearAtLeast = new(0),
                                    ClearToolInputs = true,
                                    ExcludeTools = ["string"],
                                    Keep = new(0),
                                    Trigger = new Messages::BetaInputTokensTrigger(1),
                                },
                            ],
                        },
                        Diagnostics = new() { PreviousMessageID = "previous_message_id" },
                        FallbackCreditToken = "x",
                        Fallbacks = new Messages::Default(),
                        InferenceGeo = "inference_geo",
                        McpServers =
                        [
                            new()
                            {
                                Name = "name",
                                Url = "url",
                                AuthorizationToken = "authorization_token",
                                ToolConfiguration = new()
                                {
                                    AllowedTools = ["string"],
                                    Enabled = true,
                                },
                            },
                        ],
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
                            TaskBudget = new() { Total = 1024, Remaining = 0 },
                        },
                        OutputFormat = new()
                        {
                            Schema = new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            },
                        },
                        Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
                        ServerTimeoutMinutes = 15,
                        ServiceTier = ServiceTier.Auto,
                        Speed = Speed.Standard,
                        StopSequences = ["string"],
                        Stream = false,
                        System = new(
                            [
                                new Messages::BetaTextBlockParam()
                                {
                                    Text = "Today's date is 2024-06-01.",
                                    CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                                    Citations =
                                    [
                                        new Messages::BetaCitationCharLocationParam()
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
                        Thinking = new Messages::BetaThinkingConfigAdaptive()
                        {
                            BlockBinding = new()
                            {
                                PrefixMismatchBehavior =
                                    Messages::BetaThinkingPrefixMismatchBehavior.Error,
                            },
                            Display = Messages::Display.Summarized,
                        },
                        Thread = new Messages::BetaThreadCreateParams(),
                        ToolChoice = new Messages::BetaToolChoiceAuto()
                        {
                            DisableParallelToolUse = true,
                        },
                        Tools =
                        [
                            new Messages::BetaTool()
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
                                AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                                Type = Messages::BetaToolType.Custom,
                            },
                        ],
                    },
                },
            ],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            UserProfileID = "anthropic-user-profile-id",
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        } with
        {
            // Null should be interpreted as omitted for these properties
            Betas = null,
            UserProfileID = null,
            WorkspaceID = null,
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
        Assert.Null(parameters.UserProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-user-profile-id"));
        Assert.Null(parameters.WorkspaceID);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-workspace-id"));
    }

    [Fact]
    public void Url_Works()
    {
        BatchCreateParams parameters = new()
        {
            Requests =
            [
                new()
                {
                    CustomID = "my-custom-id-1",
                    Params = new()
                    {
                        MaxTokens = 1024,
                        Messages = [new Messages::BetaUserMessageParam("Hello, world")],
                        Model = ModelsMessages::Model.ClaudeOpus5_5,
                        BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Compaction = new() { Instructions = "instructions" },
                        Container = new Messages::BetaContainerParams()
                        {
                            ID = "id",
                            Skills =
                            [
                                new()
                                {
                                    SkillID = "pdf",
                                    Type = Messages::BetaSkillParamsType.Anthropic,
                                    Version = "latest",
                                },
                            ],
                        },
                        ContextManagement = new()
                        {
                            Edits =
                            [
                                new Messages::BetaClearToolUses20250919Edit()
                                {
                                    ClearAtLeast = new(0),
                                    ClearToolInputs = true,
                                    ExcludeTools = ["string"],
                                    Keep = new(0),
                                    Trigger = new Messages::BetaInputTokensTrigger(1),
                                },
                            ],
                        },
                        Diagnostics = new() { PreviousMessageID = "previous_message_id" },
                        FallbackCreditToken = "x",
                        Fallbacks = new Messages::Default(),
                        InferenceGeo = "inference_geo",
                        McpServers =
                        [
                            new()
                            {
                                Name = "name",
                                Url = "url",
                                AuthorizationToken = "authorization_token",
                                ToolConfiguration = new()
                                {
                                    AllowedTools = ["string"],
                                    Enabled = true,
                                },
                            },
                        ],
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
                            TaskBudget = new() { Total = 1024, Remaining = 0 },
                        },
                        OutputFormat = new()
                        {
                            Schema = new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            },
                        },
                        Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
                        ServerTimeoutMinutes = 15,
                        ServiceTier = ServiceTier.Auto,
                        Speed = Speed.Standard,
                        StopSequences = ["string"],
                        Stream = false,
                        System = new(
                            [
                                new Messages::BetaTextBlockParam()
                                {
                                    Text = "Today's date is 2024-06-01.",
                                    CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                                    Citations =
                                    [
                                        new Messages::BetaCitationCharLocationParam()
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
                        Thinking = new Messages::BetaThinkingConfigAdaptive()
                        {
                            BlockBinding = new()
                            {
                                PrefixMismatchBehavior =
                                    Messages::BetaThinkingPrefixMismatchBehavior.Error,
                            },
                            Display = Messages::Display.Summarized,
                        },
                        Thread = new Messages::BetaThreadCreateParams(),
                        ToolChoice = new Messages::BetaToolChoiceAuto()
                        {
                            DisableParallelToolUse = true,
                        },
                        Tools =
                        [
                            new Messages::BetaTool()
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
                                AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                                Type = Messages::BetaToolType.Custom,
                            },
                        ],
                    },
                },
            ],
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://api.anthropic.com/v1/messages/batches"), url)
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        BatchCreateParams parameters = new()
        {
            Requests =
            [
                new()
                {
                    CustomID = "my-custom-id-1",
                    Params = new()
                    {
                        MaxTokens = 1024,
                        Messages = [new Messages::BetaUserMessageParam("Hello, world")],
                        Model = ModelsMessages::Model.ClaudeOpus5_5,
                        BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Compaction = new() { Instructions = "instructions" },
                        Container = new Messages::BetaContainerParams()
                        {
                            ID = "id",
                            Skills =
                            [
                                new()
                                {
                                    SkillID = "pdf",
                                    Type = Messages::BetaSkillParamsType.Anthropic,
                                    Version = "latest",
                                },
                            ],
                        },
                        ContextManagement = new()
                        {
                            Edits =
                            [
                                new Messages::BetaClearToolUses20250919Edit()
                                {
                                    ClearAtLeast = new(0),
                                    ClearToolInputs = true,
                                    ExcludeTools = ["string"],
                                    Keep = new(0),
                                    Trigger = new Messages::BetaInputTokensTrigger(1),
                                },
                            ],
                        },
                        Diagnostics = new() { PreviousMessageID = "previous_message_id" },
                        FallbackCreditToken = "x",
                        Fallbacks = new Messages::Default(),
                        InferenceGeo = "inference_geo",
                        McpServers =
                        [
                            new()
                            {
                                Name = "name",
                                Url = "url",
                                AuthorizationToken = "authorization_token",
                                ToolConfiguration = new()
                                {
                                    AllowedTools = ["string"],
                                    Enabled = true,
                                },
                            },
                        ],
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
                            TaskBudget = new() { Total = 1024, Remaining = 0 },
                        },
                        OutputFormat = new()
                        {
                            Schema = new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            },
                        },
                        Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
                        ServerTimeoutMinutes = 15,
                        ServiceTier = ServiceTier.Auto,
                        Speed = Speed.Standard,
                        StopSequences = ["string"],
                        Stream = false,
                        System = new(
                            [
                                new Messages::BetaTextBlockParam()
                                {
                                    Text = "Today's date is 2024-06-01.",
                                    CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                                    Citations =
                                    [
                                        new Messages::BetaCitationCharLocationParam()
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
                        Thinking = new Messages::BetaThinkingConfigAdaptive()
                        {
                            BlockBinding = new()
                            {
                                PrefixMismatchBehavior =
                                    Messages::BetaThinkingPrefixMismatchBehavior.Error,
                            },
                            Display = Messages::Display.Summarized,
                        },
                        Thread = new Messages::BetaThreadCreateParams(),
                        ToolChoice = new Messages::BetaToolChoiceAuto()
                        {
                            DisableParallelToolUse = true,
                        },
                        Tools =
                        [
                            new Messages::BetaTool()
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
                                AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                                Type = Messages::BetaToolType.Custom,
                            },
                        ],
                    },
                },
            ],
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
        var parameters = new BatchCreateParams
        {
            Requests =
            [
                new()
                {
                    CustomID = "my-custom-id-1",
                    Params = new()
                    {
                        MaxTokens = 1024,
                        Messages = [new Messages::BetaUserMessageParam("Hello, world")],
                        Model = ModelsMessages::Model.ClaudeOpus5_5,
                        BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Compaction = new() { Instructions = "instructions" },
                        Container = new Messages::BetaContainerParams()
                        {
                            ID = "id",
                            Skills =
                            [
                                new()
                                {
                                    SkillID = "pdf",
                                    Type = Messages::BetaSkillParamsType.Anthropic,
                                    Version = "latest",
                                },
                            ],
                        },
                        ContextManagement = new()
                        {
                            Edits =
                            [
                                new Messages::BetaClearToolUses20250919Edit()
                                {
                                    ClearAtLeast = new(0),
                                    ClearToolInputs = true,
                                    ExcludeTools = ["string"],
                                    Keep = new(0),
                                    Trigger = new Messages::BetaInputTokensTrigger(1),
                                },
                            ],
                        },
                        Diagnostics = new() { PreviousMessageID = "previous_message_id" },
                        FallbackCreditToken = "x",
                        Fallbacks = new Messages::Default(),
                        InferenceGeo = "inference_geo",
                        McpServers =
                        [
                            new()
                            {
                                Name = "name",
                                Url = "url",
                                AuthorizationToken = "authorization_token",
                                ToolConfiguration = new()
                                {
                                    AllowedTools = ["string"],
                                    Enabled = true,
                                },
                            },
                        ],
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
                            TaskBudget = new() { Total = 1024, Remaining = 0 },
                        },
                        OutputFormat = new()
                        {
                            Schema = new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            },
                        },
                        Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
                        ServerTimeoutMinutes = 15,
                        ServiceTier = ServiceTier.Auto,
                        Speed = Speed.Standard,
                        StopSequences = ["string"],
                        Stream = false,
                        System = new(
                            [
                                new Messages::BetaTextBlockParam()
                                {
                                    Text = "Today's date is 2024-06-01.",
                                    CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                                    Citations =
                                    [
                                        new Messages::BetaCitationCharLocationParam()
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
                        Thinking = new Messages::BetaThinkingConfigAdaptive()
                        {
                            BlockBinding = new()
                            {
                                PrefixMismatchBehavior =
                                    Messages::BetaThinkingPrefixMismatchBehavior.Error,
                            },
                            Display = Messages::Display.Summarized,
                        },
                        Thread = new Messages::BetaThreadCreateParams(),
                        ToolChoice = new Messages::BetaToolChoiceAuto()
                        {
                            DisableParallelToolUse = true,
                        },
                        Tools =
                        [
                            new Messages::BetaTool()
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
                                AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                                Type = Messages::BetaToolType.Custom,
                            },
                        ],
                    },
                },
            ],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
            UserProfileID = "anthropic-user-profile-id",
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };

        BatchCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class RequestTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Request
        {
            CustomID = "my-custom-id-1",
            Params = new()
            {
                MaxTokens = 1024,
                Messages = [new Messages::BetaUserMessageParam("Hello, world")],
                Model = ModelsMessages::Model.ClaudeOpus5_5,
                BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
                CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                Compaction = new() { Instructions = "instructions" },
                Container = new Messages::BetaContainerParams()
                {
                    ID = "id",
                    Skills =
                    [
                        new()
                        {
                            SkillID = "pdf",
                            Type = Messages::BetaSkillParamsType.Anthropic,
                            Version = "latest",
                        },
                    ],
                },
                ContextManagement = new()
                {
                    Edits =
                    [
                        new Messages::BetaClearToolUses20250919Edit()
                        {
                            ClearAtLeast = new(0),
                            ClearToolInputs = true,
                            ExcludeTools = ["string"],
                            Keep = new(0),
                            Trigger = new Messages::BetaInputTokensTrigger(1),
                        },
                    ],
                },
                Diagnostics = new() { PreviousMessageID = "previous_message_id" },
                FallbackCreditToken = "x",
                Fallbacks = new Messages::Default(),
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
                    Effort = Messages::Effort.Low,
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
                Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
                ServerTimeoutMinutes = 15,
                ServiceTier = ServiceTier.Auto,
                Speed = Speed.Standard,
                StopSequences = ["string"],
                Stream = false,
                System = new(
                    [
                        new Messages::BetaTextBlockParam()
                        {
                            Text = "Today's date is 2024-06-01.",
                            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                            Citations =
                            [
                                new Messages::BetaCitationCharLocationParam()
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
                Thinking = new Messages::BetaThinkingConfigAdaptive()
                {
                    BlockBinding = new()
                    {
                        PrefixMismatchBehavior = Messages::BetaThinkingPrefixMismatchBehavior.Error,
                    },
                    Display = Messages::Display.Summarized,
                },
                Thread = new Messages::BetaThreadCreateParams(),
                ToolChoice = new Messages::BetaToolChoiceAuto() { DisableParallelToolUse = true },
                Tools =
                [
                    new Messages::BetaTool()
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
                        AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                        Type = Messages::BetaToolType.Custom,
                    },
                ],
            },
        };

        string expectedCustomID = "my-custom-id-1";
        Params expectedParams = new()
        {
            MaxTokens = 1024,
            Messages = [new Messages::BetaUserMessageParam("Hello, world")],
            Model = ModelsMessages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            Container = new Messages::BetaContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::BetaSkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            ContextManagement = new()
            {
                Edits =
                [
                    new Messages::BetaClearToolUses20250919Edit()
                    {
                        ClearAtLeast = new(0),
                        ClearToolInputs = true,
                        ExcludeTools = ["string"],
                        Keep = new(0),
                        Trigger = new Messages::BetaInputTokensTrigger(1),
                    },
                ],
            },
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            FallbackCreditToken = "x",
            Fallbacks = new Messages::Default(),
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
                Effort = Messages::Effort.Low,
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
            Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
            ServerTimeoutMinutes = 15,
            ServiceTier = ServiceTier.Auto,
            Speed = Speed.Standard,
            StopSequences = ["string"],
            Stream = false,
            System = new(
                [
                    new Messages::BetaTextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Citations =
                        [
                            new Messages::BetaCitationCharLocationParam()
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
            Thinking = new Messages::BetaThinkingConfigAdaptive()
            {
                BlockBinding = new()
                {
                    PrefixMismatchBehavior = Messages::BetaThinkingPrefixMismatchBehavior.Error,
                },
                Display = Messages::Display.Summarized,
            },
            Thread = new Messages::BetaThreadCreateParams(),
            ToolChoice = new Messages::BetaToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new Messages::BetaTool()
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
                    AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                    Type = Messages::BetaToolType.Custom,
                },
            ],
        };

        Assert.Equal(expectedCustomID, model.CustomID);
        Assert.Equal(expectedParams, model.Params);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Request
        {
            CustomID = "my-custom-id-1",
            Params = new()
            {
                MaxTokens = 1024,
                Messages = [new Messages::BetaUserMessageParam("Hello, world")],
                Model = ModelsMessages::Model.ClaudeOpus5_5,
                BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
                CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                Compaction = new() { Instructions = "instructions" },
                Container = new Messages::BetaContainerParams()
                {
                    ID = "id",
                    Skills =
                    [
                        new()
                        {
                            SkillID = "pdf",
                            Type = Messages::BetaSkillParamsType.Anthropic,
                            Version = "latest",
                        },
                    ],
                },
                ContextManagement = new()
                {
                    Edits =
                    [
                        new Messages::BetaClearToolUses20250919Edit()
                        {
                            ClearAtLeast = new(0),
                            ClearToolInputs = true,
                            ExcludeTools = ["string"],
                            Keep = new(0),
                            Trigger = new Messages::BetaInputTokensTrigger(1),
                        },
                    ],
                },
                Diagnostics = new() { PreviousMessageID = "previous_message_id" },
                FallbackCreditToken = "x",
                Fallbacks = new Messages::Default(),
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
                    Effort = Messages::Effort.Low,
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
                Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
                ServerTimeoutMinutes = 15,
                ServiceTier = ServiceTier.Auto,
                Speed = Speed.Standard,
                StopSequences = ["string"],
                Stream = false,
                System = new(
                    [
                        new Messages::BetaTextBlockParam()
                        {
                            Text = "Today's date is 2024-06-01.",
                            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                            Citations =
                            [
                                new Messages::BetaCitationCharLocationParam()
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
                Thinking = new Messages::BetaThinkingConfigAdaptive()
                {
                    BlockBinding = new()
                    {
                        PrefixMismatchBehavior = Messages::BetaThinkingPrefixMismatchBehavior.Error,
                    },
                    Display = Messages::Display.Summarized,
                },
                Thread = new Messages::BetaThreadCreateParams(),
                ToolChoice = new Messages::BetaToolChoiceAuto() { DisableParallelToolUse = true },
                Tools =
                [
                    new Messages::BetaTool()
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
                        AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                        Type = Messages::BetaToolType.Custom,
                    },
                ],
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Request>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Request
        {
            CustomID = "my-custom-id-1",
            Params = new()
            {
                MaxTokens = 1024,
                Messages = [new Messages::BetaUserMessageParam("Hello, world")],
                Model = ModelsMessages::Model.ClaudeOpus5_5,
                BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
                CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                Compaction = new() { Instructions = "instructions" },
                Container = new Messages::BetaContainerParams()
                {
                    ID = "id",
                    Skills =
                    [
                        new()
                        {
                            SkillID = "pdf",
                            Type = Messages::BetaSkillParamsType.Anthropic,
                            Version = "latest",
                        },
                    ],
                },
                ContextManagement = new()
                {
                    Edits =
                    [
                        new Messages::BetaClearToolUses20250919Edit()
                        {
                            ClearAtLeast = new(0),
                            ClearToolInputs = true,
                            ExcludeTools = ["string"],
                            Keep = new(0),
                            Trigger = new Messages::BetaInputTokensTrigger(1),
                        },
                    ],
                },
                Diagnostics = new() { PreviousMessageID = "previous_message_id" },
                FallbackCreditToken = "x",
                Fallbacks = new Messages::Default(),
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
                    Effort = Messages::Effort.Low,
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
                Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
                ServerTimeoutMinutes = 15,
                ServiceTier = ServiceTier.Auto,
                Speed = Speed.Standard,
                StopSequences = ["string"],
                Stream = false,
                System = new(
                    [
                        new Messages::BetaTextBlockParam()
                        {
                            Text = "Today's date is 2024-06-01.",
                            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                            Citations =
                            [
                                new Messages::BetaCitationCharLocationParam()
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
                Thinking = new Messages::BetaThinkingConfigAdaptive()
                {
                    BlockBinding = new()
                    {
                        PrefixMismatchBehavior = Messages::BetaThinkingPrefixMismatchBehavior.Error,
                    },
                    Display = Messages::Display.Summarized,
                },
                Thread = new Messages::BetaThreadCreateParams(),
                ToolChoice = new Messages::BetaToolChoiceAuto() { DisableParallelToolUse = true },
                Tools =
                [
                    new Messages::BetaTool()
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
                        AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                        Type = Messages::BetaToolType.Custom,
                    },
                ],
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Request>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCustomID = "my-custom-id-1";
        Params expectedParams = new()
        {
            MaxTokens = 1024,
            Messages = [new Messages::BetaUserMessageParam("Hello, world")],
            Model = ModelsMessages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            Container = new Messages::BetaContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::BetaSkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            ContextManagement = new()
            {
                Edits =
                [
                    new Messages::BetaClearToolUses20250919Edit()
                    {
                        ClearAtLeast = new(0),
                        ClearToolInputs = true,
                        ExcludeTools = ["string"],
                        Keep = new(0),
                        Trigger = new Messages::BetaInputTokensTrigger(1),
                    },
                ],
            },
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            FallbackCreditToken = "x",
            Fallbacks = new Messages::Default(),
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
                Effort = Messages::Effort.Low,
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
            Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
            ServerTimeoutMinutes = 15,
            ServiceTier = ServiceTier.Auto,
            Speed = Speed.Standard,
            StopSequences = ["string"],
            Stream = false,
            System = new(
                [
                    new Messages::BetaTextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Citations =
                        [
                            new Messages::BetaCitationCharLocationParam()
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
            Thinking = new Messages::BetaThinkingConfigAdaptive()
            {
                BlockBinding = new()
                {
                    PrefixMismatchBehavior = Messages::BetaThinkingPrefixMismatchBehavior.Error,
                },
                Display = Messages::Display.Summarized,
            },
            Thread = new Messages::BetaThreadCreateParams(),
            ToolChoice = new Messages::BetaToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new Messages::BetaTool()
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
                    AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                    Type = Messages::BetaToolType.Custom,
                },
            ],
        };

        Assert.Equal(expectedCustomID, deserialized.CustomID);
        Assert.Equal(expectedParams, deserialized.Params);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Request
        {
            CustomID = "my-custom-id-1",
            Params = new()
            {
                MaxTokens = 1024,
                Messages = [new Messages::BetaUserMessageParam("Hello, world")],
                Model = ModelsMessages::Model.ClaudeOpus5_5,
                BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
                CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                Compaction = new() { Instructions = "instructions" },
                Container = new Messages::BetaContainerParams()
                {
                    ID = "id",
                    Skills =
                    [
                        new()
                        {
                            SkillID = "pdf",
                            Type = Messages::BetaSkillParamsType.Anthropic,
                            Version = "latest",
                        },
                    ],
                },
                ContextManagement = new()
                {
                    Edits =
                    [
                        new Messages::BetaClearToolUses20250919Edit()
                        {
                            ClearAtLeast = new(0),
                            ClearToolInputs = true,
                            ExcludeTools = ["string"],
                            Keep = new(0),
                            Trigger = new Messages::BetaInputTokensTrigger(1),
                        },
                    ],
                },
                Diagnostics = new() { PreviousMessageID = "previous_message_id" },
                FallbackCreditToken = "x",
                Fallbacks = new Messages::Default(),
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
                    Effort = Messages::Effort.Low,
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
                Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
                ServerTimeoutMinutes = 15,
                ServiceTier = ServiceTier.Auto,
                Speed = Speed.Standard,
                StopSequences = ["string"],
                Stream = false,
                System = new(
                    [
                        new Messages::BetaTextBlockParam()
                        {
                            Text = "Today's date is 2024-06-01.",
                            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                            Citations =
                            [
                                new Messages::BetaCitationCharLocationParam()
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
                Thinking = new Messages::BetaThinkingConfigAdaptive()
                {
                    BlockBinding = new()
                    {
                        PrefixMismatchBehavior = Messages::BetaThinkingPrefixMismatchBehavior.Error,
                    },
                    Display = Messages::Display.Summarized,
                },
                Thread = new Messages::BetaThreadCreateParams(),
                ToolChoice = new Messages::BetaToolChoiceAuto() { DisableParallelToolUse = true },
                Tools =
                [
                    new Messages::BetaTool()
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
                        AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                        Type = Messages::BetaToolType.Custom,
                    },
                ],
            },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Request
        {
            CustomID = "my-custom-id-1",
            Params = new()
            {
                MaxTokens = 1024,
                Messages = [new Messages::BetaUserMessageParam("Hello, world")],
                Model = ModelsMessages::Model.ClaudeOpus5_5,
                BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
                CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                Compaction = new() { Instructions = "instructions" },
                Container = new Messages::BetaContainerParams()
                {
                    ID = "id",
                    Skills =
                    [
                        new()
                        {
                            SkillID = "pdf",
                            Type = Messages::BetaSkillParamsType.Anthropic,
                            Version = "latest",
                        },
                    ],
                },
                ContextManagement = new()
                {
                    Edits =
                    [
                        new Messages::BetaClearToolUses20250919Edit()
                        {
                            ClearAtLeast = new(0),
                            ClearToolInputs = true,
                            ExcludeTools = ["string"],
                            Keep = new(0),
                            Trigger = new Messages::BetaInputTokensTrigger(1),
                        },
                    ],
                },
                Diagnostics = new() { PreviousMessageID = "previous_message_id" },
                FallbackCreditToken = "x",
                Fallbacks = new Messages::Default(),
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
                    Effort = Messages::Effort.Low,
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
                Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
                ServerTimeoutMinutes = 15,
                ServiceTier = ServiceTier.Auto,
                Speed = Speed.Standard,
                StopSequences = ["string"],
                Stream = false,
                System = new(
                    [
                        new Messages::BetaTextBlockParam()
                        {
                            Text = "Today's date is 2024-06-01.",
                            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                            Citations =
                            [
                                new Messages::BetaCitationCharLocationParam()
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
                Thinking = new Messages::BetaThinkingConfigAdaptive()
                {
                    BlockBinding = new()
                    {
                        PrefixMismatchBehavior = Messages::BetaThinkingPrefixMismatchBehavior.Error,
                    },
                    Display = Messages::Display.Summarized,
                },
                Thread = new Messages::BetaThreadCreateParams(),
                ToolChoice = new Messages::BetaToolChoiceAuto() { DisableParallelToolUse = true },
                Tools =
                [
                    new Messages::BetaTool()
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
                        AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                        Type = Messages::BetaToolType.Custom,
                    },
                ],
            },
        };

        Request copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Params
        {
            MaxTokens = 1024,
            Messages = [new Messages::BetaUserMessageParam("Hello, world")],
            Model = ModelsMessages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            Container = new Messages::BetaContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::BetaSkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            ContextManagement = new()
            {
                Edits =
                [
                    new Messages::BetaClearToolUses20250919Edit()
                    {
                        ClearAtLeast = new(0),
                        ClearToolInputs = true,
                        ExcludeTools = ["string"],
                        Keep = new(0),
                        Trigger = new Messages::BetaInputTokensTrigger(1),
                    },
                ],
            },
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            FallbackCreditToken = "x",
            Fallbacks = new Messages::Default(),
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
                Effort = Messages::Effort.Low,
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
            Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
            ServerTimeoutMinutes = 15,
            ServiceTier = ServiceTier.Auto,
            Speed = Speed.Standard,
            StopSequences = ["string"],
            Stream = false,
            System = new(
                [
                    new Messages::BetaTextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Citations =
                        [
                            new Messages::BetaCitationCharLocationParam()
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
            Thinking = new Messages::BetaThinkingConfigAdaptive()
            {
                BlockBinding = new()
                {
                    PrefixMismatchBehavior = Messages::BetaThinkingPrefixMismatchBehavior.Error,
                },
                Display = Messages::Display.Summarized,
            },
            Thread = new Messages::BetaThreadCreateParams(),
            ToolChoice = new Messages::BetaToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new Messages::BetaTool()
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
                    AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                    Type = Messages::BetaToolType.Custom,
                },
            ],
        };

        long expectedMaxTokens = 1024;
        List<Messages::BetaMessageParam> expectedMessages =
        [
            new Messages::BetaUserMessageParam("Hello, world"),
        ];
        ApiEnum<string, ModelsMessages::Model> expectedModel = ModelsMessages::Model.ClaudeOpus5_5;
        Messages::BetaBillingPolicy expectedBillingPolicy = new()
        {
            BillTo = Messages::BetaBillTo.Self,
        };
        Messages::BetaCacheControlEphemeral expectedCacheControl = new()
        {
            Ttl = Messages::Ttl.Ttl5m,
        };
        Messages::BetaCompactionConfig expectedCompaction = new() { Instructions = "instructions" };
        Container expectedContainer = new Messages::BetaContainerParams()
        {
            ID = "id",
            Skills =
            [
                new()
                {
                    SkillID = "pdf",
                    Type = Messages::BetaSkillParamsType.Anthropic,
                    Version = "latest",
                },
            ],
        };
        Messages::BetaContextManagementConfig expectedContextManagement = new()
        {
            Edits =
            [
                new Messages::BetaClearToolUses20250919Edit()
                {
                    ClearAtLeast = new(0),
                    ClearToolInputs = true,
                    ExcludeTools = ["string"],
                    Keep = new(0),
                    Trigger = new Messages::BetaInputTokensTrigger(1),
                },
            ],
        };
        Messages::BetaDiagnosticsParam expectedDiagnostics = new()
        {
            PreviousMessageID = "previous_message_id",
        };
        FallbackCreditToken expectedFallbackCreditToken = "x";
        Messages::BetaFallbacksParam expectedFallbacks = new Messages::Default();
        string expectedInferenceGeo = "inference_geo";
        List<Messages::BetaRequestMcpServerUrlDefinition> expectedMcpServers =
        [
            new()
            {
                Name = "name",
                Url = "url",
                AuthorizationToken = "authorization_token",
                ToolConfiguration = new() { AllowedTools = ["string"], Enabled = true },
            },
        ];
        Messages::BetaMetadata expectedMetadata = new()
        {
            UserID = "13803d75-b4b5-4c3e-b2a2-6f21399b021b",
        };
        Messages::BetaOutputConfig expectedOutputConfig = new()
        {
            Effort = Messages::Effort.Low,
            Format = new()
            {
                Schema = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            },
            TaskBudget = new() { Total = 1024, Remaining = 0 },
        };
        Messages::BetaJsonOutputFormat expectedOutputFormat = new()
        {
            Schema = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
        };
        Messages::BetaResumptionParam expectedResumption = new Messages::BetaResumptionEnabled()
        {
            Token = "token",
        };
        long expectedServerTimeoutMinutes = 15;
        ApiEnum<string, ServiceTier> expectedServiceTier = ServiceTier.Auto;
        ApiEnum<string, Speed> expectedSpeed = Speed.Standard;
        List<string> expectedStopSequences = ["string"];
        bool expectedStream = false;
        ParamsSystem expectedSystem = new(
            [
                new Messages::BetaTextBlockParam()
                {
                    Text = "Today's date is 2024-06-01.",
                    CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                    Citations =
                    [
                        new Messages::BetaCitationCharLocationParam()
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
        Messages::BetaThinkingConfigParam expectedThinking =
            new Messages::BetaThinkingConfigAdaptive()
            {
                BlockBinding = new()
                {
                    PrefixMismatchBehavior = Messages::BetaThinkingPrefixMismatchBehavior.Error,
                },
                Display = Messages::Display.Summarized,
            };
        Messages::BetaMessageThreadParam expectedThread = new Messages::BetaThreadCreateParams();
        Messages::BetaToolChoice expectedToolChoice = new Messages::BetaToolChoiceAuto()
        {
            DisableParallelToolUse = true,
        };
        List<Messages::BetaToolUnion> expectedTools =
        [
            new Messages::BetaTool()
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
                AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                Type = Messages::BetaToolType.Custom,
            },
        ];

        Assert.Equal(expectedMaxTokens, model.MaxTokens);
        Assert.Equal(expectedMessages.Count, model.Messages.Count);
        for (int i = 0; i < expectedMessages.Count; i++)
        {
            Assert.Equal(expectedMessages[i], model.Messages[i]);
        }
        Assert.Equal(expectedModel, model.Model);
        Assert.Equal(expectedBillingPolicy, model.BillingPolicy);
        Assert.Equal(expectedCacheControl, model.CacheControl);
        Assert.Equal(expectedCompaction, model.Compaction);
        Assert.Equal(expectedContainer, model.Container);
        Assert.Equal(expectedContextManagement, model.ContextManagement);
        Assert.Equal(expectedDiagnostics, model.Diagnostics);
        Assert.Equal(expectedFallbackCreditToken, model.FallbackCreditToken);
        Assert.Equal(expectedFallbacks, model.Fallbacks);
        Assert.Equal(expectedInferenceGeo, model.InferenceGeo);
        Assert.NotNull(model.McpServers);
        Assert.Equal(expectedMcpServers.Count, model.McpServers.Count);
        for (int i = 0; i < expectedMcpServers.Count; i++)
        {
            Assert.Equal(expectedMcpServers[i], model.McpServers[i]);
        }
        Assert.Equal(expectedMetadata, model.Metadata);
        Assert.Equal(expectedOutputConfig, model.OutputConfig);
        Assert.Equal(expectedOutputFormat, model.OutputFormat);
        Assert.Equal(expectedResumption, model.Resumption);
        Assert.Equal(expectedServerTimeoutMinutes, model.ServerTimeoutMinutes);
        Assert.Equal(expectedServiceTier, model.ServiceTier);
        Assert.Equal(expectedSpeed, model.Speed);
        Assert.NotNull(model.StopSequences);
        Assert.Equal(expectedStopSequences.Count, model.StopSequences.Count);
        for (int i = 0; i < expectedStopSequences.Count; i++)
        {
            Assert.Equal(expectedStopSequences[i], model.StopSequences[i]);
        }
        Assert.Equal(expectedStream, model.Stream);
        Assert.Equal(expectedSystem, model.System);
        Assert.Equal(expectedThinking, model.Thinking);
        Assert.Equal(expectedThread, model.Thread);
        Assert.Equal(expectedToolChoice, model.ToolChoice);
        Assert.NotNull(model.Tools);
        Assert.Equal(expectedTools.Count, model.Tools.Count);
        for (int i = 0; i < expectedTools.Count; i++)
        {
            Assert.Equal(expectedTools[i], model.Tools[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Params
        {
            MaxTokens = 1024,
            Messages = [new Messages::BetaUserMessageParam("Hello, world")],
            Model = ModelsMessages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            Container = new Messages::BetaContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::BetaSkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            ContextManagement = new()
            {
                Edits =
                [
                    new Messages::BetaClearToolUses20250919Edit()
                    {
                        ClearAtLeast = new(0),
                        ClearToolInputs = true,
                        ExcludeTools = ["string"],
                        Keep = new(0),
                        Trigger = new Messages::BetaInputTokensTrigger(1),
                    },
                ],
            },
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            FallbackCreditToken = "x",
            Fallbacks = new Messages::Default(),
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
                Effort = Messages::Effort.Low,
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
            Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
            ServerTimeoutMinutes = 15,
            ServiceTier = ServiceTier.Auto,
            Speed = Speed.Standard,
            StopSequences = ["string"],
            Stream = false,
            System = new(
                [
                    new Messages::BetaTextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Citations =
                        [
                            new Messages::BetaCitationCharLocationParam()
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
            Thinking = new Messages::BetaThinkingConfigAdaptive()
            {
                BlockBinding = new()
                {
                    PrefixMismatchBehavior = Messages::BetaThinkingPrefixMismatchBehavior.Error,
                },
                Display = Messages::Display.Summarized,
            },
            Thread = new Messages::BetaThreadCreateParams(),
            ToolChoice = new Messages::BetaToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new Messages::BetaTool()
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
                    AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                    Type = Messages::BetaToolType.Custom,
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Params>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Params
        {
            MaxTokens = 1024,
            Messages = [new Messages::BetaUserMessageParam("Hello, world")],
            Model = ModelsMessages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            Container = new Messages::BetaContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::BetaSkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            ContextManagement = new()
            {
                Edits =
                [
                    new Messages::BetaClearToolUses20250919Edit()
                    {
                        ClearAtLeast = new(0),
                        ClearToolInputs = true,
                        ExcludeTools = ["string"],
                        Keep = new(0),
                        Trigger = new Messages::BetaInputTokensTrigger(1),
                    },
                ],
            },
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            FallbackCreditToken = "x",
            Fallbacks = new Messages::Default(),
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
                Effort = Messages::Effort.Low,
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
            Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
            ServerTimeoutMinutes = 15,
            ServiceTier = ServiceTier.Auto,
            Speed = Speed.Standard,
            StopSequences = ["string"],
            Stream = false,
            System = new(
                [
                    new Messages::BetaTextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Citations =
                        [
                            new Messages::BetaCitationCharLocationParam()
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
            Thinking = new Messages::BetaThinkingConfigAdaptive()
            {
                BlockBinding = new()
                {
                    PrefixMismatchBehavior = Messages::BetaThinkingPrefixMismatchBehavior.Error,
                },
                Display = Messages::Display.Summarized,
            },
            Thread = new Messages::BetaThreadCreateParams(),
            ToolChoice = new Messages::BetaToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new Messages::BetaTool()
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
                    AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                    Type = Messages::BetaToolType.Custom,
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Params>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        long expectedMaxTokens = 1024;
        List<Messages::BetaMessageParam> expectedMessages =
        [
            new Messages::BetaUserMessageParam("Hello, world"),
        ];
        ApiEnum<string, ModelsMessages::Model> expectedModel = ModelsMessages::Model.ClaudeOpus5_5;
        Messages::BetaBillingPolicy expectedBillingPolicy = new()
        {
            BillTo = Messages::BetaBillTo.Self,
        };
        Messages::BetaCacheControlEphemeral expectedCacheControl = new()
        {
            Ttl = Messages::Ttl.Ttl5m,
        };
        Messages::BetaCompactionConfig expectedCompaction = new() { Instructions = "instructions" };
        Container expectedContainer = new Messages::BetaContainerParams()
        {
            ID = "id",
            Skills =
            [
                new()
                {
                    SkillID = "pdf",
                    Type = Messages::BetaSkillParamsType.Anthropic,
                    Version = "latest",
                },
            ],
        };
        Messages::BetaContextManagementConfig expectedContextManagement = new()
        {
            Edits =
            [
                new Messages::BetaClearToolUses20250919Edit()
                {
                    ClearAtLeast = new(0),
                    ClearToolInputs = true,
                    ExcludeTools = ["string"],
                    Keep = new(0),
                    Trigger = new Messages::BetaInputTokensTrigger(1),
                },
            ],
        };
        Messages::BetaDiagnosticsParam expectedDiagnostics = new()
        {
            PreviousMessageID = "previous_message_id",
        };
        FallbackCreditToken expectedFallbackCreditToken = "x";
        Messages::BetaFallbacksParam expectedFallbacks = new Messages::Default();
        string expectedInferenceGeo = "inference_geo";
        List<Messages::BetaRequestMcpServerUrlDefinition> expectedMcpServers =
        [
            new()
            {
                Name = "name",
                Url = "url",
                AuthorizationToken = "authorization_token",
                ToolConfiguration = new() { AllowedTools = ["string"], Enabled = true },
            },
        ];
        Messages::BetaMetadata expectedMetadata = new()
        {
            UserID = "13803d75-b4b5-4c3e-b2a2-6f21399b021b",
        };
        Messages::BetaOutputConfig expectedOutputConfig = new()
        {
            Effort = Messages::Effort.Low,
            Format = new()
            {
                Schema = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            },
            TaskBudget = new() { Total = 1024, Remaining = 0 },
        };
        Messages::BetaJsonOutputFormat expectedOutputFormat = new()
        {
            Schema = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
        };
        Messages::BetaResumptionParam expectedResumption = new Messages::BetaResumptionEnabled()
        {
            Token = "token",
        };
        long expectedServerTimeoutMinutes = 15;
        ApiEnum<string, ServiceTier> expectedServiceTier = ServiceTier.Auto;
        ApiEnum<string, Speed> expectedSpeed = Speed.Standard;
        List<string> expectedStopSequences = ["string"];
        bool expectedStream = false;
        ParamsSystem expectedSystem = new(
            [
                new Messages::BetaTextBlockParam()
                {
                    Text = "Today's date is 2024-06-01.",
                    CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                    Citations =
                    [
                        new Messages::BetaCitationCharLocationParam()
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
        Messages::BetaThinkingConfigParam expectedThinking =
            new Messages::BetaThinkingConfigAdaptive()
            {
                BlockBinding = new()
                {
                    PrefixMismatchBehavior = Messages::BetaThinkingPrefixMismatchBehavior.Error,
                },
                Display = Messages::Display.Summarized,
            };
        Messages::BetaMessageThreadParam expectedThread = new Messages::BetaThreadCreateParams();
        Messages::BetaToolChoice expectedToolChoice = new Messages::BetaToolChoiceAuto()
        {
            DisableParallelToolUse = true,
        };
        List<Messages::BetaToolUnion> expectedTools =
        [
            new Messages::BetaTool()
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
                AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                Type = Messages::BetaToolType.Custom,
            },
        ];

        Assert.Equal(expectedMaxTokens, deserialized.MaxTokens);
        Assert.Equal(expectedMessages.Count, deserialized.Messages.Count);
        for (int i = 0; i < expectedMessages.Count; i++)
        {
            Assert.Equal(expectedMessages[i], deserialized.Messages[i]);
        }
        Assert.Equal(expectedModel, deserialized.Model);
        Assert.Equal(expectedBillingPolicy, deserialized.BillingPolicy);
        Assert.Equal(expectedCacheControl, deserialized.CacheControl);
        Assert.Equal(expectedCompaction, deserialized.Compaction);
        Assert.Equal(expectedContainer, deserialized.Container);
        Assert.Equal(expectedContextManagement, deserialized.ContextManagement);
        Assert.Equal(expectedDiagnostics, deserialized.Diagnostics);
        Assert.Equal(expectedFallbackCreditToken, deserialized.FallbackCreditToken);
        Assert.Equal(expectedFallbacks, deserialized.Fallbacks);
        Assert.Equal(expectedInferenceGeo, deserialized.InferenceGeo);
        Assert.NotNull(deserialized.McpServers);
        Assert.Equal(expectedMcpServers.Count, deserialized.McpServers.Count);
        for (int i = 0; i < expectedMcpServers.Count; i++)
        {
            Assert.Equal(expectedMcpServers[i], deserialized.McpServers[i]);
        }
        Assert.Equal(expectedMetadata, deserialized.Metadata);
        Assert.Equal(expectedOutputConfig, deserialized.OutputConfig);
        Assert.Equal(expectedOutputFormat, deserialized.OutputFormat);
        Assert.Equal(expectedResumption, deserialized.Resumption);
        Assert.Equal(expectedServerTimeoutMinutes, deserialized.ServerTimeoutMinutes);
        Assert.Equal(expectedServiceTier, deserialized.ServiceTier);
        Assert.Equal(expectedSpeed, deserialized.Speed);
        Assert.NotNull(deserialized.StopSequences);
        Assert.Equal(expectedStopSequences.Count, deserialized.StopSequences.Count);
        for (int i = 0; i < expectedStopSequences.Count; i++)
        {
            Assert.Equal(expectedStopSequences[i], deserialized.StopSequences[i]);
        }
        Assert.Equal(expectedStream, deserialized.Stream);
        Assert.Equal(expectedSystem, deserialized.System);
        Assert.Equal(expectedThinking, deserialized.Thinking);
        Assert.Equal(expectedThread, deserialized.Thread);
        Assert.Equal(expectedToolChoice, deserialized.ToolChoice);
        Assert.NotNull(deserialized.Tools);
        Assert.Equal(expectedTools.Count, deserialized.Tools.Count);
        for (int i = 0; i < expectedTools.Count; i++)
        {
            Assert.Equal(expectedTools[i], deserialized.Tools[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Params
        {
            MaxTokens = 1024,
            Messages = [new Messages::BetaUserMessageParam("Hello, world")],
            Model = ModelsMessages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            Container = new Messages::BetaContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::BetaSkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            ContextManagement = new()
            {
                Edits =
                [
                    new Messages::BetaClearToolUses20250919Edit()
                    {
                        ClearAtLeast = new(0),
                        ClearToolInputs = true,
                        ExcludeTools = ["string"],
                        Keep = new(0),
                        Trigger = new Messages::BetaInputTokensTrigger(1),
                    },
                ],
            },
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            FallbackCreditToken = "x",
            Fallbacks = new Messages::Default(),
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
                Effort = Messages::Effort.Low,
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
            Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
            ServerTimeoutMinutes = 15,
            ServiceTier = ServiceTier.Auto,
            Speed = Speed.Standard,
            StopSequences = ["string"],
            Stream = false,
            System = new(
                [
                    new Messages::BetaTextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Citations =
                        [
                            new Messages::BetaCitationCharLocationParam()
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
            Thinking = new Messages::BetaThinkingConfigAdaptive()
            {
                BlockBinding = new()
                {
                    PrefixMismatchBehavior = Messages::BetaThinkingPrefixMismatchBehavior.Error,
                },
                Display = Messages::Display.Summarized,
            },
            Thread = new Messages::BetaThreadCreateParams(),
            ToolChoice = new Messages::BetaToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new Messages::BetaTool()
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
                    AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                    Type = Messages::BetaToolType.Custom,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Params
        {
            MaxTokens = 1024,
            Messages = [new Messages::BetaUserMessageParam("Hello, world")],
            Model = ModelsMessages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            Container = new Messages::BetaContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::BetaSkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            ContextManagement = new()
            {
                Edits =
                [
                    new Messages::BetaClearToolUses20250919Edit()
                    {
                        ClearAtLeast = new(0),
                        ClearToolInputs = true,
                        ExcludeTools = ["string"],
                        Keep = new(0),
                        Trigger = new Messages::BetaInputTokensTrigger(1),
                    },
                ],
            },
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            FallbackCreditToken = "x",
            Fallbacks = new Messages::Default(),
            InferenceGeo = "inference_geo",
            OutputFormat = new()
            {
                Schema = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            },
            Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
            ServerTimeoutMinutes = 15,
            Speed = Speed.Standard,
            Thread = new Messages::BetaThreadCreateParams(),
        };

        Assert.Null(model.McpServers);
        Assert.False(model.RawData.ContainsKey("mcp_servers"));
        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
        Assert.Null(model.OutputConfig);
        Assert.False(model.RawData.ContainsKey("output_config"));
        Assert.Null(model.ServiceTier);
        Assert.False(model.RawData.ContainsKey("service_tier"));
        Assert.Null(model.StopSequences);
        Assert.False(model.RawData.ContainsKey("stop_sequences"));
        Assert.Null(model.Stream);
        Assert.False(model.RawData.ContainsKey("stream"));
        Assert.Null(model.System);
        Assert.False(model.RawData.ContainsKey("system"));
        Assert.Null(model.Thinking);
        Assert.False(model.RawData.ContainsKey("thinking"));
        Assert.Null(model.ToolChoice);
        Assert.False(model.RawData.ContainsKey("tool_choice"));
        Assert.Null(model.Tools);
        Assert.False(model.RawData.ContainsKey("tools"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Params
        {
            MaxTokens = 1024,
            Messages = [new Messages::BetaUserMessageParam("Hello, world")],
            Model = ModelsMessages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            Container = new Messages::BetaContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::BetaSkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            ContextManagement = new()
            {
                Edits =
                [
                    new Messages::BetaClearToolUses20250919Edit()
                    {
                        ClearAtLeast = new(0),
                        ClearToolInputs = true,
                        ExcludeTools = ["string"],
                        Keep = new(0),
                        Trigger = new Messages::BetaInputTokensTrigger(1),
                    },
                ],
            },
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            FallbackCreditToken = "x",
            Fallbacks = new Messages::Default(),
            InferenceGeo = "inference_geo",
            OutputFormat = new()
            {
                Schema = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            },
            Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
            ServerTimeoutMinutes = 15,
            Speed = Speed.Standard,
            Thread = new Messages::BetaThreadCreateParams(),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Params
        {
            MaxTokens = 1024,
            Messages = [new Messages::BetaUserMessageParam("Hello, world")],
            Model = ModelsMessages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            Container = new Messages::BetaContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::BetaSkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            ContextManagement = new()
            {
                Edits =
                [
                    new Messages::BetaClearToolUses20250919Edit()
                    {
                        ClearAtLeast = new(0),
                        ClearToolInputs = true,
                        ExcludeTools = ["string"],
                        Keep = new(0),
                        Trigger = new Messages::BetaInputTokensTrigger(1),
                    },
                ],
            },
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            FallbackCreditToken = "x",
            Fallbacks = new Messages::Default(),
            InferenceGeo = "inference_geo",
            OutputFormat = new()
            {
                Schema = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            },
            Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
            ServerTimeoutMinutes = 15,
            Speed = Speed.Standard,
            Thread = new Messages::BetaThreadCreateParams(),

            // Null should be interpreted as omitted for these properties
            McpServers = null,
            Metadata = null,
            OutputConfig = null,
            ServiceTier = null,
            StopSequences = null,
            Stream = null,
            System = null,
            Thinking = null,
            ToolChoice = null,
            Tools = null,
        };

        Assert.Null(model.McpServers);
        Assert.False(model.RawData.ContainsKey("mcp_servers"));
        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
        Assert.Null(model.OutputConfig);
        Assert.False(model.RawData.ContainsKey("output_config"));
        Assert.Null(model.ServiceTier);
        Assert.False(model.RawData.ContainsKey("service_tier"));
        Assert.Null(model.StopSequences);
        Assert.False(model.RawData.ContainsKey("stop_sequences"));
        Assert.Null(model.Stream);
        Assert.False(model.RawData.ContainsKey("stream"));
        Assert.Null(model.System);
        Assert.False(model.RawData.ContainsKey("system"));
        Assert.Null(model.Thinking);
        Assert.False(model.RawData.ContainsKey("thinking"));
        Assert.Null(model.ToolChoice);
        Assert.False(model.RawData.ContainsKey("tool_choice"));
        Assert.Null(model.Tools);
        Assert.False(model.RawData.ContainsKey("tools"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullInWithAreUnset_Works()
    {
        var model = new Params
        {
            MaxTokens = 1024,
            Messages = [new Messages::BetaUserMessageParam("Hello, world")],
            Model = ModelsMessages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            Container = new Messages::BetaContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::BetaSkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            ContextManagement = new()
            {
                Edits =
                [
                    new Messages::BetaClearToolUses20250919Edit()
                    {
                        ClearAtLeast = new(0),
                        ClearToolInputs = true,
                        ExcludeTools = ["string"],
                        Keep = new(0),
                        Trigger = new Messages::BetaInputTokensTrigger(1),
                    },
                ],
            },
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            FallbackCreditToken = "x",
            Fallbacks = new Messages::Default(),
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
                Effort = Messages::Effort.Low,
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
            Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
            ServerTimeoutMinutes = 15,
            ServiceTier = ServiceTier.Auto,
            Speed = Speed.Standard,
            StopSequences = ["string"],
            Stream = false,
            System = new(
                [
                    new Messages::BetaTextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Citations =
                        [
                            new Messages::BetaCitationCharLocationParam()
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
            Thinking = new Messages::BetaThinkingConfigAdaptive()
            {
                BlockBinding = new()
                {
                    PrefixMismatchBehavior = Messages::BetaThinkingPrefixMismatchBehavior.Error,
                },
                Display = Messages::Display.Summarized,
            },
            Thread = new Messages::BetaThreadCreateParams(),
            ToolChoice = new Messages::BetaToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new Messages::BetaTool()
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
                    AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                    Type = Messages::BetaToolType.Custom,
                },
            ],
        } with
        {
            // Null should be interpreted as omitted for these properties
            McpServers = null,
            Metadata = null,
            OutputConfig = null,
            ServiceTier = null,
            StopSequences = null,
            Stream = null,
            System = null,
            Thinking = null,
            ToolChoice = null,
            Tools = null,
        };

        Assert.Null(model.McpServers);
        Assert.False(model.RawData.ContainsKey("mcp_servers"));
        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
        Assert.Null(model.OutputConfig);
        Assert.False(model.RawData.ContainsKey("output_config"));
        Assert.Null(model.ServiceTier);
        Assert.False(model.RawData.ContainsKey("service_tier"));
        Assert.Null(model.StopSequences);
        Assert.False(model.RawData.ContainsKey("stop_sequences"));
        Assert.Null(model.Stream);
        Assert.False(model.RawData.ContainsKey("stream"));
        Assert.Null(model.System);
        Assert.False(model.RawData.ContainsKey("system"));
        Assert.Null(model.Thinking);
        Assert.False(model.RawData.ContainsKey("thinking"));
        Assert.Null(model.ToolChoice);
        Assert.False(model.RawData.ContainsKey("tool_choice"));
        Assert.Null(model.Tools);
        Assert.False(model.RawData.ContainsKey("tools"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Params
        {
            MaxTokens = 1024,
            Messages = [new Messages::BetaUserMessageParam("Hello, world")],
            Model = ModelsMessages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            Container = new Messages::BetaContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::BetaSkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            ContextManagement = new()
            {
                Edits =
                [
                    new Messages::BetaClearToolUses20250919Edit()
                    {
                        ClearAtLeast = new(0),
                        ClearToolInputs = true,
                        ExcludeTools = ["string"],
                        Keep = new(0),
                        Trigger = new Messages::BetaInputTokensTrigger(1),
                    },
                ],
            },
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            FallbackCreditToken = "x",
            Fallbacks = new Messages::Default(),
            InferenceGeo = "inference_geo",
            OutputFormat = new()
            {
                Schema = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            },
            Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
            ServerTimeoutMinutes = 15,
            Speed = Speed.Standard,
            Thread = new Messages::BetaThreadCreateParams(),

            // Null should be interpreted as omitted for these properties
            McpServers = null,
            Metadata = null,
            OutputConfig = null,
            ServiceTier = null,
            StopSequences = null,
            Stream = null,
            System = null,
            Thinking = null,
            ToolChoice = null,
            Tools = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Params
        {
            MaxTokens = 1024,
            Messages = [new Messages::BetaUserMessageParam("Hello, world")],
            Model = ModelsMessages::Model.ClaudeOpus5_5,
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
                Effort = Messages::Effort.Low,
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
            Stream = false,
            System = new(
                [
                    new Messages::BetaTextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Citations =
                        [
                            new Messages::BetaCitationCharLocationParam()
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
            Thinking = new Messages::BetaThinkingConfigAdaptive()
            {
                BlockBinding = new()
                {
                    PrefixMismatchBehavior = Messages::BetaThinkingPrefixMismatchBehavior.Error,
                },
                Display = Messages::Display.Summarized,
            },
            ToolChoice = new Messages::BetaToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new Messages::BetaTool()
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
                    AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                    Type = Messages::BetaToolType.Custom,
                },
            ],
        };

        Assert.Null(model.BillingPolicy);
        Assert.False(model.RawData.ContainsKey("billing_policy"));
        Assert.Null(model.CacheControl);
        Assert.False(model.RawData.ContainsKey("cache_control"));
        Assert.Null(model.Compaction);
        Assert.False(model.RawData.ContainsKey("compaction"));
        Assert.Null(model.Container);
        Assert.False(model.RawData.ContainsKey("container"));
        Assert.Null(model.ContextManagement);
        Assert.False(model.RawData.ContainsKey("context_management"));
        Assert.Null(model.Diagnostics);
        Assert.False(model.RawData.ContainsKey("diagnostics"));
        Assert.Null(model.FallbackCreditToken);
        Assert.False(model.RawData.ContainsKey("fallback_credit_token"));
        Assert.Null(model.Fallbacks);
        Assert.False(model.RawData.ContainsKey("fallbacks"));
        Assert.Null(model.InferenceGeo);
        Assert.False(model.RawData.ContainsKey("inference_geo"));
        Assert.Null(model.OutputFormat);
        Assert.False(model.RawData.ContainsKey("output_format"));
        Assert.Null(model.Resumption);
        Assert.False(model.RawData.ContainsKey("resumption"));
        Assert.Null(model.ServerTimeoutMinutes);
        Assert.False(model.RawData.ContainsKey("server_timeout_minutes"));
        Assert.Null(model.Speed);
        Assert.False(model.RawData.ContainsKey("speed"));
        Assert.Null(model.Thread);
        Assert.False(model.RawData.ContainsKey("thread"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Params
        {
            MaxTokens = 1024,
            Messages = [new Messages::BetaUserMessageParam("Hello, world")],
            Model = ModelsMessages::Model.ClaudeOpus5_5,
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
                Effort = Messages::Effort.Low,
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
            Stream = false,
            System = new(
                [
                    new Messages::BetaTextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Citations =
                        [
                            new Messages::BetaCitationCharLocationParam()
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
            Thinking = new Messages::BetaThinkingConfigAdaptive()
            {
                BlockBinding = new()
                {
                    PrefixMismatchBehavior = Messages::BetaThinkingPrefixMismatchBehavior.Error,
                },
                Display = Messages::Display.Summarized,
            },
            ToolChoice = new Messages::BetaToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new Messages::BetaTool()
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
                    AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                    Type = Messages::BetaToolType.Custom,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Params
        {
            MaxTokens = 1024,
            Messages = [new Messages::BetaUserMessageParam("Hello, world")],
            Model = ModelsMessages::Model.ClaudeOpus5_5,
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
                Effort = Messages::Effort.Low,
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
            Stream = false,
            System = new(
                [
                    new Messages::BetaTextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Citations =
                        [
                            new Messages::BetaCitationCharLocationParam()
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
            Thinking = new Messages::BetaThinkingConfigAdaptive()
            {
                BlockBinding = new()
                {
                    PrefixMismatchBehavior = Messages::BetaThinkingPrefixMismatchBehavior.Error,
                },
                Display = Messages::Display.Summarized,
            },
            ToolChoice = new Messages::BetaToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new Messages::BetaTool()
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
                    AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                    Type = Messages::BetaToolType.Custom,
                },
            ],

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

        Assert.Null(model.BillingPolicy);
        Assert.True(model.RawData.ContainsKey("billing_policy"));
        Assert.Null(model.CacheControl);
        Assert.True(model.RawData.ContainsKey("cache_control"));
        Assert.Null(model.Compaction);
        Assert.True(model.RawData.ContainsKey("compaction"));
        Assert.Null(model.Container);
        Assert.True(model.RawData.ContainsKey("container"));
        Assert.Null(model.ContextManagement);
        Assert.True(model.RawData.ContainsKey("context_management"));
        Assert.Null(model.Diagnostics);
        Assert.True(model.RawData.ContainsKey("diagnostics"));
        Assert.Null(model.FallbackCreditToken);
        Assert.True(model.RawData.ContainsKey("fallback_credit_token"));
        Assert.Null(model.Fallbacks);
        Assert.True(model.RawData.ContainsKey("fallbacks"));
        Assert.Null(model.InferenceGeo);
        Assert.True(model.RawData.ContainsKey("inference_geo"));
        Assert.Null(model.OutputFormat);
        Assert.True(model.RawData.ContainsKey("output_format"));
        Assert.Null(model.Resumption);
        Assert.True(model.RawData.ContainsKey("resumption"));
        Assert.Null(model.ServerTimeoutMinutes);
        Assert.True(model.RawData.ContainsKey("server_timeout_minutes"));
        Assert.Null(model.Speed);
        Assert.True(model.RawData.ContainsKey("speed"));
        Assert.Null(model.Thread);
        Assert.True(model.RawData.ContainsKey("thread"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Params
        {
            MaxTokens = 1024,
            Messages = [new Messages::BetaUserMessageParam("Hello, world")],
            Model = ModelsMessages::Model.ClaudeOpus5_5,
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
                Effort = Messages::Effort.Low,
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
            Stream = false,
            System = new(
                [
                    new Messages::BetaTextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Citations =
                        [
                            new Messages::BetaCitationCharLocationParam()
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
            Thinking = new Messages::BetaThinkingConfigAdaptive()
            {
                BlockBinding = new()
                {
                    PrefixMismatchBehavior = Messages::BetaThinkingPrefixMismatchBehavior.Error,
                },
                Display = Messages::Display.Summarized,
            },
            ToolChoice = new Messages::BetaToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new Messages::BetaTool()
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
                    AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                    Type = Messages::BetaToolType.Custom,
                },
            ],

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

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Params
        {
            MaxTokens = 1024,
            Messages = [new Messages::BetaUserMessageParam("Hello, world")],
            Model = ModelsMessages::Model.ClaudeOpus5_5,
            BillingPolicy = new() { BillTo = Messages::BetaBillTo.Self },
            CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
            Compaction = new() { Instructions = "instructions" },
            Container = new Messages::BetaContainerParams()
            {
                ID = "id",
                Skills =
                [
                    new()
                    {
                        SkillID = "pdf",
                        Type = Messages::BetaSkillParamsType.Anthropic,
                        Version = "latest",
                    },
                ],
            },
            ContextManagement = new()
            {
                Edits =
                [
                    new Messages::BetaClearToolUses20250919Edit()
                    {
                        ClearAtLeast = new(0),
                        ClearToolInputs = true,
                        ExcludeTools = ["string"],
                        Keep = new(0),
                        Trigger = new Messages::BetaInputTokensTrigger(1),
                    },
                ],
            },
            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
            FallbackCreditToken = "x",
            Fallbacks = new Messages::Default(),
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
                Effort = Messages::Effort.Low,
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
            Resumption = new Messages::BetaResumptionEnabled() { Token = "token" },
            ServerTimeoutMinutes = 15,
            ServiceTier = ServiceTier.Auto,
            Speed = Speed.Standard,
            StopSequences = ["string"],
            Stream = false,
            System = new(
                [
                    new Messages::BetaTextBlockParam()
                    {
                        Text = "Today's date is 2024-06-01.",
                        CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                        Citations =
                        [
                            new Messages::BetaCitationCharLocationParam()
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
            Thinking = new Messages::BetaThinkingConfigAdaptive()
            {
                BlockBinding = new()
                {
                    PrefixMismatchBehavior = Messages::BetaThinkingPrefixMismatchBehavior.Error,
                },
                Display = Messages::Display.Summarized,
            },
            Thread = new Messages::BetaThreadCreateParams(),
            ToolChoice = new Messages::BetaToolChoiceAuto() { DisableParallelToolUse = true },
            Tools =
            [
                new Messages::BetaTool()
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
                    AllowedCallers = [Messages::BetaToolAllowedCaller.Direct],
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
                    Type = Messages::BetaToolType.Custom,
                },
            ],
        };

        Params copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ContainerTest : TestBase
{
    [Fact]
    public void BetaContainerParamsValidationWorks()
    {
        Container value = new Messages::BetaContainerParams()
        {
            ID = "id",
            Skills =
            [
                new()
                {
                    SkillID = "pdf",
                    Type = Messages::BetaSkillParamsType.Anthropic,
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
        Container value = new Messages::BetaContainerParams()
        {
            ID = "id",
            Skills =
            [
                new()
                {
                    SkillID = "pdf",
                    Type = Messages::BetaSkillParamsType.Anthropic,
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
        FallbackCreditToken value = new Messages::BetaFallbackCreditTokenParam()
        {
            Token = "x",
            Mode = Messages::Mode.Strict,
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
        FallbackCreditToken value = new Messages::BetaFallbackCreditTokenParam()
        {
            Token = "x",
            Mode = Messages::Mode.Strict,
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

public class ParamsSystemTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        ParamsSystem value = "string";
        value.Validate();
    }

    [Fact]
    public void BetaTextBlockParamsValidationWorks()
    {
        ParamsSystem value = new(
            [
                new Messages::BetaTextBlockParam()
                {
                    Text = "x",
                    CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                    Citations =
                    [
                        new Messages::BetaCitationCharLocationParam()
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
        ParamsSystem value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ParamsSystem>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaTextBlockParamsSerializationRoundtripWorks()
    {
        ParamsSystem value = new(
            [
                new Messages::BetaTextBlockParam()
                {
                    Text = "x",
                    CacheControl = new() { Ttl = Messages::Ttl.Ttl5m },
                    Citations =
                    [
                        new Messages::BetaCitationCharLocationParam()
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
        var deserialized = JsonSerializer.Deserialize<ParamsSystem>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
