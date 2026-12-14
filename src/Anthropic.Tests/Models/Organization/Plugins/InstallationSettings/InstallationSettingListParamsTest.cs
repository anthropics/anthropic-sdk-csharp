using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.Plugins.InstallationSettings;

namespace Anthropic.Tests.Models.Organization.Plugins.InstallationSettings;

public class InstallationSettingListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new InstallationSettingListParams
        {
            PluginID = "plugin_id",
            Limit = 1,
            OrganizationID = "organization_id",
            Page = "page",
            TargetType = InstallationSettingListTargetType.Organization,
        };

        string expectedPluginID = "plugin_id";
        long expectedLimit = 1;
        string expectedOrganizationID = "organization_id";
        string expectedPage = "page";
        ApiEnum<string, InstallationSettingListTargetType> expectedTargetType =
            InstallationSettingListTargetType.Organization;

        Assert.Equal(expectedPluginID, parameters.PluginID);
        Assert.Equal(expectedLimit, parameters.Limit);
        Assert.Equal(expectedOrganizationID, parameters.OrganizationID);
        Assert.Equal(expectedPage, parameters.Page);
        Assert.Equal(expectedTargetType, parameters.TargetType);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new InstallationSettingListParams
        {
            PluginID = "plugin_id",
            OrganizationID = "organization_id",
            Page = "page",
            TargetType = InstallationSettingListTargetType.Organization,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new InstallationSettingListParams
        {
            PluginID = "plugin_id",
            OrganizationID = "organization_id",
            Page = "page",
            TargetType = InstallationSettingListTargetType.Organization,

            // Null should be interpreted as omitted for these properties
            Limit = null,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new InstallationSettingListParams
        {
            PluginID = "plugin_id",
            Limit = 1,
            OrganizationID = "organization_id",
            Page = "page",
            TargetType = InstallationSettingListTargetType.Organization,
        } with
        {
            // Null should be interpreted as omitted for these properties
            Limit = null,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new InstallationSettingListParams { PluginID = "plugin_id", Limit = 1 };

        Assert.Null(parameters.OrganizationID);
        Assert.False(parameters.RawQueryData.ContainsKey("organization_id"));
        Assert.Null(parameters.Page);
        Assert.False(parameters.RawQueryData.ContainsKey("page"));
        Assert.Null(parameters.TargetType);
        Assert.False(parameters.RawQueryData.ContainsKey("target_type"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new InstallationSettingListParams
        {
            PluginID = "plugin_id",
            Limit = 1,

            OrganizationID = null,
            Page = null,
            TargetType = null,
        };

        Assert.Null(parameters.OrganizationID);
        Assert.True(parameters.RawQueryData.ContainsKey("organization_id"));
        Assert.Null(parameters.Page);
        Assert.True(parameters.RawQueryData.ContainsKey("page"));
        Assert.Null(parameters.TargetType);
        Assert.True(parameters.RawQueryData.ContainsKey("target_type"));
    }

    [Fact]
    public void Url_Works()
    {
        InstallationSettingListParams parameters = new()
        {
            PluginID = "plugin_id",
            Limit = 1,
            OrganizationID = "organization_id",
            Page = "page",
            TargetType = InstallationSettingListTargetType.Organization,
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/plugins/plugin_id/installation_settings?limit=1&organization_id=organization_id&page=page&target_type=organization"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new InstallationSettingListParams
        {
            PluginID = "plugin_id",
            Limit = 1,
            OrganizationID = "organization_id",
            Page = "page",
            TargetType = InstallationSettingListTargetType.Organization,
        };

        InstallationSettingListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class InstallationSettingListTargetTypeTest : TestBase
{
    [Theory]
    [InlineData(InstallationSettingListTargetType.Organization)]
    [InlineData(InstallationSettingListTargetType.RbacGroup)]
    public void Validation_Works(InstallationSettingListTargetType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InstallationSettingListTargetType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, InstallationSettingListTargetType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(InstallationSettingListTargetType.Organization, 766532004, "organization")]
    [InlineData(InstallationSettingListTargetType.RbacGroup, 1176732690, "rbac_group")]
    public void EnumMemberSerializationRoundtrip_Works(
        InstallationSettingListTargetType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InstallationSettingListTargetType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InstallationSettingListTargetType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, InstallationSettingListTargetType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InstallationSettingListTargetType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
