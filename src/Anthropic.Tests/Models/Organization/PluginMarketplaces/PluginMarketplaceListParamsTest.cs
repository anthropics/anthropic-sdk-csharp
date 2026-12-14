using System;
using Anthropic.Core;
using Anthropic.Models.Organization.PluginMarketplaces;
using Anthropic.Models.Organization.Plugins;

namespace Anthropic.Tests.Models.Organization.PluginMarketplaces;

public class PluginMarketplaceListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PluginMarketplaceListParams
        {
            Limit = 1,
            OrganizationID = "organization_id",
            OwnerType = PluginOwnerType.Organization,
            Page = "page",
            Source = PluginMarketplaceSource.Directory,
        };

        long expectedLimit = 1;
        string expectedOrganizationID = "organization_id";
        ApiEnum<string, PluginOwnerType> expectedOwnerType = PluginOwnerType.Organization;
        string expectedPage = "page";
        ApiEnum<string, PluginMarketplaceSource> expectedSource = PluginMarketplaceSource.Directory;

        Assert.Equal(expectedLimit, parameters.Limit);
        Assert.Equal(expectedOrganizationID, parameters.OrganizationID);
        Assert.Equal(expectedOwnerType, parameters.OwnerType);
        Assert.Equal(expectedPage, parameters.Page);
        Assert.Equal(expectedSource, parameters.Source);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new PluginMarketplaceListParams
        {
            OrganizationID = "organization_id",
            OwnerType = PluginOwnerType.Organization,
            Page = "page",
            Source = PluginMarketplaceSource.Directory,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new PluginMarketplaceListParams
        {
            OrganizationID = "organization_id",
            OwnerType = PluginOwnerType.Organization,
            Page = "page",
            Source = PluginMarketplaceSource.Directory,

            // Null should be interpreted as omitted for these properties
            Limit = null,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new PluginMarketplaceListParams
        {
            Limit = 1,
            OrganizationID = "organization_id",
            OwnerType = PluginOwnerType.Organization,
            Page = "page",
            Source = PluginMarketplaceSource.Directory,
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
        var parameters = new PluginMarketplaceListParams { Limit = 1 };

        Assert.Null(parameters.OrganizationID);
        Assert.False(parameters.RawQueryData.ContainsKey("organization_id"));
        Assert.Null(parameters.OwnerType);
        Assert.False(parameters.RawQueryData.ContainsKey("owner_type"));
        Assert.Null(parameters.Page);
        Assert.False(parameters.RawQueryData.ContainsKey("page"));
        Assert.Null(parameters.Source);
        Assert.False(parameters.RawQueryData.ContainsKey("source"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new PluginMarketplaceListParams
        {
            Limit = 1,

            OrganizationID = null,
            OwnerType = null,
            Page = null,
            Source = null,
        };

        Assert.Null(parameters.OrganizationID);
        Assert.True(parameters.RawQueryData.ContainsKey("organization_id"));
        Assert.Null(parameters.OwnerType);
        Assert.True(parameters.RawQueryData.ContainsKey("owner_type"));
        Assert.Null(parameters.Page);
        Assert.True(parameters.RawQueryData.ContainsKey("page"));
        Assert.Null(parameters.Source);
        Assert.True(parameters.RawQueryData.ContainsKey("source"));
    }

    [Fact]
    public void Url_Works()
    {
        PluginMarketplaceListParams parameters = new()
        {
            Limit = 1,
            OrganizationID = "organization_id",
            OwnerType = PluginOwnerType.Organization,
            Page = "page",
            Source = PluginMarketplaceSource.Directory,
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/plugin_marketplaces?limit=1&organization_id=organization_id&owner_type=organization&page=page&source=directory"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PluginMarketplaceListParams
        {
            Limit = 1,
            OrganizationID = "organization_id",
            OwnerType = PluginOwnerType.Organization,
            Page = "page",
            Source = PluginMarketplaceSource.Directory,
        };

        PluginMarketplaceListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
