using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

namespace Anthropic.Tests.Models.Beta.Organization.Apps.ProjectTagKeys;

public class BetaTagValueNotOnListErrorDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaTagValueNotOnListErrorDetails { };

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement("tag_value_not_on_list");

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, model.ErrorCode));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaTagValueNotOnListErrorDetails { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaTagValueNotOnListErrorDetails>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaTagValueNotOnListErrorDetails { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaTagValueNotOnListErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement("tag_value_not_on_list");

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, deserialized.ErrorCode));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaTagValueNotOnListErrorDetails { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaTagValueNotOnListErrorDetails { };

        BetaTagValueNotOnListErrorDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}
