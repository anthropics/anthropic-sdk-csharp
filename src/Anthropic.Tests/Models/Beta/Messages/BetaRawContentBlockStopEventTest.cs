using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaRawContentBlockStopEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaRawContentBlockStopEvent { Index = 0, Incomplete = true };

        long expectedIndex = 0;
        JsonElement expectedType = JsonSerializer.SerializeToElement("content_block_stop");
        bool expectedIncomplete = true;

        Assert.Equal(expectedIndex, model.Index);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedIncomplete, model.Incomplete);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaRawContentBlockStopEvent { Index = 0, Incomplete = true };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaRawContentBlockStopEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaRawContentBlockStopEvent { Index = 0, Incomplete = true };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaRawContentBlockStopEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        long expectedIndex = 0;
        JsonElement expectedType = JsonSerializer.SerializeToElement("content_block_stop");
        bool expectedIncomplete = true;

        Assert.Equal(expectedIndex, deserialized.Index);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedIncomplete, deserialized.Incomplete);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaRawContentBlockStopEvent { Index = 0, Incomplete = true };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaRawContentBlockStopEvent { Index = 0 };

        Assert.Null(model.Incomplete);
        Assert.False(model.RawData.ContainsKey("incomplete"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaRawContentBlockStopEvent { Index = 0 };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new BetaRawContentBlockStopEvent
        {
            Index = 0,

            // Null should be interpreted as omitted for these properties
            Incomplete = null,
        };

        Assert.Null(model.Incomplete);
        Assert.False(model.RawData.ContainsKey("incomplete"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullInWithAreUnset_Works()
    {
        var model = new BetaRawContentBlockStopEvent { Index = 0, Incomplete = true } with
        {
            // Null should be interpreted as omitted for these properties
            Incomplete = null,
        };

        Assert.Null(model.Incomplete);
        Assert.False(model.RawData.ContainsKey("incomplete"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaRawContentBlockStopEvent
        {
            Index = 0,

            // Null should be interpreted as omitted for these properties
            Incomplete = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaRawContentBlockStopEvent { Index = 0, Incomplete = true };

        BetaRawContentBlockStopEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}
