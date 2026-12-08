using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Connectors;

namespace Anthropic.Tests.Models.Beta.Organization.Connectors;

public class BetaConnectorPreviouslyRemovedErrorDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaConnectorPreviouslyRemovedErrorDetails { };

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "connector_previously_removed"
        );

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, model.ErrorCode));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaConnectorPreviouslyRemovedErrorDetails { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnectorPreviouslyRemovedErrorDetails>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaConnectorPreviouslyRemovedErrorDetails { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnectorPreviouslyRemovedErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "connector_previously_removed"
        );

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, deserialized.ErrorCode));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaConnectorPreviouslyRemovedErrorDetails { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaConnectorPreviouslyRemovedErrorDetails { };

        BetaConnectorPreviouslyRemovedErrorDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}
