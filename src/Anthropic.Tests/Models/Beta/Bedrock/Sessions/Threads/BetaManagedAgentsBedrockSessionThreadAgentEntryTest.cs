using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Agents;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Bedrock.Sessions;
using Anthropic.Models.Beta.Bedrock.Sessions.Threads;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Threads;

public class BetaManagedAgentsBedrockSessionThreadAgentEntryTest : TestBase
{
    [Fact]
    public void BetaManagedAgentsBedrockSessionThreadAgentValidationWorks()
    {
        BetaManagedAgentsBedrockSessionThreadAgentEntry value =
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
            };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsBedrockSessionThreadAgentSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionThreadAgentEntry value =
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
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionThreadAgentEntry>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsBedrockSessionThreadAgentTypeWorks()
    {
        BetaManagedAgentsBedrockSessionThreadAgentEntry value =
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
            };
        Assert.Equal(BetaManagedAgentsBedrockSessionThreadAgentEntryType.Agent, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsBedrockSessionThreadAgentEntry value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "agent"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsBedrockSessionThreadAgentEntryType> expectedType =
            BetaManagedAgentsBedrockSessionThreadAgentEntryType.Agent;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsBedrockSessionThreadAgentEntry emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsBedrockSessionThreadAgentEntryTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockSessionThreadAgentEntryType.Agent)]
    public void Validation_Works(BetaManagedAgentsBedrockSessionThreadAgentEntryType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockSessionThreadAgentEntryType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionThreadAgentEntryType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsBedrockSessionThreadAgentEntryType.Agent, 992270882, "agent")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockSessionThreadAgentEntryType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockSessionThreadAgentEntryType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionThreadAgentEntryType>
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
            ApiEnum<string, BetaManagedAgentsBedrockSessionThreadAgentEntryType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionThreadAgentEntryType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
