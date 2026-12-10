using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;
using Agents = Anthropic.Models.Beta.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsBedrockModelConfigParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockModelConfigParams
        {
            ID = "us.anthropic.claude-sonnet-5-5",
            Effort = BetaManagedAgentsEffortLevel.Low,
        };

        string expectedID = "us.anthropic.claude-sonnet-5-5";
        Effort expectedEffort = BetaManagedAgentsEffortLevel.Low;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedEffort, model.Effort);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockModelConfigParams
        {
            ID = "us.anthropic.claude-sonnet-5-5",
            Effort = BetaManagedAgentsEffortLevel.Low,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockModelConfigParams>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockModelConfigParams
        {
            ID = "us.anthropic.claude-sonnet-5-5",
            Effort = BetaManagedAgentsEffortLevel.Low,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockModelConfigParams>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "us.anthropic.claude-sonnet-5-5";
        Effort expectedEffort = BetaManagedAgentsEffortLevel.Low;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedEffort, deserialized.Effort);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockModelConfigParams
        {
            ID = "us.anthropic.claude-sonnet-5-5",
            Effort = BetaManagedAgentsEffortLevel.Low,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaManagedAgentsBedrockModelConfigParams
        {
            ID = "us.anthropic.claude-sonnet-5-5",
        };

        Assert.Null(model.Effort);
        Assert.False(model.RawData.ContainsKey("effort"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockModelConfigParams
        {
            ID = "us.anthropic.claude-sonnet-5-5",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BetaManagedAgentsBedrockModelConfigParams
        {
            ID = "us.anthropic.claude-sonnet-5-5",

            Effort = null,
        };

        Assert.Null(model.Effort);
        Assert.True(model.RawData.ContainsKey("effort"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockModelConfigParams
        {
            ID = "us.anthropic.claude-sonnet-5-5",

            Effort = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockModelConfigParams
        {
            ID = "us.anthropic.claude-sonnet-5-5",
            Effort = BetaManagedAgentsEffortLevel.Low,
        };

        BetaManagedAgentsBedrockModelConfigParams copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class EffortTest : TestBase
{
    [Fact]
    public void BetaManagedAgentsEffortLevelValidationWorks()
    {
        Effort value = BetaManagedAgentsEffortLevel.Low;
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsEffortLowValidationWorks()
    {
        Effort value = new Agents::BetaManagedAgentsEffortLow();
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsEffortMediumValidationWorks()
    {
        Effort value = new Agents::BetaManagedAgentsEffortMedium();
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsEffortHighValidationWorks()
    {
        Effort value = new Agents::BetaManagedAgentsEffortHigh();
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsEffortXhighValidationWorks()
    {
        Effort value = new Agents::BetaManagedAgentsEffortXhigh();
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsEffortMaxValidationWorks()
    {
        Effort value = new Agents::BetaManagedAgentsEffortMax();
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsEffortLevelSerializationRoundtripWorks()
    {
        Effort value = BetaManagedAgentsEffortLevel.Low;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Effort>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsEffortLowSerializationRoundtripWorks()
    {
        Effort value = new Agents::BetaManagedAgentsEffortLow();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Effort>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsEffortMediumSerializationRoundtripWorks()
    {
        Effort value = new Agents::BetaManagedAgentsEffortMedium();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Effort>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsEffortHighSerializationRoundtripWorks()
    {
        Effort value = new Agents::BetaManagedAgentsEffortHigh();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Effort>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsEffortXhighSerializationRoundtripWorks()
    {
        Effort value = new Agents::BetaManagedAgentsEffortXhigh();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Effort>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsEffortMaxSerializationRoundtripWorks()
    {
        Effort value = new Agents::BetaManagedAgentsEffortMax();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Effort>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        Effort value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "low"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        JsonElement expectedType = JsonSerializer.SerializeToElement("low");

        Assert.NotNull(value.Type);
        Assert.True(JsonElement.DeepEquals(expectedType, value.Type.Value));

        Effort emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Null(emptyValue.Type);
    }
}

public class BetaManagedAgentsEffortLevelTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsEffortLevel.Low)]
    [InlineData(BetaManagedAgentsEffortLevel.Medium)]
    [InlineData(BetaManagedAgentsEffortLevel.High)]
    [InlineData(BetaManagedAgentsEffortLevel.Xhigh)]
    [InlineData(BetaManagedAgentsEffortLevel.Max)]
    public void Validation_Works(BetaManagedAgentsEffortLevel rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsEffortLevel> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaManagedAgentsEffortLevel>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsEffortLevel.Low, 455465860, "low")]
    [InlineData(BetaManagedAgentsEffortLevel.Medium, 812278919, "medium")]
    [InlineData(BetaManagedAgentsEffortLevel.High, 1522409804, "high")]
    [InlineData(BetaManagedAgentsEffortLevel.Xhigh, 189157938, "xhigh")]
    [InlineData(BetaManagedAgentsEffortLevel.Max, 1338369845, "max")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsEffortLevel rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsEffortLevel> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsEffortLevel>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaManagedAgentsEffortLevel>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsEffortLevel>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
