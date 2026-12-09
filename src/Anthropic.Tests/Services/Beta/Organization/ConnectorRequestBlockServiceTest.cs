using System.Threading.Tasks;

namespace Anthropic.Tests.Services.Beta.Organization;

public class ConnectorRequestBlockServiceTest : TestBase
{
    [Fact]
    public async Task Retrieve_Works()
    {
        var betaConnectorRequestBlock = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ConnectorRequestBlocks.Retrieve(
                "directory_connector_id",
                new(),
                TestContext.Current.CancellationToken
            );
        betaConnectorRequestBlock.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ConnectorRequestBlocks.List(
                new(),
                TestContext.Current.CancellationToken
            );
        page.Validate();
    }

    [Fact]
    public async Task Delete_Works()
    {
        var betaDeletedConnectorRequestBlock = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ConnectorRequestBlocks.Delete(
                "directory_connector_id",
                new(),
                TestContext.Current.CancellationToken
            );
        betaDeletedConnectorRequestBlock.Validate();
    }

    [Fact]
    public async Task Set_Works()
    {
        var betaConnectorRequestBlock = await this
            .client.WithQuery("beta=true")
            .Beta.Organization.ConnectorRequestBlocks.Set(
                "directory_connector_id",
                new(),
                TestContext.Current.CancellationToken
            );
        betaConnectorRequestBlock.Validate();
    }
}
