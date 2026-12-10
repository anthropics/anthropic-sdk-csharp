using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Bedrock.Agents;
using Agents = Anthropic.Models.Beta.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BedrockAgentCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new BedrockAgentCreateParams
        {
            ExecutionIdentity = new("arn:aws:iam::111122223333:role/ExampleAgentRole"),
            Model = "us.anthropic.claude-sonnet-5-5",
            Name = "My First Agent",
            Description = "A general-purpose starter agent.",
            McpServers =
            [
                new()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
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
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        Agents::BetaManagedAgentsAwsRoleExecutionIdentityParams expectedExecutionIdentity = new(
            "arn:aws:iam::111122223333:role/ExampleAgentRole"
        );
        Model expectedModel = "us.anthropic.claude-sonnet-5-5";
        string expectedName = "My First Agent";
        string expectedDescription = "A general-purpose starter agent.";
        List<BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams> expectedMcpServers =
        [
            new()
            {
                GatewayArn =
                    "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                Name = "example-mcp",
            },
        ];
        Dictionary<string, string> expectedMetadata = new() { { "foo", "bar" } };
        BetaManagedAgentsBedrockMultiagentCoordinatorParams expectedMultiagent = new(
            ["agent_011CZkYqphY8vELVzwCUpqiQ", new Agents::BetaManagedAgentsMultiagentSelfParams()]
        );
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
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedExecutionIdentity, parameters.ExecutionIdentity);
        Assert.Equal(expectedModel, parameters.Model);
        Assert.Equal(expectedName, parameters.Name);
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
        Assert.Equal(expectedMultiagent, parameters.Multiagent);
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
        var parameters = new BedrockAgentCreateParams
        {
            ExecutionIdentity = new("arn:aws:iam::111122223333:role/ExampleAgentRole"),
            Model = "us.anthropic.claude-sonnet-5-5",
            Name = "My First Agent",
            Description = "A general-purpose starter agent.",
            McpServers =
            [
                new()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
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
        };

        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new BedrockAgentCreateParams
        {
            ExecutionIdentity = new("arn:aws:iam::111122223333:role/ExampleAgentRole"),
            Model = "us.anthropic.claude-sonnet-5-5",
            Name = "My First Agent",
            Description = "A general-purpose starter agent.",
            McpServers =
            [
                new()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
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

            // Null should be interpreted as omitted for these properties
            Metadata = null,
            Betas = null,
        };

        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new BedrockAgentCreateParams
        {
            ExecutionIdentity = new("arn:aws:iam::111122223333:role/ExampleAgentRole"),
            Model = "us.anthropic.claude-sonnet-5-5",
            Name = "My First Agent",
            Description = "A general-purpose starter agent.",
            McpServers =
            [
                new()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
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
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        } with
        {
            // Null should be interpreted as omitted for these properties
            Metadata = null,
            Betas = null,
        };

        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new BedrockAgentCreateParams
        {
            ExecutionIdentity = new("arn:aws:iam::111122223333:role/ExampleAgentRole"),
            Model = "us.anthropic.claude-sonnet-5-5",
            Name = "My First Agent",
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        Assert.Null(parameters.Description);
        Assert.False(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.McpServers);
        Assert.False(parameters.RawBodyData.ContainsKey("mcp_servers"));
        Assert.Null(parameters.Multiagent);
        Assert.False(parameters.RawBodyData.ContainsKey("multiagent"));
        Assert.Null(parameters.Skills);
        Assert.False(parameters.RawBodyData.ContainsKey("skills"));
        Assert.Null(parameters.System);
        Assert.False(parameters.RawBodyData.ContainsKey("system"));
        Assert.Null(parameters.Tools);
        Assert.False(parameters.RawBodyData.ContainsKey("tools"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new BedrockAgentCreateParams
        {
            ExecutionIdentity = new("arn:aws:iam::111122223333:role/ExampleAgentRole"),
            Model = "us.anthropic.claude-sonnet-5-5",
            Name = "My First Agent",
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],

            Description = null,
            McpServers = null,
            Multiagent = null,
            Skills = null,
            System = null,
            Tools = null,
        };

        Assert.Null(parameters.Description);
        Assert.True(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.McpServers);
        Assert.True(parameters.RawBodyData.ContainsKey("mcp_servers"));
        Assert.Null(parameters.Multiagent);
        Assert.True(parameters.RawBodyData.ContainsKey("multiagent"));
        Assert.Null(parameters.Skills);
        Assert.True(parameters.RawBodyData.ContainsKey("skills"));
        Assert.Null(parameters.System);
        Assert.True(parameters.RawBodyData.ContainsKey("system"));
        Assert.Null(parameters.Tools);
        Assert.True(parameters.RawBodyData.ContainsKey("tools"));
    }

    [Fact]
    public void Url_Works()
    {
        BedrockAgentCreateParams parameters = new()
        {
            ExecutionIdentity = new("arn:aws:iam::111122223333:role/ExampleAgentRole"),
            Model = "us.anthropic.claude-sonnet-5-5",
            Name = "My First Agent",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(TestBase.UrisEqual(new Uri("https://api.anthropic.com/v1/agents"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        BedrockAgentCreateParams parameters = new()
        {
            ExecutionIdentity = new("arn:aws:iam::111122223333:role/ExampleAgentRole"),
            Model = "us.anthropic.claude-sonnet-5-5",
            Name = "My First Agent",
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
        var parameters = new BedrockAgentCreateParams
        {
            ExecutionIdentity = new("arn:aws:iam::111122223333:role/ExampleAgentRole"),
            Model = "us.anthropic.claude-sonnet-5-5",
            Name = "My First Agent",
            Description = "A general-purpose starter agent.",
            McpServers =
            [
                new()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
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
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        BedrockAgentCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class ModelTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        Model value = "string";
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsBedrockModelConfigParamsValidationWorks()
    {
        Model value = new BetaManagedAgentsBedrockModelConfigParams()
        {
            ID = "us.anthropic.claude-sonnet-5-5",
            Effort = BetaManagedAgentsEffortLevel.Low,
        };
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Model value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Model>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsBedrockModelConfigParamsSerializationRoundtripWorks()
    {
        Model value = new BetaManagedAgentsBedrockModelConfigParams()
        {
            ID = "us.anthropic.claude-sonnet-5-5",
            Effort = BetaManagedAgentsEffortLevel.Low,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Model>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
