using System.Threading.Tasks;
using Anthropic.Models.Beta.Organization.Plugins;

namespace Anthropic.Tests.Services.Beta.Organization.Plugins;

public class InstallationSettingServiceTest : TestBase
{
    [Fact]
    public async Task Update_Works()
    {
        var betaPluginInstallationSetting = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.Plugins.InstallationSettings.Update(
                "target",
                new()
                {
                    PluginID = "plugin_id",
                    InstallationPreference = BetaPluginInstallationPreference.Required,
                },
                TestContext.Current.CancellationToken
            );
        betaPluginInstallationSetting.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.Plugins.InstallationSettings.List(
                "plugin_id",
                new(),
                TestContext.Current.CancellationToken
            );
        page.Validate();
    }

    [Fact]
    public async Task Remove_Works()
    {
        var betaDeletedPluginInstallationSetting = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.Plugins.InstallationSettings.Remove(
                "target",
                new() { PluginID = "plugin_id" },
                TestContext.Current.CancellationToken
            );
        betaDeletedPluginInstallationSetting.Validate();
    }
}
