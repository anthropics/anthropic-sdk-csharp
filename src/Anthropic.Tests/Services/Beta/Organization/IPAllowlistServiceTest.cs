using System.Threading.Tasks;

namespace Anthropic.Tests.Services.Beta.Organization;

public class IPAllowlistServiceTest : TestBase
{
    [Fact]
    public async Task Retrieve_Works()
    {
        var betaIPAllowlist = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.IPAllowlist.Retrieve(new(), TestContext.Current.CancellationToken);
        betaIPAllowlist.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var betaIPAllowlist = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.IPAllowlist.Update(
                new()
                {
                    IPRanges = ["192.0.2.0/24", "2001:db8::/48"],
                    IPRangesVersion =
                        "308c1d686d21b8f5ba8ad995ce27a5c68ffb2278b0979e6446406b4fdb02a5ae",
                },
                TestContext.Current.CancellationToken
            );
        betaIPAllowlist.Validate();
    }
}
