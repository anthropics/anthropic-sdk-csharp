using System;
using Anthropic.Models.Organization.Plugins;

namespace Anthropic.Tests.Models.Organization.Plugins;

public class PluginDeleteParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PluginDeleteParams { PluginID = "plugin_id" };

        string expectedPluginID = "plugin_id";

        Assert.Equal(expectedPluginID, parameters.PluginID);
    }

    [Fact]
    public void Url_Works()
    {
        PluginDeleteParams parameters = new() { PluginID = "plugin_id" };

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
        var parameters = new PluginDeleteParams { PluginID = "plugin_id" };

        PluginDeleteParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
