using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.SpendLimits;

namespace Anthropic.Tests.Models.Organization.SpendLimits;

public class SpendLimitAutoRaiseRevertsToTest : TestBase
{
    [Fact]
    public void AmountValidationWorks()
    {
        SpendLimitAutoRaiseRevertsTo value = new SpendLimitAutoRaiseRevertsToAmount("50000");
        value.Validate();
    }

    [Fact]
    public void InheritedValidationWorks()
    {
        SpendLimitAutoRaiseRevertsTo value = new SpendLimitAutoRaiseRevertsToInherited();
        value.Validate();
    }

    [Fact]
    public void AmountSerializationRoundtripWorks()
    {
        SpendLimitAutoRaiseRevertsTo value = new SpendLimitAutoRaiseRevertsToAmount("50000");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SpendLimitAutoRaiseRevertsTo>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InheritedSerializationRoundtripWorks()
    {
        SpendLimitAutoRaiseRevertsTo value = new SpendLimitAutoRaiseRevertsToInherited();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SpendLimitAutoRaiseRevertsTo>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AmountTypeWorks()
    {
        SpendLimitAutoRaiseRevertsTo value = new SpendLimitAutoRaiseRevertsToAmount("50000");
        Assert.Equal(SpendLimitAutoRaiseRevertsToType.Amount, value.Type.Value());
    }

    [Fact]
    public void InheritedTypeWorks()
    {
        SpendLimitAutoRaiseRevertsTo value = new SpendLimitAutoRaiseRevertsToInherited();
        Assert.Equal(SpendLimitAutoRaiseRevertsToType.Inherited, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        SpendLimitAutoRaiseRevertsTo value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "amount"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, SpendLimitAutoRaiseRevertsToType> expectedType =
            SpendLimitAutoRaiseRevertsToType.Amount;

        Assert.Equal(expectedType, value.Type);

        SpendLimitAutoRaiseRevertsTo emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class SpendLimitAutoRaiseRevertsToTypeTest : TestBase
{
    [Theory]
    [InlineData(SpendLimitAutoRaiseRevertsToType.Amount)]
    [InlineData(SpendLimitAutoRaiseRevertsToType.Inherited)]
    public void Validation_Works(SpendLimitAutoRaiseRevertsToType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SpendLimitAutoRaiseRevertsToType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, SpendLimitAutoRaiseRevertsToType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SpendLimitAutoRaiseRevertsToType.Amount, 1606807611, "amount")]
    [InlineData(SpendLimitAutoRaiseRevertsToType.Inherited, 1267075631, "inherited")]
    public void EnumMemberSerializationRoundtrip_Works(
        SpendLimitAutoRaiseRevertsToType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SpendLimitAutoRaiseRevertsToType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SpendLimitAutoRaiseRevertsToType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, SpendLimitAutoRaiseRevertsToType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SpendLimitAutoRaiseRevertsToType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
