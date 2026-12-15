using System.Threading.Tasks;
using Anthropic.Models.Organization.Plugins;

namespace Anthropic.Tests.Services.Organization.Plugins;

public class InstallationSettingServiceTest : TestBase
{
    [Fact]
    public async Task Update_Works()
    {
        var pluginInstallationSetting =
            await this.client.Organization.Plugins.InstallationSettings.Update(
                "target",
                new()
                {
                    PluginID = "plugin_id",
                    InstallationPreference = PluginInstallationPreference.Required,
                },
                TestContext.Current.CancellationToken
            );
        pluginInstallationSetting.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Organization.Plugins.InstallationSettings.List(
            "plugin_id",
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact]
    public async Task Remove_Works()
    {
        var deletedPluginInstallationSetting =
            await this.client.Organization.Plugins.InstallationSettings.Remove(
                "target",
                new() { PluginID = "plugin_id" },
                TestContext.Current.CancellationToken
            );
        deletedPluginInstallationSetting.Validate();
    }
}
