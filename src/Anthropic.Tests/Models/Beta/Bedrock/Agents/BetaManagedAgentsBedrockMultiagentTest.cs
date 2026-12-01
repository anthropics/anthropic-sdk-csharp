using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Agents;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsBedrockMultiagentTest : TestBase
{
    [Fact]
    public void CoordinatorValidationWorks()
    {
        BetaManagedAgentsBedrockMultiagent value =
            new BetaManagedAgentsBedrockMultiagentCoordinator(
                [
                    new BetaManagedAgentsAgentReference()
                    {
                        ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                        Version = 1,
                    },
                ]
            );
        value.Validate();
    }

    [Fact]
    public void CoordinatorSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockMultiagent value =
            new BetaManagedAgentsBedrockMultiagentCoordinator(
                [
                    new BetaManagedAgentsAgentReference()
                    {
                        ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                        Version = 1,
                    },
                ]
            );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockMultiagent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CoordinatorTypeWorks()
    {
        BetaManagedAgentsBedrockMultiagent value =
            new BetaManagedAgentsBedrockMultiagentCoordinator(
                [
                    new BetaManagedAgentsAgentReference()
                    {
                        ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                        Version = 1,
                    },
                ]
            );
        Assert.Equal(BetaManagedAgentsBedrockMultiagentType.Coordinator, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsBedrockMultiagent value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "coordinator"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsBedrockMultiagentType> expectedType =
            BetaManagedAgentsBedrockMultiagentType.Coordinator;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsBedrockMultiagent emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsBedrockMultiagentTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockMultiagentType.Coordinator)]
    public void Validation_Works(BetaManagedAgentsBedrockMultiagentType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockMultiagentType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockMultiagentType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsBedrockMultiagentType.Coordinator, 1212950186, "coordinator")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockMultiagentType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockMultiagentType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockMultiagentType>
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
            ApiEnum<string, BetaManagedAgentsBedrockMultiagentType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockMultiagentType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
