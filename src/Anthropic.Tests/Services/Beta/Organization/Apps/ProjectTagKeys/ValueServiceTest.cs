using System.Threading.Tasks;

namespace Anthropic.Tests.Services.Beta.Organization.Apps.ProjectTagKeys;

public class ValueServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var betaProjectTagValue = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.Apps.ProjectTagKeys.Values.Create(
                "project_tag_key_id",
                new() { Value = "x" },
                TestContext.Current.CancellationToken
            );
        betaProjectTagValue.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.Apps.ProjectTagKeys.Values.List(
                "project_tag_key_id",
                new(),
                TestContext.Current.CancellationToken
            );
        page.Validate();
    }
}
