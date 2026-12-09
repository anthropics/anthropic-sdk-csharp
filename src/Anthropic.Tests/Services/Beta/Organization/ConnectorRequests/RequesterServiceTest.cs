using System.Threading.Tasks;

namespace Anthropic.Tests.Services.Beta.Organization.ConnectorRequests;

public class RequesterServiceTest : TestBase
{
    [Fact]
    public async Task List_Works()
    {
        var page = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ConnectorRequests.Requesters.List(
                "directory_connector_id",
                new(),
                TestContext.Current.CancellationToken
            );
        page.Validate();
    }
}
