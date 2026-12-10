using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Sessions;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions;

public class BetaManagedAgentsBedrockSessionListItemUsageTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionListItemUsage
        {
            InputTokens = 0,
            OutputTokens = 0,
        };

        long expectedInputTokens = 0;
        long expectedOutputTokens = 0;

        Assert.Equal(expectedInputTokens, model.InputTokens);
        Assert.Equal(expectedOutputTokens, model.OutputTokens);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionListItemUsage
        {
            InputTokens = 0,
            OutputTokens = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionListItemUsage>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionListItemUsage
        {
            InputTokens = 0,
            OutputTokens = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionListItemUsage>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        long expectedInputTokens = 0;
        long expectedOutputTokens = 0;

        Assert.Equal(expectedInputTokens, deserialized.InputTokens);
        Assert.Equal(expectedOutputTokens, deserialized.OutputTokens);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionListItemUsage
        {
            InputTokens = 0,
            OutputTokens = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionListItemUsage { };

        Assert.Null(model.InputTokens);
        Assert.False(model.RawData.ContainsKey("input_tokens"));
        Assert.Null(model.OutputTokens);
        Assert.False(model.RawData.ContainsKey("output_tokens"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionListItemUsage { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionListItemUsage
        {
            // Null should be interpreted as omitted for these properties
            InputTokens = null,
            OutputTokens = null,
        };

        Assert.Null(model.InputTokens);
        Assert.False(model.RawData.ContainsKey("input_tokens"));
        Assert.Null(model.OutputTokens);
        Assert.False(model.RawData.ContainsKey("output_tokens"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullInWithAreUnset_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionListItemUsage
        {
            InputTokens = 0,
            OutputTokens = 0,
        } with
        {
            // Null should be interpreted as omitted for these properties
            InputTokens = null,
            OutputTokens = null,
        };

        Assert.Null(model.InputTokens);
        Assert.False(model.RawData.ContainsKey("input_tokens"));
        Assert.Null(model.OutputTokens);
        Assert.False(model.RawData.ContainsKey("output_tokens"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionListItemUsage
        {
            // Null should be interpreted as omitted for these properties
            InputTokens = null,
            OutputTokens = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionListItemUsage
        {
            InputTokens = 0,
            OutputTokens = 0,
        };

        BetaManagedAgentsBedrockSessionListItemUsage copied = new(model);

        Assert.Equal(model, copied);
    }
}
