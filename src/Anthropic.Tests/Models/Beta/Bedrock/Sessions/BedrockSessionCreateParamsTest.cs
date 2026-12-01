using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Bedrock.Sessions;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;
using Anthropic.Models.Beta.Sessions.Events;
using Agents = Anthropic.Models.Beta.Agents;
using Sessions = Anthropic.Models.Beta.Sessions;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions;

public class BedrockSessionCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new BedrockSessionCreateParams
        {
            Agent = "agent_011CZkYpogX7uDKUyvBTophP",
            EnvironmentID =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5",
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            ExecutionIdentity = new("arn:aws:iam::111122223333:role/ExampleRole"),
            InitialEvents = [new([new BetaManagedAgentsTextBlock("Summarize claim 2291.")])],
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Resources =
            [
                new BetaManagedAgentsS3MountResourceParams()
                {
                    MountAs = BetaManagedAgentsS3MountResourceParamsMountAs.ReadWrite,
                    MountPath = "/mnt/outputs",
                    Region = "us-east-1",
                    S3Uri = "s3://acme-agents/outputs/{session_id}/",
                    Description = "The finished claim report",
                    Instructions = "Cite the file and page for every fact you take from these.",
                    IsOutput = true,
                },
            ],
            RoleArn = "arn:y:iam::i:role/y",
            Title = "Claim 2291",
            WorkingDirectory = "/",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        Agent expectedAgent = "agent_011CZkYpogX7uDKUyvBTophP";
        string expectedEnvironmentID =
            "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5";
        Sessions::BetaManagedAgentsBudgetLimit expectedBudget = new(
            new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }
        );
        Agents::BetaManagedAgentsAwsRoleExecutionIdentityParams expectedExecutionIdentity = new(
            "arn:aws:iam::111122223333:role/ExampleRole"
        );
        List<BetaManagedAgentsBedrockUserMessageEventParams> expectedInitialEvents =
        [
            new([new BetaManagedAgentsTextBlock("Summarize claim 2291.")]),
        ];
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        List<BetaManagedAgentsBedrockSessionResourceParams> expectedResources =
        [
            new BetaManagedAgentsS3MountResourceParams()
            {
                MountAs = BetaManagedAgentsS3MountResourceParamsMountAs.ReadWrite,
                MountPath = "/mnt/outputs",
                Region = "us-east-1",
                S3Uri = "s3://acme-agents/outputs/{session_id}/",
                Description = "The finished claim report",
                Instructions = "Cite the file and page for every fact you take from these.",
                IsOutput = true,
            },
        ];
        string expectedRoleArn = "arn:y:iam::i:role/y";
        string expectedTitle = "Claim 2291";
        string expectedWorkingDirectory = "/";
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedAgent, parameters.Agent);
        Assert.Equal(expectedEnvironmentID, parameters.EnvironmentID);
        Assert.Equal(expectedBudget, parameters.Budget);
        Assert.Equal(expectedExecutionIdentity, parameters.ExecutionIdentity);
        Assert.NotNull(parameters.InitialEvents);
        Assert.Equal(expectedInitialEvents.Count, parameters.InitialEvents.Count);
        for (int i = 0; i < expectedInitialEvents.Count; i++)
        {
            Assert.Equal(expectedInitialEvents[i], parameters.InitialEvents[i]);
        }
        Assert.NotNull(parameters.Metadata);
        Assert.Equal(expectedMetadata.Count, parameters.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(parameters.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, parameters.Metadata[item.Key]);
        }
        Assert.NotNull(parameters.Resources);
        Assert.Equal(expectedResources.Count, parameters.Resources.Count);
        for (int i = 0; i < expectedResources.Count; i++)
        {
            Assert.Equal(expectedResources[i], parameters.Resources[i]);
        }
        Assert.Equal(expectedRoleArn, parameters.RoleArn);
        Assert.Equal(expectedTitle, parameters.Title);
        Assert.Equal(expectedWorkingDirectory, parameters.WorkingDirectory);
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
        var parameters = new BedrockSessionCreateParams
        {
            Agent = "agent_011CZkYpogX7uDKUyvBTophP",
            EnvironmentID =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5",
            InitialEvents = [new([new BetaManagedAgentsTextBlock("Summarize claim 2291.")])],
            Resources =
            [
                new BetaManagedAgentsS3MountResourceParams()
                {
                    MountAs = BetaManagedAgentsS3MountResourceParamsMountAs.ReadWrite,
                    MountPath = "/mnt/outputs",
                    Region = "us-east-1",
                    S3Uri = "s3://acme-agents/outputs/{session_id}/",
                    Description = "The finished claim report",
                    Instructions = "Cite the file and page for every fact you take from these.",
                    IsOutput = true,
                },
            ],
            Title = "Claim 2291",
            WorkingDirectory = "/",
        };

        Assert.Null(parameters.Budget);
        Assert.False(parameters.RawBodyData.ContainsKey("budget"));
        Assert.Null(parameters.ExecutionIdentity);
        Assert.False(parameters.RawBodyData.ContainsKey("execution_identity"));
        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.RoleArn);
        Assert.False(parameters.RawBodyData.ContainsKey("role_arn"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new BedrockSessionCreateParams
        {
            Agent = "agent_011CZkYpogX7uDKUyvBTophP",
            EnvironmentID =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5",
            InitialEvents = [new([new BetaManagedAgentsTextBlock("Summarize claim 2291.")])],
            Resources =
            [
                new BetaManagedAgentsS3MountResourceParams()
                {
                    MountAs = BetaManagedAgentsS3MountResourceParamsMountAs.ReadWrite,
                    MountPath = "/mnt/outputs",
                    Region = "us-east-1",
                    S3Uri = "s3://acme-agents/outputs/{session_id}/",
                    Description = "The finished claim report",
                    Instructions = "Cite the file and page for every fact you take from these.",
                    IsOutput = true,
                },
            ],
            Title = "Claim 2291",
            WorkingDirectory = "/",

            // Null should be interpreted as omitted for these properties
            Budget = null,
            ExecutionIdentity = null,
            Metadata = null,
            RoleArn = null,
            Betas = null,
        };

        Assert.Null(parameters.Budget);
        Assert.False(parameters.RawBodyData.ContainsKey("budget"));
        Assert.Null(parameters.ExecutionIdentity);
        Assert.False(parameters.RawBodyData.ContainsKey("execution_identity"));
        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.RoleArn);
        Assert.False(parameters.RawBodyData.ContainsKey("role_arn"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new BedrockSessionCreateParams
        {
            Agent = "agent_011CZkYpogX7uDKUyvBTophP",
            EnvironmentID =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5",
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            ExecutionIdentity = new("arn:aws:iam::111122223333:role/ExampleRole"),
            InitialEvents = [new([new BetaManagedAgentsTextBlock("Summarize claim 2291.")])],
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Resources =
            [
                new BetaManagedAgentsS3MountResourceParams()
                {
                    MountAs = BetaManagedAgentsS3MountResourceParamsMountAs.ReadWrite,
                    MountPath = "/mnt/outputs",
                    Region = "us-east-1",
                    S3Uri = "s3://acme-agents/outputs/{session_id}/",
                    Description = "The finished claim report",
                    Instructions = "Cite the file and page for every fact you take from these.",
                    IsOutput = true,
                },
            ],
            RoleArn = "arn:y:iam::i:role/y",
            Title = "Claim 2291",
            WorkingDirectory = "/",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        } with
        {
            // Null should be interpreted as omitted for these properties
            Budget = null,
            ExecutionIdentity = null,
            Metadata = null,
            RoleArn = null,
            Betas = null,
        };

        Assert.Null(parameters.Budget);
        Assert.False(parameters.RawBodyData.ContainsKey("budget"));
        Assert.Null(parameters.ExecutionIdentity);
        Assert.False(parameters.RawBodyData.ContainsKey("execution_identity"));
        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.RoleArn);
        Assert.False(parameters.RawBodyData.ContainsKey("role_arn"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new BedrockSessionCreateParams
        {
            Agent = "agent_011CZkYpogX7uDKUyvBTophP",
            EnvironmentID =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5",
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            ExecutionIdentity = new("arn:aws:iam::111122223333:role/ExampleRole"),
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            RoleArn = "arn:y:iam::i:role/y",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        Assert.Null(parameters.InitialEvents);
        Assert.False(parameters.RawBodyData.ContainsKey("initial_events"));
        Assert.Null(parameters.Resources);
        Assert.False(parameters.RawBodyData.ContainsKey("resources"));
        Assert.Null(parameters.Title);
        Assert.False(parameters.RawBodyData.ContainsKey("title"));
        Assert.Null(parameters.WorkingDirectory);
        Assert.False(parameters.RawBodyData.ContainsKey("working_directory"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new BedrockSessionCreateParams
        {
            Agent = "agent_011CZkYpogX7uDKUyvBTophP",
            EnvironmentID =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5",
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            ExecutionIdentity = new("arn:aws:iam::111122223333:role/ExampleRole"),
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            RoleArn = "arn:y:iam::i:role/y",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],

            InitialEvents = null,
            Resources = null,
            Title = null,
            WorkingDirectory = null,
        };

        Assert.Null(parameters.InitialEvents);
        Assert.True(parameters.RawBodyData.ContainsKey("initial_events"));
        Assert.Null(parameters.Resources);
        Assert.True(parameters.RawBodyData.ContainsKey("resources"));
        Assert.Null(parameters.Title);
        Assert.True(parameters.RawBodyData.ContainsKey("title"));
        Assert.Null(parameters.WorkingDirectory);
        Assert.True(parameters.RawBodyData.ContainsKey("working_directory"));
    }

    [Fact]
    public void Url_Works()
    {
        BedrockSessionCreateParams parameters = new()
        {
            Agent = "agent_011CZkYpogX7uDKUyvBTophP",
            EnvironmentID =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(TestBase.UrisEqual(new Uri("https://api.anthropic.com/v1/sessions"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        BedrockSessionCreateParams parameters = new()
        {
            Agent = "agent_011CZkYpogX7uDKUyvBTophP",
            EnvironmentID =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5",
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
        var parameters = new BedrockSessionCreateParams
        {
            Agent = "agent_011CZkYpogX7uDKUyvBTophP",
            EnvironmentID =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5",
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
            ExecutionIdentity = new("arn:aws:iam::111122223333:role/ExampleRole"),
            InitialEvents = [new([new BetaManagedAgentsTextBlock("Summarize claim 2291.")])],
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Resources =
            [
                new BetaManagedAgentsS3MountResourceParams()
                {
                    MountAs = BetaManagedAgentsS3MountResourceParamsMountAs.ReadWrite,
                    MountPath = "/mnt/outputs",
                    Region = "us-east-1",
                    S3Uri = "s3://acme-agents/outputs/{session_id}/",
                    Description = "The finished claim report",
                    Instructions = "Cite the file and page for every fact you take from these.",
                    IsOutput = true,
                },
            ],
            RoleArn = "arn:y:iam::i:role/y",
            Title = "Claim 2291",
            WorkingDirectory = "/",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        BedrockSessionCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class AgentTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        Agent value = "string";
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsAgentParamsValidationWorks()
    {
        Agent value = new Sessions::BetaManagedAgentsAgentParams() { ID = "x", Version = 0 };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsBedrockAgentWithOverridesParamsValidationWorks()
    {
        Agent value = new BetaManagedAgentsBedrockAgentWithOverridesParams()
        {
            ID = "id",
            McpServers =
            [
                new BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Model = new BetaManagedAgentsBedrockModelConfigParams()
            {
                ID = "us.anthropic.claude-sonnet-5-5",
                Effort = BetaManagedAgentsEffortLevel.Low,
            },
            Skills = [new BetaManagedAgentsSandboxPathSkillParams("/workspace/skills")],
            System = "system",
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
            Version = 0,
        };
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Agent value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Agent>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsAgentParamsSerializationRoundtripWorks()
    {
        Agent value = new Sessions::BetaManagedAgentsAgentParams() { ID = "x", Version = 0 };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Agent>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsBedrockAgentWithOverridesParamsSerializationRoundtripWorks()
    {
        Agent value = new BetaManagedAgentsBedrockAgentWithOverridesParams()
        {
            ID = "id",
            McpServers =
            [
                new BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
                {
                    GatewayArn =
                        "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                    Name = "example-mcp",
                },
            ],
            Model = new BetaManagedAgentsBedrockModelConfigParams()
            {
                ID = "us.anthropic.claude-sonnet-5-5",
                Effort = BetaManagedAgentsEffortLevel.Low,
            },
            Skills = [new BetaManagedAgentsSandboxPathSkillParams("/workspace/skills")],
            System = "system",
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
            Version = 0,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Agent>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        Agent value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "id": "x",
                  "type": "agent",
                  "version": 0
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        string expectedID = "x";
        JsonElement expectedType = JsonSerializer.SerializeToElement("agent");
        int expectedVersion = 0;

        Assert.Equal(expectedID, value.ID);
        Assert.NotNull(value.Type);
        Assert.True(JsonElement.DeepEquals(expectedType, value.Type.Value));
        Assert.Equal(expectedVersion, value.Version);

        Agent emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Null(emptyValue.ID);
        Assert.Null(emptyValue.Type);
        Assert.Null(emptyValue.Version);

        Agent mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "id": [
                    "invalid"
                  ],
                  "version": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Null(mismatchedValue.ID);
        Assert.Null(mismatchedValue.Version);
    }
}
