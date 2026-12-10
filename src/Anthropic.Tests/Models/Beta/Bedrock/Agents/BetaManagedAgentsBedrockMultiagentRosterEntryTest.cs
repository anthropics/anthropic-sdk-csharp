using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Agents;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsBedrockMultiagentRosterEntryTest : TestBase
{
    [Fact]
    public void AgentReferenceValidationWorks()
    {
        BetaManagedAgentsBedrockMultiagentRosterEntry value = new BetaManagedAgentsAgentReference()
        {
            ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
            Version = 1,
        };
        value.Validate();
    }

    [Fact]
    public void AgentReferenceSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockMultiagentRosterEntry value = new BetaManagedAgentsAgentReference()
        {
            ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
            Version = 1,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockMultiagentRosterEntry>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentReferenceTypeWorks()
    {
        BetaManagedAgentsBedrockMultiagentRosterEntry value = new BetaManagedAgentsAgentReference()
        {
            ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
            Version = 1,
        };
        Assert.Equal(BetaManagedAgentsBedrockMultiagentRosterEntryType.Agent, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsBedrockMultiagentRosterEntry value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "agent"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsBedrockMultiagentRosterEntryType> expectedType =
            BetaManagedAgentsBedrockMultiagentRosterEntryType.Agent;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsBedrockMultiagentRosterEntry emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsBedrockMultiagentRosterEntryTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockMultiagentRosterEntryType.Agent)]
    public void Validation_Works(BetaManagedAgentsBedrockMultiagentRosterEntryType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockMultiagentRosterEntryType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockMultiagentRosterEntryType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsBedrockMultiagentRosterEntryType.Agent, 992270882, "agent")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockMultiagentRosterEntryType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockMultiagentRosterEntryType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockMultiagentRosterEntryType>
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
            ApiEnum<string, BetaManagedAgentsBedrockMultiagentRosterEntryType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockMultiagentRosterEntryType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
