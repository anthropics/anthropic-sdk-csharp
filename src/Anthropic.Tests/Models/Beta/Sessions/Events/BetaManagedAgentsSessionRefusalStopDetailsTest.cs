using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Sessions.Events;

public class BetaManagedAgentsSessionRefusalStopDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsSessionRefusalStopDetails
        {
            Category = Category.Cyber,
            Explanation = "explanation",
        };

        ApiEnum<string, Category> expectedCategory = Category.Cyber;
        string expectedExplanation = "explanation";
        JsonElement expectedType = JsonSerializer.SerializeToElement("refusal");

        Assert.Equal(expectedCategory, model.Category);
        Assert.Equal(expectedExplanation, model.Explanation);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsSessionRefusalStopDetails
        {
            Category = Category.Cyber,
            Explanation = "explanation",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsSessionRefusalStopDetails>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsSessionRefusalStopDetails
        {
            Category = Category.Cyber,
            Explanation = "explanation",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsSessionRefusalStopDetails>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Category> expectedCategory = Category.Cyber;
        string expectedExplanation = "explanation";
        JsonElement expectedType = JsonSerializer.SerializeToElement("refusal");

        Assert.Equal(expectedCategory, deserialized.Category);
        Assert.Equal(expectedExplanation, deserialized.Explanation);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsSessionRefusalStopDetails
        {
            Category = Category.Cyber,
            Explanation = "explanation",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsSessionRefusalStopDetails
        {
            Category = Category.Cyber,
            Explanation = "explanation",
        };

        BetaManagedAgentsSessionRefusalStopDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CategoryTest : TestBase
{
    [Theory]
    [InlineData(Category.Cyber)]
    [InlineData(Category.Bio)]
    [InlineData(Category.FrontierLlm)]
    [InlineData(Category.ReasoningExtraction)]
    [InlineData(Category.GeneralHarms)]
    [InlineData(Category.Cryptanalysis)]
    public void Validation_Works(Category rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Category> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Category>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Category.Cyber, 0, "cyber")]
    [InlineData(Category.Bio, 1, "bio")]
    [InlineData(Category.FrontierLlm, 2, "frontier_llm")]
    [InlineData(Category.ReasoningExtraction, 3, "reasoning_extraction")]
    [InlineData(Category.GeneralHarms, 4, "general_harms")]
    [InlineData(Category.Cryptanalysis, 1701055960, "cryptanalysis")]
    public void EnumMemberSerializationRoundtrip_Works(
        Category rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Category> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Category>>(
            apiJson,
            ModelBase.SerializerOptions
        );

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Category>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Category>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
