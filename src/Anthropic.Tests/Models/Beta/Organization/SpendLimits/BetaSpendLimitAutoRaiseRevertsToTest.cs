using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.SpendLimits;

namespace Anthropic.Tests.Models.Beta.Organization.SpendLimits;

public class BetaSpendLimitAutoRaiseRevertsToTest : TestBase
{
    [Fact]
    public void AmountValidationWorks()
    {
        BetaSpendLimitAutoRaiseRevertsTo value = new BetaSpendLimitAutoRaiseRevertsToAmount(
            "50000"
        );
        value.Validate();
    }

    [Fact]
    public void InheritedValidationWorks()
    {
        BetaSpendLimitAutoRaiseRevertsTo value = new BetaSpendLimitAutoRaiseRevertsToInherited();
        value.Validate();
    }

    [Fact]
    public void AmountSerializationRoundtripWorks()
    {
        BetaSpendLimitAutoRaiseRevertsTo value = new BetaSpendLimitAutoRaiseRevertsToAmount(
            "50000"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaSpendLimitAutoRaiseRevertsTo>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InheritedSerializationRoundtripWorks()
    {
        BetaSpendLimitAutoRaiseRevertsTo value = new BetaSpendLimitAutoRaiseRevertsToInherited();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaSpendLimitAutoRaiseRevertsTo>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AmountTypeWorks()
    {
        BetaSpendLimitAutoRaiseRevertsTo value = new BetaSpendLimitAutoRaiseRevertsToAmount(
            "50000"
        );
        Assert.Equal(BetaSpendLimitAutoRaiseRevertsToType.Amount, value.Type.Value());
    }

    [Fact]
    public void InheritedTypeWorks()
    {
        BetaSpendLimitAutoRaiseRevertsTo value = new BetaSpendLimitAutoRaiseRevertsToInherited();
        Assert.Equal(BetaSpendLimitAutoRaiseRevertsToType.Inherited, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaSpendLimitAutoRaiseRevertsTo value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "amount"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaSpendLimitAutoRaiseRevertsToType> expectedType =
            BetaSpendLimitAutoRaiseRevertsToType.Amount;

        Assert.Equal(expectedType, value.Type);

        BetaSpendLimitAutoRaiseRevertsTo emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaSpendLimitAutoRaiseRevertsToTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaSpendLimitAutoRaiseRevertsToType.Amount)]
    [InlineData(BetaSpendLimitAutoRaiseRevertsToType.Inherited)]
    public void Validation_Works(BetaSpendLimitAutoRaiseRevertsToType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaSpendLimitAutoRaiseRevertsToType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaSpendLimitAutoRaiseRevertsToType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaSpendLimitAutoRaiseRevertsToType.Amount, 1606807611, "amount")]
    [InlineData(BetaSpendLimitAutoRaiseRevertsToType.Inherited, 1267075631, "inherited")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaSpendLimitAutoRaiseRevertsToType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaSpendLimitAutoRaiseRevertsToType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaSpendLimitAutoRaiseRevertsToType>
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
            ApiEnum<string, BetaSpendLimitAutoRaiseRevertsToType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaSpendLimitAutoRaiseRevertsToType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
