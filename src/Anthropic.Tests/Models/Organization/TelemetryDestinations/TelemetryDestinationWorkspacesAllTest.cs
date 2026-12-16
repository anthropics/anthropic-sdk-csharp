using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Models.Organization.TelemetryDestinations;

public class TelemetryDestinationWorkspacesAllTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TelemetryDestinationWorkspacesAll { };

        JsonElement expectedType = JsonSerializer.SerializeToElement("all");

        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TelemetryDestinationWorkspacesAll { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationWorkspacesAll>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TelemetryDestinationWorkspacesAll { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationWorkspacesAll>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedType = JsonSerializer.SerializeToElement("all");

        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TelemetryDestinationWorkspacesAll { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TelemetryDestinationWorkspacesAll { };

        TelemetryDestinationWorkspacesAll copied = new(model);

        Assert.Equal(model, copied);
    }
}
