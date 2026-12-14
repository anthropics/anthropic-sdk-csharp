using System;
using Anthropic.Models.Organization.Plugins;

namespace Anthropic.Tests.Models.Organization.Plugins;

public class PluginUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PluginUpdateParams
        {
            PluginID = "plugin_id",
            ServedVersionID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8",
        };

        string expectedPluginID = "plugin_id";
        string expectedServedVersionID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8";

        Assert.Equal(expectedPluginID, parameters.PluginID);
        Assert.Equal(expectedServedVersionID, parameters.ServedVersionID);
    }

    [Fact]
    public void Url_Works()
    {
        PluginUpdateParams parameters = new()
        {
            PluginID = "plugin_id",
            ServedVersionID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.anthropic.com/v1/organizations/plugins/plugin_id"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PluginUpdateParams
        {
            PluginID = "plugin_id",
            ServedVersionID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8",
        };

        PluginUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
