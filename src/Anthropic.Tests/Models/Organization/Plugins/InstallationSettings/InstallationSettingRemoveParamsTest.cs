using System;
using Anthropic.Models.Organization.Plugins.InstallationSettings;

namespace Anthropic.Tests.Models.Organization.Plugins.InstallationSettings;

public class InstallationSettingRemoveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new InstallationSettingRemoveParams
        {
            PluginID = "plugin_id",
            Target = "target",
        };

        string expectedPluginID = "plugin_id";
        string expectedTarget = "target";

        Assert.Equal(expectedPluginID, parameters.PluginID);
        Assert.Equal(expectedTarget, parameters.Target);
    }

    [Fact]
    public void Url_Works()
    {
        InstallationSettingRemoveParams parameters = new()
        {
            PluginID = "plugin_id",
            Target = "target",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/plugins/plugin_id/installation_settings/target"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new InstallationSettingRemoveParams
        {
            PluginID = "plugin_id",
            Target = "target",
        };

        InstallationSettingRemoveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
