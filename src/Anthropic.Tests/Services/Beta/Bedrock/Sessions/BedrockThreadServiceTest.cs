using System.Threading.Tasks;
using Anthropic.Services.Beta;

namespace Anthropic.Tests.Services.Beta.Bedrock.Sessions;

public class BedrockThreadServiceTest : TestBase
{
    [Fact]
    public async Task Retrieve_Works()
    {
        var betaManagedAgentsBedrockSessionThread = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).Sessions.Threads.Retrieve(
            "sthr_011CZkZVWa6oJjw1rgXZpnBt",
            new() { SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7" },
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsBedrockSessionThread.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).Sessions.Threads.List(
            "sesn_011CZkZAtmR3yMPDzynEDxu7",
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact]
    public async Task Archive_Works()
    {
        var betaManagedAgentsBedrockSessionThread = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).Sessions.Threads.Archive(
            "sthr_011CZkZVWa6oJjw1rgXZpnBt",
            new() { SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7" },
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsBedrockSessionThread.Validate();
    }
}
