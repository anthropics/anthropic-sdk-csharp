using System.Text;
using System.Threading.Tasks;

namespace Anthropic.Tests.Services.Organization.Plugins;

public class VersionServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var pluginVersion = await this.client.Organization.Plugins.Versions.Create(
            "plugin_id",
            new() { Files = [Encoding.UTF8.GetBytes("Example data")] },
            TestContext.Current.CancellationToken
        );
        pluginVersion.Validate();
    }

    [Fact]
    public async Task Retrieve_Works()
    {
        var pluginVersion = await this.client.Organization.Plugins.Versions.Retrieve(
            "version",
            new() { PluginID = "plugin_id" },
            TestContext.Current.CancellationToken
        );
        pluginVersion.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Organization.Plugins.Versions.List(
            "plugin_id",
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact]
    public async Task Download_Works()
    {
        await this.client.Organization.Plugins.Versions.Download(
            "version",
            new() { PluginID = "plugin_id" },
            TestContext.Current.CancellationToken
        );
    }
}
