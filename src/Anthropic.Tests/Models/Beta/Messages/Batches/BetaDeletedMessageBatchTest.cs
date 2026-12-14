using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages.Batches;

namespace Anthropic.Tests.Models.Beta.Messages.Batches;

public class BetaDeletedMessageBatchTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaDeletedMessageBatch
        {
            ID = "msgbatch_013Zva2CMHLNnXjNJJKqJ2EF",
            MessageBatchID = "msgbatch_013Zva2CMHLNnXjNJJKqJ2EF",
        };

        string expectedID = "msgbatch_013Zva2CMHLNnXjNJJKqJ2EF";
        string expectedMessageBatchID = "msgbatch_013Zva2CMHLNnXjNJJKqJ2EF";
        JsonElement expectedType = JsonSerializer.SerializeToElement("message_batch_deleted");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedMessageBatchID, model.MessageBatchID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaDeletedMessageBatch
        {
            ID = "msgbatch_013Zva2CMHLNnXjNJJKqJ2EF",
            MessageBatchID = "msgbatch_013Zva2CMHLNnXjNJJKqJ2EF",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaDeletedMessageBatch>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaDeletedMessageBatch
        {
            ID = "msgbatch_013Zva2CMHLNnXjNJJKqJ2EF",
            MessageBatchID = "msgbatch_013Zva2CMHLNnXjNJJKqJ2EF",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaDeletedMessageBatch>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "msgbatch_013Zva2CMHLNnXjNJJKqJ2EF";
        string expectedMessageBatchID = "msgbatch_013Zva2CMHLNnXjNJJKqJ2EF";
        JsonElement expectedType = JsonSerializer.SerializeToElement("message_batch_deleted");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedMessageBatchID, deserialized.MessageBatchID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaDeletedMessageBatch
        {
            ID = "msgbatch_013Zva2CMHLNnXjNJJKqJ2EF",
            MessageBatchID = "msgbatch_013Zva2CMHLNnXjNJJKqJ2EF",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaDeletedMessageBatch
        {
            ID = "msgbatch_013Zva2CMHLNnXjNJJKqJ2EF",
            MessageBatchID = "msgbatch_013Zva2CMHLNnXjNJJKqJ2EF",
        };

        BetaDeletedMessageBatch copied = new(model);

        Assert.Equal(model, copied);
    }
}
