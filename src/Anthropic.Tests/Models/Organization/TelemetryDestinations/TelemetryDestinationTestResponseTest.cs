using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Models.Organization.TelemetryDestinations;

public class TelemetryDestinationTestResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TelemetryDestinationTestResponse
        {
            Result = new TelemetryDestinationTestSuccess(),
        };

        TelemetryDestinationTestResult expectedResult = new TelemetryDestinationTestSuccess();
        JsonElement expectedType = JsonSerializer.SerializeToElement("telemetry_destination_test");

        Assert.Equal(expectedResult, model.Result);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TelemetryDestinationTestResponse
        {
            Result = new TelemetryDestinationTestSuccess(),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationTestResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TelemetryDestinationTestResponse
        {
            Result = new TelemetryDestinationTestSuccess(),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationTestResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        TelemetryDestinationTestResult expectedResult = new TelemetryDestinationTestSuccess();
        JsonElement expectedType = JsonSerializer.SerializeToElement("telemetry_destination_test");

        Assert.Equal(expectedResult, deserialized.Result);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TelemetryDestinationTestResponse
        {
            Result = new TelemetryDestinationTestSuccess(),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TelemetryDestinationTestResponse
        {
            Result = new TelemetryDestinationTestSuccess(),
        };

        TelemetryDestinationTestResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
