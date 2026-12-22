using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaServerTimeoutStopDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaServerTimeoutStopDetails
        {
            Resumption = new BetaResumptionAvailable("token"),
        };

        BetaStopDetailsResumption expectedResumption = new BetaResumptionAvailable("token");
        JsonElement expectedType = JsonSerializer.SerializeToElement("server_timeout");

        Assert.Equal(expectedResumption, model.Resumption);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaServerTimeoutStopDetails
        {
            Resumption = new BetaResumptionAvailable("token"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaServerTimeoutStopDetails>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaServerTimeoutStopDetails
        {
            Resumption = new BetaResumptionAvailable("token"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaServerTimeoutStopDetails>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        BetaStopDetailsResumption expectedResumption = new BetaResumptionAvailable("token");
        JsonElement expectedType = JsonSerializer.SerializeToElement("server_timeout");

        Assert.Equal(expectedResumption, deserialized.Resumption);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaServerTimeoutStopDetails
        {
            Resumption = new BetaResumptionAvailable("token"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaServerTimeoutStopDetails
        {
            Resumption = new BetaResumptionAvailable("token"),
        };

        BetaServerTimeoutStopDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}
