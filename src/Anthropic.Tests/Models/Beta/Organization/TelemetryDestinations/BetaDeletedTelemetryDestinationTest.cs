using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Models.Beta.Organization.TelemetryDestinations;

public class BetaDeletedTelemetryDestinationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaDeletedTelemetryDestination
        {
            ID = "id",
            TelemetryDestinationID = "telemetry_destination_id",
        };

        string expectedID = "id";
        string expectedTelemetryDestinationID = "telemetry_destination_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "telemetry_destination_deleted"
        );

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedTelemetryDestinationID, model.TelemetryDestinationID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaDeletedTelemetryDestination
        {
            ID = "id",
            TelemetryDestinationID = "telemetry_destination_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaDeletedTelemetryDestination>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaDeletedTelemetryDestination
        {
            ID = "id",
            TelemetryDestinationID = "telemetry_destination_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaDeletedTelemetryDestination>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedTelemetryDestinationID = "telemetry_destination_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "telemetry_destination_deleted"
        );

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedTelemetryDestinationID, deserialized.TelemetryDestinationID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaDeletedTelemetryDestination
        {
            ID = "id",
            TelemetryDestinationID = "telemetry_destination_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaDeletedTelemetryDestination
        {
            ID = "id",
            TelemetryDestinationID = "telemetry_destination_id",
        };

        BetaDeletedTelemetryDestination copied = new(model);

        Assert.Equal(model, copied);
    }
}
