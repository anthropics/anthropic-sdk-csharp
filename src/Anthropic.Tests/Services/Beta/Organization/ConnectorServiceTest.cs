using System.Threading.Tasks;

namespace Anthropic.Tests.Services.Beta.Organization;

public class ConnectorServiceTest : TestBase
{
    [Fact]
    public async Task Retrieve_Works()
    {
        var betaConnector = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.Connectors.Retrieve(
                "connector_id",
                new(),
                TestContext.Current.CancellationToken
            );
        betaConnector.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.Connectors.List(new(), TestContext.Current.CancellationToken);
        page.Validate();
    }
}
