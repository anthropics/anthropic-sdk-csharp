using System;
using System.IO;
using System.Text;
using Anthropic.Core;
using Anthropic.Models.Organization.PluginMarketplaces;

namespace Anthropic.Tests.Models.Organization.PluginMarketplaces;

public class PluginMarketplaceValidateArchiveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        BinaryContent archive = Encoding.UTF8.GetBytes("Example data");

        var parameters = new PluginMarketplaceValidateArchiveParams { Archive = archive };

        BinaryContent expectedArchive = archive;

        Assert.Equal(expectedArchive, parameters.Archive);
    }

    [Fact]
    public void Url_Works()
    {
        PluginMarketplaceValidateArchiveParams parameters = new()
        {
            Archive = Encoding.UTF8.GetBytes("Example data"),
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/plugin_marketplaces/validate_archive"
                ),
                url
            )
        );
    }

    [Fact]
    public void IsBodyRepeatable_Works()
    {
        BinaryContent archive = Encoding.UTF8.GetBytes("Example data");

        var parameters = new PluginMarketplaceValidateArchiveParams { Archive = archive };

        Assert.True(parameters.IsBodyRepeatable());
    }

    [Fact]
    public void IsBodyRepeatableFromStream_Works()
    {
        BinaryContent archive = new()
        {
            Stream = new MemoryStream(Encoding.UTF8.GetBytes("Example data")),
        };

        var parameters = new PluginMarketplaceValidateArchiveParams { Archive = archive };

        Assert.False(parameters.IsBodyRepeatable());
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PluginMarketplaceValidateArchiveParams
        {
            Archive = Encoding.UTF8.GetBytes("Example data"),
        };

        PluginMarketplaceValidateArchiveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
