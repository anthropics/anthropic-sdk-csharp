using System.Threading.Tasks;
using Anthropic.Services.Beta;

namespace Anthropic.Tests.Services.Beta.Bedrock.MemoryStores;

public class BedrockMemoryServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var betaManagedAgentsMemory = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).MemoryStores.Memories.Create(
            "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            new() { Content = "content", Path = "/P" },
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsMemory.Validate();
    }

    [Fact]
    public async Task Retrieve_Works()
    {
        var betaManagedAgentsMemory = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).MemoryStores.Memories.Retrieve(
            "mem_011CZkZ9X2dpNyB6YbtxvB6e",
            new() { MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd" },
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsMemory.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var betaManagedAgentsMemory = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).MemoryStores.Memories.Update(
            "mem_011CZkZ9X2dpNyB6YbtxvB6e",
            new() { MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd" },
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsMemory.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).MemoryStores.Memories.List(
            "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact]
    public async Task Delete_Works()
    {
        var betaManagedAgentsDeletedMemory = await new BedrockService(
            this.client.WithQuery("beta=true&bedrock=true")
        ).MemoryStores.Memories.Delete(
            "mem_011CZkZ9X2dpNyB6YbtxvB6e",
            new() { MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd" },
            TestContext.Current.CancellationToken
        );
        betaManagedAgentsDeletedMemory.Validate();
    }
}
