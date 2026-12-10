using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Agents;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Bedrock.Sessions;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions;

public class BetaManagedAgentsBedrockSessionMultiagentCoordinatorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionMultiagentCoordinator
        {
            Agents =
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
            ],
        };

        List<BetaManagedAgentsBedrockSessionRosterEntry> expectedAgents =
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
        ];
        JsonElement expectedType = JsonSerializer.SerializeToElement("coordinator");

        Assert.Equal(expectedAgents.Count, model.Agents.Count);
        for (int i = 0; i < expectedAgents.Count; i++)
        {
            Assert.Equal(expectedAgents[i], model.Agents[i]);
        }
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionMultiagentCoordinator
        {
            Agents =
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
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionMultiagentCoordinator>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionMultiagentCoordinator
        {
            Agents =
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
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionMultiagentCoordinator>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<BetaManagedAgentsBedrockSessionRosterEntry> expectedAgents =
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
        ];
        JsonElement expectedType = JsonSerializer.SerializeToElement("coordinator");

        Assert.Equal(expectedAgents.Count, deserialized.Agents.Count);
        for (int i = 0; i < expectedAgents.Count; i++)
        {
            Assert.Equal(expectedAgents[i], deserialized.Agents[i]);
        }
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionMultiagentCoordinator
        {
            Agents =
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
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionMultiagentCoordinator
        {
            Agents =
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
            ],
        };

        BetaManagedAgentsBedrockSessionMultiagentCoordinator copied = new(model);

        Assert.Equal(model, copied);
    }
}
