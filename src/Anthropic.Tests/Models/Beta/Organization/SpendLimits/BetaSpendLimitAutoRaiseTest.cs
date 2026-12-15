using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.SpendLimits;

namespace Anthropic.Tests.Models.Beta.Organization.SpendLimits;

public class BetaSpendLimitAutoRaiseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaSpendLimitAutoRaise
        {
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            RevertsTo = new BetaSpendLimitAutoRaiseRevertsToAmount("50000"),
            SpendLimitIncreaseRequestID = "spend_limit_increase_request_id",
        };

        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        BetaSpendLimitAutoRaiseRevertsTo expectedRevertsTo =
            new BetaSpendLimitAutoRaiseRevertsToAmount("50000");
        string expectedSpendLimitIncreaseRequestID = "spend_limit_increase_request_id";

        Assert.Equal(expectedExpiresAt, model.ExpiresAt);
        Assert.Equal(expectedRevertsTo, model.RevertsTo);
        Assert.Equal(expectedSpendLimitIncreaseRequestID, model.SpendLimitIncreaseRequestID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaSpendLimitAutoRaise
        {
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            RevertsTo = new BetaSpendLimitAutoRaiseRevertsToAmount("50000"),
            SpendLimitIncreaseRequestID = "spend_limit_increase_request_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaSpendLimitAutoRaise>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaSpendLimitAutoRaise
        {
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            RevertsTo = new BetaSpendLimitAutoRaiseRevertsToAmount("50000"),
            SpendLimitIncreaseRequestID = "spend_limit_increase_request_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaSpendLimitAutoRaise>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        BetaSpendLimitAutoRaiseRevertsTo expectedRevertsTo =
            new BetaSpendLimitAutoRaiseRevertsToAmount("50000");
        string expectedSpendLimitIncreaseRequestID = "spend_limit_increase_request_id";

        Assert.Equal(expectedExpiresAt, deserialized.ExpiresAt);
        Assert.Equal(expectedRevertsTo, deserialized.RevertsTo);
        Assert.Equal(expectedSpendLimitIncreaseRequestID, deserialized.SpendLimitIncreaseRequestID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaSpendLimitAutoRaise
        {
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            RevertsTo = new BetaSpendLimitAutoRaiseRevertsToAmount("50000"),
            SpendLimitIncreaseRequestID = "spend_limit_increase_request_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaSpendLimitAutoRaise
        {
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            RevertsTo = new BetaSpendLimitAutoRaiseRevertsToAmount("50000"),
            SpendLimitIncreaseRequestID = "spend_limit_increase_request_id",
        };

        BetaSpendLimitAutoRaise copied = new(model);

        Assert.Equal(model, copied);
    }
}
