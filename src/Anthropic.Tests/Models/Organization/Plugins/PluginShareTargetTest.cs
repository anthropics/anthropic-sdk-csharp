using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.Plugins;

namespace Anthropic.Tests.Models.Organization.Plugins;

public class PluginShareTargetTest : TestBase
{
    [Fact]
    public void TargetOrganizationValidationWorks()
    {
        PluginShareTarget value = new PluginTargetOrganization();
        value.Validate();
    }

    [Fact]
    public void TargetRbacGroupValidationWorks()
    {
        PluginShareTarget value = new PluginTargetRbacGroup("rbac_group_012rppKaSVsmTo6NqRDXQXNF");
        value.Validate();
    }

    [Fact]
    public void TargetOrganizationMemberValidationWorks()
    {
        PluginShareTarget value = new PluginTargetOrganizationMember(
            "user_01WxYzAbCdEfGhJkMnPqRsTu"
        );
        value.Validate();
    }

    [Fact]
    public void TargetOrganizationSerializationRoundtripWorks()
    {
        PluginShareTarget value = new PluginTargetOrganization();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginShareTarget>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TargetRbacGroupSerializationRoundtripWorks()
    {
        PluginShareTarget value = new PluginTargetRbacGroup("rbac_group_012rppKaSVsmTo6NqRDXQXNF");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginShareTarget>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TargetOrganizationMemberSerializationRoundtripWorks()
    {
        PluginShareTarget value = new PluginTargetOrganizationMember(
            "user_01WxYzAbCdEfGhJkMnPqRsTu"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginShareTarget>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TargetOrganizationTypeWorks()
    {
        PluginShareTarget value = new PluginTargetOrganization();
        Assert.Equal(PluginShareTargetType.Organization, value.Type.Value());
    }

    [Fact]
    public void TargetRbacGroupTypeWorks()
    {
        PluginShareTarget value = new PluginTargetRbacGroup("rbac_group_012rppKaSVsmTo6NqRDXQXNF");
        Assert.Equal(PluginShareTargetType.RbacGroup, value.Type.Value());
    }

    [Fact]
    public void TargetOrganizationMemberTypeWorks()
    {
        PluginShareTarget value = new PluginTargetOrganizationMember(
            "user_01WxYzAbCdEfGhJkMnPqRsTu"
        );
        Assert.Equal(PluginShareTargetType.OrganizationMember, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        PluginShareTarget value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "organization"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, PluginShareTargetType> expectedType = PluginShareTargetType.Organization;

        Assert.Equal(expectedType, value.Type);

        PluginShareTarget emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class PluginShareTargetTypeTest : TestBase
{
    [Theory]
    [InlineData(PluginShareTargetType.Organization)]
    [InlineData(PluginShareTargetType.RbacGroup)]
    [InlineData(PluginShareTargetType.OrganizationMember)]
    public void Validation_Works(PluginShareTargetType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PluginShareTargetType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PluginShareTargetType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PluginShareTargetType.Organization, 766532004, "organization")]
    [InlineData(PluginShareTargetType.RbacGroup, 1176732690, "rbac_group")]
    [InlineData(PluginShareTargetType.OrganizationMember, 1211201538, "organization_member")]
    public void EnumMemberSerializationRoundtrip_Works(
        PluginShareTargetType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PluginShareTargetType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PluginShareTargetType>>(
            apiJson,
            ModelBase.SerializerOptions
        );

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PluginShareTargetType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PluginShareTargetType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
