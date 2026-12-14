using System;
using Anthropic.Models.Organization.PluginMarketplaces;

namespace Anthropic.Tests.Models.Organization.PluginMarketplaces;

public class PluginMarketplaceValidateRepositoryParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PluginMarketplaceValidateRepositoryParams
        {
            RepositoryUrl = "https://github.com/example-org/example-marketplace",
            Ref = "main",
        };

        string expectedRepositoryUrl = "https://github.com/example-org/example-marketplace";
        string expectedRef = "main";

        Assert.Equal(expectedRepositoryUrl, parameters.RepositoryUrl);
        Assert.Equal(expectedRef, parameters.Ref);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new PluginMarketplaceValidateRepositoryParams
        {
            RepositoryUrl = "https://github.com/example-org/example-marketplace",
        };

        Assert.Null(parameters.Ref);
        Assert.False(parameters.RawBodyData.ContainsKey("ref"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new PluginMarketplaceValidateRepositoryParams
        {
            RepositoryUrl = "https://github.com/example-org/example-marketplace",

            Ref = null,
        };

        Assert.Null(parameters.Ref);
        Assert.True(parameters.RawBodyData.ContainsKey("ref"));
    }

    [Fact]
    public void Url_Works()
    {
        PluginMarketplaceValidateRepositoryParams parameters = new()
        {
            RepositoryUrl = "https://github.com/example-org/example-marketplace",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/plugin_marketplaces/validate_repository"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PluginMarketplaceValidateRepositoryParams
        {
            RepositoryUrl = "https://github.com/example-org/example-marketplace",
            Ref = "main",
        };

        PluginMarketplaceValidateRepositoryParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
