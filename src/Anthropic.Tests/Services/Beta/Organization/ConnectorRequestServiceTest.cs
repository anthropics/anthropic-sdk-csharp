using System.Threading.Tasks;

namespace Anthropic.Tests.Services.Beta.Organization;

public class ConnectorRequestServiceTest : TestBase
{
    [Fact]
    public async Task Retrieve_Works()
    {
        var betaConnectorRequest = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ConnectorRequests.Retrieve(
                "directory_connector_id",
                new(),
                TestContext.Current.CancellationToken
            );
        betaConnectorRequest.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ConnectorRequests.List(new(), TestContext.Current.CancellationToken);
        page.Validate();
    }

    [Fact]
    public async Task Approve_Works()
    {
        var betaConnectorRequest = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ConnectorRequests.Approve(
                "directory_connector_id",
                new(),
                TestContext.Current.CancellationToken
            );
        betaConnectorRequest.Validate();
    }

    [Fact]
    public async Task Deny_Works()
    {
        var betaConnectorRequest = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ConnectorRequests.Deny(
                "directory_connector_id",
                new(),
                TestContext.Current.CancellationToken
            );
        betaConnectorRequest.Validate();
    }
}
