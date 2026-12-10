using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

namespace Anthropic.Tests.Models.Beta.Organization.Apps.ProjectTagKeys;

public class BetaTagKeyNotListErrorDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaTagKeyNotListErrorDetails { };

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement("tag_key_not_list");

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, model.ErrorCode));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaTagKeyNotListErrorDetails { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaTagKeyNotListErrorDetails>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaTagKeyNotListErrorDetails { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaTagKeyNotListErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement("tag_key_not_list");

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, deserialized.ErrorCode));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaTagKeyNotListErrorDetails { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaTagKeyNotListErrorDetails { };

        BetaTagKeyNotListErrorDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}
