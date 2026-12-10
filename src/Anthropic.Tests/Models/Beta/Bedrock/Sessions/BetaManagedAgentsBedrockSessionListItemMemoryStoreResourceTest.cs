using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Sessions;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions;

public class BetaManagedAgentsBedrockSessionListItemMemoryStoreResourceTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionListItemMemoryStoreResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
        };

        string expectedID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a";
        string expectedMemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd";
        JsonElement expectedType = JsonSerializer.SerializeToElement("memory_store");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedMemoryStoreID, model.MemoryStoreID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionListItemMemoryStoreResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionListItemMemoryStoreResource>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionListItemMemoryStoreResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionListItemMemoryStoreResource>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a";
        string expectedMemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd";
        JsonElement expectedType = JsonSerializer.SerializeToElement("memory_store");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedMemoryStoreID, deserialized.MemoryStoreID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionListItemMemoryStoreResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionListItemMemoryStoreResource
        {
            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
        };

        BetaManagedAgentsBedrockSessionListItemMemoryStoreResource copied = new(model);

        Assert.Equal(model, copied);
    }
}
