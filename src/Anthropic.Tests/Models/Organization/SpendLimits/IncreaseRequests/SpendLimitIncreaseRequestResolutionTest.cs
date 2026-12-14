using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.SpendLimits.IncreaseRequests;

namespace Anthropic.Tests.Models.Organization.SpendLimits.IncreaseRequests;

public class SpendLimitIncreaseRequestResolutionTest : TestBase
{
    [Fact]
    public void DecisionValidationWorks()
    {
        SpendLimitIncreaseRequestResolution value =
            new SpendLimitIncreaseRequestDecisionResolution();
        value.Validate();
    }

    [Fact]
    public void AutoApprovalValidationWorks()
    {
        SpendLimitIncreaseRequestResolution value =
            new SpendLimitIncreaseRequestAutoApprovalResolution()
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
        SpendLimitIncreaseRequestResolution value =
            new SpendLimitIncreaseRequestDecisionResolution();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SpendLimitIncreaseRequestResolution>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AutoApprovalSerializationRoundtripWorks()
    {
        SpendLimitIncreaseRequestResolution value =
            new SpendLimitIncreaseRequestAutoApprovalResolution()
            {
                Amount = "50000",
                Currency = "USD",
                IncreaseAmount = "5000",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SpendLimitIncreaseRequestResolution>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DecisionTypeWorks()
    {
        SpendLimitIncreaseRequestResolution value =
            new SpendLimitIncreaseRequestDecisionResolution();
        Assert.Equal(SpendLimitIncreaseRequestResolutionType.Decision, value.Type.Value());
    }

    [Fact]
    public void AutoApprovalTypeWorks()
    {
        SpendLimitIncreaseRequestResolution value =
            new SpendLimitIncreaseRequestAutoApprovalResolution()
            {
                Amount = "50000",
                Currency = "USD",
                IncreaseAmount = "5000",
            };
        Assert.Equal(SpendLimitIncreaseRequestResolutionType.AutoApproval, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        SpendLimitIncreaseRequestResolution value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "decision"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, SpendLimitIncreaseRequestResolutionType> expectedType =
            SpendLimitIncreaseRequestResolutionType.Decision;

        Assert.Equal(expectedType, value.Type);

        SpendLimitIncreaseRequestResolution emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class SpendLimitIncreaseRequestResolutionTypeTest : TestBase
{
    [Theory]
    [InlineData(SpendLimitIncreaseRequestResolutionType.Decision)]
    [InlineData(SpendLimitIncreaseRequestResolutionType.AutoApproval)]
    public void Validation_Works(SpendLimitIncreaseRequestResolutionType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SpendLimitIncreaseRequestResolutionType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SpendLimitIncreaseRequestResolutionType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SpendLimitIncreaseRequestResolutionType.Decision, 67364674, "decision")]
    [InlineData(SpendLimitIncreaseRequestResolutionType.AutoApproval, 320668513, "auto_approval")]
    public void EnumMemberSerializationRoundtrip_Works(
        SpendLimitIncreaseRequestResolutionType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SpendLimitIncreaseRequestResolutionType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SpendLimitIncreaseRequestResolutionType>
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
            ApiEnum<string, SpendLimitIncreaseRequestResolutionType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SpendLimitIncreaseRequestResolutionType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
