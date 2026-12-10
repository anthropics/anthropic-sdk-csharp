using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Agents;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Bedrock.Sessions;
using Anthropic.Models.Beta.Sessions;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions;

public class BetaManagedAgentsBedrockSessionUpdatedEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionUpdatedEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Agent = new()
            {
                ID = "id",
                Description = "description",
                McpServers =
                [
                    new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                    {
                        GatewayArn =
                            "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                        Name = "example-mcp",
                    },
                ],
                Model = new()
                {
                    ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                    Effort = new BetaManagedAgentsEffortLow(),
                    InferenceGeo = "inference_geo",
                    Speed = Speed.Standard,
                },
                Multiagent = new BetaManagedAgentsBedrockSessionMultiagentCoordinator(
                    [
                        new BetaManagedAgentsBedrockSessionThreadAgent()
                        {
                            ID = "id",
                            Description = "description",
                            McpServers =
                            [
                                new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                                {
                                    GatewayArn =
                                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                                    Name = "example-mcp",
                                },
                            ],
                            Model = new()
                            {
                                ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                                Effort = new BetaManagedAgentsEffortLow(),
                                InferenceGeo = "inference_geo",
                                Speed = Speed.Standard,
                            },
                            Name = "name",
                            Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                            System = "system",
                            Tools =
                            [
                                new BetaManagedAgentsAgentToolset20260401()
                                {
                                    Configs =
                                    [
                                        new BetaManagedAgentsBashToolConfig()
                                        {
                                            Enabled = true,
                                            PermissionPolicy =
                                                new BetaManagedAgentsAlwaysAllowPolicy(),
                                        },
                                    ],
                                    DefaultConfig = new()
                                    {
                                        Enabled = true,
                                        PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                                    },
                                },
                            ],
                            Version = 0,
                        },
                    ]
                ),
                Name = "name",
                Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                System = "system",
                Tools =
                [
                    new BetaManagedAgentsAgentToolset20260401()
                    {
                        Configs =
                        [
                            new BetaManagedAgentsBashToolConfig()
                            {
                                Enabled = true,
                                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                            },
                        ],
                        DefaultConfig = new()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                        },
                    },
                ],
                Version = 0,
            },
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Title = "title",
        };

        string expectedID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        BetaManagedAgentsCallerIdentity expectedSentBy = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn:aws:iam::111122223333:role/ExampleRole",
            RoleID = "AROAEXAMPLEID",
        };
        JsonElement expectedType = JsonSerializer.SerializeToElement("session.updated");
        BetaManagedAgentsBedrockSessionAgent expectedAgent = new()
        {
            ID = "id",
            Description = "description",
            McpServers =
            [
                new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Model = new()
            {
                ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                Effort = new BetaManagedAgentsEffortLow(),
                InferenceGeo = "inference_geo",
                Speed = Speed.Standard,
            },
            Multiagent = new BetaManagedAgentsBedrockSessionMultiagentCoordinator(
                [
                    new BetaManagedAgentsBedrockSessionThreadAgent()
                    {
                        ID = "id",
                        Description = "description",
                        McpServers =
                        [
                            new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                            {
                                GatewayArn =
                                    "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                                Name = "example-mcp",
                            },
                        ],
                        Model = new()
                        {
                            ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                            Effort = new BetaManagedAgentsEffortLow(),
                            InferenceGeo = "inference_geo",
                            Speed = Speed.Standard,
                        },
                        Name = "name",
                        Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                        System = "system",
                        Tools =
                        [
                            new BetaManagedAgentsAgentToolset20260401()
                            {
                                Configs =
                                [
                                    new BetaManagedAgentsBashToolConfig()
                                    {
                                        Enabled = true,
                                        PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                                    },
                                ],
                                DefaultConfig = new()
                                {
                                    Enabled = true,
                                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                                },
                            },
                        ],
                        Version = 0,
                    },
                ]
            ),
            Name = "name",
            Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
            System = "system",
            Tools =
            [
                new BetaManagedAgentsAgentToolset20260401()
                {
                    Configs =
                    [
                        new BetaManagedAgentsBashToolConfig()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                        },
                    ],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                    },
                },
            ],
            Version = 0,
        };
        BetaManagedAgentsBudgetLimit expectedBudget = new(
            new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }
        );
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        string expectedTitle = "title";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedProcessedAt, model.ProcessedAt);
        Assert.Equal(expectedSentBy, model.SentBy);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedAgent, model.Agent);
        Assert.Equal(expectedBudget, model.Budget);
        Assert.NotNull(model.Metadata);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedTitle, model.Title);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionUpdatedEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Agent = new()
            {
                ID = "id",
                Description = "description",
                McpServers =
                [
                    new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                    {
                        GatewayArn =
                            "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                        Name = "example-mcp",
                    },
                ],
                Model = new()
                {
                    ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                    Effort = new BetaManagedAgentsEffortLow(),
                    InferenceGeo = "inference_geo",
                    Speed = Speed.Standard,
                },
                Multiagent = new BetaManagedAgentsBedrockSessionMultiagentCoordinator(
                    [
                        new BetaManagedAgentsBedrockSessionThreadAgent()
                        {
                            ID = "id",
                            Description = "description",
                            McpServers =
                            [
                                new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                                {
                                    GatewayArn =
                                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                                    Name = "example-mcp",
                                },
                            ],
                            Model = new()
                            {
                                ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                                Effort = new BetaManagedAgentsEffortLow(),
                                InferenceGeo = "inference_geo",
                                Speed = Speed.Standard,
                            },
                            Name = "name",
                            Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                            System = "system",
                            Tools =
                            [
                                new BetaManagedAgentsAgentToolset20260401()
                                {
                                    Configs =
                                    [
                                        new BetaManagedAgentsBashToolConfig()
                                        {
                                            Enabled = true,
                                            PermissionPolicy =
                                                new BetaManagedAgentsAlwaysAllowPolicy(),
                                        },
                                    ],
                                    DefaultConfig = new()
                                    {
                                        Enabled = true,
                                        PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                                    },
                                },
                            ],
                            Version = 0,
                        },
                    ]
                ),
                Name = "name",
                Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                System = "system",
                Tools =
                [
                    new BetaManagedAgentsAgentToolset20260401()
                    {
                        Configs =
                        [
                            new BetaManagedAgentsBashToolConfig()
                            {
                                Enabled = true,
                                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                            },
                        ],
                        DefaultConfig = new()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                        },
                    },
                ],
                Version = 0,
            },
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Title = "title",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionUpdatedEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionUpdatedEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Agent = new()
            {
                ID = "id",
                Description = "description",
                McpServers =
                [
                    new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                    {
                        GatewayArn =
                            "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                        Name = "example-mcp",
                    },
                ],
                Model = new()
                {
                    ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                    Effort = new BetaManagedAgentsEffortLow(),
                    InferenceGeo = "inference_geo",
                    Speed = Speed.Standard,
                },
                Multiagent = new BetaManagedAgentsBedrockSessionMultiagentCoordinator(
                    [
                        new BetaManagedAgentsBedrockSessionThreadAgent()
                        {
                            ID = "id",
                            Description = "description",
                            McpServers =
                            [
                                new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                                {
                                    GatewayArn =
                                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                                    Name = "example-mcp",
                                },
                            ],
                            Model = new()
                            {
                                ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                                Effort = new BetaManagedAgentsEffortLow(),
                                InferenceGeo = "inference_geo",
                                Speed = Speed.Standard,
                            },
                            Name = "name",
                            Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                            System = "system",
                            Tools =
                            [
                                new BetaManagedAgentsAgentToolset20260401()
                                {
                                    Configs =
                                    [
                                        new BetaManagedAgentsBashToolConfig()
                                        {
                                            Enabled = true,
                                            PermissionPolicy =
                                                new BetaManagedAgentsAlwaysAllowPolicy(),
                                        },
                                    ],
                                    DefaultConfig = new()
                                    {
                                        Enabled = true,
                                        PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                                    },
                                },
                            ],
                            Version = 0,
                        },
                    ]
                ),
                Name = "name",
                Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                System = "system",
                Tools =
                [
                    new BetaManagedAgentsAgentToolset20260401()
                    {
                        Configs =
                        [
                            new BetaManagedAgentsBashToolConfig()
                            {
                                Enabled = true,
                                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                            },
                        ],
                        DefaultConfig = new()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                        },
                    },
                ],
                Version = 0,
            },
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Title = "title",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionUpdatedEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        BetaManagedAgentsCallerIdentity expectedSentBy = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn:aws:iam::111122223333:role/ExampleRole",
            RoleID = "AROAEXAMPLEID",
        };
        JsonElement expectedType = JsonSerializer.SerializeToElement("session.updated");
        BetaManagedAgentsBedrockSessionAgent expectedAgent = new()
        {
            ID = "id",
            Description = "description",
            McpServers =
            [
                new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Model = new()
            {
                ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                Effort = new BetaManagedAgentsEffortLow(),
                InferenceGeo = "inference_geo",
                Speed = Speed.Standard,
            },
            Multiagent = new BetaManagedAgentsBedrockSessionMultiagentCoordinator(
                [
                    new BetaManagedAgentsBedrockSessionThreadAgent()
                    {
                        ID = "id",
                        Description = "description",
                        McpServers =
                        [
                            new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                            {
                                GatewayArn =
                                    "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                                Name = "example-mcp",
                            },
                        ],
                        Model = new()
                        {
                            ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                            Effort = new BetaManagedAgentsEffortLow(),
                            InferenceGeo = "inference_geo",
                            Speed = Speed.Standard,
                        },
                        Name = "name",
                        Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                        System = "system",
                        Tools =
                        [
                            new BetaManagedAgentsAgentToolset20260401()
                            {
                                Configs =
                                [
                                    new BetaManagedAgentsBashToolConfig()
                                    {
                                        Enabled = true,
                                        PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                                    },
                                ],
                                DefaultConfig = new()
                                {
                                    Enabled = true,
                                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                                },
                            },
                        ],
                        Version = 0,
                    },
                ]
            ),
            Name = "name",
            Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
            System = "system",
            Tools =
            [
                new BetaManagedAgentsAgentToolset20260401()
                {
                    Configs =
                    [
                        new BetaManagedAgentsBashToolConfig()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                        },
                    ],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                    },
                },
            ],
            Version = 0,
        };
        BetaManagedAgentsBudgetLimit expectedBudget = new(
            new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }
        );
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        string expectedTitle = "title";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedProcessedAt, deserialized.ProcessedAt);
        Assert.Equal(expectedSentBy, deserialized.SentBy);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedAgent, deserialized.Agent);
        Assert.Equal(expectedBudget, deserialized.Budget);
        Assert.NotNull(deserialized.Metadata);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedTitle, deserialized.Title);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionUpdatedEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Agent = new()
            {
                ID = "id",
                Description = "description",
                McpServers =
                [
                    new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                    {
                        GatewayArn =
                            "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                        Name = "example-mcp",
                    },
                ],
                Model = new()
                {
                    ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                    Effort = new BetaManagedAgentsEffortLow(),
                    InferenceGeo = "inference_geo",
                    Speed = Speed.Standard,
                },
                Multiagent = new BetaManagedAgentsBedrockSessionMultiagentCoordinator(
                    [
                        new BetaManagedAgentsBedrockSessionThreadAgent()
                        {
                            ID = "id",
                            Description = "description",
                            McpServers =
                            [
                                new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                                {
                                    GatewayArn =
                                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                                    Name = "example-mcp",
                                },
                            ],
                            Model = new()
                            {
                                ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                                Effort = new BetaManagedAgentsEffortLow(),
                                InferenceGeo = "inference_geo",
                                Speed = Speed.Standard,
                            },
                            Name = "name",
                            Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                            System = "system",
                            Tools =
                            [
                                new BetaManagedAgentsAgentToolset20260401()
                                {
                                    Configs =
                                    [
                                        new BetaManagedAgentsBashToolConfig()
                                        {
                                            Enabled = true,
                                            PermissionPolicy =
                                                new BetaManagedAgentsAlwaysAllowPolicy(),
                                        },
                                    ],
                                    DefaultConfig = new()
                                    {
                                        Enabled = true,
                                        PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                                    },
                                },
                            ],
                            Version = 0,
                        },
                    ]
                ),
                Name = "name",
                Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                System = "system",
                Tools =
                [
                    new BetaManagedAgentsAgentToolset20260401()
                    {
                        Configs =
                        [
                            new BetaManagedAgentsBashToolConfig()
                            {
                                Enabled = true,
                                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                            },
                        ],
                        DefaultConfig = new()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                        },
                    },
                ],
                Version = 0,
            },
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Title = "title",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionUpdatedEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
        };

        Assert.Null(model.Agent);
        Assert.False(model.RawData.ContainsKey("agent"));
        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
        Assert.Null(model.Title);
        Assert.False(model.RawData.ContainsKey("title"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionUpdatedEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionUpdatedEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),

            // Null should be interpreted as omitted for these properties
            Agent = null,
            Metadata = null,
            Title = null,
        };

        Assert.Null(model.Agent);
        Assert.False(model.RawData.ContainsKey("agent"));
        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
        Assert.Null(model.Title);
        Assert.False(model.RawData.ContainsKey("title"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullInWithAreUnset_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionUpdatedEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Agent = new()
            {
                ID = "id",
                Description = "description",
                McpServers =
                [
                    new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                    {
                        GatewayArn =
                            "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                        Name = "example-mcp",
                    },
                ],
                Model = new()
                {
                    ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                    Effort = new BetaManagedAgentsEffortLow(),
                    InferenceGeo = "inference_geo",
                    Speed = Speed.Standard,
                },
                Multiagent = new BetaManagedAgentsBedrockSessionMultiagentCoordinator(
                    [
                        new BetaManagedAgentsBedrockSessionThreadAgent()
                        {
                            ID = "id",
                            Description = "description",
                            McpServers =
                            [
                                new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                                {
                                    GatewayArn =
                                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                                    Name = "example-mcp",
                                },
                            ],
                            Model = new()
                            {
                                ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                                Effort = new BetaManagedAgentsEffortLow(),
                                InferenceGeo = "inference_geo",
                                Speed = Speed.Standard,
                            },
                            Name = "name",
                            Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                            System = "system",
                            Tools =
                            [
                                new BetaManagedAgentsAgentToolset20260401()
                                {
                                    Configs =
                                    [
                                        new BetaManagedAgentsBashToolConfig()
                                        {
                                            Enabled = true,
                                            PermissionPolicy =
                                                new BetaManagedAgentsAlwaysAllowPolicy(),
                                        },
                                    ],
                                    DefaultConfig = new()
                                    {
                                        Enabled = true,
                                        PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                                    },
                                },
                            ],
                            Version = 0,
                        },
                    ]
                ),
                Name = "name",
                Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                System = "system",
                Tools =
                [
                    new BetaManagedAgentsAgentToolset20260401()
                    {
                        Configs =
                        [
                            new BetaManagedAgentsBashToolConfig()
                            {
                                Enabled = true,
                                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                            },
                        ],
                        DefaultConfig = new()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                        },
                    },
                ],
                Version = 0,
            },
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Title = "title",
        } with
        {
            // Null should be interpreted as omitted for these properties
            Agent = null,
            Metadata = null,
            Title = null,
        };

        Assert.Null(model.Agent);
        Assert.False(model.RawData.ContainsKey("agent"));
        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
        Assert.Null(model.Title);
        Assert.False(model.RawData.ContainsKey("title"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionUpdatedEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),

            // Null should be interpreted as omitted for these properties
            Agent = null,
            Metadata = null,
            Title = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionUpdatedEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Agent = new()
            {
                ID = "id",
                Description = "description",
                McpServers =
                [
                    new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                    {
                        GatewayArn =
                            "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                        Name = "example-mcp",
                    },
                ],
                Model = new()
                {
                    ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                    Effort = new BetaManagedAgentsEffortLow(),
                    InferenceGeo = "inference_geo",
                    Speed = Speed.Standard,
                },
                Multiagent = new BetaManagedAgentsBedrockSessionMultiagentCoordinator(
                    [
                        new BetaManagedAgentsBedrockSessionThreadAgent()
                        {
                            ID = "id",
                            Description = "description",
                            McpServers =
                            [
                                new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                                {
                                    GatewayArn =
                                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                                    Name = "example-mcp",
                                },
                            ],
                            Model = new()
                            {
                                ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                                Effort = new BetaManagedAgentsEffortLow(),
                                InferenceGeo = "inference_geo",
                                Speed = Speed.Standard,
                            },
                            Name = "name",
                            Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                            System = "system",
                            Tools =
                            [
                                new BetaManagedAgentsAgentToolset20260401()
                                {
                                    Configs =
                                    [
                                        new BetaManagedAgentsBashToolConfig()
                                        {
                                            Enabled = true,
                                            PermissionPolicy =
                                                new BetaManagedAgentsAlwaysAllowPolicy(),
                                        },
                                    ],
                                    DefaultConfig = new()
                                    {
                                        Enabled = true,
                                        PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                                    },
                                },
                            ],
                            Version = 0,
                        },
                    ]
                ),
                Name = "name",
                Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                System = "system",
                Tools =
                [
                    new BetaManagedAgentsAgentToolset20260401()
                    {
                        Configs =
                        [
                            new BetaManagedAgentsBashToolConfig()
                            {
                                Enabled = true,
                                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                            },
                        ],
                        DefaultConfig = new()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                        },
                    },
                ],
                Version = 0,
            },
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Title = "title",
        };

        Assert.Null(model.Budget);
        Assert.False(model.RawData.ContainsKey("budget"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionUpdatedEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Agent = new()
            {
                ID = "id",
                Description = "description",
                McpServers =
                [
                    new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                    {
                        GatewayArn =
                            "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                        Name = "example-mcp",
                    },
                ],
                Model = new()
                {
                    ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                    Effort = new BetaManagedAgentsEffortLow(),
                    InferenceGeo = "inference_geo",
                    Speed = Speed.Standard,
                },
                Multiagent = new BetaManagedAgentsBedrockSessionMultiagentCoordinator(
                    [
                        new BetaManagedAgentsBedrockSessionThreadAgent()
                        {
                            ID = "id",
                            Description = "description",
                            McpServers =
                            [
                                new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                                {
                                    GatewayArn =
                                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                                    Name = "example-mcp",
                                },
                            ],
                            Model = new()
                            {
                                ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                                Effort = new BetaManagedAgentsEffortLow(),
                                InferenceGeo = "inference_geo",
                                Speed = Speed.Standard,
                            },
                            Name = "name",
                            Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                            System = "system",
                            Tools =
                            [
                                new BetaManagedAgentsAgentToolset20260401()
                                {
                                    Configs =
                                    [
                                        new BetaManagedAgentsBashToolConfig()
                                        {
                                            Enabled = true,
                                            PermissionPolicy =
                                                new BetaManagedAgentsAlwaysAllowPolicy(),
                                        },
                                    ],
                                    DefaultConfig = new()
                                    {
                                        Enabled = true,
                                        PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                                    },
                                },
                            ],
                            Version = 0,
                        },
                    ]
                ),
                Name = "name",
                Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                System = "system",
                Tools =
                [
                    new BetaManagedAgentsAgentToolset20260401()
                    {
                        Configs =
                        [
                            new BetaManagedAgentsBashToolConfig()
                            {
                                Enabled = true,
                                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                            },
                        ],
                        DefaultConfig = new()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                        },
                    },
                ],
                Version = 0,
            },
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Title = "title",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionUpdatedEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Agent = new()
            {
                ID = "id",
                Description = "description",
                McpServers =
                [
                    new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                    {
                        GatewayArn =
                            "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                        Name = "example-mcp",
                    },
                ],
                Model = new()
                {
                    ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                    Effort = new BetaManagedAgentsEffortLow(),
                    InferenceGeo = "inference_geo",
                    Speed = Speed.Standard,
                },
                Multiagent = new BetaManagedAgentsBedrockSessionMultiagentCoordinator(
                    [
                        new BetaManagedAgentsBedrockSessionThreadAgent()
                        {
                            ID = "id",
                            Description = "description",
                            McpServers =
                            [
                                new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                                {
                                    GatewayArn =
                                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                                    Name = "example-mcp",
                                },
                            ],
                            Model = new()
                            {
                                ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                                Effort = new BetaManagedAgentsEffortLow(),
                                InferenceGeo = "inference_geo",
                                Speed = Speed.Standard,
                            },
                            Name = "name",
                            Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                            System = "system",
                            Tools =
                            [
                                new BetaManagedAgentsAgentToolset20260401()
                                {
                                    Configs =
                                    [
                                        new BetaManagedAgentsBashToolConfig()
                                        {
                                            Enabled = true,
                                            PermissionPolicy =
                                                new BetaManagedAgentsAlwaysAllowPolicy(),
                                        },
                                    ],
                                    DefaultConfig = new()
                                    {
                                        Enabled = true,
                                        PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                                    },
                                },
                            ],
                            Version = 0,
                        },
                    ]
                ),
                Name = "name",
                Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                System = "system",
                Tools =
                [
                    new BetaManagedAgentsAgentToolset20260401()
                    {
                        Configs =
                        [
                            new BetaManagedAgentsBashToolConfig()
                            {
                                Enabled = true,
                                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                            },
                        ],
                        DefaultConfig = new()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                        },
                    },
                ],
                Version = 0,
            },
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Title = "title",

            Budget = null,
        };

        Assert.Null(model.Budget);
        Assert.True(model.RawData.ContainsKey("budget"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionUpdatedEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Agent = new()
            {
                ID = "id",
                Description = "description",
                McpServers =
                [
                    new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                    {
                        GatewayArn =
                            "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                        Name = "example-mcp",
                    },
                ],
                Model = new()
                {
                    ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                    Effort = new BetaManagedAgentsEffortLow(),
                    InferenceGeo = "inference_geo",
                    Speed = Speed.Standard,
                },
                Multiagent = new BetaManagedAgentsBedrockSessionMultiagentCoordinator(
                    [
                        new BetaManagedAgentsBedrockSessionThreadAgent()
                        {
                            ID = "id",
                            Description = "description",
                            McpServers =
                            [
                                new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                                {
                                    GatewayArn =
                                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                                    Name = "example-mcp",
                                },
                            ],
                            Model = new()
                            {
                                ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                                Effort = new BetaManagedAgentsEffortLow(),
                                InferenceGeo = "inference_geo",
                                Speed = Speed.Standard,
                            },
                            Name = "name",
                            Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                            System = "system",
                            Tools =
                            [
                                new BetaManagedAgentsAgentToolset20260401()
                                {
                                    Configs =
                                    [
                                        new BetaManagedAgentsBashToolConfig()
                                        {
                                            Enabled = true,
                                            PermissionPolicy =
                                                new BetaManagedAgentsAlwaysAllowPolicy(),
                                        },
                                    ],
                                    DefaultConfig = new()
                                    {
                                        Enabled = true,
                                        PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                                    },
                                },
                            ],
                            Version = 0,
                        },
                    ]
                ),
                Name = "name",
                Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                System = "system",
                Tools =
                [
                    new BetaManagedAgentsAgentToolset20260401()
                    {
                        Configs =
                        [
                            new BetaManagedAgentsBashToolConfig()
                            {
                                Enabled = true,
                                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                            },
                        ],
                        DefaultConfig = new()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                        },
                    },
                ],
                Version = 0,
            },
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Title = "title",

            Budget = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionUpdatedEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Agent = new()
            {
                ID = "id",
                Description = "description",
                McpServers =
                [
                    new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                    {
                        GatewayArn =
                            "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                        Name = "example-mcp",
                    },
                ],
                Model = new()
                {
                    ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                    Effort = new BetaManagedAgentsEffortLow(),
                    InferenceGeo = "inference_geo",
                    Speed = Speed.Standard,
                },
                Multiagent = new BetaManagedAgentsBedrockSessionMultiagentCoordinator(
                    [
                        new BetaManagedAgentsBedrockSessionThreadAgent()
                        {
                            ID = "id",
                            Description = "description",
                            McpServers =
                            [
                                new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                                {
                                    GatewayArn =
                                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                                    Name = "example-mcp",
                                },
                            ],
                            Model = new()
                            {
                                ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                                Effort = new BetaManagedAgentsEffortLow(),
                                InferenceGeo = "inference_geo",
                                Speed = Speed.Standard,
                            },
                            Name = "name",
                            Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                            System = "system",
                            Tools =
                            [
                                new BetaManagedAgentsAgentToolset20260401()
                                {
                                    Configs =
                                    [
                                        new BetaManagedAgentsBashToolConfig()
                                        {
                                            Enabled = true,
                                            PermissionPolicy =
                                                new BetaManagedAgentsAlwaysAllowPolicy(),
                                        },
                                    ],
                                    DefaultConfig = new()
                                    {
                                        Enabled = true,
                                        PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                                    },
                                },
                            ],
                            Version = 0,
                        },
                    ]
                ),
                Name = "name",
                Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                System = "system",
                Tools =
                [
                    new BetaManagedAgentsAgentToolset20260401()
                    {
                        Configs =
                        [
                            new BetaManagedAgentsBashToolConfig()
                            {
                                Enabled = true,
                                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                            },
                        ],
                        DefaultConfig = new()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                        },
                    },
                ],
                Version = 0,
            },
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Title = "title",
        };

        BetaManagedAgentsBedrockSessionUpdatedEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}
