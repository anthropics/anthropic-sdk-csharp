using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Bedrock.Agents;
using Agents = Anthropic.Models.Beta.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BedrockAgentUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new BedrockAgentUpdateParams
        {
            AgentID = "agent_011CZkYpogX7uDKUyvBTophP",
            Description = "description",
            McpServers =
            [
                new()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Model = new BetaManagedAgentsBedrockModelConfigParams()
            {
                ID = "us.anthropic.claude-sonnet-5-5",
                Effort = BetaManagedAgentsEffortLevel.Low,
            },
            Multiagent = new(
                [
                    "agent_011CZkYqphY8vELVzwCUpqiQ",
                    new Agents::BetaManagedAgentsMultiagentSelfParams(),
                ]
            ),
            Name = "x",
            Skills = [new BetaManagedAgentsSandboxPathSkillParams("/workspace/skills")],
            System =
                "You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user's task end to end.",
            Tools =
            [
                new Agents::BetaManagedAgentsAgentToolset20260401Params()
                {
                    Configs =
                    [
                        new Agents::BetaManagedAgentsBashToolConfigParams()
                        {
                            Enabled = true,
                            PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                            Type = Agents::Type.Bash,
                        },
                    ],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                    },
                },
            ],
            Version = 1,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedAgentID = "agent_011CZkYpogX7uDKUyvBTophP";
        string expectedDescription = "description";
        List<BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams> expectedMcpServers =
        [
            new()
            {
                GatewayArn =
                    "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                Name = "example-mcp",
            },
        ];
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };
        BedrockAgentUpdateParamsModel expectedModel =
            new BetaManagedAgentsBedrockModelConfigParams()
            {
                ID = "us.anthropic.claude-sonnet-5-5",
                Effort = BetaManagedAgentsEffortLevel.Low,
            };
        BetaManagedAgentsBedrockMultiagentCoordinatorParams expectedMultiagent = new(
            ["agent_011CZkYqphY8vELVzwCUpqiQ", new Agents::BetaManagedAgentsMultiagentSelfParams()]
        );
        string expectedName = "x";
        List<BetaManagedAgentsSandboxSkillParams> expectedSkills =
        [
            new BetaManagedAgentsSandboxPathSkillParams("/workspace/skills"),
        ];
        string expectedSystem =
            "You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user's task end to end.";
        List<BetaManagedAgentsBedrockAgentToolParams> expectedTools =
        [
            new Agents::BetaManagedAgentsAgentToolset20260401Params()
            {
                Configs =
                [
                    new Agents::BetaManagedAgentsBashToolConfigParams()
                    {
                        Enabled = true,
                        PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                        Type = Agents::Type.Bash,
                    },
                ],
                DefaultConfig = new()
                {
                    Enabled = true,
                    PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                },
            },
        ];
        int expectedVersion = 1;
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedAgentID, parameters.AgentID);
        Assert.Equal(expectedDescription, parameters.Description);
        Assert.NotNull(parameters.McpServers);
        Assert.Equal(expectedMcpServers.Count, parameters.McpServers.Count);
        for (int i = 0; i < expectedMcpServers.Count; i++)
        {
            Assert.Equal(expectedMcpServers[i], parameters.McpServers[i]);
        }
        Assert.NotNull(parameters.Metadata);
        Assert.Equal(expectedMetadata.Count, parameters.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(parameters.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, parameters.Metadata[item.Key]);
        }
        Assert.Equal(expectedModel, parameters.Model);
        Assert.Equal(expectedMultiagent, parameters.Multiagent);
        Assert.Equal(expectedName, parameters.Name);
        Assert.NotNull(parameters.Skills);
        Assert.Equal(expectedSkills.Count, parameters.Skills.Count);
        for (int i = 0; i < expectedSkills.Count; i++)
        {
            Assert.Equal(expectedSkills[i], parameters.Skills[i]);
        }
        Assert.Equal(expectedSystem, parameters.System);
        Assert.NotNull(parameters.Tools);
        Assert.Equal(expectedTools.Count, parameters.Tools.Count);
        for (int i = 0; i < expectedTools.Count; i++)
        {
            Assert.Equal(expectedTools[i], parameters.Tools[i]);
        }
        Assert.Equal(expectedVersion, parameters.Version);
        Assert.NotNull(parameters.Betas);
        Assert.Equal(expectedBetas.Count, parameters.Betas.Count);
        for (int i = 0; i < expectedBetas.Count; i++)
        {
            Assert.Equal(expectedBetas[i], parameters.Betas[i]);
        }
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new BedrockAgentUpdateParams
        {
            AgentID = "agent_011CZkYpogX7uDKUyvBTophP",
            Description = "description",
            McpServers =
            [
                new()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Multiagent = new(
                [
                    "agent_011CZkYqphY8vELVzwCUpqiQ",
                    new Agents::BetaManagedAgentsMultiagentSelfParams(),
                ]
            ),
            Skills = [new BetaManagedAgentsSandboxPathSkillParams("/workspace/skills")],
            System =
                "You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user's task end to end.",
            Tools =
            [
                new Agents::BetaManagedAgentsAgentToolset20260401Params()
                {
                    Configs =
                    [
                        new Agents::BetaManagedAgentsBashToolConfigParams()
                        {
                            Enabled = true,
                            PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                            Type = Agents::Type.Bash,
                        },
                    ],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                    },
                },
            ],
            Version = 1,
        };

        Assert.Null(parameters.Model);
        Assert.False(parameters.RawBodyData.ContainsKey("model"));
        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new BedrockAgentUpdateParams
        {
            AgentID = "agent_011CZkYpogX7uDKUyvBTophP",
            Description = "description",
            McpServers =
            [
                new()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Multiagent = new(
                [
                    "agent_011CZkYqphY8vELVzwCUpqiQ",
                    new Agents::BetaManagedAgentsMultiagentSelfParams(),
                ]
            ),
            Skills = [new BetaManagedAgentsSandboxPathSkillParams("/workspace/skills")],
            System =
                "You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user's task end to end.",
            Tools =
            [
                new Agents::BetaManagedAgentsAgentToolset20260401Params()
                {
                    Configs =
                    [
                        new Agents::BetaManagedAgentsBashToolConfigParams()
                        {
                            Enabled = true,
                            PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                            Type = Agents::Type.Bash,
                        },
                    ],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                    },
                },
            ],
            Version = 1,

            // Null should be interpreted as omitted for these properties
            Model = null,
            Name = null,
            Betas = null,
        };

        Assert.Null(parameters.Model);
        Assert.False(parameters.RawBodyData.ContainsKey("model"));
        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new BedrockAgentUpdateParams
        {
            AgentID = "agent_011CZkYpogX7uDKUyvBTophP",
            Description = "description",
            McpServers =
            [
                new()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Model = new BetaManagedAgentsBedrockModelConfigParams()
            {
                ID = "us.anthropic.claude-sonnet-5-5",
                Effort = BetaManagedAgentsEffortLevel.Low,
            },
            Multiagent = new(
                [
                    "agent_011CZkYqphY8vELVzwCUpqiQ",
                    new Agents::BetaManagedAgentsMultiagentSelfParams(),
                ]
            ),
            Name = "x",
            Skills = [new BetaManagedAgentsSandboxPathSkillParams("/workspace/skills")],
            System =
                "You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user's task end to end.",
            Tools =
            [
                new Agents::BetaManagedAgentsAgentToolset20260401Params()
                {
                    Configs =
                    [
                        new Agents::BetaManagedAgentsBashToolConfigParams()
                        {
                            Enabled = true,
                            PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                            Type = Agents::Type.Bash,
                        },
                    ],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                    },
                },
            ],
            Version = 1,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        } with
        {
            // Null should be interpreted as omitted for these properties
            Model = null,
            Name = null,
            Betas = null,
        };

        Assert.Null(parameters.Model);
        Assert.False(parameters.RawBodyData.ContainsKey("model"));
        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new BedrockAgentUpdateParams
        {
            AgentID = "agent_011CZkYpogX7uDKUyvBTophP",
            Model = new BetaManagedAgentsBedrockModelConfigParams()
            {
                ID = "us.anthropic.claude-sonnet-5-5",
                Effort = BetaManagedAgentsEffortLevel.Low,
            },
            Name = "x",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        Assert.Null(parameters.Description);
        Assert.False(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.McpServers);
        Assert.False(parameters.RawBodyData.ContainsKey("mcp_servers"));
        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.Multiagent);
        Assert.False(parameters.RawBodyData.ContainsKey("multiagent"));
        Assert.Null(parameters.Skills);
        Assert.False(parameters.RawBodyData.ContainsKey("skills"));
        Assert.Null(parameters.System);
        Assert.False(parameters.RawBodyData.ContainsKey("system"));
        Assert.Null(parameters.Tools);
        Assert.False(parameters.RawBodyData.ContainsKey("tools"));
        Assert.Null(parameters.Version);
        Assert.False(parameters.RawBodyData.ContainsKey("version"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new BedrockAgentUpdateParams
        {
            AgentID = "agent_011CZkYpogX7uDKUyvBTophP",
            Model = new BetaManagedAgentsBedrockModelConfigParams()
            {
                ID = "us.anthropic.claude-sonnet-5-5",
                Effort = BetaManagedAgentsEffortLevel.Low,
            },
            Name = "x",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],

            Description = null,
            McpServers = null,
            Metadata = null,
            Multiagent = null,
            Skills = null,
            System = null,
            Tools = null,
            Version = null,
        };

        Assert.Null(parameters.Description);
        Assert.True(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.McpServers);
        Assert.True(parameters.RawBodyData.ContainsKey("mcp_servers"));
        Assert.Null(parameters.Metadata);
        Assert.True(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.Multiagent);
        Assert.True(parameters.RawBodyData.ContainsKey("multiagent"));
        Assert.Null(parameters.Skills);
        Assert.True(parameters.RawBodyData.ContainsKey("skills"));
        Assert.Null(parameters.System);
        Assert.True(parameters.RawBodyData.ContainsKey("system"));
        Assert.Null(parameters.Tools);
        Assert.True(parameters.RawBodyData.ContainsKey("tools"));
        Assert.Null(parameters.Version);
        Assert.True(parameters.RawBodyData.ContainsKey("version"));
    }

    [Fact]
    public void Url_Works()
    {
        BedrockAgentUpdateParams parameters = new() { AgentID = "agent_011CZkYpogX7uDKUyvBTophP" };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.anthropic.com/v1/agents/agent_011CZkYpogX7uDKUyvBTophP"),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        BedrockAgentUpdateParams parameters = new()
        {
            AgentID = "agent_011CZkYpogX7uDKUyvBTophP",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "my-anthropic-api-key" });

        Assert.Equal(
            ["computer-use-2024-10-22,managed-agents-2026-04-01"],
            requestMessage.Headers.GetValues("anthropic-beta")
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new BedrockAgentUpdateParams
        {
            AgentID = "agent_011CZkYpogX7uDKUyvBTophP",
            Description = "description",
            McpServers =
            [
                new()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Model = new BetaManagedAgentsBedrockModelConfigParams()
            {
                ID = "us.anthropic.claude-sonnet-5-5",
                Effort = BetaManagedAgentsEffortLevel.Low,
            },
            Multiagent = new(
                [
                    "agent_011CZkYqphY8vELVzwCUpqiQ",
                    new Agents::BetaManagedAgentsMultiagentSelfParams(),
                ]
            ),
            Name = "x",
            Skills = [new BetaManagedAgentsSandboxPathSkillParams("/workspace/skills")],
            System =
                "You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user's task end to end.",
            Tools =
            [
                new Agents::BetaManagedAgentsAgentToolset20260401Params()
                {
                    Configs =
                    [
                        new Agents::BetaManagedAgentsBashToolConfigParams()
                        {
                            Enabled = true,
                            PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                            Type = Agents::Type.Bash,
                        },
                    ],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
                    },
                },
            ],
            Version = 1,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        BedrockAgentUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class BedrockAgentUpdateParamsModelTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        BedrockAgentUpdateParamsModel value = "string";
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsBedrockModelConfigParamsValidationWorks()
    {
        BedrockAgentUpdateParamsModel value = new BetaManagedAgentsBedrockModelConfigParams()
        {
            ID = "us.anthropic.claude-sonnet-5-5",
            Effort = BetaManagedAgentsEffortLevel.Low,
        };
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        BedrockAgentUpdateParamsModel value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BedrockAgentUpdateParamsModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsBedrockModelConfigParamsSerializationRoundtripWorks()
    {
        BedrockAgentUpdateParamsModel value = new BetaManagedAgentsBedrockModelConfigParams()
        {
            ID = "us.anthropic.claude-sonnet-5-5",
            Effort = BetaManagedAgentsEffortLevel.Low,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BedrockAgentUpdateParamsModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
