using System.Text;
using System.Threading.Tasks;
using Anthropic.Models.Organization.Plugins;

namespace Anthropic.Tests.Services.Organization;

public class PluginMarketplaceServiceTest : TestBase
{
    [Fact]
    public async Task Retrieve_Works()
    {
        var pluginMarketplace = await this.client.Organization.PluginMarketplaces.Retrieve(
            "marketplace_id",
            new(),
            TestContext.Current.CancellationToken
        );
        pluginMarketplace.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var pluginMarketplace = await this.client.Organization.PluginMarketplaces.Update(
            "marketplace_id",
            new() { DefaultInstallationPreference = PluginInstallationPreference.Available },
            TestContext.Current.CancellationToken
        );
        pluginMarketplace.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Organization.PluginMarketplaces.List(
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact]
    public async Task ValidateArchive_Works()
    {
        var pluginMarketplaceValidationReport =
            await this.client.Organization.PluginMarketplaces.ValidateArchive(
                new() { Archive = Encoding.UTF8.GetBytes("Example data") },
                TestContext.Current.CancellationToken
            );
        pluginMarketplaceValidationReport.Validate();
    }

    [Fact]
    public async Task ValidateRepository_Works()
    {
        var pluginMarketplaceValidationReport =
            await this.client.Organization.PluginMarketplaces.ValidateRepository(
                new() { RepositoryUrl = "https://github.com/example-org/example-marketplace" },
                TestContext.Current.CancellationToken
            );
        pluginMarketplaceValidationReport.Validate();
    }
}
