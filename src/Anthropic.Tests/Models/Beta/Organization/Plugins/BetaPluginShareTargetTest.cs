using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Plugins;

namespace Anthropic.Tests.Models.Beta.Organization.Plugins;

public class BetaPluginShareTargetTest : TestBase
{
    [Fact]
    public void TargetOrganizationValidationWorks()
    {
        BetaPluginShareTarget value = new BetaPluginTargetOrganization();
        value.Validate();
    }

    [Fact]
    public void TargetRbacGroupValidationWorks()
    {
        BetaPluginShareTarget value = new BetaPluginTargetRbacGroup(
            "rbac_group_012rppKaSVsmTo6NqRDXQXNF"
        );
        value.Validate();
    }

    [Fact]
    public void TargetOrganizationMemberValidationWorks()
    {
        BetaPluginShareTarget value = new BetaPluginTargetOrganizationMember(
            "user_01WxYzAbCdEfGhJkMnPqRsTu"
        );
        value.Validate();
    }

    [Fact]
    public void TargetOrganizationSerializationRoundtripWorks()
    {
        BetaPluginShareTarget value = new BetaPluginTargetOrganization();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaPluginShareTarget>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TargetRbacGroupSerializationRoundtripWorks()
    {
        BetaPluginShareTarget value = new BetaPluginTargetRbacGroup(
            "rbac_group_012rppKaSVsmTo6NqRDXQXNF"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaPluginShareTarget>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TargetOrganizationMemberSerializationRoundtripWorks()
    {
        BetaPluginShareTarget value = new BetaPluginTargetOrganizationMember(
            "user_01WxYzAbCdEfGhJkMnPqRsTu"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaPluginShareTarget>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TargetOrganizationTypeWorks()
    {
        BetaPluginShareTarget value = new BetaPluginTargetOrganization();
        Assert.Equal(BetaPluginShareTargetType.Organization, value.Type.Value());
    }

    [Fact]
    public void TargetRbacGroupTypeWorks()
    {
        BetaPluginShareTarget value = new BetaPluginTargetRbacGroup(
            "rbac_group_012rppKaSVsmTo6NqRDXQXNF"
        );
        Assert.Equal(BetaPluginShareTargetType.RbacGroup, value.Type.Value());
    }

    [Fact]
    public void TargetOrganizationMemberTypeWorks()
    {
        BetaPluginShareTarget value = new BetaPluginTargetOrganizationMember(
            "user_01WxYzAbCdEfGhJkMnPqRsTu"
        );
        Assert.Equal(BetaPluginShareTargetType.OrganizationMember, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaPluginShareTarget value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "organization"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaPluginShareTargetType> expectedType =
            BetaPluginShareTargetType.Organization;

        Assert.Equal(expectedType, value.Type);

        BetaPluginShareTarget emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaPluginShareTargetTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaPluginShareTargetType.Organization)]
    [InlineData(BetaPluginShareTargetType.RbacGroup)]
    [InlineData(BetaPluginShareTargetType.OrganizationMember)]
    public void Validation_Works(BetaPluginShareTargetType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaPluginShareTargetType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaPluginShareTargetType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaPluginShareTargetType.Organization, 766532004, "organization")]
    [InlineData(BetaPluginShareTargetType.RbacGroup, 1176732690, "rbac_group")]
    [InlineData(BetaPluginShareTargetType.OrganizationMember, 1211201538, "organization_member")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaPluginShareTargetType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaPluginShareTargetType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BetaPluginShareTargetType>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaPluginShareTargetType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BetaPluginShareTargetType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
