using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ConnectorRequests;

namespace Anthropic.Tests.Models.Beta.Organization.ConnectorRequests;

public class BetaConnectorRequestDeniedErrorDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaConnectorRequestDeniedErrorDetails { };

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "connector_request_denied"
        );

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, model.ErrorCode));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaConnectorRequestDeniedErrorDetails { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnectorRequestDeniedErrorDetails>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaConnectorRequestDeniedErrorDetails { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnectorRequestDeniedErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "connector_request_denied"
        );

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, deserialized.ErrorCode));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaConnectorRequestDeniedErrorDetails { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaConnectorRequestDeniedErrorDetails { };

        BetaConnectorRequestDeniedErrorDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}
