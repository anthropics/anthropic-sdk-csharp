using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Sessions.Events;

public class BetaManagedAgentsMcpSkillDecisionTest : TestBase
{
    [Fact]
    public void AllowValidationWorks()
    {
        BetaManagedAgentsMcpSkillDecision value = new BetaManagedAgentsMcpSkillDecisionAllow();
        value.Validate();
    }

    [Fact]
    public void DenyValidationWorks()
    {
        BetaManagedAgentsMcpSkillDecision value = new BetaManagedAgentsMcpSkillDecisionDeny(
            "message"
        );
        value.Validate();
    }

    [Fact]
    public void AllowSerializationRoundtripWorks()
    {
        BetaManagedAgentsMcpSkillDecision value = new BetaManagedAgentsMcpSkillDecisionAllow();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillDecision>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DenySerializationRoundtripWorks()
    {
        BetaManagedAgentsMcpSkillDecision value = new BetaManagedAgentsMcpSkillDecisionDeny(
            "message"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillDecision>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AllowTypeWorks()
    {
        BetaManagedAgentsMcpSkillDecision value = new BetaManagedAgentsMcpSkillDecisionAllow();
        Assert.Equal(BetaManagedAgentsMcpSkillDecisionType.Allow, value.Type.Value());
    }

    [Fact]
    public void DenyTypeWorks()
    {
        BetaManagedAgentsMcpSkillDecision value = new BetaManagedAgentsMcpSkillDecisionDeny(
            "message"
        );
        Assert.Equal(BetaManagedAgentsMcpSkillDecisionType.Deny, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsMcpSkillDecision value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "allow"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsMcpSkillDecisionType> expectedType =
            BetaManagedAgentsMcpSkillDecisionType.Allow;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsMcpSkillDecision emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsMcpSkillDecisionTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsMcpSkillDecisionType.Allow)]
    [InlineData(BetaManagedAgentsMcpSkillDecisionType.Deny)]
    public void Validation_Works(BetaManagedAgentsMcpSkillDecisionType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsMcpSkillDecisionType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsMcpSkillDecisionType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsMcpSkillDecisionType.Allow, 745158065, "allow")]
    [InlineData(BetaManagedAgentsMcpSkillDecisionType.Deny, 1766852004, "deny")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsMcpSkillDecisionType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsMcpSkillDecisionType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsMcpSkillDecisionType>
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
            ApiEnum<string, BetaManagedAgentsMcpSkillDecisionType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsMcpSkillDecisionType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
