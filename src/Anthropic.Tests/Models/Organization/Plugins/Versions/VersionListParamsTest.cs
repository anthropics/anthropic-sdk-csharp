using System;
using Anthropic.Models.Organization.Plugins.Versions;

namespace Anthropic.Tests.Models.Organization.Plugins.Versions;

public class VersionListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new VersionListParams
        {
            PluginID = "plugin_id",
            Limit = 1,
            OrganizationID = "organization_id",
            Page = "page",
        };

        string expectedPluginID = "plugin_id";
        long expectedLimit = 1;
        string expectedOrganizationID = "organization_id";
        string expectedPage = "page";

        Assert.Equal(expectedPluginID, parameters.PluginID);
        Assert.Equal(expectedLimit, parameters.Limit);
        Assert.Equal(expectedOrganizationID, parameters.OrganizationID);
        Assert.Equal(expectedPage, parameters.Page);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new VersionListParams
        {
            PluginID = "plugin_id",
            OrganizationID = "organization_id",
            Page = "page",
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new VersionListParams
        {
            PluginID = "plugin_id",
            OrganizationID = "organization_id",
            Page = "page",

            // Null should be interpreted as omitted for these properties
            Limit = null,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new VersionListParams
        {
            PluginID = "plugin_id",
            Limit = 1,
            OrganizationID = "organization_id",
            Page = "page",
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
        var parameters = new VersionListParams { PluginID = "plugin_id", Limit = 1 };

        Assert.Null(parameters.OrganizationID);
        Assert.False(parameters.RawQueryData.ContainsKey("organization_id"));
        Assert.Null(parameters.Page);
        Assert.False(parameters.RawQueryData.ContainsKey("page"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new VersionListParams
        {
            PluginID = "plugin_id",
            Limit = 1,

            OrganizationID = null,
            Page = null,
        };

        Assert.Null(parameters.OrganizationID);
        Assert.True(parameters.RawQueryData.ContainsKey("organization_id"));
        Assert.Null(parameters.Page);
        Assert.True(parameters.RawQueryData.ContainsKey("page"));
    }

    [Fact]
    public void Url_Works()
    {
        VersionListParams parameters = new()
        {
            PluginID = "plugin_id",
            Limit = 1,
            OrganizationID = "organization_id",
            Page = "page",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/plugins/plugin_id/versions?limit=1&organization_id=organization_id&page=page"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new VersionListParams
        {
            PluginID = "plugin_id",
            Limit = 1,
            OrganizationID = "organization_id",
            Page = "page",
        };

        VersionListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
