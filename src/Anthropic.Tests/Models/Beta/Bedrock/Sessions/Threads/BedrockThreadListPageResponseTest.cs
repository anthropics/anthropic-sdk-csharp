using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Agents;
using Anthropic.Models.Beta.Bedrock.Sessions;
using Anthropic.Models.Beta.Bedrock.Sessions.Threads;
using Anthropic.Models.Beta.Sessions.Threads;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Threads;

public class BedrockThreadListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BedrockThreadListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                    Agent = new BetaManagedAgentsBedrockSessionThreadAgent()
                    {
                        ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                        Description = "A focused research subagent.",
                        McpServers = [],
                        Model = new()
                        {
                            ID = BetaManagedAgentsModel.ClaudeFable5_2,
                            Effort = new BetaManagedAgentsEffortLow(),
                            InferenceGeo = "inference_geo",
                            Speed = Speed.Standard,
                        },
                        Name = "Researcher",
                        Skills = [],
                        System =
                            "You are a research subagent that gathers and summarises sources for the coordinating agent.",
                        Tools =
                        [
                            new BetaManagedAgentsAgentToolset20260401()
                            {
                                Configs = [],
                                DefaultConfig = new()
                                {
                                    Enabled = true,
                                    PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                                },
                            },
                        ],
                        Version = 1,
                    },
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    ParentThreadID = null,
                    SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                    Stats = new()
                    {
                        ActiveSeconds = 0,
                        DurationSeconds = 0,
                        StartupSeconds = 0,
                    },
                    Status = BetaManagedAgentsSessionThreadStatus.Idle,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Usage = new()
                    {
                        ActiveSeconds = 0,
                        CacheCreation = new()
                        {
                            Ephemeral1hInputTokens = 0,
                            Ephemeral5mInputTokens = 0,
                        },
                        CacheReadInputTokens = 0,
                        InputTokens = 0,
                        ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                        OutputTokens = 0,
                        ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
                    },
                },
            ],
            NextPage = "page_N",
        };

        List<BetaManagedAgentsBedrockSessionThread> expectedData =
        [
            new()
            {
                ID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                Agent = new BetaManagedAgentsBedrockSessionThreadAgent()
                {
                    ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                    Description = "A focused research subagent.",
                    McpServers = [],
                    Model = new()
                    {
                        ID = BetaManagedAgentsModel.ClaudeFable5_2,
                        Effort = new BetaManagedAgentsEffortLow(),
                        InferenceGeo = "inference_geo",
                        Speed = Speed.Standard,
                    },
                    Name = "Researcher",
                    Skills = [],
                    System =
                        "You are a research subagent that gathers and summarises sources for the coordinating agent.",
                    Tools =
                    [
                        new BetaManagedAgentsAgentToolset20260401()
                        {
                            Configs = [],
                            DefaultConfig = new()
                            {
                                Enabled = true,
                                PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                            },
                        },
                    ],
                    Version = 1,
                },
                ArchivedAt = null,
                CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                ParentThreadID = null,
                SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                Stats = new()
                {
                    ActiveSeconds = 0,
                    DurationSeconds = 0,
                    StartupSeconds = 0,
                },
                Status = BetaManagedAgentsSessionThreadStatus.Idle,
                UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                Usage = new()
                {
                    ActiveSeconds = 0,
                    CacheCreation = new()
                    {
                        Ephemeral1hInputTokens = 0,
                        Ephemeral5mInputTokens = 0,
                    },
                    CacheReadInputTokens = 0,
                    InputTokens = 0,
                    ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                    OutputTokens = 0,
                    ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
                },
            },
        ];
        string expectedNextPage = "page_N";

        Assert.Equal(expectedData.Count, model.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], model.Data[i]);
        }
        Assert.Equal(expectedNextPage, model.NextPage);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BedrockThreadListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                    Agent = new BetaManagedAgentsBedrockSessionThreadAgent()
                    {
                        ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                        Description = "A focused research subagent.",
                        McpServers = [],
                        Model = new()
                        {
                            ID = BetaManagedAgentsModel.ClaudeFable5_2,
                            Effort = new BetaManagedAgentsEffortLow(),
                            InferenceGeo = "inference_geo",
                            Speed = Speed.Standard,
                        },
                        Name = "Researcher",
                        Skills = [],
                        System =
                            "You are a research subagent that gathers and summarises sources for the coordinating agent.",
                        Tools =
                        [
                            new BetaManagedAgentsAgentToolset20260401()
                            {
                                Configs = [],
                                DefaultConfig = new()
                                {
                                    Enabled = true,
                                    PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                                },
                            },
                        ],
                        Version = 1,
                    },
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    ParentThreadID = null,
                    SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                    Stats = new()
                    {
                        ActiveSeconds = 0,
                        DurationSeconds = 0,
                        StartupSeconds = 0,
                    },
                    Status = BetaManagedAgentsSessionThreadStatus.Idle,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Usage = new()
                    {
                        ActiveSeconds = 0,
                        CacheCreation = new()
                        {
                            Ephemeral1hInputTokens = 0,
                            Ephemeral5mInputTokens = 0,
                        },
                        CacheReadInputTokens = 0,
                        InputTokens = 0,
                        ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                        OutputTokens = 0,
                        ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
                    },
                },
            ],
            NextPage = "page_N",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BedrockThreadListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BedrockThreadListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                    Agent = new BetaManagedAgentsBedrockSessionThreadAgent()
                    {
                        ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                        Description = "A focused research subagent.",
                        McpServers = [],
                        Model = new()
                        {
                            ID = BetaManagedAgentsModel.ClaudeFable5_2,
                            Effort = new BetaManagedAgentsEffortLow(),
                            InferenceGeo = "inference_geo",
                            Speed = Speed.Standard,
                        },
                        Name = "Researcher",
                        Skills = [],
                        System =
                            "You are a research subagent that gathers and summarises sources for the coordinating agent.",
                        Tools =
                        [
                            new BetaManagedAgentsAgentToolset20260401()
                            {
                                Configs = [],
                                DefaultConfig = new()
                                {
                                    Enabled = true,
                                    PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                                },
                            },
                        ],
                        Version = 1,
                    },
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    ParentThreadID = null,
                    SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                    Stats = new()
                    {
                        ActiveSeconds = 0,
                        DurationSeconds = 0,
                        StartupSeconds = 0,
                    },
                    Status = BetaManagedAgentsSessionThreadStatus.Idle,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Usage = new()
                    {
                        ActiveSeconds = 0,
                        CacheCreation = new()
                        {
                            Ephemeral1hInputTokens = 0,
                            Ephemeral5mInputTokens = 0,
                        },
                        CacheReadInputTokens = 0,
                        InputTokens = 0,
                        ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                        OutputTokens = 0,
                        ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
                    },
                },
            ],
            NextPage = "page_N",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BedrockThreadListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<BetaManagedAgentsBedrockSessionThread> expectedData =
        [
            new()
            {
                ID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                Agent = new BetaManagedAgentsBedrockSessionThreadAgent()
                {
                    ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                    Description = "A focused research subagent.",
                    McpServers = [],
                    Model = new()
                    {
                        ID = BetaManagedAgentsModel.ClaudeFable5_2,
                        Effort = new BetaManagedAgentsEffortLow(),
                        InferenceGeo = "inference_geo",
                        Speed = Speed.Standard,
                    },
                    Name = "Researcher",
                    Skills = [],
                    System =
                        "You are a research subagent that gathers and summarises sources for the coordinating agent.",
                    Tools =
                    [
                        new BetaManagedAgentsAgentToolset20260401()
                        {
                            Configs = [],
                            DefaultConfig = new()
                            {
                                Enabled = true,
                                PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                            },
                        },
                    ],
                    Version = 1,
                },
                ArchivedAt = null,
                CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                ParentThreadID = null,
                SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                Stats = new()
                {
                    ActiveSeconds = 0,
                    DurationSeconds = 0,
                    StartupSeconds = 0,
                },
                Status = BetaManagedAgentsSessionThreadStatus.Idle,
                UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                Usage = new()
                {
                    ActiveSeconds = 0,
                    CacheCreation = new()
                    {
                        Ephemeral1hInputTokens = 0,
                        Ephemeral5mInputTokens = 0,
                    },
                    CacheReadInputTokens = 0,
                    InputTokens = 0,
                    ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                    OutputTokens = 0,
                    ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
                },
            },
        ];
        string expectedNextPage = "page_N";

        Assert.Equal(expectedData.Count, deserialized.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], deserialized.Data[i]);
        }
        Assert.Equal(expectedNextPage, deserialized.NextPage);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BedrockThreadListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                    Agent = new BetaManagedAgentsBedrockSessionThreadAgent()
                    {
                        ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                        Description = "A focused research subagent.",
                        McpServers = [],
                        Model = new()
                        {
                            ID = BetaManagedAgentsModel.ClaudeFable5_2,
                            Effort = new BetaManagedAgentsEffortLow(),
                            InferenceGeo = "inference_geo",
                            Speed = Speed.Standard,
                        },
                        Name = "Researcher",
                        Skills = [],
                        System =
                            "You are a research subagent that gathers and summarises sources for the coordinating agent.",
                        Tools =
                        [
                            new BetaManagedAgentsAgentToolset20260401()
                            {
                                Configs = [],
                                DefaultConfig = new()
                                {
                                    Enabled = true,
                                    PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                                },
                            },
                        ],
                        Version = 1,
                    },
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    ParentThreadID = null,
                    SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                    Stats = new()
                    {
                        ActiveSeconds = 0,
                        DurationSeconds = 0,
                        StartupSeconds = 0,
                    },
                    Status = BetaManagedAgentsSessionThreadStatus.Idle,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Usage = new()
                    {
                        ActiveSeconds = 0,
                        CacheCreation = new()
                        {
                            Ephemeral1hInputTokens = 0,
                            Ephemeral5mInputTokens = 0,
                        },
                        CacheReadInputTokens = 0,
                        InputTokens = 0,
                        ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                        OutputTokens = 0,
                        ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
                    },
                },
            ],
            NextPage = "page_N",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BedrockThreadListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                    Agent = new BetaManagedAgentsBedrockSessionThreadAgent()
                    {
                        ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                        Description = "A focused research subagent.",
                        McpServers = [],
                        Model = new()
                        {
                            ID = BetaManagedAgentsModel.ClaudeFable5_2,
                            Effort = new BetaManagedAgentsEffortLow(),
                            InferenceGeo = "inference_geo",
                            Speed = Speed.Standard,
                        },
                        Name = "Researcher",
                        Skills = [],
                        System =
                            "You are a research subagent that gathers and summarises sources for the coordinating agent.",
                        Tools =
                        [
                            new BetaManagedAgentsAgentToolset20260401()
                            {
                                Configs = [],
                                DefaultConfig = new()
                                {
                                    Enabled = true,
                                    PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                                },
                            },
                        ],
                        Version = 1,
                    },
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    ParentThreadID = null,
                    SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                    Stats = new()
                    {
                        ActiveSeconds = 0,
                        DurationSeconds = 0,
                        StartupSeconds = 0,
                    },
                    Status = BetaManagedAgentsSessionThreadStatus.Idle,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Usage = new()
                    {
                        ActiveSeconds = 0,
                        CacheCreation = new()
                        {
                            Ephemeral1hInputTokens = 0,
                            Ephemeral5mInputTokens = 0,
                        },
                        CacheReadInputTokens = 0,
                        InputTokens = 0,
                        ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                        OutputTokens = 0,
                        ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
                    },
                },
            ],
        };

        Assert.Null(model.NextPage);
        Assert.False(model.RawData.ContainsKey("next_page"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new BedrockThreadListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                    Agent = new BetaManagedAgentsBedrockSessionThreadAgent()
                    {
                        ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                        Description = "A focused research subagent.",
                        McpServers = [],
                        Model = new()
                        {
                            ID = BetaManagedAgentsModel.ClaudeFable5_2,
                            Effort = new BetaManagedAgentsEffortLow(),
                            InferenceGeo = "inference_geo",
                            Speed = Speed.Standard,
                        },
                        Name = "Researcher",
                        Skills = [],
                        System =
                            "You are a research subagent that gathers and summarises sources for the coordinating agent.",
                        Tools =
                        [
                            new BetaManagedAgentsAgentToolset20260401()
                            {
                                Configs = [],
                                DefaultConfig = new()
                                {
                                    Enabled = true,
                                    PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                                },
                            },
                        ],
                        Version = 1,
                    },
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    ParentThreadID = null,
                    SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                    Stats = new()
                    {
                        ActiveSeconds = 0,
                        DurationSeconds = 0,
                        StartupSeconds = 0,
                    },
                    Status = BetaManagedAgentsSessionThreadStatus.Idle,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Usage = new()
                    {
                        ActiveSeconds = 0,
                        CacheCreation = new()
                        {
                            Ephemeral1hInputTokens = 0,
                            Ephemeral5mInputTokens = 0,
                        },
                        CacheReadInputTokens = 0,
                        InputTokens = 0,
                        ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                        OutputTokens = 0,
                        ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
                    },
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new BedrockThreadListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                    Agent = new BetaManagedAgentsBedrockSessionThreadAgent()
                    {
                        ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                        Description = "A focused research subagent.",
                        McpServers = [],
                        Model = new()
                        {
                            ID = BetaManagedAgentsModel.ClaudeFable5_2,
                            Effort = new BetaManagedAgentsEffortLow(),
                            InferenceGeo = "inference_geo",
                            Speed = Speed.Standard,
                        },
                        Name = "Researcher",
                        Skills = [],
                        System =
                            "You are a research subagent that gathers and summarises sources for the coordinating agent.",
                        Tools =
                        [
                            new BetaManagedAgentsAgentToolset20260401()
                            {
                                Configs = [],
                                DefaultConfig = new()
                                {
                                    Enabled = true,
                                    PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                                },
                            },
                        ],
                        Version = 1,
                    },
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    ParentThreadID = null,
                    SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                    Stats = new()
                    {
                        ActiveSeconds = 0,
                        DurationSeconds = 0,
                        StartupSeconds = 0,
                    },
                    Status = BetaManagedAgentsSessionThreadStatus.Idle,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Usage = new()
                    {
                        ActiveSeconds = 0,
                        CacheCreation = new()
                        {
                            Ephemeral1hInputTokens = 0,
                            Ephemeral5mInputTokens = 0,
                        },
                        CacheReadInputTokens = 0,
                        InputTokens = 0,
                        ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                        OutputTokens = 0,
                        ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
                    },
                },
            ],

            // Null should be interpreted as omitted for these properties
            NextPage = null,
        };

        Assert.Null(model.NextPage);
        Assert.False(model.RawData.ContainsKey("next_page"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullInWithAreUnset_Works()
    {
        var model = new BedrockThreadListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                    Agent = new BetaManagedAgentsBedrockSessionThreadAgent()
                    {
                        ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                        Description = "A focused research subagent.",
                        McpServers = [],
                        Model = new()
                        {
                            ID = BetaManagedAgentsModel.ClaudeFable5_2,
                            Effort = new BetaManagedAgentsEffortLow(),
                            InferenceGeo = "inference_geo",
                            Speed = Speed.Standard,
                        },
                        Name = "Researcher",
                        Skills = [],
                        System =
                            "You are a research subagent that gathers and summarises sources for the coordinating agent.",
                        Tools =
                        [
                            new BetaManagedAgentsAgentToolset20260401()
                            {
                                Configs = [],
                                DefaultConfig = new()
                                {
                                    Enabled = true,
                                    PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                                },
                            },
                        ],
                        Version = 1,
                    },
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    ParentThreadID = null,
                    SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                    Stats = new()
                    {
                        ActiveSeconds = 0,
                        DurationSeconds = 0,
                        StartupSeconds = 0,
                    },
                    Status = BetaManagedAgentsSessionThreadStatus.Idle,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Usage = new()
                    {
                        ActiveSeconds = 0,
                        CacheCreation = new()
                        {
                            Ephemeral1hInputTokens = 0,
                            Ephemeral5mInputTokens = 0,
                        },
                        CacheReadInputTokens = 0,
                        InputTokens = 0,
                        ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                        OutputTokens = 0,
                        ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
                    },
                },
            ],
            NextPage = "page_N",
        } with
        {
            // Null should be interpreted as omitted for these properties
            NextPage = null,
        };

        Assert.Null(model.NextPage);
        Assert.False(model.RawData.ContainsKey("next_page"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BedrockThreadListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                    Agent = new BetaManagedAgentsBedrockSessionThreadAgent()
                    {
                        ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                        Description = "A focused research subagent.",
                        McpServers = [],
                        Model = new()
                        {
                            ID = BetaManagedAgentsModel.ClaudeFable5_2,
                            Effort = new BetaManagedAgentsEffortLow(),
                            InferenceGeo = "inference_geo",
                            Speed = Speed.Standard,
                        },
                        Name = "Researcher",
                        Skills = [],
                        System =
                            "You are a research subagent that gathers and summarises sources for the coordinating agent.",
                        Tools =
                        [
                            new BetaManagedAgentsAgentToolset20260401()
                            {
                                Configs = [],
                                DefaultConfig = new()
                                {
                                    Enabled = true,
                                    PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                                },
                            },
                        ],
                        Version = 1,
                    },
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    ParentThreadID = null,
                    SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                    Stats = new()
                    {
                        ActiveSeconds = 0,
                        DurationSeconds = 0,
                        StartupSeconds = 0,
                    },
                    Status = BetaManagedAgentsSessionThreadStatus.Idle,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Usage = new()
                    {
                        ActiveSeconds = 0,
                        CacheCreation = new()
                        {
                            Ephemeral1hInputTokens = 0,
                            Ephemeral5mInputTokens = 0,
                        },
                        CacheReadInputTokens = 0,
                        InputTokens = 0,
                        ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                        OutputTokens = 0,
                        ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
                    },
                },
            ],

            // Null should be interpreted as omitted for these properties
            NextPage = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BedrockThreadListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                    Agent = new BetaManagedAgentsBedrockSessionThreadAgent()
                    {
                        ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                        Description = "A focused research subagent.",
                        McpServers = [],
                        Model = new()
                        {
                            ID = BetaManagedAgentsModel.ClaudeFable5_2,
                            Effort = new BetaManagedAgentsEffortLow(),
                            InferenceGeo = "inference_geo",
                            Speed = Speed.Standard,
                        },
                        Name = "Researcher",
                        Skills = [],
                        System =
                            "You are a research subagent that gathers and summarises sources for the coordinating agent.",
                        Tools =
                        [
                            new BetaManagedAgentsAgentToolset20260401()
                            {
                                Configs = [],
                                DefaultConfig = new()
                                {
                                    Enabled = true,
                                    PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                                },
                            },
                        ],
                        Version = 1,
                    },
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    ParentThreadID = null,
                    SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                    Stats = new()
                    {
                        ActiveSeconds = 0,
                        DurationSeconds = 0,
                        StartupSeconds = 0,
                    },
                    Status = BetaManagedAgentsSessionThreadStatus.Idle,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Usage = new()
                    {
                        ActiveSeconds = 0,
                        CacheCreation = new()
                        {
                            Ephemeral1hInputTokens = 0,
                            Ephemeral5mInputTokens = 0,
                        },
                        CacheReadInputTokens = 0,
                        InputTokens = 0,
                        ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                        OutputTokens = 0,
                        ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
                    },
                },
            ],
            NextPage = "page_N",
        };

        BedrockThreadListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
