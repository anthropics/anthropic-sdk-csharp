using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ConnectorRequestBlocks;

namespace Anthropic.Tests.Models.Beta.Organization.ConnectorRequestBlocks;

public class BetaBlockNotRecordedErrorDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaBlockNotRecordedErrorDetails { };

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement("block_not_recorded");

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, model.ErrorCode));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaBlockNotRecordedErrorDetails { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaBlockNotRecordedErrorDetails>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaBlockNotRecordedErrorDetails { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaBlockNotRecordedErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement("block_not_recorded");

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, deserialized.ErrorCode));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaBlockNotRecordedErrorDetails { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaBlockNotRecordedErrorDetails { };

        BetaBlockNotRecordedErrorDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}
