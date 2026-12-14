using System;
using Anthropic.Models.Organization.PluginMarketplaces;

namespace Anthropic.Tests.Models.Organization.PluginMarketplaces;

public class PluginMarketplaceRetrieveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PluginMarketplaceRetrieveParams
        {
            MarketplaceID = "marketplace_id",
            OrganizationID = "organization_id",
        };

        string expectedMarketplaceID = "marketplace_id";
        string expectedOrganizationID = "organization_id";

        Assert.Equal(expectedMarketplaceID, parameters.MarketplaceID);
        Assert.Equal(expectedOrganizationID, parameters.OrganizationID);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new PluginMarketplaceRetrieveParams { MarketplaceID = "marketplace_id" };

        Assert.Null(parameters.OrganizationID);
        Assert.False(parameters.RawQueryData.ContainsKey("organization_id"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new PluginMarketplaceRetrieveParams
        {
            MarketplaceID = "marketplace_id",

            OrganizationID = null,
        };

        Assert.Null(parameters.OrganizationID);
        Assert.True(parameters.RawQueryData.ContainsKey("organization_id"));
    }

    [Fact]
    public void Url_Works()
    {
        PluginMarketplaceRetrieveParams parameters = new()
        {
            MarketplaceID = "marketplace_id",
            OrganizationID = "organization_id",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/plugin_marketplaces/marketplace_id?organization_id=organization_id"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PluginMarketplaceRetrieveParams
        {
            MarketplaceID = "marketplace_id",
            OrganizationID = "organization_id",
        };

        PluginMarketplaceRetrieveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
