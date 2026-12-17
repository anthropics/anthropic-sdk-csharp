using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Agents;

namespace Anthropic.Tests.Models.Beta.Agents;

public class BetaManagedAgentsMcpSkillPermissionPolicyTest : TestBase
{
    [Fact]
    public void AlwaysAllowValidationWorks()
    {
        BetaManagedAgentsMcpSkillPermissionPolicy value = new BetaManagedAgentsAlwaysAllowPolicy();
        value.Validate();
    }

    [Fact]
    public void AskOnceValidationWorks()
    {
        BetaManagedAgentsMcpSkillPermissionPolicy value = new BetaManagedAgentsAskOncePolicy();
        value.Validate();
    }

    [Fact]
    public void AutoValidationWorks()
    {
        BetaManagedAgentsMcpSkillPermissionPolicy value = new BetaManagedAgentsAutoPolicy();
        value.Validate();
    }

    [Fact]
    public void AlwaysAllowSerializationRoundtripWorks()
    {
        BetaManagedAgentsMcpSkillPermissionPolicy value = new BetaManagedAgentsAlwaysAllowPolicy();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillPermissionPolicy>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AskOnceSerializationRoundtripWorks()
    {
        BetaManagedAgentsMcpSkillPermissionPolicy value = new BetaManagedAgentsAskOncePolicy();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillPermissionPolicy>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AutoSerializationRoundtripWorks()
    {
        BetaManagedAgentsMcpSkillPermissionPolicy value = new BetaManagedAgentsAutoPolicy();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillPermissionPolicy>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AlwaysAllowTypeWorks()
    {
        BetaManagedAgentsMcpSkillPermissionPolicy value = new BetaManagedAgentsAlwaysAllowPolicy();
        Assert.Equal(BetaManagedAgentsMcpSkillPermissionPolicyType.AlwaysAllow, value.Type.Value());
    }

    [Fact]
    public void AskOnceTypeWorks()
    {
        BetaManagedAgentsMcpSkillPermissionPolicy value = new BetaManagedAgentsAskOncePolicy();
        Assert.Equal(BetaManagedAgentsMcpSkillPermissionPolicyType.AskOnce, value.Type.Value());
    }

    [Fact]
    public void AutoTypeWorks()
    {
        BetaManagedAgentsMcpSkillPermissionPolicy value = new BetaManagedAgentsAutoPolicy();
        Assert.Equal(BetaManagedAgentsMcpSkillPermissionPolicyType.Auto, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsMcpSkillPermissionPolicy value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "always_allow"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsMcpSkillPermissionPolicyType> expectedType =
            BetaManagedAgentsMcpSkillPermissionPolicyType.AlwaysAllow;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsMcpSkillPermissionPolicy emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsMcpSkillPermissionPolicyTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsMcpSkillPermissionPolicyType.AlwaysAllow)]
    [InlineData(BetaManagedAgentsMcpSkillPermissionPolicyType.AskOnce)]
    [InlineData(BetaManagedAgentsMcpSkillPermissionPolicyType.Auto)]
    public void Validation_Works(BetaManagedAgentsMcpSkillPermissionPolicyType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsMcpSkillPermissionPolicyType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsMcpSkillPermissionPolicyType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        BetaManagedAgentsMcpSkillPermissionPolicyType.AlwaysAllow,
        1259002642,
        "always_allow"
    )]
    [InlineData(BetaManagedAgentsMcpSkillPermissionPolicyType.AskOnce, 1276676502, "ask_once")]
    [InlineData(BetaManagedAgentsMcpSkillPermissionPolicyType.Auto, 832772817, "auto")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsMcpSkillPermissionPolicyType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsMcpSkillPermissionPolicyType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsMcpSkillPermissionPolicyType>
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
            ApiEnum<string, BetaManagedAgentsMcpSkillPermissionPolicyType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsMcpSkillPermissionPolicyType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
