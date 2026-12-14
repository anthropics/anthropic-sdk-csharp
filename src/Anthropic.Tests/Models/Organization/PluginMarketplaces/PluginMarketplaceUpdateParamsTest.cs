using System;
using Anthropic.Core;
using Anthropic.Models.Organization.PluginMarketplaces;
using Anthropic.Models.Organization.Plugins;

namespace Anthropic.Tests.Models.Organization.PluginMarketplaces;

public class PluginMarketplaceUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PluginMarketplaceUpdateParams
        {
            MarketplaceID = "marketplace_id",
            DefaultInstallationPreference = PluginInstallationPreference.Available,
        };

        string expectedMarketplaceID = "marketplace_id";
        ApiEnum<string, PluginInstallationPreference> expectedDefaultInstallationPreference =
            PluginInstallationPreference.Available;

        Assert.Equal(expectedMarketplaceID, parameters.MarketplaceID);
        Assert.Equal(
            expectedDefaultInstallationPreference,
            parameters.DefaultInstallationPreference
        );
    }

    [Fact]
    public void Url_Works()
    {
        PluginMarketplaceUpdateParams parameters = new()
        {
            MarketplaceID = "marketplace_id",
            DefaultInstallationPreference = PluginInstallationPreference.Available,
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/plugin_marketplaces/marketplace_id"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PluginMarketplaceUpdateParams
        {
            MarketplaceID = "marketplace_id",
            DefaultInstallationPreference = PluginInstallationPreference.Available,
        };

        PluginMarketplaceUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
