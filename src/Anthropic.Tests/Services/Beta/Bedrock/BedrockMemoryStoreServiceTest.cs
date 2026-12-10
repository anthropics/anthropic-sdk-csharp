using System.Threading.Tasks;
using Anthropic.Services.Beta;

namespace Anthropic.Tests.Services.Beta.Bedrock;

public class BedrockMemoryStoreServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var betaManagedAgentsBedrockMemoryStore = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).MemoryStores.Create(
            new() { Name = "User Preferences" },
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsBedrockMemoryStore.Validate();
    }

    [Fact]
    public async Task Retrieve_Works()
    {
        var betaManagedAgentsBedrockMemoryStore = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).MemoryStores.Retrieve(
            "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            new(),
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsBedrockMemoryStore.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var betaManagedAgentsBedrockMemoryStore = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).MemoryStores.Update(
            "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            new(),
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsBedrockMemoryStore.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).MemoryStores.List(new(), TestContext.Current.CancellationToken);
        page.Validate();
    }

    [Fact]
    public async Task Delete_Works()
    {
        var betaManagedAgentsDeletedMemoryStore = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).MemoryStores.Delete(
            "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            new(),
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsDeletedMemoryStore.Validate();
    }

    [Fact]
    public async Task Archive_Works()
    {
        var betaManagedAgentsBedrockMemoryStore = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).MemoryStores.Archive(
            "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            new(),
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsBedrockMemoryStore.Validate();
    }
}
