using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.Plugins;

namespace Anthropic.Tests.Models.Organization.Plugins;

public class PluginInstallationTargetTest : TestBase
{
    [Fact]
    public void TargetOrganizationValidationWorks()
    {
        PluginInstallationTarget value = new PluginTargetOrganization();
        value.Validate();
    }

    [Fact]
    public void TargetRbacGroupValidationWorks()
    {
        PluginInstallationTarget value = new PluginTargetRbacGroup(
            "rbac_group_012rppKaSVsmTo6NqRDXQXNF"
        );
        value.Validate();
    }

    [Fact]
    public void TargetOrganizationSerializationRoundtripWorks()
    {
        PluginInstallationTarget value = new PluginTargetOrganization();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginInstallationTarget>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TargetRbacGroupSerializationRoundtripWorks()
    {
        PluginInstallationTarget value = new PluginTargetRbacGroup(
            "rbac_group_012rppKaSVsmTo6NqRDXQXNF"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginInstallationTarget>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TargetOrganizationTypeWorks()
    {
        PluginInstallationTarget value = new PluginTargetOrganization();
        Assert.Equal(PluginInstallationTargetType.Organization, value.Type.Value());
    }

    [Fact]
    public void TargetRbacGroupTypeWorks()
    {
        PluginInstallationTarget value = new PluginTargetRbacGroup(
            "rbac_group_012rppKaSVsmTo6NqRDXQXNF"
        );
        Assert.Equal(PluginInstallationTargetType.RbacGroup, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        PluginInstallationTarget value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "organization"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, PluginInstallationTargetType> expectedType =
            PluginInstallationTargetType.Organization;

        Assert.Equal(expectedType, value.Type);

        PluginInstallationTarget emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class PluginInstallationTargetTypeTest : TestBase
{
    [Theory]
    [InlineData(PluginInstallationTargetType.Organization)]
    [InlineData(PluginInstallationTargetType.RbacGroup)]
    public void Validation_Works(PluginInstallationTargetType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PluginInstallationTargetType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PluginInstallationTargetType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PluginInstallationTargetType.Organization, 766532004, "organization")]
    [InlineData(PluginInstallationTargetType.RbacGroup, 1176732690, "rbac_group")]
    public void EnumMemberSerializationRoundtrip_Works(
        PluginInstallationTargetType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PluginInstallationTargetType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PluginInstallationTargetType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PluginInstallationTargetType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PluginInstallationTargetType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
