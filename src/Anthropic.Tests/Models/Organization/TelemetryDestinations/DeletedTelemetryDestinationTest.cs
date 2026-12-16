using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Models.Organization.TelemetryDestinations;

public class DeletedTelemetryDestinationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new DeletedTelemetryDestination
        {
            TelemetryDestinationID = "telemetry_destination_id",
        };

        string expectedTelemetryDestinationID = "telemetry_destination_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "telemetry_destination_deleted"
        );

        Assert.Equal(expectedTelemetryDestinationID, model.TelemetryDestinationID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new DeletedTelemetryDestination
        {
            TelemetryDestinationID = "telemetry_destination_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DeletedTelemetryDestination>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new DeletedTelemetryDestination
        {
            TelemetryDestinationID = "telemetry_destination_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DeletedTelemetryDestination>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedTelemetryDestinationID = "telemetry_destination_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "telemetry_destination_deleted"
        );

        Assert.Equal(expectedTelemetryDestinationID, deserialized.TelemetryDestinationID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new DeletedTelemetryDestination
        {
            TelemetryDestinationID = "telemetry_destination_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new DeletedTelemetryDestination
        {
            TelemetryDestinationID = "telemetry_destination_id",
        };

        DeletedTelemetryDestination copied = new(model);

        Assert.Equal(model, copied);
    }
}
