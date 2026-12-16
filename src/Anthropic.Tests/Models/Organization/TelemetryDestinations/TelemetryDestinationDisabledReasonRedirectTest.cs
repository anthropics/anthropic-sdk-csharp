using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Models.Organization.TelemetryDestinations;

public class TelemetryDestinationDisabledReasonRedirectTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TelemetryDestinationDisabledReasonRedirect { };

        JsonElement expectedType = JsonSerializer.SerializeToElement("redirect");

        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TelemetryDestinationDisabledReasonRedirect { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationDisabledReasonRedirect>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TelemetryDestinationDisabledReasonRedirect { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationDisabledReasonRedirect>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedType = JsonSerializer.SerializeToElement("redirect");

        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TelemetryDestinationDisabledReasonRedirect { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TelemetryDestinationDisabledReasonRedirect { };

        TelemetryDestinationDisabledReasonRedirect copied = new(model);

        Assert.Equal(model, copied);
    }
}
