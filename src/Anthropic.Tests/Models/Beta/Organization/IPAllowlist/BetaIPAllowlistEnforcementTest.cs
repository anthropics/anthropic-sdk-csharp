using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.IPAllowlist;

namespace Anthropic.Tests.Models.Beta.Organization.IPAllowlist;

public class BetaIPAllowlistEnforcementTest : TestBase
{
    [Fact]
    public void EnabledValidationWorks()
    {
        BetaIPAllowlistEnforcement value = new BetaIPAllowlistEnforcementEnabled(
            new BetaIPAllowlistAdminAccessAnyAddress()
        );
        value.Validate();
    }

    [Fact]
    public void DisabledValidationWorks()
    {
        BetaIPAllowlistEnforcement value = new BetaIPAllowlistEnforcementDisabled();
        value.Validate();
    }

    [Fact]
    public void EnabledSerializationRoundtripWorks()
    {
        BetaIPAllowlistEnforcement value = new BetaIPAllowlistEnforcementEnabled(
            new BetaIPAllowlistAdminAccessAnyAddress()
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIPAllowlistEnforcement>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DisabledSerializationRoundtripWorks()
    {
        BetaIPAllowlistEnforcement value = new BetaIPAllowlistEnforcementDisabled();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIPAllowlistEnforcement>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EnabledTypeWorks()
    {
        BetaIPAllowlistEnforcement value = new BetaIPAllowlistEnforcementEnabled(
            new BetaIPAllowlistAdminAccessAnyAddress()
        );
        Assert.Equal(BetaIPAllowlistEnforcementType.Enabled, value.Type.Value());
    }

    [Fact]
    public void DisabledTypeWorks()
    {
        BetaIPAllowlistEnforcement value = new BetaIPAllowlistEnforcementDisabled();
        Assert.Equal(BetaIPAllowlistEnforcementType.Disabled, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaIPAllowlistEnforcement value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "enabled"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaIPAllowlistEnforcementType> expectedType =
            BetaIPAllowlistEnforcementType.Enabled;

        Assert.Equal(expectedType, value.Type);

        BetaIPAllowlistEnforcement emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaIPAllowlistEnforcementTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaIPAllowlistEnforcementType.Enabled)]
    [InlineData(BetaIPAllowlistEnforcementType.Disabled)]
    public void Validation_Works(BetaIPAllowlistEnforcementType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaIPAllowlistEnforcementType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaIPAllowlistEnforcementType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaIPAllowlistEnforcementType.Enabled, 924343854, "enabled")]
    [InlineData(BetaIPAllowlistEnforcementType.Disabled, 2068438255, "disabled")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaIPAllowlistEnforcementType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaIPAllowlistEnforcementType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaIPAllowlistEnforcementType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaIPAllowlistEnforcementType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaIPAllowlistEnforcementType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
