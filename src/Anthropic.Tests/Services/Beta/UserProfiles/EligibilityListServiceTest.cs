using System.Threading.Tasks;

namespace Anthropic.Tests.Services.Beta.UserProfiles;

public class EligibilityListServiceTest : TestBase
{
    [Fact]
    public async Task Retrieve_Works()
    {
        var betaEligibilityList = await this
            .client.WithQuery("beta=true")
            .Beta.UserProfiles.EligibilityLists.Retrieve(
                "elst_011CZkZEw1jJdr7oATSiWoB2",
                new(),
                TestContext.Current.CancellationToken
            );
        betaEligibilityList.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this
            .client.WithQuery("beta=true")
            .Beta.UserProfiles.EligibilityLists.List(
                new() { Policy = "policy" },
                TestContext.Current.CancellationToken
            );
        page.Validate();
    }

    [Fact]
    public async Task Download_Works()
    {
        await this
            .client.WithQuery("beta=true")
            .Beta.UserProfiles.EligibilityLists.Download(
                "elst_011CZkZEw1jJdr7oATSiWoB2",
                new(),
                TestContext.Current.CancellationToken
            );
    }
}
