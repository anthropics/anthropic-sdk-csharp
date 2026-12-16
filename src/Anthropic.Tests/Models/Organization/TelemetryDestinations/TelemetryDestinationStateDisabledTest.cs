using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Models.Organization.TelemetryDestinations;

public class TelemetryDestinationStateDisabledTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TelemetryDestinationStateDisabled
        {
            Reason = new TelemetryDestinationDisabledReasonCaller(),
        };

        TelemetryDestinationDisabledReason expectedReason =
            new TelemetryDestinationDisabledReasonCaller();
        JsonElement expectedType = JsonSerializer.SerializeToElement("disabled");

        Assert.Equal(expectedReason, model.Reason);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TelemetryDestinationStateDisabled
        {
            Reason = new TelemetryDestinationDisabledReasonCaller(),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationStateDisabled>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TelemetryDestinationStateDisabled
        {
            Reason = new TelemetryDestinationDisabledReasonCaller(),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationStateDisabled>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        TelemetryDestinationDisabledReason expectedReason =
            new TelemetryDestinationDisabledReasonCaller();
        JsonElement expectedType = JsonSerializer.SerializeToElement("disabled");

        Assert.Equal(expectedReason, deserialized.Reason);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TelemetryDestinationStateDisabled
        {
            Reason = new TelemetryDestinationDisabledReasonCaller(),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TelemetryDestinationStateDisabled
        {
            Reason = new TelemetryDestinationDisabledReasonCaller(),
        };

        TelemetryDestinationStateDisabled copied = new(model);

        Assert.Equal(model, copied);
    }
}
