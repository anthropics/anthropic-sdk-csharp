using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Anthropic.Core;
using Anthropic.Models.Organization.Plugins.Versions;

namespace Anthropic.Tests.Models.Organization.Plugins.Versions;

public class VersionCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        BinaryContent files = Encoding.UTF8.GetBytes("Example data");

        var parameters = new VersionCreateParams
        {
            PluginID = "plugin_id",
            Files = [files],
            ReleaseNotes = "release_notes",
        };

        string expectedPluginID = "plugin_id";
        List<BinaryContent> expectedFiles = [files];
        string expectedReleaseNotes = "release_notes";

        Assert.Equal(expectedPluginID, parameters.PluginID);
        Assert.Equal(expectedFiles.Count, parameters.Files.Count);
        for (int i = 0; i < expectedFiles.Count; i++)
        {
            Assert.Equal(expectedFiles[i], parameters.Files[i]);
        }
        Assert.Equal(expectedReleaseNotes, parameters.ReleaseNotes);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        BinaryContent files = Encoding.UTF8.GetBytes("Example data");

        var parameters = new VersionCreateParams { PluginID = "plugin_id", Files = [files] };

        Assert.Null(parameters.ReleaseNotes);
        Assert.False(parameters.RawBodyData.ContainsKey("release_notes"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        BinaryContent files = Encoding.UTF8.GetBytes("Example data");

        var parameters = new VersionCreateParams
        {
            PluginID = "plugin_id",
            Files = [files],

            // Null should be interpreted as omitted for these properties
            ReleaseNotes = null,
        };

        Assert.Null(parameters.ReleaseNotes);
        Assert.False(parameters.RawBodyData.ContainsKey("release_notes"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        BinaryContent files = Encoding.UTF8.GetBytes("Example data");

        var parameters = new VersionCreateParams
        {
            PluginID = "plugin_id",
            Files = [files],
            ReleaseNotes = "release_notes",
        } with
        {
            // Null should be interpreted as omitted for these properties
            ReleaseNotes = null,
        };

        Assert.Null(parameters.ReleaseNotes);
        Assert.False(parameters.RawBodyData.ContainsKey("release_notes"));
    }

    [Fact]
    public void Url_Works()
    {
        VersionCreateParams parameters = new()
        {
            PluginID = "plugin_id",
            Files = [Encoding.UTF8.GetBytes("Example data")],
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.anthropic.com/v1/organizations/plugins/plugin_id/versions"),
                url
            )
        );
    }

    [Fact]
    public void IsBodyRepeatable_Works()
    {
        BinaryContent files = Encoding.UTF8.GetBytes("Example data");

        var parameters = new VersionCreateParams
        {
            PluginID = "plugin_id",
            Files = [files],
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

        var parameters = new VersionCreateParams
        {
            PluginID = "plugin_id",
            Files = [files],
            ReleaseNotes = "release_notes",
        };

        Assert.False(parameters.IsBodyRepeatable());
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new VersionCreateParams
        {
            PluginID = "plugin_id",
            Files = [Encoding.UTF8.GetBytes("Example data")],
            ReleaseNotes = "release_notes",
        };

        VersionCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
