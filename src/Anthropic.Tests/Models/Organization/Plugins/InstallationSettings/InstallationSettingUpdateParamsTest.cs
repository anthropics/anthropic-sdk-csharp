using System;
using Anthropic.Core;
using Anthropic.Models.Organization.Plugins;
using Anthropic.Models.Organization.Plugins.InstallationSettings;

namespace Anthropic.Tests.Models.Organization.Plugins.InstallationSettings;

public class InstallationSettingUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new InstallationSettingUpdateParams
        {
            PluginID = "plugin_id",
            Target = "target",
            InstallationPreference = PluginInstallationPreference.Required,
        };

        string expectedPluginID = "plugin_id";
        string expectedTarget = "target";
        ApiEnum<string, PluginInstallationPreference> expectedInstallationPreference =
            PluginInstallationPreference.Required;

        Assert.Equal(expectedPluginID, parameters.PluginID);
        Assert.Equal(expectedTarget, parameters.Target);
        Assert.Equal(expectedInstallationPreference, parameters.InstallationPreference);
    }

    [Fact]
    public void Url_Works()
    {
        InstallationSettingUpdateParams parameters = new()
        {
            PluginID = "plugin_id",
            Target = "target",
            InstallationPreference = PluginInstallationPreference.Required,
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
        var parameters = new InstallationSettingUpdateParams
        {
            PluginID = "plugin_id",
            Target = "target",
            InstallationPreference = PluginInstallationPreference.Required,
        };

        InstallationSettingUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
