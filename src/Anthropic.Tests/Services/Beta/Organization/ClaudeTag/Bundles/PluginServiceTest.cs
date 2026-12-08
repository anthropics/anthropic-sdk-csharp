using System.Threading.Tasks;

namespace Anthropic.Tests.Services.Beta.Organization.ClaudeTag.Bundles;

public class PluginServiceTest : TestBase
{
    [Fact]
    public async Task Retrieve_Works()
    {
        var betaClaudeTagBundlePlugins = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ClaudeTag.Bundles.Plugins.Retrieve(
                "capp_011CZkZjLP1cWxj5EtMmdgbq",
                new(),
                TestContext.Current.CancellationToken
            );
        betaClaudeTagBundlePlugins.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var betaClaudeTagBundlePlugins = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ClaudeTag.Bundles.Plugins.Update(
                "capp_011CZkZjLP1cWxj5EtMmdgbq",
                new(),
                TestContext.Current.CancellationToken
            );
        betaClaudeTagBundlePlugins.Validate();
    }
}
