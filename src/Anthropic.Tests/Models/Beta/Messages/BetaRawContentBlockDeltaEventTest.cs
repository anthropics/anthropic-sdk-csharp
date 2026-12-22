using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaRawContentBlockDeltaEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaRawContentBlockDeltaEvent
        {
            Delta = new BetaTextDelta("text"),
            Index = 0,
            Replayed = true,
        };

        BetaRawContentBlockDelta expectedDelta = new BetaTextDelta("text");
        long expectedIndex = 0;
        JsonElement expectedType = JsonSerializer.SerializeToElement("content_block_delta");
        bool expectedReplayed = true;

        Assert.Equal(expectedDelta, model.Delta);
        Assert.Equal(expectedIndex, model.Index);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedReplayed, model.Replayed);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaRawContentBlockDeltaEvent
        {
            Delta = new BetaTextDelta("text"),
            Index = 0,
            Replayed = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaRawContentBlockDeltaEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaRawContentBlockDeltaEvent
        {
            Delta = new BetaTextDelta("text"),
            Index = 0,
            Replayed = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaRawContentBlockDeltaEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        BetaRawContentBlockDelta expectedDelta = new BetaTextDelta("text");
        long expectedIndex = 0;
        JsonElement expectedType = JsonSerializer.SerializeToElement("content_block_delta");
        bool expectedReplayed = true;

        Assert.Equal(expectedDelta, deserialized.Delta);
        Assert.Equal(expectedIndex, deserialized.Index);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedReplayed, deserialized.Replayed);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaRawContentBlockDeltaEvent
        {
            Delta = new BetaTextDelta("text"),
            Index = 0,
            Replayed = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaRawContentBlockDeltaEvent
        {
            Delta = new BetaTextDelta("text"),
            Index = 0,
        };

        Assert.Null(model.Replayed);
        Assert.False(model.RawData.ContainsKey("replayed"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaRawContentBlockDeltaEvent
        {
            Delta = new BetaTextDelta("text"),
            Index = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new BetaRawContentBlockDeltaEvent
        {
            Delta = new BetaTextDelta("text"),
            Index = 0,

            // Null should be interpreted as omitted for these properties
            Replayed = null,
        };

        Assert.Null(model.Replayed);
        Assert.False(model.RawData.ContainsKey("replayed"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullInWithAreUnset_Works()
    {
        var model = new BetaRawContentBlockDeltaEvent
        {
            Delta = new BetaTextDelta("text"),
            Index = 0,
            Replayed = true,
        } with
        {
            // Null should be interpreted as omitted for these properties
            Replayed = null,
        };

        Assert.Null(model.Replayed);
        Assert.False(model.RawData.ContainsKey("replayed"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaRawContentBlockDeltaEvent
        {
            Delta = new BetaTextDelta("text"),
            Index = 0,

            // Null should be interpreted as omitted for these properties
            Replayed = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaRawContentBlockDeltaEvent
        {
            Delta = new BetaTextDelta("text"),
            Index = 0,
            Replayed = true,
        };

        BetaRawContentBlockDeltaEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}
