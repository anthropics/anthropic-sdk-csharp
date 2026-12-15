using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.PluginMarketplaces;
using Anthropic.Models.Beta.Organization.Plugins;

namespace Anthropic.Tests.Models.Beta.Organization.PluginMarketplaces;

public class PluginMarketplaceUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PluginMarketplaceUpdateParams
        {
            MarketplaceID = "marketplace_id",
            DefaultInstallationPreference = BetaPluginInstallationPreference.Available,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedMarketplaceID = "marketplace_id";
        ApiEnum<string, BetaPluginInstallationPreference> expectedDefaultInstallationPreference =
            BetaPluginInstallationPreference.Available;
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedMarketplaceID, parameters.MarketplaceID);
        Assert.Equal(
            expectedDefaultInstallationPreference,
            parameters.DefaultInstallationPreference
        );
        Assert.NotNull(parameters.Betas);
        Assert.Equal(expectedBetas.Count, parameters.Betas.Count);
        for (int i = 0; i < expectedBetas.Count; i++)
        {
            Assert.Equal(expectedBetas[i], parameters.Betas[i]);
        }
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new PluginMarketplaceUpdateParams
        {
            MarketplaceID = "marketplace_id",
            DefaultInstallationPreference = BetaPluginInstallationPreference.Available,
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new PluginMarketplaceUpdateParams
        {
            MarketplaceID = "marketplace_id",
            DefaultInstallationPreference = BetaPluginInstallationPreference.Available,

            // Null should be interpreted as omitted for these properties
            Betas = null,
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new PluginMarketplaceUpdateParams
        {
            MarketplaceID = "marketplace_id",
            DefaultInstallationPreference = BetaPluginInstallationPreference.Available,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        } with
        {
            // Null should be interpreted as omitted for these properties
            Betas = null,
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void Url_Works()
    {
        PluginMarketplaceUpdateParams parameters = new()
        {
            MarketplaceID = "marketplace_id",
            DefaultInstallationPreference = BetaPluginInstallationPreference.Available,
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
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        PluginMarketplaceUpdateParams parameters = new()
        {
            MarketplaceID = "marketplace_id",
            DefaultInstallationPreference = BetaPluginInstallationPreference.Available,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "my-anthropic-api-key" });

        Assert.Equal(
            ["computer-use-2024-10-22"],
            requestMessage.Headers.GetValues("anthropic-beta")
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PluginMarketplaceUpdateParams
        {
            MarketplaceID = "marketplace_id",
            DefaultInstallationPreference = BetaPluginInstallationPreference.Available,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        PluginMarketplaceUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
