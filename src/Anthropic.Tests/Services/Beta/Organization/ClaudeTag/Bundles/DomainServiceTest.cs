using System.Threading.Tasks;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

namespace Anthropic.Tests.Services.Beta.Organization.ClaudeTag.Bundles;

public class DomainServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var betaClaudeTagBundleDomain = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ClaudeTag.Bundles.Domains.Create(
                "capp_011CZkZjLP1cWxj5EtMmdgbq",
                new()
                {
                    Action = new BetaClaudeTagBundleDomainAllow(),
                    Match = new()
                    {
                        Hosts = ["example.com"],
                        Methods = [BetaClaudeTagBundleDomainMethod.Get],
                        PathPatterns = ["string"],
                        Ports = [0],
                    },
                },
                TestContext.Current.CancellationToken
            );
        betaClaudeTagBundleDomain.Validate();
    }

    [Fact]
    public async Task Retrieve_Works()
    {
        var betaClaudeTagBundleDomain = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ClaudeTag.Bundles.Domains.Retrieve(
                "apr_01SvpyRQK3nN6eH9uhRA7n1q",
                new() { BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq" },
                TestContext.Current.CancellationToken
            );
        betaClaudeTagBundleDomain.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var betaClaudeTagBundleDomain = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ClaudeTag.Bundles.Domains.Update(
                "apr_01SvpyRQK3nN6eH9uhRA7n1q",
                new() { BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq" },
                TestContext.Current.CancellationToken
            );
        betaClaudeTagBundleDomain.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ClaudeTag.Bundles.Domains.List(
                "capp_011CZkZjLP1cWxj5EtMmdgbq",
                new(),
                TestContext.Current.CancellationToken
            );
        page.Validate();
    }

    [Fact]
    public async Task Delete_Works()
    {
        var betaClaudeTagDeletedBundleDomain = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ClaudeTag.Bundles.Domains.Delete(
                "apr_01SvpyRQK3nN6eH9uhRA7n1q",
                new() { BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq" },
                TestContext.Current.CancellationToken
            );
        betaClaudeTagDeletedBundleDomain.Validate();
    }
}
