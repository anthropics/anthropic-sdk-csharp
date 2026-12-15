using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.Plugins.Shares;

namespace Anthropic.Tests.Models.Organization.Plugins.Shares;

public class ShareListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new ShareListParams
        {
            PluginID = "plugin_id",
            Limit = 1,
            OrganizationID = "organization_id",
            Page = "page",
            TargetType = ShareListTargetType.Organization,
        };

        string expectedPluginID = "plugin_id";
        long expectedLimit = 1;
        string expectedOrganizationID = "organization_id";
        string expectedPage = "page";
        ApiEnum<string, ShareListTargetType> expectedTargetType = ShareListTargetType.Organization;

        Assert.Equal(expectedPluginID, parameters.PluginID);
        Assert.Equal(expectedLimit, parameters.Limit);
        Assert.Equal(expectedOrganizationID, parameters.OrganizationID);
        Assert.Equal(expectedPage, parameters.Page);
        Assert.Equal(expectedTargetType, parameters.TargetType);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new ShareListParams
        {
            PluginID = "plugin_id",
            OrganizationID = "organization_id",
            Page = "page",
            TargetType = ShareListTargetType.Organization,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new ShareListParams
        {
            PluginID = "plugin_id",
            OrganizationID = "organization_id",
            Page = "page",
            TargetType = ShareListTargetType.Organization,

            // Null should be interpreted as omitted for these properties
            Limit = null,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new ShareListParams
        {
            PluginID = "plugin_id",
            Limit = 1,
            OrganizationID = "organization_id",
            Page = "page",
            TargetType = ShareListTargetType.Organization,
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
        var parameters = new ShareListParams { PluginID = "plugin_id", Limit = 1 };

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
        var parameters = new ShareListParams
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
        ShareListParams parameters = new()
        {
            PluginID = "plugin_id",
            Limit = 1,
            OrganizationID = "organization_id",
            Page = "page",
            TargetType = ShareListTargetType.Organization,
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/plugins/plugin_id/shares?limit=1&organization_id=organization_id&page=page&target_type=organization"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new ShareListParams
        {
            PluginID = "plugin_id",
            Limit = 1,
            OrganizationID = "organization_id",
            Page = "page",
            TargetType = ShareListTargetType.Organization,
        };

        ShareListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class ShareListTargetTypeTest : TestBase
{
    [Theory]
    [InlineData(ShareListTargetType.Organization)]
    [InlineData(ShareListTargetType.OrganizationMember)]
    [InlineData(ShareListTargetType.RbacGroup)]
    public void Validation_Works(ShareListTargetType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ShareListTargetType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ShareListTargetType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ShareListTargetType.Organization, 766532004, "organization")]
    [InlineData(ShareListTargetType.OrganizationMember, 1211201538, "organization_member")]
    [InlineData(ShareListTargetType.RbacGroup, 1176732690, "rbac_group")]
    public void EnumMemberSerializationRoundtrip_Works(
        ShareListTargetType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ShareListTargetType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ShareListTargetType>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, ShareListTargetType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ShareListTargetType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
