using System;
using Anthropic.Models.Organization.Plugins.Versions;

namespace Anthropic.Tests.Models.Organization.Plugins.Versions;

public class VersionDownloadParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new VersionDownloadParams
        {
            PluginID = "plugin_id",
            Version = "version",
            OrganizationID = "organization_id",
        };

        string expectedPluginID = "plugin_id";
        string expectedVersion = "version";
        string expectedOrganizationID = "organization_id";

        Assert.Equal(expectedPluginID, parameters.PluginID);
        Assert.Equal(expectedVersion, parameters.Version);
        Assert.Equal(expectedOrganizationID, parameters.OrganizationID);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new VersionDownloadParams { PluginID = "plugin_id", Version = "version" };

        Assert.Null(parameters.OrganizationID);
        Assert.False(parameters.RawQueryData.ContainsKey("organization_id"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new VersionDownloadParams
        {
            PluginID = "plugin_id",
            Version = "version",

            OrganizationID = null,
        };

        Assert.Null(parameters.OrganizationID);
        Assert.True(parameters.RawQueryData.ContainsKey("organization_id"));
    }

    [Fact]
    public void Url_Works()
    {
        VersionDownloadParams parameters = new()
        {
            PluginID = "plugin_id",
            Version = "version",
            OrganizationID = "organization_id",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/plugins/plugin_id/versions/version/content?organization_id=organization_id"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new VersionDownloadParams
        {
            PluginID = "plugin_id",
            Version = "version",
            OrganizationID = "organization_id",
        };

        VersionDownloadParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
