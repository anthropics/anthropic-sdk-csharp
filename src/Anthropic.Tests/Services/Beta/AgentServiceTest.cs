using System.Threading.Tasks;
using Anthropic.Models.Beta.Agents;

namespace Anthropic.Tests.Services.Beta;

public class AgentServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var betaManagedAgentsAgent = await this
            .client.WithQuery("beta=true")
            .Beta.Agents.Create(
                new()
                {
                    Model = new BetaManagedAgentsModelConfigParams()
                    {
                        ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                        Effort = BetaManagedAgentsEffortLevel.High,
                        InferenceGeo = "inference_geo",
                        Speed = BetaManagedAgentsModelConfigParamsSpeed.Standard,
                    },
                    Name = "My First Agent",
                },
                TestContext.Current.CancellationToken
            );
        betaManagedAgentsAgent.Validate();
    }

    [Fact]
    public async Task Retrieve_Works()
    {
        var betaManagedAgentsAgent = await this
            .client.WithQuery("beta=true")
            .Beta.Agents.Retrieve(
                "agent_011CZkYpogX7uDKUyvBTophP",
                new(),
                TestContext.Current.CancellationToken
            );
        betaManagedAgentsAgent.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var betaManagedAgentsAgent = await this
            .client.WithQuery("beta=true")
            .Beta.Agents.Update(
                "agent_011CZkYpogX7uDKUyvBTophP",
                new(),
                TestContext.Current.CancellationToken
            );
        betaManagedAgentsAgent.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this
            .client.WithQuery("beta=true")
            .Beta.Agents.List(new(), TestContext.Current.CancellationToken);
        page.Validate();
    }

    [Fact]
    public async Task Archive_Works()
    {
        var betaManagedAgentsAgent = await this
            .client.WithQuery("beta=true")
            .Beta.Agents.Archive(
                "agent_011CZkYpogX7uDKUyvBTophP",
                new(),
                TestContext.Current.CancellationToken
            );
        betaManagedAgentsAgent.Validate();
    }
}
