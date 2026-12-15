using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.SpendLimits.IncreaseRequests;

namespace Anthropic.Tests.Models.Beta.Organization.SpendLimits.IncreaseRequests;

public class BetaSpendLimitIncreaseRequestAutoApprovalResolutionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaSpendLimitIncreaseRequestAutoApprovalResolution
        {
            Amount = "50000",
            Currency = "USD",
            IncreaseAmount = "5000",
        };

        string expectedAmount = "50000";
        string expectedCurrency = "USD";
        string expectedIncreaseAmount = "5000";
        JsonElement expectedType = JsonSerializer.SerializeToElement("auto_approval");

        Assert.Equal(expectedAmount, model.Amount);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedIncreaseAmount, model.IncreaseAmount);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaSpendLimitIncreaseRequestAutoApprovalResolution
        {
            Amount = "50000",
            Currency = "USD",
            IncreaseAmount = "5000",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaSpendLimitIncreaseRequestAutoApprovalResolution>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaSpendLimitIncreaseRequestAutoApprovalResolution
        {
            Amount = "50000",
            Currency = "USD",
            IncreaseAmount = "5000",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaSpendLimitIncreaseRequestAutoApprovalResolution>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedAmount = "50000";
        string expectedCurrency = "USD";
        string expectedIncreaseAmount = "5000";
        JsonElement expectedType = JsonSerializer.SerializeToElement("auto_approval");

        Assert.Equal(expectedAmount, deserialized.Amount);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedIncreaseAmount, deserialized.IncreaseAmount);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaSpendLimitIncreaseRequestAutoApprovalResolution
        {
            Amount = "50000",
            Currency = "USD",
            IncreaseAmount = "5000",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaSpendLimitIncreaseRequestAutoApprovalResolution
        {
            Amount = "50000",
            Currency = "USD",
            IncreaseAmount = "5000",
        };

        BetaSpendLimitIncreaseRequestAutoApprovalResolution copied = new(model);

        Assert.Equal(model, copied);
    }
}
