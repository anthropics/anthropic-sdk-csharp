using System.Threading.Tasks;
using Anthropic.Services.Beta;

namespace Anthropic.Tests.Services.Beta.Bedrock.Sessions.Threads;

public class BedrockEventServiceTest : TestBase
{
    [Fact]
    public async Task List_Works()
    {
        var page = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).Sessions.Threads.Events.List(
            "sthr_011CZkZVWa6oJjw1rgXZpnBt",
            new() { SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7" },
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact]
    public async Task StreamStreaming_Works()
    {
        var stream = new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).Sessions.Threads.Events.StreamStreaming(
            "sthr_011CZkZVWa6oJjw1rgXZpnBt",
            new() { SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7" },
            TestContext.Current.CancellationToken
        );

        await foreach (var betaManagedAgentsStreamBedrockSessionThreadEvents in stream)
        {
            betaManagedAgentsStreamBedrockSessionThreadEvents.Validate();
        }
    }
}
