using System.Threading.Tasks;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;
using Anthropic.Models.Beta.Sessions.Events;
using Anthropic.Services.Beta;

namespace Anthropic.Tests.Services.Beta.Bedrock.Sessions;

public class BedrockEventServiceTest : TestBase
{
    [Fact]
    public async Task List_Works()
    {
        var page = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).Sessions.Events.List(
            "sesn_011CZkZAtmR3yMPDzynEDxu7",
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact]
    public async Task Send_Works()
    {
        var betaManagedAgentsSendBedrockSessionEvents = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).Sessions.Events.Send(
            "sesn_011CZkZAtmR3yMPDzynEDxu7",
            new()
            {
                Events =
                [
                    new BetaManagedAgentsBedrockUserMessageEventParams(
                        [new BetaManagedAgentsTextBlock("Summarize claim 2291.")]
                    ),
                ],
            },
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsSendBedrockSessionEvents.Validate();
    }

    [Fact]
    public async Task StreamStreaming_Works()
    {
        var stream = new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).Sessions.Events.StreamStreaming(
            "sesn_011CZkZAtmR3yMPDzynEDxu7",
            new(),
            TestContext.Current.CancellationToken
        );

        await foreach (var betaManagedAgentsStreamBedrockSessionEvents in stream)
        {
            betaManagedAgentsStreamBedrockSessionEvents.Validate();
        }
    }
}
