using System.Text;
using System.Threading.Tasks;

namespace Anthropic.Tests.Services.Organization;

public class PluginServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var plugin = await this.client.Organization.Plugins.Create(
            new() { Files = [Encoding.UTF8.GetBytes("Example data")] },
            TestContext.Current.CancellationToken
        );
        plugin.Validate();
    }

    [Fact]
    public async Task Retrieve_Works()
    {
        var plugin = await this.client.Organization.Plugins.Retrieve(
            "plugin_id",
            new(),
            TestContext.Current.CancellationToken
        );
        plugin.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var plugin = await this.client.Organization.Plugins.Update(
            "plugin_id",
            new() { ServedVersionID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8" },
            TestContext.Current.CancellationToken
        );
        plugin.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Organization.Plugins.List(
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact]
    public async Task Delete_Works()
    {
        var deletedPlugin = await this.client.Organization.Plugins.Delete(
            "plugin_id",
            new(),
            TestContext.Current.CancellationToken
        );
        deletedPlugin.Validate();
    }
}
