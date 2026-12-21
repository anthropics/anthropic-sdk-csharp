using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaThinkingConfigEnabledTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaThinkingConfigEnabled
        {
            BudgetTokens = 1024,
            BlockBinding = new()
            {
                PrefixMismatchBehavior = BetaThinkingPrefixMismatchBehavior.Error,
            },
            Display = BetaThinkingConfigEnabledDisplay.Summarized,
        };

        long expectedBudgetTokens = 1024;
        JsonElement expectedType = JsonSerializer.SerializeToElement("enabled");
        BetaThinkingBlockBinding expectedBlockBinding = new()
        {
            PrefixMismatchBehavior = BetaThinkingPrefixMismatchBehavior.Error,
        };
        ApiEnum<string, BetaThinkingConfigEnabledDisplay> expectedDisplay =
            BetaThinkingConfigEnabledDisplay.Summarized;

        Assert.Equal(expectedBudgetTokens, model.BudgetTokens);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedBlockBinding, model.BlockBinding);
        Assert.Equal(expectedDisplay, model.Display);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaThinkingConfigEnabled
        {
            BudgetTokens = 1024,
            BlockBinding = new()
            {
                PrefixMismatchBehavior = BetaThinkingPrefixMismatchBehavior.Error,
            },
            Display = BetaThinkingConfigEnabledDisplay.Summarized,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaThinkingConfigEnabled>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaThinkingConfigEnabled
        {
            BudgetTokens = 1024,
            BlockBinding = new()
            {
                PrefixMismatchBehavior = BetaThinkingPrefixMismatchBehavior.Error,
            },
            Display = BetaThinkingConfigEnabledDisplay.Summarized,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaThinkingConfigEnabled>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        long expectedBudgetTokens = 1024;
        JsonElement expectedType = JsonSerializer.SerializeToElement("enabled");
        BetaThinkingBlockBinding expectedBlockBinding = new()
        {
            PrefixMismatchBehavior = BetaThinkingPrefixMismatchBehavior.Error,
        };
        ApiEnum<string, BetaThinkingConfigEnabledDisplay> expectedDisplay =
            BetaThinkingConfigEnabledDisplay.Summarized;

        Assert.Equal(expectedBudgetTokens, deserialized.BudgetTokens);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedBlockBinding, deserialized.BlockBinding);
        Assert.Equal(expectedDisplay, deserialized.Display);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaThinkingConfigEnabled
        {
            BudgetTokens = 1024,
            BlockBinding = new()
            {
                PrefixMismatchBehavior = BetaThinkingPrefixMismatchBehavior.Error,
            },
            Display = BetaThinkingConfigEnabledDisplay.Summarized,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaThinkingConfigEnabled { BudgetTokens = 1024 };

        Assert.Null(model.BlockBinding);
        Assert.False(model.RawData.ContainsKey("block_binding"));
        Assert.Null(model.Display);
        Assert.False(model.RawData.ContainsKey("display"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaThinkingConfigEnabled { BudgetTokens = 1024 };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BetaThinkingConfigEnabled
        {
            BudgetTokens = 1024,

            BlockBinding = null,
            Display = null,
        };

        Assert.Null(model.BlockBinding);
        Assert.True(model.RawData.ContainsKey("block_binding"));
        Assert.Null(model.Display);
        Assert.True(model.RawData.ContainsKey("display"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaThinkingConfigEnabled
        {
            BudgetTokens = 1024,

            BlockBinding = null,
            Display = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaThinkingConfigEnabled
        {
            BudgetTokens = 1024,
            BlockBinding = new()
            {
                PrefixMismatchBehavior = BetaThinkingPrefixMismatchBehavior.Error,
            },
            Display = BetaThinkingConfigEnabledDisplay.Summarized,
        };

        BetaThinkingConfigEnabled copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BetaThinkingConfigEnabledDisplayTest : TestBase
{
    [Theory]
    [InlineData(BetaThinkingConfigEnabledDisplay.Summarized)]
    [InlineData(BetaThinkingConfigEnabledDisplay.Omitted)]
    [InlineData(BetaThinkingConfigEnabledDisplay.Updates)]
    [InlineData(BetaThinkingConfigEnabledDisplay.Titles)]
    public void Validation_Works(BetaThinkingConfigEnabledDisplay rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaThinkingConfigEnabledDisplay> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaThinkingConfigEnabledDisplay>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaThinkingConfigEnabledDisplay.Summarized, 0, "summarized")]
    [InlineData(BetaThinkingConfigEnabledDisplay.Omitted, 1, "omitted")]
    [InlineData(BetaThinkingConfigEnabledDisplay.Updates, 2, "updates")]
    [InlineData(BetaThinkingConfigEnabledDisplay.Titles, 1591118090, "titles")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaThinkingConfigEnabledDisplay rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaThinkingConfigEnabledDisplay> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaThinkingConfigEnabledDisplay>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaThinkingConfigEnabledDisplay>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaThinkingConfigEnabledDisplay>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
