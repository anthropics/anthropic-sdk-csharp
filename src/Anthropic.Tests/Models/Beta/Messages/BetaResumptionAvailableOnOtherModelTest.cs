using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaResumptionAvailableOnOtherModelTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaResumptionAvailableOnOtherModel { Token = "token" };

        string expectedToken = "token";
        JsonElement expectedType = JsonSerializer.SerializeToElement("available_on_other_model");

        Assert.Equal(expectedToken, model.Token);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaResumptionAvailableOnOtherModel { Token = "token" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaResumptionAvailableOnOtherModel>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaResumptionAvailableOnOtherModel { Token = "token" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaResumptionAvailableOnOtherModel>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedToken = "token";
        JsonElement expectedType = JsonSerializer.SerializeToElement("available_on_other_model");

        Assert.Equal(expectedToken, deserialized.Token);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaResumptionAvailableOnOtherModel { Token = "token" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaResumptionAvailableOnOtherModel { Token = "token" };

        BetaResumptionAvailableOnOtherModel copied = new(model);

        Assert.Equal(model, copied);
    }
}
