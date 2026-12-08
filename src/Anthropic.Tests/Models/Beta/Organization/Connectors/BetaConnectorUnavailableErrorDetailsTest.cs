using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Connectors;

namespace Anthropic.Tests.Models.Beta.Organization.Connectors;

public class BetaConnectorUnavailableErrorDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaConnectorUnavailableErrorDetails { };

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement("connector_unavailable");

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, model.ErrorCode));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaConnectorUnavailableErrorDetails { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnectorUnavailableErrorDetails>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaConnectorUnavailableErrorDetails { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnectorUnavailableErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement("connector_unavailable");

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, deserialized.ErrorCode));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaConnectorUnavailableErrorDetails { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaConnectorUnavailableErrorDetails { };

        BetaConnectorUnavailableErrorDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}
