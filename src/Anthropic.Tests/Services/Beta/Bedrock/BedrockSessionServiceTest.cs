using System.Threading.Tasks;
using Anthropic.Services.Beta;

namespace Anthropic.Tests.Services.Beta.Bedrock;

public class BedrockSessionServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var betaManagedAgentsBedrockSession = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).Sessions.Create(
            new()
            {
                Agent = "agent_011CZkYpogX7uDKUyvBTophP",
                EnvironmentID =
                    "arn:aws:bedrock-agentcore:us-east-1:111122223333:runtime/example-sandbox-a1b2c3d4e5",
            },
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsBedrockSession.Validate();
    }

    [Fact]
    public async Task Retrieve_Works()
    {
        var betaManagedAgentsBedrockSession = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).Sessions.Retrieve(
            "sesn_011CZkZAtmR3yMPDzynEDxu7",
            new(),
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsBedrockSession.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var betaManagedAgentsBedrockSession = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).Sessions.Update(
            "sesn_011CZkZAtmR3yMPDzynEDxu7",
            new(),
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsBedrockSession.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).Sessions.List(new(), TestContext.Current.CancellationToken);
        page.Validate();
    }

    [Fact]
    public async Task Delete_Works()
    {
        var betaManagedAgentsDeletedSession = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).Sessions.Delete(
            "sesn_011CZkZAtmR3yMPDzynEDxu7",
            new(),
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsDeletedSession.Validate();
    }

    [Fact]
    public async Task Archive_Works()
    {
        var betaManagedAgentsBedrockSession = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).Sessions.Archive(
            "sesn_011CZkZAtmR3yMPDzynEDxu7",
            new(),
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsBedrockSession.Validate();
    }
}
