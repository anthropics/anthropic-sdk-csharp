using System.Threading.Tasks;

namespace Anthropic.Tests.Services.Beta.Organization.Apps;

public class ProjectTagKeyServiceTest : TestBase
{
    [Fact]
    public async Task Retrieve_Works()
    {
        var betaProjectTagKey = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.Apps.ProjectTagKeys.Retrieve(
                "project_tag_key_id",
                new(),
                TestContext.Current.CancellationToken
            );
        betaProjectTagKey.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.Apps.ProjectTagKeys.List(
                new(),
                TestContext.Current.CancellationToken
            );
        page.Validate();
    }
}
