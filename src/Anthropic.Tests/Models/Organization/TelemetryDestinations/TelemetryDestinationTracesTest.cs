using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Models.Organization.TelemetryDestinations;

public class TelemetryDestinationTracesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TelemetryDestinationTraces
        {
            ContentMode = TelemetryDestinationContentMode.MetadataOnly,
            Enabled = true,
            EndpointUrl = "endpoint_url",
            MaxContentBytes = 0,
        };

        ApiEnum<string, TelemetryDestinationContentMode> expectedContentMode =
            TelemetryDestinationContentMode.MetadataOnly;
        bool expectedEnabled = true;
        string expectedEndpointUrl = "endpoint_url";
        int expectedMaxContentBytes = 0;

        Assert.Equal(expectedContentMode, model.ContentMode);
        Assert.Equal(expectedEnabled, model.Enabled);
        Assert.Equal(expectedEndpointUrl, model.EndpointUrl);
        Assert.Equal(expectedMaxContentBytes, model.MaxContentBytes);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TelemetryDestinationTraces
        {
            ContentMode = TelemetryDestinationContentMode.MetadataOnly,
            Enabled = true,
            EndpointUrl = "endpoint_url",
            MaxContentBytes = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationTraces>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TelemetryDestinationTraces
        {
            ContentMode = TelemetryDestinationContentMode.MetadataOnly,
            Enabled = true,
            EndpointUrl = "endpoint_url",
            MaxContentBytes = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationTraces>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, TelemetryDestinationContentMode> expectedContentMode =
            TelemetryDestinationContentMode.MetadataOnly;
        bool expectedEnabled = true;
        string expectedEndpointUrl = "endpoint_url";
        int expectedMaxContentBytes = 0;

        Assert.Equal(expectedContentMode, deserialized.ContentMode);
        Assert.Equal(expectedEnabled, deserialized.Enabled);
        Assert.Equal(expectedEndpointUrl, deserialized.EndpointUrl);
        Assert.Equal(expectedMaxContentBytes, deserialized.MaxContentBytes);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TelemetryDestinationTraces
        {
            ContentMode = TelemetryDestinationContentMode.MetadataOnly,
            Enabled = true,
            EndpointUrl = "endpoint_url",
            MaxContentBytes = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TelemetryDestinationTraces
        {
            ContentMode = TelemetryDestinationContentMode.MetadataOnly,
            Enabled = true,
            EndpointUrl = "endpoint_url",
            MaxContentBytes = 0,
        };

        TelemetryDestinationTraces copied = new(model);

        Assert.Equal(model, copied);
    }
}
