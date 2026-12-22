using System.Threading.Tasks;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

namespace Anthropic.Tests.Services.Beta.Organization.ClaudeTag.Bundles;

public class CredentialServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var betaClaudeTagBundleCredential = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ClaudeTag.Bundles.Credentials.Create(
                "capp_011CZkZjLP1cWxj5EtMmdgbq",
                new()
                {
                    AllowedHosts = ["api.example.com"],
                    Auth = new BetaClaudeTagBundleCredentialBearerAuthParam(
                        [new() { Name = "Authorization", Value = "Bearer YOUR_TOKEN" }]
                    ),
                    DisplayName = "Internal billing API",
                },
                TestContext.Current.CancellationToken
            );
        betaClaudeTagBundleCredential.Validate();
    }

    [Fact]
    public async Task Retrieve_Works()
    {
        var betaClaudeTagBundleCredential = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ClaudeTag.Bundles.Credentials.Retrieve(
                "apc_01SvpyRQK3nN6eH9uhRA7n1q",
                new() { BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq" },
                TestContext.Current.CancellationToken
            );
        betaClaudeTagBundleCredential.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var betaClaudeTagBundleCredential = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ClaudeTag.Bundles.Credentials.Update(
                "apc_01SvpyRQK3nN6eH9uhRA7n1q",
                new() { BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq" },
                TestContext.Current.CancellationToken
            );
        betaClaudeTagBundleCredential.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ClaudeTag.Bundles.Credentials.List(
                "capp_011CZkZjLP1cWxj5EtMmdgbq",
                new(),
                TestContext.Current.CancellationToken
            );
        page.Validate();
    }

    [Fact]
    public async Task Delete_Works()
    {
        var betaClaudeTagDeletedBundleCredential = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ClaudeTag.Bundles.Credentials.Delete(
                "apc_01SvpyRQK3nN6eH9uhRA7n1q",
                new() { BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq" },
                TestContext.Current.CancellationToken
            );
        betaClaudeTagDeletedBundleCredential.Validate();
    }
}
