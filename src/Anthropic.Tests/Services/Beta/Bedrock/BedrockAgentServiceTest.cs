using System.Threading.Tasks;
using Anthropic.Services.Beta;

namespace Anthropic.Tests.Services.Beta.Bedrock;

public class BedrockAgentServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var betaManagedAgentsBedrockAgent = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).Agents.Create(
            new()
            {
                ExecutionIdentity = new("arn:aws:iam::111122223333:role/ExampleAgentRole"),
                Model = "us.anthropic.claude-sonnet-5-5",
                Name = "My First Agent",
            },
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsBedrockAgent.Validate();
    }

    [Fact]
    public async Task Retrieve_Works()
    {
        var betaManagedAgentsBedrockAgent = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).Agents.Retrieve(
            "agent_011CZkYpogX7uDKUyvBTophP",
            new(),
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsBedrockAgent.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var betaManagedAgentsBedrockAgent = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).Agents.Update(
            "agent_011CZkYpogX7uDKUyvBTophP",
            new(),
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsBedrockAgent.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).Agents.List(new(), TestContext.Current.CancellationToken);
        page.Validate();
    }

    [Fact]
    public async Task Archive_Works()
    {
        var betaManagedAgentsBedrockAgent = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).Agents.Archive(
            "agent_011CZkYpogX7uDKUyvBTophP",
            new(),
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsBedrockAgent.Validate();
    }
}
