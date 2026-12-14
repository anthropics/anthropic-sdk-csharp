using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Plugins;

namespace Anthropic.Tests.Models.Beta.Organization.Plugins;

public class BetaPluginInstallationTargetTest : TestBase
{
    [Fact]
    public void TargetOrganizationValidationWorks()
    {
        BetaPluginInstallationTarget value = new BetaPluginTargetOrganization();
        value.Validate();
    }

    [Fact]
    public void TargetRbacGroupValidationWorks()
    {
        BetaPluginInstallationTarget value = new BetaPluginTargetRbacGroup(
            "rbac_group_012rppKaSVsmTo6NqRDXQXNF"
        );
        value.Validate();
    }

    [Fact]
    public void TargetOrganizationSerializationRoundtripWorks()
    {
        BetaPluginInstallationTarget value = new BetaPluginTargetOrganization();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaPluginInstallationTarget>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TargetRbacGroupSerializationRoundtripWorks()
    {
        BetaPluginInstallationTarget value = new BetaPluginTargetRbacGroup(
            "rbac_group_012rppKaSVsmTo6NqRDXQXNF"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaPluginInstallationTarget>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TargetOrganizationTypeWorks()
    {
        BetaPluginInstallationTarget value = new BetaPluginTargetOrganization();
        Assert.Equal(BetaPluginInstallationTargetType.Organization, value.Type.Value());
    }

    [Fact]
    public void TargetRbacGroupTypeWorks()
    {
        BetaPluginInstallationTarget value = new BetaPluginTargetRbacGroup(
            "rbac_group_012rppKaSVsmTo6NqRDXQXNF"
        );
        Assert.Equal(BetaPluginInstallationTargetType.RbacGroup, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaPluginInstallationTarget value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "organization"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaPluginInstallationTargetType> expectedType =
            BetaPluginInstallationTargetType.Organization;

        Assert.Equal(expectedType, value.Type);

        BetaPluginInstallationTarget emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaPluginInstallationTargetTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaPluginInstallationTargetType.Organization)]
    [InlineData(BetaPluginInstallationTargetType.RbacGroup)]
    public void Validation_Works(BetaPluginInstallationTargetType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaPluginInstallationTargetType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaPluginInstallationTargetType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaPluginInstallationTargetType.Organization, 766532004, "organization")]
    [InlineData(BetaPluginInstallationTargetType.RbacGroup, 1176732690, "rbac_group")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaPluginInstallationTargetType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaPluginInstallationTargetType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaPluginInstallationTargetType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaPluginInstallationTargetType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaPluginInstallationTargetType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
