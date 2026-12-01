using System.Threading.Tasks;
using Anthropic.Services.Beta;

namespace Anthropic.Tests.Services.Beta.Bedrock.Agents;

public class BedrockVersionServiceTest : TestBase
{
    [Fact]
    public async Task List_Works()
    {
        var page = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).Agents.Versions.List(
            "agent_011CZkYpogX7uDKUyvBTophP",
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }
}
