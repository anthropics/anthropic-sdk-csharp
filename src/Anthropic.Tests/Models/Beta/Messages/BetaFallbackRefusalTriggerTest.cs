using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaFallbackRefusalTriggerTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaFallbackRefusalTrigger
        {
            Category = BetaFallbackRefusalTriggerCategory.Cyber,
        };

        ApiEnum<string, BetaFallbackRefusalTriggerCategory> expectedCategory =
            BetaFallbackRefusalTriggerCategory.Cyber;
        JsonElement expectedType = JsonSerializer.SerializeToElement("refusal");

        Assert.Equal(expectedCategory, model.Category);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaFallbackRefusalTrigger
        {
            Category = BetaFallbackRefusalTriggerCategory.Cyber,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaFallbackRefusalTrigger>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaFallbackRefusalTrigger
        {
            Category = BetaFallbackRefusalTriggerCategory.Cyber,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaFallbackRefusalTrigger>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, BetaFallbackRefusalTriggerCategory> expectedCategory =
            BetaFallbackRefusalTriggerCategory.Cyber;
        JsonElement expectedType = JsonSerializer.SerializeToElement("refusal");

        Assert.Equal(expectedCategory, deserialized.Category);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaFallbackRefusalTrigger
        {
            Category = BetaFallbackRefusalTriggerCategory.Cyber,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaFallbackRefusalTrigger
        {
            Category = BetaFallbackRefusalTriggerCategory.Cyber,
        };

        BetaFallbackRefusalTrigger copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BetaFallbackRefusalTriggerCategoryTest : TestBase
{
    [Theory]
    [InlineData(BetaFallbackRefusalTriggerCategory.Cyber)]
    [InlineData(BetaFallbackRefusalTriggerCategory.Bio)]
    [InlineData(BetaFallbackRefusalTriggerCategory.FrontierLlm)]
    [InlineData(BetaFallbackRefusalTriggerCategory.ReasoningExtraction)]
    [InlineData(BetaFallbackRefusalTriggerCategory.GeneralHarms)]
    [InlineData(BetaFallbackRefusalTriggerCategory.Cryptanalysis)]
    public void Validation_Works(BetaFallbackRefusalTriggerCategory rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaFallbackRefusalTriggerCategory> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaFallbackRefusalTriggerCategory>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaFallbackRefusalTriggerCategory.Cyber, 0, "cyber")]
    [InlineData(BetaFallbackRefusalTriggerCategory.Bio, 1, "bio")]
    [InlineData(BetaFallbackRefusalTriggerCategory.FrontierLlm, 2, "frontier_llm")]
    [InlineData(BetaFallbackRefusalTriggerCategory.ReasoningExtraction, 3, "reasoning_extraction")]
    [InlineData(BetaFallbackRefusalTriggerCategory.GeneralHarms, 4, "general_harms")]
    [InlineData(BetaFallbackRefusalTriggerCategory.Cryptanalysis, 1701055960, "cryptanalysis")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaFallbackRefusalTriggerCategory rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaFallbackRefusalTriggerCategory> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaFallbackRefusalTriggerCategory>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaFallbackRefusalTriggerCategory>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaFallbackRefusalTriggerCategory>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
