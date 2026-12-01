using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Agents;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Bedrock.Sessions;
using Anthropic.Models.Beta.Sessions;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions;

public class BetaManagedAgentsBedrockSessionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockSession
        {
            ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Agent = new()
            {
                ID = "agent_011CZkYpogX7uDKUyvBTophP",
                Description = "A general-purpose starter agent.",
                McpServers = [],
                Model = new()
                {
                    ID = BetaManagedAgentsModel.ClaudeFable5_2,
                    Effort = new BetaManagedAgentsEffortLow(),
                    InferenceGeo = "inference_geo",
                    Speed = Speed.Standard,
                },
                Multiagent = null,
                Name = "My First Agent",
                Skills = [new BetaManagedAgentsSandboxPathSkill("/opt/company-skills")],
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
                ],
                Version = 1,
            },
            ArchivedAt = null,
            Budget = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            EnvironmentID =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5",
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
            OutcomeEvaluations = [],
            ResourceArn = null,
            Resources =
            [
                new BetaManagedAgentsS3MountResource()
                {
                    ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1b",
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Description = "The finished claim report",
                    Instructions = null,
                    IsOutput = true,
                    MountAs = MountAs.ReadWrite,
                    MountPath = "/mnt/outputs",
                    Region = "us-east-1",
                    S3Uri = "s3://acme-agents/outputs/sesn_011CZkZAtmR3yMPDzynEDxu7/",
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                },
            ],
            Stats = new() { ActiveSeconds = 0, DurationSeconds = 0 },
            Status = BetaManagedAgentsBedrockSessionStatus.Idle,
            Title = "Claim 2291",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Usage = new()
            {
                ActiveSeconds = 0,
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheReadInputTokens = 0,
                InputTokens = 0,
                ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                OutputTokens = 0,
                ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
            },
            WorkingDirectory = "/mnt/workspace",
            ExecutionIdentity = new BetaManagedAgentsAwsRoleExecutionIdentity(
                "arn:aws:iam::111122223333:role/ExampleRole"
            ),
        };

        string expectedID = "sesn_011CZkZAtmR3yMPDzynEDxu7";
        BetaManagedAgentsBedrockSessionAgent expectedAgent = new()
        {
            ID = "agent_011CZkYpogX7uDKUyvBTophP",
            Description = "A general-purpose starter agent.",
            McpServers = [],
            Model = new()
            {
                ID = BetaManagedAgentsModel.ClaudeFable5_2,
                Effort = new BetaManagedAgentsEffortLow(),
                InferenceGeo = "inference_geo",
                Speed = Speed.Standard,
            },
            Multiagent = null,
            Name = "My First Agent",
            Skills = [new BetaManagedAgentsSandboxPathSkill("/opt/company-skills")],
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
            ],
            Version = 1,
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        BetaManagedAgentsCallerIdentity expectedCreatedBy = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn:aws:iam::111122223333:role/ExampleRole",
            RoleID = "AROAEXAMPLEID",
        };
        string expectedEnvironmentID =
            "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5";
        Dictionary<string, string> expectedMetadata = new() { { "foo", "bar" } };
        List<BetaManagedAgentsOutcomeEvaluationResource> expectedOutcomeEvaluations = [];
        List<BetaManagedAgentsBedrockSessionResource> expectedResources =
        [
            new BetaManagedAgentsS3MountResource()
            {
                ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1b",
                CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                Description = "The finished claim report",
                Instructions = null,
                IsOutput = true,
                MountAs = MountAs.ReadWrite,
                MountPath = "/mnt/outputs",
                Region = "us-east-1",
                S3Uri = "s3://acme-agents/outputs/sesn_011CZkZAtmR3yMPDzynEDxu7/",
                UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            },
        ];
        BetaManagedAgentsSessionStats expectedStats = new()
        {
            ActiveSeconds = 0,
            DurationSeconds = 0,
        };
        ApiEnum<string, BetaManagedAgentsBedrockSessionStatus> expectedStatus =
            BetaManagedAgentsBedrockSessionStatus.Idle;
        string expectedTitle = "Claim 2291";
        JsonElement expectedType = JsonSerializer.SerializeToElement("session");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        BetaManagedAgentsSessionUsage expectedUsage = new()
        {
            ActiveSeconds = 0,
            CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
            CacheReadInputTokens = 0,
            InputTokens = 0,
            ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
            OutputTokens = 0,
            ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
        };
        string expectedWorkingDirectory = "/mnt/workspace";
        BetaManagedAgentsBedrockExecutionIdentity expectedExecutionIdentity =
            new BetaManagedAgentsAwsRoleExecutionIdentity(
                "arn:aws:iam::111122223333:role/ExampleRole"
            );

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAgent, model.Agent);
        Assert.Null(model.ArchivedAt);
        Assert.Null(model.Budget);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCreatedBy, model.CreatedBy);
        Assert.Equal(expectedEnvironmentID, model.EnvironmentID);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedOutcomeEvaluations.Count, model.OutcomeEvaluations.Count);
        for (int i = 0; i < expectedOutcomeEvaluations.Count; i++)
        {
            Assert.Equal(expectedOutcomeEvaluations[i], model.OutcomeEvaluations[i]);
        }
        Assert.Null(model.ResourceArn);
        Assert.Equal(expectedResources.Count, model.Resources.Count);
        for (int i = 0; i < expectedResources.Count; i++)
        {
            Assert.Equal(expectedResources[i], model.Resources[i]);
        }
        Assert.Equal(expectedStats, model.Stats);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedTitle, model.Title);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
        Assert.Equal(expectedUsage, model.Usage);
        Assert.Equal(expectedWorkingDirectory, model.WorkingDirectory);
        Assert.Equal(expectedExecutionIdentity, model.ExecutionIdentity);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockSession
        {
            ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Agent = new()
            {
                ID = "agent_011CZkYpogX7uDKUyvBTophP",
                Description = "A general-purpose starter agent.",
                McpServers = [],
                Model = new()
                {
                    ID = BetaManagedAgentsModel.ClaudeFable5_2,
                    Effort = new BetaManagedAgentsEffortLow(),
                    InferenceGeo = "inference_geo",
                    Speed = Speed.Standard,
                },
                Multiagent = null,
                Name = "My First Agent",
                Skills = [new BetaManagedAgentsSandboxPathSkill("/opt/company-skills")],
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
                ],
                Version = 1,
            },
            ArchivedAt = null,
            Budget = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            EnvironmentID =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5",
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
            OutcomeEvaluations = [],
            ResourceArn = null,
            Resources =
            [
                new BetaManagedAgentsS3MountResource()
                {
                    ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1b",
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Description = "The finished claim report",
                    Instructions = null,
                    IsOutput = true,
                    MountAs = MountAs.ReadWrite,
                    MountPath = "/mnt/outputs",
                    Region = "us-east-1",
                    S3Uri = "s3://acme-agents/outputs/sesn_011CZkZAtmR3yMPDzynEDxu7/",
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                },
            ],
            Stats = new() { ActiveSeconds = 0, DurationSeconds = 0 },
            Status = BetaManagedAgentsBedrockSessionStatus.Idle,
            Title = "Claim 2291",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Usage = new()
            {
                ActiveSeconds = 0,
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheReadInputTokens = 0,
                InputTokens = 0,
                ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                OutputTokens = 0,
                ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
            },
            WorkingDirectory = "/mnt/workspace",
            ExecutionIdentity = new BetaManagedAgentsAwsRoleExecutionIdentity(
                "arn:aws:iam::111122223333:role/ExampleRole"
            ),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSession>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockSession
        {
            ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Agent = new()
            {
                ID = "agent_011CZkYpogX7uDKUyvBTophP",
                Description = "A general-purpose starter agent.",
                McpServers = [],
                Model = new()
                {
                    ID = BetaManagedAgentsModel.ClaudeFable5_2,
                    Effort = new BetaManagedAgentsEffortLow(),
                    InferenceGeo = "inference_geo",
                    Speed = Speed.Standard,
                },
                Multiagent = null,
                Name = "My First Agent",
                Skills = [new BetaManagedAgentsSandboxPathSkill("/opt/company-skills")],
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
                ],
                Version = 1,
            },
            ArchivedAt = null,
            Budget = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            EnvironmentID =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5",
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
            OutcomeEvaluations = [],
            ResourceArn = null,
            Resources =
            [
                new BetaManagedAgentsS3MountResource()
                {
                    ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1b",
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Description = "The finished claim report",
                    Instructions = null,
                    IsOutput = true,
                    MountAs = MountAs.ReadWrite,
                    MountPath = "/mnt/outputs",
                    Region = "us-east-1",
                    S3Uri = "s3://acme-agents/outputs/sesn_011CZkZAtmR3yMPDzynEDxu7/",
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                },
            ],
            Stats = new() { ActiveSeconds = 0, DurationSeconds = 0 },
            Status = BetaManagedAgentsBedrockSessionStatus.Idle,
            Title = "Claim 2291",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Usage = new()
            {
                ActiveSeconds = 0,
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheReadInputTokens = 0,
                InputTokens = 0,
                ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                OutputTokens = 0,
                ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
            },
            WorkingDirectory = "/mnt/workspace",
            ExecutionIdentity = new BetaManagedAgentsAwsRoleExecutionIdentity(
                "arn:aws:iam::111122223333:role/ExampleRole"
            ),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSession>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "sesn_011CZkZAtmR3yMPDzynEDxu7";
        BetaManagedAgentsBedrockSessionAgent expectedAgent = new()
        {
            ID = "agent_011CZkYpogX7uDKUyvBTophP",
            Description = "A general-purpose starter agent.",
            McpServers = [],
            Model = new()
            {
                ID = BetaManagedAgentsModel.ClaudeFable5_2,
                Effort = new BetaManagedAgentsEffortLow(),
                InferenceGeo = "inference_geo",
                Speed = Speed.Standard,
            },
            Multiagent = null,
            Name = "My First Agent",
            Skills = [new BetaManagedAgentsSandboxPathSkill("/opt/company-skills")],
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
            ],
            Version = 1,
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        BetaManagedAgentsCallerIdentity expectedCreatedBy = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn:aws:iam::111122223333:role/ExampleRole",
            RoleID = "AROAEXAMPLEID",
        };
        string expectedEnvironmentID =
            "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5";
        Dictionary<string, string> expectedMetadata = new() { { "foo", "bar" } };
        List<BetaManagedAgentsOutcomeEvaluationResource> expectedOutcomeEvaluations = [];
        List<BetaManagedAgentsBedrockSessionResource> expectedResources =
        [
            new BetaManagedAgentsS3MountResource()
            {
                ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1b",
                CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                Description = "The finished claim report",
                Instructions = null,
                IsOutput = true,
                MountAs = MountAs.ReadWrite,
                MountPath = "/mnt/outputs",
                Region = "us-east-1",
                S3Uri = "s3://acme-agents/outputs/sesn_011CZkZAtmR3yMPDzynEDxu7/",
                UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            },
        ];
        BetaManagedAgentsSessionStats expectedStats = new()
        {
            ActiveSeconds = 0,
            DurationSeconds = 0,
        };
        ApiEnum<string, BetaManagedAgentsBedrockSessionStatus> expectedStatus =
            BetaManagedAgentsBedrockSessionStatus.Idle;
        string expectedTitle = "Claim 2291";
        JsonElement expectedType = JsonSerializer.SerializeToElement("session");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        BetaManagedAgentsSessionUsage expectedUsage = new()
        {
            ActiveSeconds = 0,
            CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
            CacheReadInputTokens = 0,
            InputTokens = 0,
            ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
            OutputTokens = 0,
            ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
        };
        string expectedWorkingDirectory = "/mnt/workspace";
        BetaManagedAgentsBedrockExecutionIdentity expectedExecutionIdentity =
            new BetaManagedAgentsAwsRoleExecutionIdentity(
                "arn:aws:iam::111122223333:role/ExampleRole"
            );

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAgent, deserialized.Agent);
        Assert.Null(deserialized.ArchivedAt);
        Assert.Null(deserialized.Budget);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCreatedBy, deserialized.CreatedBy);
        Assert.Equal(expectedEnvironmentID, deserialized.EnvironmentID);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedOutcomeEvaluations.Count, deserialized.OutcomeEvaluations.Count);
        for (int i = 0; i < expectedOutcomeEvaluations.Count; i++)
        {
            Assert.Equal(expectedOutcomeEvaluations[i], deserialized.OutcomeEvaluations[i]);
        }
        Assert.Null(deserialized.ResourceArn);
        Assert.Equal(expectedResources.Count, deserialized.Resources.Count);
        for (int i = 0; i < expectedResources.Count; i++)
        {
            Assert.Equal(expectedResources[i], deserialized.Resources[i]);
        }
        Assert.Equal(expectedStats, deserialized.Stats);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedTitle, deserialized.Title);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
        Assert.Equal(expectedUsage, deserialized.Usage);
        Assert.Equal(expectedWorkingDirectory, deserialized.WorkingDirectory);
        Assert.Equal(expectedExecutionIdentity, deserialized.ExecutionIdentity);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockSession
        {
            ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Agent = new()
            {
                ID = "agent_011CZkYpogX7uDKUyvBTophP",
                Description = "A general-purpose starter agent.",
                McpServers = [],
                Model = new()
                {
                    ID = BetaManagedAgentsModel.ClaudeFable5_2,
                    Effort = new BetaManagedAgentsEffortLow(),
                    InferenceGeo = "inference_geo",
                    Speed = Speed.Standard,
                },
                Multiagent = null,
                Name = "My First Agent",
                Skills = [new BetaManagedAgentsSandboxPathSkill("/opt/company-skills")],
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
                ],
                Version = 1,
            },
            ArchivedAt = null,
            Budget = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            EnvironmentID =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5",
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
            OutcomeEvaluations = [],
            ResourceArn = null,
            Resources =
            [
                new BetaManagedAgentsS3MountResource()
                {
                    ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1b",
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Description = "The finished claim report",
                    Instructions = null,
                    IsOutput = true,
                    MountAs = MountAs.ReadWrite,
                    MountPath = "/mnt/outputs",
                    Region = "us-east-1",
                    S3Uri = "s3://acme-agents/outputs/sesn_011CZkZAtmR3yMPDzynEDxu7/",
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                },
            ],
            Stats = new() { ActiveSeconds = 0, DurationSeconds = 0 },
            Status = BetaManagedAgentsBedrockSessionStatus.Idle,
            Title = "Claim 2291",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Usage = new()
            {
                ActiveSeconds = 0,
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheReadInputTokens = 0,
                InputTokens = 0,
                ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                OutputTokens = 0,
                ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
            },
            WorkingDirectory = "/mnt/workspace",
            ExecutionIdentity = new BetaManagedAgentsAwsRoleExecutionIdentity(
                "arn:aws:iam::111122223333:role/ExampleRole"
            ),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaManagedAgentsBedrockSession
        {
            ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Agent = new()
            {
                ID = "agent_011CZkYpogX7uDKUyvBTophP",
                Description = "A general-purpose starter agent.",
                McpServers = [],
                Model = new()
                {
                    ID = BetaManagedAgentsModel.ClaudeFable5_2,
                    Effort = new BetaManagedAgentsEffortLow(),
                    InferenceGeo = "inference_geo",
                    Speed = Speed.Standard,
                },
                Multiagent = null,
                Name = "My First Agent",
                Skills = [new BetaManagedAgentsSandboxPathSkill("/opt/company-skills")],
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
                ],
                Version = 1,
            },
            ArchivedAt = null,
            Budget = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            EnvironmentID =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5",
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
            OutcomeEvaluations = [],
            ResourceArn = null,
            Resources =
            [
                new BetaManagedAgentsS3MountResource()
                {
                    ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1b",
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Description = "The finished claim report",
                    Instructions = null,
                    IsOutput = true,
                    MountAs = MountAs.ReadWrite,
                    MountPath = "/mnt/outputs",
                    Region = "us-east-1",
                    S3Uri = "s3://acme-agents/outputs/sesn_011CZkZAtmR3yMPDzynEDxu7/",
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                },
            ],
            Stats = new() { ActiveSeconds = 0, DurationSeconds = 0 },
            Status = BetaManagedAgentsBedrockSessionStatus.Idle,
            Title = "Claim 2291",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Usage = new()
            {
                ActiveSeconds = 0,
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheReadInputTokens = 0,
                InputTokens = 0,
                ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                OutputTokens = 0,
                ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
            },
            WorkingDirectory = "/mnt/workspace",
        };

        Assert.Null(model.ExecutionIdentity);
        Assert.False(model.RawData.ContainsKey("execution_identity"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockSession
        {
            ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Agent = new()
            {
                ID = "agent_011CZkYpogX7uDKUyvBTophP",
                Description = "A general-purpose starter agent.",
                McpServers = [],
                Model = new()
                {
                    ID = BetaManagedAgentsModel.ClaudeFable5_2,
                    Effort = new BetaManagedAgentsEffortLow(),
                    InferenceGeo = "inference_geo",
                    Speed = Speed.Standard,
                },
                Multiagent = null,
                Name = "My First Agent",
                Skills = [new BetaManagedAgentsSandboxPathSkill("/opt/company-skills")],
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
                ],
                Version = 1,
            },
            ArchivedAt = null,
            Budget = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            EnvironmentID =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5",
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
            OutcomeEvaluations = [],
            ResourceArn = null,
            Resources =
            [
                new BetaManagedAgentsS3MountResource()
                {
                    ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1b",
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Description = "The finished claim report",
                    Instructions = null,
                    IsOutput = true,
                    MountAs = MountAs.ReadWrite,
                    MountPath = "/mnt/outputs",
                    Region = "us-east-1",
                    S3Uri = "s3://acme-agents/outputs/sesn_011CZkZAtmR3yMPDzynEDxu7/",
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                },
            ],
            Stats = new() { ActiveSeconds = 0, DurationSeconds = 0 },
            Status = BetaManagedAgentsBedrockSessionStatus.Idle,
            Title = "Claim 2291",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Usage = new()
            {
                ActiveSeconds = 0,
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheReadInputTokens = 0,
                InputTokens = 0,
                ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                OutputTokens = 0,
                ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
            },
            WorkingDirectory = "/mnt/workspace",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BetaManagedAgentsBedrockSession
        {
            ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Agent = new()
            {
                ID = "agent_011CZkYpogX7uDKUyvBTophP",
                Description = "A general-purpose starter agent.",
                McpServers = [],
                Model = new()
                {
                    ID = BetaManagedAgentsModel.ClaudeFable5_2,
                    Effort = new BetaManagedAgentsEffortLow(),
                    InferenceGeo = "inference_geo",
                    Speed = Speed.Standard,
                },
                Multiagent = null,
                Name = "My First Agent",
                Skills = [new BetaManagedAgentsSandboxPathSkill("/opt/company-skills")],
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
                ],
                Version = 1,
            },
            ArchivedAt = null,
            Budget = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            EnvironmentID =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5",
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
            OutcomeEvaluations = [],
            ResourceArn = null,
            Resources =
            [
                new BetaManagedAgentsS3MountResource()
                {
                    ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1b",
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Description = "The finished claim report",
                    Instructions = null,
                    IsOutput = true,
                    MountAs = MountAs.ReadWrite,
                    MountPath = "/mnt/outputs",
                    Region = "us-east-1",
                    S3Uri = "s3://acme-agents/outputs/sesn_011CZkZAtmR3yMPDzynEDxu7/",
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                },
            ],
            Stats = new() { ActiveSeconds = 0, DurationSeconds = 0 },
            Status = BetaManagedAgentsBedrockSessionStatus.Idle,
            Title = "Claim 2291",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Usage = new()
            {
                ActiveSeconds = 0,
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheReadInputTokens = 0,
                InputTokens = 0,
                ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                OutputTokens = 0,
                ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
            },
            WorkingDirectory = "/mnt/workspace",

            ExecutionIdentity = null,
        };

        Assert.Null(model.ExecutionIdentity);
        Assert.True(model.RawData.ContainsKey("execution_identity"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockSession
        {
            ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Agent = new()
            {
                ID = "agent_011CZkYpogX7uDKUyvBTophP",
                Description = "A general-purpose starter agent.",
                McpServers = [],
                Model = new()
                {
                    ID = BetaManagedAgentsModel.ClaudeFable5_2,
                    Effort = new BetaManagedAgentsEffortLow(),
                    InferenceGeo = "inference_geo",
                    Speed = Speed.Standard,
                },
                Multiagent = null,
                Name = "My First Agent",
                Skills = [new BetaManagedAgentsSandboxPathSkill("/opt/company-skills")],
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
                ],
                Version = 1,
            },
            ArchivedAt = null,
            Budget = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            EnvironmentID =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5",
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
            OutcomeEvaluations = [],
            ResourceArn = null,
            Resources =
            [
                new BetaManagedAgentsS3MountResource()
                {
                    ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1b",
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Description = "The finished claim report",
                    Instructions = null,
                    IsOutput = true,
                    MountAs = MountAs.ReadWrite,
                    MountPath = "/mnt/outputs",
                    Region = "us-east-1",
                    S3Uri = "s3://acme-agents/outputs/sesn_011CZkZAtmR3yMPDzynEDxu7/",
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                },
            ],
            Stats = new() { ActiveSeconds = 0, DurationSeconds = 0 },
            Status = BetaManagedAgentsBedrockSessionStatus.Idle,
            Title = "Claim 2291",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Usage = new()
            {
                ActiveSeconds = 0,
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheReadInputTokens = 0,
                InputTokens = 0,
                ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                OutputTokens = 0,
                ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
            },
            WorkingDirectory = "/mnt/workspace",

            ExecutionIdentity = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockSession
        {
            ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Agent = new()
            {
                ID = "agent_011CZkYpogX7uDKUyvBTophP",
                Description = "A general-purpose starter agent.",
                McpServers = [],
                Model = new()
                {
                    ID = BetaManagedAgentsModel.ClaudeFable5_2,
                    Effort = new BetaManagedAgentsEffortLow(),
                    InferenceGeo = "inference_geo",
                    Speed = Speed.Standard,
                },
                Multiagent = null,
                Name = "My First Agent",
                Skills = [new BetaManagedAgentsSandboxPathSkill("/opt/company-skills")],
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
                ],
                Version = 1,
            },
            ArchivedAt = null,
            Budget = null,
            CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            CreatedBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            EnvironmentID =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5",
            Metadata = new Dictionary<string, string>() { { "foo", "bar" } },
            OutcomeEvaluations = [],
            ResourceArn = null,
            Resources =
            [
                new BetaManagedAgentsS3MountResource()
                {
                    ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1b",
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Description = "The finished claim report",
                    Instructions = null,
                    IsOutput = true,
                    MountAs = MountAs.ReadWrite,
                    MountPath = "/mnt/outputs",
                    Region = "us-east-1",
                    S3Uri = "s3://acme-agents/outputs/sesn_011CZkZAtmR3yMPDzynEDxu7/",
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                },
            ],
            Stats = new() { ActiveSeconds = 0, DurationSeconds = 0 },
            Status = BetaManagedAgentsBedrockSessionStatus.Idle,
            Title = "Claim 2291",
            UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            Usage = new()
            {
                ActiveSeconds = 0,
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheReadInputTokens = 0,
                InputTokens = 0,
                ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                OutputTokens = 0,
                ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
            },
            WorkingDirectory = "/mnt/workspace",
            ExecutionIdentity = new BetaManagedAgentsAwsRoleExecutionIdentity(
                "arn:aws:iam::111122223333:role/ExampleRole"
            ),
        };

        BetaManagedAgentsBedrockSession copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BetaManagedAgentsBedrockSessionStatusTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockSessionStatus.Rescheduling)]
    [InlineData(BetaManagedAgentsBedrockSessionStatus.Running)]
    [InlineData(BetaManagedAgentsBedrockSessionStatus.Idle)]
    [InlineData(BetaManagedAgentsBedrockSessionStatus.Terminated)]
    public void Validation_Works(BetaManagedAgentsBedrockSessionStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockSessionStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsBedrockSessionStatus.Rescheduling, 1119503949, "rescheduling")]
    [InlineData(BetaManagedAgentsBedrockSessionStatus.Running, 1021872976, "running")]
    [InlineData(BetaManagedAgentsBedrockSessionStatus.Idle, 1049175565, "idle")]
    [InlineData(BetaManagedAgentsBedrockSessionStatus.Terminated, 204140668, "terminated")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockSessionStatus rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockSessionStatus> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionStatus>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
