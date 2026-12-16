using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Models.Organization.TelemetryDestinations;

public class TelemetryDestinationDisabledReasonCallerTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TelemetryDestinationDisabledReasonCaller { };

        JsonElement expectedType = JsonSerializer.SerializeToElement("caller");

        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TelemetryDestinationDisabledReasonCaller { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationDisabledReasonCaller>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TelemetryDestinationDisabledReasonCaller { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationDisabledReasonCaller>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedType = JsonSerializer.SerializeToElement("caller");

        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TelemetryDestinationDisabledReasonCaller { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TelemetryDestinationDisabledReasonCaller { };

        TelemetryDestinationDisabledReasonCaller copied = new(model);

        Assert.Equal(model, copied);
    }
}
