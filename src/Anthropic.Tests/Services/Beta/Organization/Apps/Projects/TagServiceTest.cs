using System.Collections.Generic;
using System.Threading.Tasks;

namespace Anthropic.Tests.Services.Beta.Organization.Apps.Projects;

public class TagServiceTest : TestBase
{
    [Fact]
    public async Task Retrieve_Works()
    {
        var betaProjectTags = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.Apps.Projects.Tags.Retrieve(
                "claude_project_id",
                new(),
                TestContext.Current.CancellationToken
            );
        betaProjectTags.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var betaProjectTags = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.Apps.Projects.Tags.Update(
                "claude_project_id",
                new() { Tags = new Dictionary<string, string?>() { { "foo", "x" } } },
                TestContext.Current.CancellationToken
            );
        betaProjectTags.Validate();
    }
}
