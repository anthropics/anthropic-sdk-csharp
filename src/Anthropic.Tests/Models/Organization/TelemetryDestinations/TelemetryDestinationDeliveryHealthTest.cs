using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Models.Organization.TelemetryDestinations;

public class TelemetryDestinationDeliveryHealthTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TelemetryDestinationDeliveryHealth
        {
            Traces = new()
            {
                LastError = "last_error",
                LastErrorAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                LastSuccessAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        };

        TelemetryDestinationSignalDeliveryHealth expectedTraces = new()
        {
            LastError = "last_error",
            LastErrorAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            LastSuccessAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Equal(expectedTraces, model.Traces);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TelemetryDestinationDeliveryHealth
        {
            Traces = new()
            {
                LastError = "last_error",
                LastErrorAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                LastSuccessAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationDeliveryHealth>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TelemetryDestinationDeliveryHealth
        {
            Traces = new()
            {
                LastError = "last_error",
                LastErrorAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                LastSuccessAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationDeliveryHealth>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        TelemetryDestinationSignalDeliveryHealth expectedTraces = new()
        {
            LastError = "last_error",
            LastErrorAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            LastSuccessAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Equal(expectedTraces, deserialized.Traces);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TelemetryDestinationDeliveryHealth
        {
            Traces = new()
            {
                LastError = "last_error",
                LastErrorAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                LastSuccessAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TelemetryDestinationDeliveryHealth
        {
            Traces = new()
            {
                LastError = "last_error",
                LastErrorAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                LastSuccessAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        };

        TelemetryDestinationDeliveryHealth copied = new(model);

        Assert.Equal(model, copied);
    }
}
