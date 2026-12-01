using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Agents;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsBedrockMultiagentParamsTest : TestBase
{
    [Fact]
    public void CoordinatorValidationWorks()
    {
        BetaManagedAgentsBedrockMultiagentParams value =
            new BetaManagedAgentsBedrockMultiagentCoordinatorParams(
                ["agent_011CZkYqphY8vELVzwCUpqiQ", new BetaManagedAgentsMultiagentSelfParams()]
            );
        value.Validate();
    }

    [Fact]
    public void CoordinatorSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockMultiagentParams value =
            new BetaManagedAgentsBedrockMultiagentCoordinatorParams(
                ["agent_011CZkYqphY8vELVzwCUpqiQ", new BetaManagedAgentsMultiagentSelfParams()]
            );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockMultiagentParams>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CoordinatorTypeWorks()
    {
        BetaManagedAgentsBedrockMultiagentParams value =
            new BetaManagedAgentsBedrockMultiagentCoordinatorParams(
                ["agent_011CZkYqphY8vELVzwCUpqiQ", new BetaManagedAgentsMultiagentSelfParams()]
            );
        Assert.Equal(BetaManagedAgentsBedrockMultiagentParamsType.Coordinator, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsBedrockMultiagentParams value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "coordinator"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsBedrockMultiagentParamsType> expectedType =
            BetaManagedAgentsBedrockMultiagentParamsType.Coordinator;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsBedrockMultiagentParams emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsBedrockMultiagentParamsTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockMultiagentParamsType.Coordinator)]
    public void Validation_Works(BetaManagedAgentsBedrockMultiagentParamsType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockMultiagentParamsType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockMultiagentParamsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        BetaManagedAgentsBedrockMultiagentParamsType.Coordinator,
        1212950186,
        "coordinator"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockMultiagentParamsType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockMultiagentParamsType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockMultiagentParamsType>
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
            ApiEnum<string, BetaManagedAgentsBedrockMultiagentParamsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockMultiagentParamsType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
