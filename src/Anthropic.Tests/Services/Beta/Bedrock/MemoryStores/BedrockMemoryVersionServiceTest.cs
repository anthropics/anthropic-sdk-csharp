using System.Threading.Tasks;
using Anthropic.Services.Beta;

namespace Anthropic.Tests.Services.Beta.Bedrock.MemoryStores;

public class BedrockMemoryVersionServiceTest : TestBase
{
    [Fact]
    public async Task Retrieve_Works()
    {
        var betaManagedAgentsBedrockMemoryVersion = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).MemoryStores.MemoryVersions.Retrieve(
            "memver_011CZkZBJq5dWxk9fVLNcPht",
            new() { MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd" },
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsBedrockMemoryVersion.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).MemoryStores.MemoryVersions.List(
            "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact]
    public async Task Redact_Works()
    {
        var betaManagedAgentsBedrockMemoryVersion = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).MemoryStores.MemoryVersions.Redact(
            "memver_011CZkZBJq5dWxk9fVLNcPht",
            new() { MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd" },
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsBedrockMemoryVersion.Validate();
    }
}
