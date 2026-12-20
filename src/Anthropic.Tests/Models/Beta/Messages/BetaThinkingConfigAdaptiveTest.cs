using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaThinkingConfigAdaptiveTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaThinkingConfigAdaptive
        {
            BlockBinding = new()
            {
                PrefixMismatchBehavior = BetaThinkingPrefixMismatchBehavior.Error,
            },
            Display = Display.Summarized,
        };

        JsonElement expectedType = JsonSerializer.SerializeToElement("adaptive");
        BetaThinkingBlockBinding expectedBlockBinding = new()
        {
            PrefixMismatchBehavior = BetaThinkingPrefixMismatchBehavior.Error,
        };
        ApiEnum<string, Display> expectedDisplay = Display.Summarized;

        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedBlockBinding, model.BlockBinding);
        Assert.Equal(expectedDisplay, model.Display);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaThinkingConfigAdaptive
        {
            BlockBinding = new()
            {
                PrefixMismatchBehavior = BetaThinkingPrefixMismatchBehavior.Error,
            },
            Display = Display.Summarized,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaThinkingConfigAdaptive>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaThinkingConfigAdaptive
        {
            BlockBinding = new()
            {
                PrefixMismatchBehavior = BetaThinkingPrefixMismatchBehavior.Error,
            },
            Display = Display.Summarized,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaThinkingConfigAdaptive>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedType = JsonSerializer.SerializeToElement("adaptive");
        BetaThinkingBlockBinding expectedBlockBinding = new()
        {
            PrefixMismatchBehavior = BetaThinkingPrefixMismatchBehavior.Error,
        };
        ApiEnum<string, Display> expectedDisplay = Display.Summarized;

        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedBlockBinding, deserialized.BlockBinding);
        Assert.Equal(expectedDisplay, deserialized.Display);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaThinkingConfigAdaptive
        {
            BlockBinding = new()
            {
                PrefixMismatchBehavior = BetaThinkingPrefixMismatchBehavior.Error,
            },
            Display = Display.Summarized,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaThinkingConfigAdaptive { };

        Assert.Null(model.BlockBinding);
        Assert.False(model.RawData.ContainsKey("block_binding"));
        Assert.Null(model.Display);
        Assert.False(model.RawData.ContainsKey("display"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaThinkingConfigAdaptive { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BetaThinkingConfigAdaptive { BlockBinding = null, Display = null };

        Assert.Null(model.BlockBinding);
        Assert.True(model.RawData.ContainsKey("block_binding"));
        Assert.Null(model.Display);
        Assert.True(model.RawData.ContainsKey("display"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaThinkingConfigAdaptive { BlockBinding = null, Display = null };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaThinkingConfigAdaptive
        {
            BlockBinding = new()
            {
                PrefixMismatchBehavior = BetaThinkingPrefixMismatchBehavior.Error,
            },
            Display = Display.Summarized,
        };

        BetaThinkingConfigAdaptive copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DisplayTest : TestBase
{
    [Theory]
    [InlineData(Display.Summarized)]
    [InlineData(Display.Omitted)]
    [InlineData(Display.Updates)]
    [InlineData(Display.Titles)]
    public void Validation_Works(Display rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Display> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Display>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Display.Summarized, 0, "summarized")]
    [InlineData(Display.Omitted, 1, "omitted")]
    [InlineData(Display.Updates, 2, "updates")]
    [InlineData(Display.Titles, 1591118090, "titles")]
    public void EnumMemberSerializationRoundtrip_Works(
        Display rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Display> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Display>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, Display>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Display>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
