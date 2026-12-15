using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Anthropic.Core;
using Anthropic.Models.Organization.Plugins;

namespace Anthropic.Tests.Models.Organization.Plugins;

public class PluginCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        BinaryContent files = Encoding.UTF8.GetBytes("Example data");

        var parameters = new PluginCreateParams
        {
            Files = [files],
            MarketplaceID = "marketplace_id",
            ReleaseNotes = "release_notes",
        };

        List<BinaryContent> expectedFiles = [files];
        string expectedMarketplaceID = "marketplace_id";
        string expectedReleaseNotes = "release_notes";

        Assert.Equal(expectedFiles.Count, parameters.Files.Count);
        for (int i = 0; i < expectedFiles.Count; i++)
        {
            Assert.Equal(expectedFiles[i], parameters.Files[i]);
        }
        Assert.Equal(expectedMarketplaceID, parameters.MarketplaceID);
        Assert.Equal(expectedReleaseNotes, parameters.ReleaseNotes);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        BinaryContent files = Encoding.UTF8.GetBytes("Example data");

        var parameters = new PluginCreateParams { Files = [files] };

        Assert.Null(parameters.MarketplaceID);
        Assert.False(parameters.RawBodyData.ContainsKey("marketplace_id"));
        Assert.Null(parameters.ReleaseNotes);
        Assert.False(parameters.RawBodyData.ContainsKey("release_notes"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        BinaryContent files = Encoding.UTF8.GetBytes("Example data");

        var parameters = new PluginCreateParams
        {
            Files = [files],

            // Null should be interpreted as omitted for these properties
            MarketplaceID = null,
            ReleaseNotes = null,
        };

        Assert.Null(parameters.MarketplaceID);
        Assert.False(parameters.RawBodyData.ContainsKey("marketplace_id"));
        Assert.Null(parameters.ReleaseNotes);
        Assert.False(parameters.RawBodyData.ContainsKey("release_notes"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        BinaryContent files = Encoding.UTF8.GetBytes("Example data");

        var parameters = new PluginCreateParams
        {
            Files = [files],
            MarketplaceID = "marketplace_id",
            ReleaseNotes = "release_notes",
        } with
        {
            // Null should be interpreted as omitted for these properties
            MarketplaceID = null,
            ReleaseNotes = null,
        };

        Assert.Null(parameters.MarketplaceID);
        Assert.False(parameters.RawBodyData.ContainsKey("marketplace_id"));
        Assert.Null(parameters.ReleaseNotes);
        Assert.False(parameters.RawBodyData.ContainsKey("release_notes"));
    }

    [Fact]
    public void Url_Works()
    {
        PluginCreateParams parameters = new() { Files = [Encoding.UTF8.GetBytes("Example data")] };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://api.anthropic.com/v1/organizations/plugins"), url)
        );
    }

    [Fact]
    public void IsBodyRepeatable_Works()
    {
        BinaryContent files = Encoding.UTF8.GetBytes("Example data");

        var parameters = new PluginCreateParams
        {
            Files = [files],
            MarketplaceID = "marketplace_id",
            ReleaseNotes = "release_notes",
        };

        Assert.True(parameters.IsBodyRepeatable());
    }

    [Fact]
    public void IsBodyRepeatableFromStream_Works()
    {
        BinaryContent files = new()
        {
            Stream = new MemoryStream(Encoding.UTF8.GetBytes("Example data")),
        };

        var parameters = new PluginCreateParams
        {
            Files = [files],
            MarketplaceID = "marketplace_id",
            ReleaseNotes = "release_notes",
        };

        Assert.False(parameters.IsBodyRepeatable());
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PluginCreateParams
        {
            Files = [Encoding.UTF8.GetBytes("Example data")],
            MarketplaceID = "marketplace_id",
            ReleaseNotes = "release_notes",
        };

        PluginCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
