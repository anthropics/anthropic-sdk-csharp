using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.SpendLimits;

namespace Anthropic.Tests.Models.Beta.Organization.SpendLimits;

public class BetaSpendLimitAutoRaiseRevertsToAmountTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaSpendLimitAutoRaiseRevertsToAmount { Amount = "50000" };

        string expectedAmount = "50000";
        JsonElement expectedType = JsonSerializer.SerializeToElement("amount");

        Assert.Equal(expectedAmount, model.Amount);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaSpendLimitAutoRaiseRevertsToAmount { Amount = "50000" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaSpendLimitAutoRaiseRevertsToAmount>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaSpendLimitAutoRaiseRevertsToAmount { Amount = "50000" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaSpendLimitAutoRaiseRevertsToAmount>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedAmount = "50000";
        JsonElement expectedType = JsonSerializer.SerializeToElement("amount");

        Assert.Equal(expectedAmount, deserialized.Amount);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaSpendLimitAutoRaiseRevertsToAmount { Amount = "50000" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaSpendLimitAutoRaiseRevertsToAmount { Amount = "50000" };

        BetaSpendLimitAutoRaiseRevertsToAmount copied = new(model);

        Assert.Equal(model, copied);
    }
}
