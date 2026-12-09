using System.Threading.Tasks;

namespace Anthropic.Tests.Services.Beta.Organization.ClaudeTag.Bundles;

public class RepositoryServiceTest : TestBase
{
    [Fact]
    public async Task Retrieve_Works()
    {
        var betaClaudeTagBundleRepositories = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ClaudeTag.Bundles.Repositories.Retrieve(
                "capp_011CZkZjLP1cWxj5EtMmdgbq",
                new(),
                TestContext.Current.CancellationToken
            );
        betaClaudeTagBundleRepositories.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var betaClaudeTagBundleRepositories = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ClaudeTag.Bundles.Repositories.Update(
                "capp_011CZkZjLP1cWxj5EtMmdgbq",
                new(),
                TestContext.Current.CancellationToken
            );
        betaClaudeTagBundleRepositories.Validate();
    }
}
