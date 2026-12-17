using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Sessions.Events;

public class BetaManagedAgentsMcpSkillDecisionParamsTest : TestBase
{
    [Fact]
    public void AllowValidationWorks()
    {
        BetaManagedAgentsMcpSkillDecisionParams value =
            new BetaManagedAgentsMcpSkillDecisionAllowParams();
        value.Validate();
    }

    [Fact]
    public void DenyValidationWorks()
    {
        BetaManagedAgentsMcpSkillDecisionParams value =
            new BetaManagedAgentsMcpSkillDecisionDenyParams() { Message = "message" };
        value.Validate();
    }

    [Fact]
    public void AllowSerializationRoundtripWorks()
    {
        BetaManagedAgentsMcpSkillDecisionParams value =
            new BetaManagedAgentsMcpSkillDecisionAllowParams();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillDecisionParams>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DenySerializationRoundtripWorks()
    {
        BetaManagedAgentsMcpSkillDecisionParams value =
            new BetaManagedAgentsMcpSkillDecisionDenyParams() { Message = "message" };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillDecisionParams>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AllowTypeWorks()
    {
        BetaManagedAgentsMcpSkillDecisionParams value =
            new BetaManagedAgentsMcpSkillDecisionAllowParams();
        Assert.Equal(BetaManagedAgentsMcpSkillDecisionParamsType.Allow, value.Type.Value());
    }

    [Fact]
    public void DenyTypeWorks()
    {
        BetaManagedAgentsMcpSkillDecisionParams value =
            new BetaManagedAgentsMcpSkillDecisionDenyParams() { Message = "message" };
        Assert.Equal(BetaManagedAgentsMcpSkillDecisionParamsType.Deny, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsMcpSkillDecisionParams value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "allow"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsMcpSkillDecisionParamsType> expectedType =
            BetaManagedAgentsMcpSkillDecisionParamsType.Allow;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsMcpSkillDecisionParams emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsMcpSkillDecisionParamsTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsMcpSkillDecisionParamsType.Allow)]
    [InlineData(BetaManagedAgentsMcpSkillDecisionParamsType.Deny)]
    public void Validation_Works(BetaManagedAgentsMcpSkillDecisionParamsType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsMcpSkillDecisionParamsType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsMcpSkillDecisionParamsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsMcpSkillDecisionParamsType.Allow, 745158065, "allow")]
    [InlineData(BetaManagedAgentsMcpSkillDecisionParamsType.Deny, 1766852004, "deny")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsMcpSkillDecisionParamsType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsMcpSkillDecisionParamsType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsMcpSkillDecisionParamsType>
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
            ApiEnum<string, BetaManagedAgentsMcpSkillDecisionParamsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsMcpSkillDecisionParamsType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
