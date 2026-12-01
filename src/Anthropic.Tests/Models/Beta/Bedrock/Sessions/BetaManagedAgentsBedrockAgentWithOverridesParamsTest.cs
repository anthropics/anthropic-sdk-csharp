using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Sessions;
using Agents = Anthropic.Models.Beta.Bedrock.Agents;
using BetaAgents = Anthropic.Models.Beta.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions;

public class BetaManagedAgentsBedrockAgentWithOverridesParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentWithOverridesParams
        {
            ID = "id",
            McpServers =
            [
                new Agents::BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Model = new Agents::BetaManagedAgentsBedrockModelConfigParams()
            {
                ID = "us.anthropic.claude-sonnet-5-5",
                Effort = Agents::BetaManagedAgentsEffortLevel.Low,
            },
            Skills = [new Agents::BetaManagedAgentsSandboxPathSkillParams("/workspace/skills")],
            System = "system",
            Tools =
            [
                new BetaAgents::BetaManagedAgentsAgentToolset20260401Params()
                {
                    Configs =
                    [
                        new BetaAgents::BetaManagedAgentsBashToolConfigParams()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                            Type = BetaAgents::Type.Bash,
                        },
                    ],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                    },
                },
            ],
            Version = 0,
        };

        string expectedID = "id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("agent_with_overrides");
        List<Agents::BetaManagedAgentsGatewayMcpServerParams> expectedMcpServers =
        [
            new Agents::BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
            {
                GatewayArn =
                    "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                Name = "example-mcp",
            },
        ];
        Model expectedModel = new Agents::BetaManagedAgentsBedrockModelConfigParams()
        {
            ID = "us.anthropic.claude-sonnet-5-5",
            Effort = Agents::BetaManagedAgentsEffortLevel.Low,
        };
        List<Agents::BetaManagedAgentsSandboxSkillParams> expectedSkills =
        [
            new Agents::BetaManagedAgentsSandboxPathSkillParams("/workspace/skills"),
        ];
        string expectedSystem = "system";
        List<Agents::BetaManagedAgentsBedrockAgentToolParams> expectedTools =
        [
            new BetaAgents::BetaManagedAgentsAgentToolset20260401Params()
            {
                Configs =
                [
                    new BetaAgents::BetaManagedAgentsBashToolConfigParams()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                        Type = BetaAgents::Type.Bash,
                    },
                ],
                DefaultConfig = new()
                {
                    Enabled = true,
                    PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                },
            },
        ];
        int expectedVersion = 0;

        Assert.Equal(expectedID, model.ID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.NotNull(model.McpServers);
        Assert.Equal(expectedMcpServers.Count, model.McpServers.Count);
        for (int i = 0; i < expectedMcpServers.Count; i++)
        {
            Assert.Equal(expectedMcpServers[i], model.McpServers[i]);
        }
        Assert.Equal(expectedModel, model.Model);
        Assert.NotNull(model.Skills);
        Assert.Equal(expectedSkills.Count, model.Skills.Count);
        for (int i = 0; i < expectedSkills.Count; i++)
        {
            Assert.Equal(expectedSkills[i], model.Skills[i]);
        }
        Assert.Equal(expectedSystem, model.System);
        Assert.NotNull(model.Tools);
        Assert.Equal(expectedTools.Count, model.Tools.Count);
        for (int i = 0; i < expectedTools.Count; i++)
        {
            Assert.Equal(expectedTools[i], model.Tools[i]);
        }
        Assert.Equal(expectedVersion, model.Version);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentWithOverridesParams
        {
            ID = "id",
            McpServers =
            [
                new Agents::BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Model = new Agents::BetaManagedAgentsBedrockModelConfigParams()
            {
                ID = "us.anthropic.claude-sonnet-5-5",
                Effort = Agents::BetaManagedAgentsEffortLevel.Low,
            },
            Skills = [new Agents::BetaManagedAgentsSandboxPathSkillParams("/workspace/skills")],
            System = "system",
            Tools =
            [
                new BetaAgents::BetaManagedAgentsAgentToolset20260401Params()
                {
                    Configs =
                    [
                        new BetaAgents::BetaManagedAgentsBashToolConfigParams()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                            Type = BetaAgents::Type.Bash,
                        },
                    ],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                    },
                },
            ],
            Version = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgentWithOverridesParams>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentWithOverridesParams
        {
            ID = "id",
            McpServers =
            [
                new Agents::BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Model = new Agents::BetaManagedAgentsBedrockModelConfigParams()
            {
                ID = "us.anthropic.claude-sonnet-5-5",
                Effort = Agents::BetaManagedAgentsEffortLevel.Low,
            },
            Skills = [new Agents::BetaManagedAgentsSandboxPathSkillParams("/workspace/skills")],
            System = "system",
            Tools =
            [
                new BetaAgents::BetaManagedAgentsAgentToolset20260401Params()
                {
                    Configs =
                    [
                        new BetaAgents::BetaManagedAgentsBashToolConfigParams()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                            Type = BetaAgents::Type.Bash,
                        },
                    ],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                    },
                },
            ],
            Version = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgentWithOverridesParams>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("agent_with_overrides");
        List<Agents::BetaManagedAgentsGatewayMcpServerParams> expectedMcpServers =
        [
            new Agents::BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
            {
                GatewayArn =
                    "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                Name = "example-mcp",
            },
        ];
        Model expectedModel = new Agents::BetaManagedAgentsBedrockModelConfigParams()
        {
            ID = "us.anthropic.claude-sonnet-5-5",
            Effort = Agents::BetaManagedAgentsEffortLevel.Low,
        };
        List<Agents::BetaManagedAgentsSandboxSkillParams> expectedSkills =
        [
            new Agents::BetaManagedAgentsSandboxPathSkillParams("/workspace/skills"),
        ];
        string expectedSystem = "system";
        List<Agents::BetaManagedAgentsBedrockAgentToolParams> expectedTools =
        [
            new BetaAgents::BetaManagedAgentsAgentToolset20260401Params()
            {
                Configs =
                [
                    new BetaAgents::BetaManagedAgentsBashToolConfigParams()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                        Type = BetaAgents::Type.Bash,
                    },
                ],
                DefaultConfig = new()
                {
                    Enabled = true,
                    PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                },
            },
        ];
        int expectedVersion = 0;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.NotNull(deserialized.McpServers);
        Assert.Equal(expectedMcpServers.Count, deserialized.McpServers.Count);
        for (int i = 0; i < expectedMcpServers.Count; i++)
        {
            Assert.Equal(expectedMcpServers[i], deserialized.McpServers[i]);
        }
        Assert.Equal(expectedModel, deserialized.Model);
        Assert.NotNull(deserialized.Skills);
        Assert.Equal(expectedSkills.Count, deserialized.Skills.Count);
        for (int i = 0; i < expectedSkills.Count; i++)
        {
            Assert.Equal(expectedSkills[i], deserialized.Skills[i]);
        }
        Assert.Equal(expectedSystem, deserialized.System);
        Assert.NotNull(deserialized.Tools);
        Assert.Equal(expectedTools.Count, deserialized.Tools.Count);
        for (int i = 0; i < expectedTools.Count; i++)
        {
            Assert.Equal(expectedTools[i], deserialized.Tools[i]);
        }
        Assert.Equal(expectedVersion, deserialized.Version);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentWithOverridesParams
        {
            ID = "id",
            McpServers =
            [
                new Agents::BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Model = new Agents::BetaManagedAgentsBedrockModelConfigParams()
            {
                ID = "us.anthropic.claude-sonnet-5-5",
                Effort = Agents::BetaManagedAgentsEffortLevel.Low,
            },
            Skills = [new Agents::BetaManagedAgentsSandboxPathSkillParams("/workspace/skills")],
            System = "system",
            Tools =
            [
                new BetaAgents::BetaManagedAgentsAgentToolset20260401Params()
                {
                    Configs =
                    [
                        new BetaAgents::BetaManagedAgentsBashToolConfigParams()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                            Type = BetaAgents::Type.Bash,
                        },
                    ],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                    },
                },
            ],
            Version = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentWithOverridesParams
        {
            ID = "id",
            McpServers =
            [
                new Agents::BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Skills = [new Agents::BetaManagedAgentsSandboxPathSkillParams("/workspace/skills")],
            System = "system",
            Tools =
            [
                new BetaAgents::BetaManagedAgentsAgentToolset20260401Params()
                {
                    Configs =
                    [
                        new BetaAgents::BetaManagedAgentsBashToolConfigParams()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                            Type = BetaAgents::Type.Bash,
                        },
                    ],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                    },
                },
            ],
            Version = 0,
        };

        Assert.Null(model.Model);
        Assert.False(model.RawData.ContainsKey("model"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentWithOverridesParams
        {
            ID = "id",
            McpServers =
            [
                new Agents::BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Skills = [new Agents::BetaManagedAgentsSandboxPathSkillParams("/workspace/skills")],
            System = "system",
            Tools =
            [
                new BetaAgents::BetaManagedAgentsAgentToolset20260401Params()
                {
                    Configs =
                    [
                        new BetaAgents::BetaManagedAgentsBashToolConfigParams()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                            Type = BetaAgents::Type.Bash,
                        },
                    ],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                    },
                },
            ],
            Version = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentWithOverridesParams
        {
            ID = "id",
            McpServers =
            [
                new Agents::BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Skills = [new Agents::BetaManagedAgentsSandboxPathSkillParams("/workspace/skills")],
            System = "system",
            Tools =
            [
                new BetaAgents::BetaManagedAgentsAgentToolset20260401Params()
                {
                    Configs =
                    [
                        new BetaAgents::BetaManagedAgentsBashToolConfigParams()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                            Type = BetaAgents::Type.Bash,
                        },
                    ],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                    },
                },
            ],
            Version = 0,

            // Null should be interpreted as omitted for these properties
            Model = null,
        };

        Assert.Null(model.Model);
        Assert.False(model.RawData.ContainsKey("model"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullInWithAreUnset_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentWithOverridesParams
        {
            ID = "id",
            McpServers =
            [
                new Agents::BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Model = new Agents::BetaManagedAgentsBedrockModelConfigParams()
            {
                ID = "us.anthropic.claude-sonnet-5-5",
                Effort = Agents::BetaManagedAgentsEffortLevel.Low,
            },
            Skills = [new Agents::BetaManagedAgentsSandboxPathSkillParams("/workspace/skills")],
            System = "system",
            Tools =
            [
                new BetaAgents::BetaManagedAgentsAgentToolset20260401Params()
                {
                    Configs =
                    [
                        new BetaAgents::BetaManagedAgentsBashToolConfigParams()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                            Type = BetaAgents::Type.Bash,
                        },
                    ],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                    },
                },
            ],
            Version = 0,
        } with
        {
            // Null should be interpreted as omitted for these properties
            Model = null,
        };

        Assert.Null(model.Model);
        Assert.False(model.RawData.ContainsKey("model"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentWithOverridesParams
        {
            ID = "id",
            McpServers =
            [
                new Agents::BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Skills = [new Agents::BetaManagedAgentsSandboxPathSkillParams("/workspace/skills")],
            System = "system",
            Tools =
            [
                new BetaAgents::BetaManagedAgentsAgentToolset20260401Params()
                {
                    Configs =
                    [
                        new BetaAgents::BetaManagedAgentsBashToolConfigParams()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                            Type = BetaAgents::Type.Bash,
                        },
                    ],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                    },
                },
            ],
            Version = 0,

            // Null should be interpreted as omitted for these properties
            Model = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentWithOverridesParams
        {
            ID = "id",
            Model = new Agents::BetaManagedAgentsBedrockModelConfigParams()
            {
                ID = "us.anthropic.claude-sonnet-5-5",
                Effort = Agents::BetaManagedAgentsEffortLevel.Low,
            },
        };

        Assert.Null(model.McpServers);
        Assert.False(model.RawData.ContainsKey("mcp_servers"));
        Assert.Null(model.Skills);
        Assert.False(model.RawData.ContainsKey("skills"));
        Assert.Null(model.System);
        Assert.False(model.RawData.ContainsKey("system"));
        Assert.Null(model.Tools);
        Assert.False(model.RawData.ContainsKey("tools"));
        Assert.Null(model.Version);
        Assert.False(model.RawData.ContainsKey("version"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentWithOverridesParams
        {
            ID = "id",
            Model = new Agents::BetaManagedAgentsBedrockModelConfigParams()
            {
                ID = "us.anthropic.claude-sonnet-5-5",
                Effort = Agents::BetaManagedAgentsEffortLevel.Low,
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentWithOverridesParams
        {
            ID = "id",
            Model = new Agents::BetaManagedAgentsBedrockModelConfigParams()
            {
                ID = "us.anthropic.claude-sonnet-5-5",
                Effort = Agents::BetaManagedAgentsEffortLevel.Low,
            },

            McpServers = null,
            Skills = null,
            System = null,
            Tools = null,
            Version = null,
        };

        Assert.Null(model.McpServers);
        Assert.True(model.RawData.ContainsKey("mcp_servers"));
        Assert.Null(model.Skills);
        Assert.True(model.RawData.ContainsKey("skills"));
        Assert.Null(model.System);
        Assert.True(model.RawData.ContainsKey("system"));
        Assert.Null(model.Tools);
        Assert.True(model.RawData.ContainsKey("tools"));
        Assert.Null(model.Version);
        Assert.True(model.RawData.ContainsKey("version"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentWithOverridesParams
        {
            ID = "id",
            Model = new Agents::BetaManagedAgentsBedrockModelConfigParams()
            {
                ID = "us.anthropic.claude-sonnet-5-5",
                Effort = Agents::BetaManagedAgentsEffortLevel.Low,
            },

            McpServers = null,
            Skills = null,
            System = null,
            Tools = null,
            Version = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentWithOverridesParams
        {
            ID = "id",
            McpServers =
            [
                new Agents::BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Model = new Agents::BetaManagedAgentsBedrockModelConfigParams()
            {
                ID = "us.anthropic.claude-sonnet-5-5",
                Effort = Agents::BetaManagedAgentsEffortLevel.Low,
            },
            Skills = [new Agents::BetaManagedAgentsSandboxPathSkillParams("/workspace/skills")],
            System = "system",
            Tools =
            [
                new BetaAgents::BetaManagedAgentsAgentToolset20260401Params()
                {
                    Configs =
                    [
                        new BetaAgents::BetaManagedAgentsBashToolConfigParams()
                        {
                            Enabled = true,
                            PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                            Type = BetaAgents::Type.Bash,
                        },
                    ],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaAgents::BetaManagedAgentsAlwaysAllowPolicy(),
                    },
                },
            ],
            Version = 0,
        };

        BetaManagedAgentsBedrockAgentWithOverridesParams copied = new(model);

        Assert.Equal(model, copied);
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
        Model value = new Agents::BetaManagedAgentsBedrockModelConfigParams()
        {
            ID = "us.anthropic.claude-sonnet-5-5",
            Effort = Agents::BetaManagedAgentsEffortLevel.Low,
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
        Model value = new Agents::BetaManagedAgentsBedrockModelConfigParams()
        {
            ID = "us.anthropic.claude-sonnet-5-5",
            Effort = Agents::BetaManagedAgentsEffortLevel.Low,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Model>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
