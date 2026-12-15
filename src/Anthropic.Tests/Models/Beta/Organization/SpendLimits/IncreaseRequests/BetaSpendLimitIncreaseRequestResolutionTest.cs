using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.SpendLimits.IncreaseRequests;

namespace Anthropic.Tests.Models.Beta.Organization.SpendLimits.IncreaseRequests;

public class BetaSpendLimitIncreaseRequestResolutionTest : TestBase
{
    [Fact]
    public void DecisionValidationWorks()
    {
        BetaSpendLimitIncreaseRequestResolution value =
            new BetaSpendLimitIncreaseRequestDecisionResolution();
        value.Validate();
    }

    [Fact]
    public void AutoApprovalValidationWorks()
    {
        BetaSpendLimitIncreaseRequestResolution value =
            new BetaSpendLimitIncreaseRequestAutoApprovalResolution()
            {
                Amount = "50000",
                Currency = "USD",
                IncreaseAmount = "5000",
            };
        value.Validate();
    }

    [Fact]
    public void DecisionSerializationRoundtripWorks()
    {
        BetaSpendLimitIncreaseRequestResolution value =
            new BetaSpendLimitIncreaseRequestDecisionResolution();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaSpendLimitIncreaseRequestResolution>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AutoApprovalSerializationRoundtripWorks()
    {
        BetaSpendLimitIncreaseRequestResolution value =
            new BetaSpendLimitIncreaseRequestAutoApprovalResolution()
            {
                Amount = "50000",
                Currency = "USD",
                IncreaseAmount = "5000",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaSpendLimitIncreaseRequestResolution>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DecisionTypeWorks()
    {
        BetaSpendLimitIncreaseRequestResolution value =
            new BetaSpendLimitIncreaseRequestDecisionResolution();
        Assert.Equal(BetaSpendLimitIncreaseRequestResolutionType.Decision, value.Type.Value());
    }

    [Fact]
    public void AutoApprovalTypeWorks()
    {
        BetaSpendLimitIncreaseRequestResolution value =
            new BetaSpendLimitIncreaseRequestAutoApprovalResolution()
            {
                Amount = "50000",
                Currency = "USD",
                IncreaseAmount = "5000",
            };
        Assert.Equal(BetaSpendLimitIncreaseRequestResolutionType.AutoApproval, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaSpendLimitIncreaseRequestResolution value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "decision"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaSpendLimitIncreaseRequestResolutionType> expectedType =
            BetaSpendLimitIncreaseRequestResolutionType.Decision;

        Assert.Equal(expectedType, value.Type);

        BetaSpendLimitIncreaseRequestResolution emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaSpendLimitIncreaseRequestResolutionTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaSpendLimitIncreaseRequestResolutionType.Decision)]
    [InlineData(BetaSpendLimitIncreaseRequestResolutionType.AutoApproval)]
    public void Validation_Works(BetaSpendLimitIncreaseRequestResolutionType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaSpendLimitIncreaseRequestResolutionType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaSpendLimitIncreaseRequestResolutionType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaSpendLimitIncreaseRequestResolutionType.Decision, 67364674, "decision")]
    [InlineData(
        BetaSpendLimitIncreaseRequestResolutionType.AutoApproval,
        320668513,
        "auto_approval"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaSpendLimitIncreaseRequestResolutionType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaSpendLimitIncreaseRequestResolutionType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaSpendLimitIncreaseRequestResolutionType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaSpendLimitIncreaseRequestResolutionType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaSpendLimitIncreaseRequestResolutionType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
