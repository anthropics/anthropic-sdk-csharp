using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.PluginMarketplaces;
using Anthropic.Models.Beta.Organization.Plugins;

namespace Anthropic.Tests.Models.Beta.Organization.PluginMarketplaces;

public class PluginMarketplaceListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PluginMarketplaceListParams
        {
            Limit = 1,
            OrganizationID = "organization_id",
            OwnerType = BetaPluginOwnerType.Organization,
            Page = "page",
            Source = BetaPluginMarketplaceSource.Directory,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        long expectedLimit = 1;
        string expectedOrganizationID = "organization_id";
        ApiEnum<string, BetaPluginOwnerType> expectedOwnerType = BetaPluginOwnerType.Organization;
        string expectedPage = "page";
        ApiEnum<string, BetaPluginMarketplaceSource> expectedSource =
            BetaPluginMarketplaceSource.Directory;
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedLimit, parameters.Limit);
        Assert.Equal(expectedOrganizationID, parameters.OrganizationID);
        Assert.Equal(expectedOwnerType, parameters.OwnerType);
        Assert.Equal(expectedPage, parameters.Page);
        Assert.Equal(expectedSource, parameters.Source);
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
        var parameters = new PluginMarketplaceListParams
        {
            OrganizationID = "organization_id",
            OwnerType = BetaPluginOwnerType.Organization,
            Page = "page",
            Source = BetaPluginMarketplaceSource.Directory,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new PluginMarketplaceListParams
        {
            OrganizationID = "organization_id",
            OwnerType = BetaPluginOwnerType.Organization,
            Page = "page",
            Source = BetaPluginMarketplaceSource.Directory,

            // Null should be interpreted as omitted for these properties
            Limit = null,
            Betas = null,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new PluginMarketplaceListParams
        {
            Limit = 1,
            OrganizationID = "organization_id",
            OwnerType = BetaPluginOwnerType.Organization,
            Page = "page",
            Source = BetaPluginMarketplaceSource.Directory,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        } with
        {
            // Null should be interpreted as omitted for these properties
            Limit = null,
            Betas = null,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new PluginMarketplaceListParams
        {
            Limit = 1,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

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
            Betas = [AnthropicBeta.ComputerUse2024_10_22],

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
            OwnerType = BetaPluginOwnerType.Organization,
            Page = "page",
            Source = BetaPluginMarketplaceSource.Directory,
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
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        PluginMarketplaceListParams parameters = new()
        {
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
        var parameters = new PluginMarketplaceListParams
        {
            Limit = 1,
            OrganizationID = "organization_id",
            OwnerType = BetaPluginOwnerType.Organization,
            Page = "page",
            Source = BetaPluginMarketplaceSource.Directory,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        PluginMarketplaceListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
