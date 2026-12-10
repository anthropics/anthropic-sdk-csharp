using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Agents;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsBedrockAgentTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockAgent
        {
            ID = "agent_011CZkYpogX7uDKUyvBTophP",
            ArchivedAt = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Description = "A general-purpose starter agent.",
            McpServers =
            [
                new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
            Model = new()
            {
                ID = BetaManagedAgentsModel.ClaudeFable5_2,
                Effort = new BetaManagedAgentsEffortLow(),
                InferenceGeo = "inference_geo",
                Speed = Speed.Standard,
            },
            Multiagent = null,
            Name = "My First Agent",
            ResourceArn = null,
            Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
            System =
                "You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user's task end to end.",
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
                new BetaManagedAgentsMcpToolset()
                {
                    Configs = [],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                    },
                    McpServerName = "example-mcp",
                },
            ],
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Version = 1,
            ExecutionIdentity = new BetaManagedAgentsAwsRoleExecutionIdentity(
                "arn:aws:iam::111122223333:role/ExampleAgentRole"
            ),
        };

        string expectedID = "agent_011CZkYpogX7uDKUyvBTophP";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        BetaManagedAgentsCallerIdentity expectedCreatedBy = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn:aws:iam::111122223333:role/ExampleRole",
            RoleID = "AROAEXAMPLEID",
        };
        string expectedDescription = "A general-purpose starter agent.";
        List<BetaManagedAgentsGatewayMcpServer> expectedMcpServers =
        [
            new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
            {
                GatewayArn =
                    "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                Name = "example-mcp",
            },
        ];
        Dictionary<string, string> expectedMetadata = new() { { "foo", "bar" } };
        BetaManagedAgentsModelConfig expectedModel = new()
        {
            ID = BetaManagedAgentsModel.ClaudeFable5_2,
            Effort = new BetaManagedAgentsEffortLow(),
            InferenceGeo = "inference_geo",
            Speed = Speed.Standard,
        };
        string expectedName = "My First Agent";
        List<BetaManagedAgentsSandboxSkill> expectedSkills =
        [
            new BetaManagedAgentsSandboxPathSkill("/workspace/skills"),
        ];
        string expectedSystem =
            "You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user's task end to end.";
        List<BetaManagedAgentsBedrockAgentTool> expectedTools =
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
            new BetaManagedAgentsMcpToolset()
            {
                Configs = [],
                DefaultConfig = new()
                {
                    Enabled = true,
                    PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                },
                McpServerName = "example-mcp",
            },
        ];
        JsonElement expectedType = JsonSerializer.SerializeToElement("agent");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        int expectedVersion = 1;
        BetaManagedAgentsBedrockExecutionIdentity expectedExecutionIdentity =
            new BetaManagedAgentsAwsRoleExecutionIdentity(
                "arn:aws:iam::111122223333:role/ExampleAgentRole"
            );

        Assert.Equal(expectedID, model.ID);
        Assert.Null(model.ArchivedAt);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCreatedBy, model.CreatedBy);
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedMcpServers.Count, model.McpServers.Count);
        for (int i = 0; i < expectedMcpServers.Count; i++)
        {
            Assert.Equal(expectedMcpServers[i], model.McpServers[i]);
        }
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedModel, model.Model);
        Assert.Null(model.Multiagent);
        Assert.Equal(expectedName, model.Name);
        Assert.Null(model.ResourceArn);
        Assert.Equal(expectedSkills.Count, model.Skills.Count);
        for (int i = 0; i < expectedSkills.Count; i++)
        {
            Assert.Equal(expectedSkills[i], model.Skills[i]);
        }
        Assert.Equal(expectedSystem, model.System);
        Assert.Equal(expectedTools.Count, model.Tools.Count);
        for (int i = 0; i < expectedTools.Count; i++)
        {
            Assert.Equal(expectedTools[i], model.Tools[i]);
        }
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
        Assert.Equal(expectedVersion, model.Version);
        Assert.Equal(expectedExecutionIdentity, model.ExecutionIdentity);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockAgent
        {
            ID = "agent_011CZkYpogX7uDKUyvBTophP",
            ArchivedAt = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Description = "A general-purpose starter agent.",
            McpServers =
            [
                new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
            Model = new()
            {
                ID = BetaManagedAgentsModel.ClaudeFable5_2,
                Effort = new BetaManagedAgentsEffortLow(),
                InferenceGeo = "inference_geo",
                Speed = Speed.Standard,
            },
            Multiagent = null,
            Name = "My First Agent",
            ResourceArn = null,
            Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
            System =
                "You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user's task end to end.",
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
                new BetaManagedAgentsMcpToolset()
                {
                    Configs = [],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                    },
                    McpServerName = "example-mcp",
                },
            ],
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Version = 1,
            ExecutionIdentity = new BetaManagedAgentsAwsRoleExecutionIdentity(
                "arn:aws:iam::111122223333:role/ExampleAgentRole"
            ),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockAgent
        {
            ID = "agent_011CZkYpogX7uDKUyvBTophP",
            ArchivedAt = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Description = "A general-purpose starter agent.",
            McpServers =
            [
                new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
            Model = new()
            {
                ID = BetaManagedAgentsModel.ClaudeFable5_2,
                Effort = new BetaManagedAgentsEffortLow(),
                InferenceGeo = "inference_geo",
                Speed = Speed.Standard,
            },
            Multiagent = null,
            Name = "My First Agent",
            ResourceArn = null,
            Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
            System =
                "You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user's task end to end.",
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
                new BetaManagedAgentsMcpToolset()
                {
                    Configs = [],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                    },
                    McpServerName = "example-mcp",
                },
            ],
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Version = 1,
            ExecutionIdentity = new BetaManagedAgentsAwsRoleExecutionIdentity(
                "arn:aws:iam::111122223333:role/ExampleAgentRole"
            ),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "agent_011CZkYpogX7uDKUyvBTophP";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        BetaManagedAgentsCallerIdentity expectedCreatedBy = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn:aws:iam::111122223333:role/ExampleRole",
            RoleID = "AROAEXAMPLEID",
        };
        string expectedDescription = "A general-purpose starter agent.";
        List<BetaManagedAgentsGatewayMcpServer> expectedMcpServers =
        [
            new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
            {
                GatewayArn =
                    "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                Name = "example-mcp",
            },
        ];
        Dictionary<string, string> expectedMetadata = new() { { "foo", "bar" } };
        BetaManagedAgentsModelConfig expectedModel = new()
        {
            ID = BetaManagedAgentsModel.ClaudeFable5_2,
            Effort = new BetaManagedAgentsEffortLow(),
            InferenceGeo = "inference_geo",
            Speed = Speed.Standard,
        };
        string expectedName = "My First Agent";
        List<BetaManagedAgentsSandboxSkill> expectedSkills =
        [
            new BetaManagedAgentsSandboxPathSkill("/workspace/skills"),
        ];
        string expectedSystem =
            "You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user's task end to end.";
        List<BetaManagedAgentsBedrockAgentTool> expectedTools =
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
            new BetaManagedAgentsMcpToolset()
            {
                Configs = [],
                DefaultConfig = new()
                {
                    Enabled = true,
                    PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                },
                McpServerName = "example-mcp",
            },
        ];
        JsonElement expectedType = JsonSerializer.SerializeToElement("agent");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        int expectedVersion = 1;
        BetaManagedAgentsBedrockExecutionIdentity expectedExecutionIdentity =
            new BetaManagedAgentsAwsRoleExecutionIdentity(
                "arn:aws:iam::111122223333:role/ExampleAgentRole"
            );

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Null(deserialized.ArchivedAt);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCreatedBy, deserialized.CreatedBy);
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedMcpServers.Count, deserialized.McpServers.Count);
        for (int i = 0; i < expectedMcpServers.Count; i++)
        {
            Assert.Equal(expectedMcpServers[i], deserialized.McpServers[i]);
        }
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedModel, deserialized.Model);
        Assert.Null(deserialized.Multiagent);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Null(deserialized.ResourceArn);
        Assert.Equal(expectedSkills.Count, deserialized.Skills.Count);
        for (int i = 0; i < expectedSkills.Count; i++)
        {
            Assert.Equal(expectedSkills[i], deserialized.Skills[i]);
        }
        Assert.Equal(expectedSystem, deserialized.System);
        Assert.Equal(expectedTools.Count, deserialized.Tools.Count);
        for (int i = 0; i < expectedTools.Count; i++)
        {
            Assert.Equal(expectedTools[i], deserialized.Tools[i]);
        }
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
        Assert.Equal(expectedVersion, deserialized.Version);
        Assert.Equal(expectedExecutionIdentity, deserialized.ExecutionIdentity);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockAgent
        {
            ID = "agent_011CZkYpogX7uDKUyvBTophP",
            ArchivedAt = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Description = "A general-purpose starter agent.",
            McpServers =
            [
                new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
            Model = new()
            {
                ID = BetaManagedAgentsModel.ClaudeFable5_2,
                Effort = new BetaManagedAgentsEffortLow(),
                InferenceGeo = "inference_geo",
                Speed = Speed.Standard,
            },
            Multiagent = null,
            Name = "My First Agent",
            ResourceArn = null,
            Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
            System =
                "You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user's task end to end.",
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
                new BetaManagedAgentsMcpToolset()
                {
                    Configs = [],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                    },
                    McpServerName = "example-mcp",
                },
            ],
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Version = 1,
            ExecutionIdentity = new BetaManagedAgentsAwsRoleExecutionIdentity(
                "arn:aws:iam::111122223333:role/ExampleAgentRole"
            ),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaManagedAgentsBedrockAgent
        {
            ID = "agent_011CZkYpogX7uDKUyvBTophP",
            ArchivedAt = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Description = "A general-purpose starter agent.",
            McpServers =
            [
                new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
            Model = new()
            {
                ID = BetaManagedAgentsModel.ClaudeFable5_2,
                Effort = new BetaManagedAgentsEffortLow(),
                InferenceGeo = "inference_geo",
                Speed = Speed.Standard,
            },
            Multiagent = null,
            Name = "My First Agent",
            ResourceArn = null,
            Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
            System =
                "You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user's task end to end.",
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
                new BetaManagedAgentsMcpToolset()
                {
                    Configs = [],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                    },
                    McpServerName = "example-mcp",
                },
            ],
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Version = 1,
        };

        Assert.Null(model.ExecutionIdentity);
        Assert.False(model.RawData.ContainsKey("execution_identity"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockAgent
        {
            ID = "agent_011CZkYpogX7uDKUyvBTophP",
            ArchivedAt = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Description = "A general-purpose starter agent.",
            McpServers =
            [
                new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
            Model = new()
            {
                ID = BetaManagedAgentsModel.ClaudeFable5_2,
                Effort = new BetaManagedAgentsEffortLow(),
                InferenceGeo = "inference_geo",
                Speed = Speed.Standard,
            },
            Multiagent = null,
            Name = "My First Agent",
            ResourceArn = null,
            Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
            System =
                "You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user's task end to end.",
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
                new BetaManagedAgentsMcpToolset()
                {
                    Configs = [],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                    },
                    McpServerName = "example-mcp",
                },
            ],
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Version = 1,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BetaManagedAgentsBedrockAgent
        {
            ID = "agent_011CZkYpogX7uDKUyvBTophP",
            ArchivedAt = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Description = "A general-purpose starter agent.",
            McpServers =
            [
                new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
            Model = new()
            {
                ID = BetaManagedAgentsModel.ClaudeFable5_2,
                Effort = new BetaManagedAgentsEffortLow(),
                InferenceGeo = "inference_geo",
                Speed = Speed.Standard,
            },
            Multiagent = null,
            Name = "My First Agent",
            ResourceArn = null,
            Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
            System =
                "You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user's task end to end.",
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
                new BetaManagedAgentsMcpToolset()
                {
                    Configs = [],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                    },
                    McpServerName = "example-mcp",
                },
            ],
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Version = 1,

            ExecutionIdentity = null,
        };

        Assert.Null(model.ExecutionIdentity);
        Assert.True(model.RawData.ContainsKey("execution_identity"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockAgent
        {
            ID = "agent_011CZkYpogX7uDKUyvBTophP",
            ArchivedAt = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Description = "A general-purpose starter agent.",
            McpServers =
            [
                new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
            Model = new()
            {
                ID = BetaManagedAgentsModel.ClaudeFable5_2,
                Effort = new BetaManagedAgentsEffortLow(),
                InferenceGeo = "inference_geo",
                Speed = Speed.Standard,
            },
            Multiagent = null,
            Name = "My First Agent",
            ResourceArn = null,
            Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
            System =
                "You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user's task end to end.",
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
                new BetaManagedAgentsMcpToolset()
                {
                    Configs = [],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                    },
                    McpServerName = "example-mcp",
                },
            ],
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Version = 1,

            ExecutionIdentity = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockAgent
        {
            ID = "agent_011CZkYpogX7uDKUyvBTophP",
            ArchivedAt = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Description = "A general-purpose starter agent.",
            McpServers =
            [
                new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
            Model = new()
            {
                ID = BetaManagedAgentsModel.ClaudeFable5_2,
                Effort = new BetaManagedAgentsEffortLow(),
                InferenceGeo = "inference_geo",
                Speed = Speed.Standard,
            },
            Multiagent = null,
            Name = "My First Agent",
            ResourceArn = null,
            Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
            System =
                "You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user's task end to end.",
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
                new BetaManagedAgentsMcpToolset()
                {
                    Configs = [],
                    DefaultConfig = new()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaManagedAgentsAlwaysAskPolicy(),
                    },
                    McpServerName = "example-mcp",
                },
            ],
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Version = 1,
            ExecutionIdentity = new BetaManagedAgentsAwsRoleExecutionIdentity(
                "arn:aws:iam::111122223333:role/ExampleAgentRole"
            ),
        };

        BetaManagedAgentsBedrockAgent copied = new(model);

        Assert.Equal(model, copied);
    }
}
