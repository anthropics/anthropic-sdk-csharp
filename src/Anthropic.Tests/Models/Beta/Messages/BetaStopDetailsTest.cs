using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaStopDetailsTest : TestBase
{
    [Fact]
    public void RefusalValidationWorks()
    {
        BetaStopDetails value = new BetaRefusalStopDetails()
        {
            Category = Category.Cyber,
            Explanation =
                "This request was declined because it conflicts with Anthropic's Usage Policy.",
            FallbackCreditToken = "QW50aHJvcGljL0NsYXVkZQ==",
            FallbackHasPrefillClaim = true,
            RecommendedModel = "claude-opus-4-8",
            Resumption = new BetaResumptionAvailableOnOtherModel("token"),
        };
        value.Validate();
    }

    [Fact]
    public void PauseValidationWorks()
    {
        BetaStopDetails value = new BetaPauseStopDetails(new BetaResumptionAvailable("token"));
        value.Validate();
    }

    [Fact]
    public void MaxTokensValidationWorks()
    {
        BetaStopDetails value = new BetaMaxTokensStopDetails(new BetaResumptionAvailable("token"));
        value.Validate();
    }

    [Fact]
    public void ServerTimeoutValidationWorks()
    {
        BetaStopDetails value = new BetaServerTimeoutStopDetails(
            new BetaResumptionAvailable("token")
        );
        value.Validate();
    }

    [Fact]
    public void EndTurnValidationWorks()
    {
        BetaStopDetails value = new BetaEndTurnStopDetails();
        value.Validate();
    }

    [Fact]
    public void ToolUseValidationWorks()
    {
        BetaStopDetails value = new BetaToolUseStopDetails();
        value.Validate();
    }

    [Fact]
    public void SequenceValidationWorks()
    {
        BetaStopDetails value = new BetaStopSequenceStopDetails();
        value.Validate();
    }

    [Fact]
    public void CompactionValidationWorks()
    {
        BetaStopDetails value = new BetaCompactionStopDetails();
        value.Validate();
    }

    [Fact]
    public void ModelContextWindowExceededValidationWorks()
    {
        BetaStopDetails value = new BetaModelContextWindowExceededStopDetails();
        value.Validate();
    }

    [Fact]
    public void SchemaEnforcementFailedValidationWorks()
    {
        BetaStopDetails value = new BetaSchemaEnforcementFailedStopDetails();
        value.Validate();
    }

    [Fact]
    public void RefusalSerializationRoundtripWorks()
    {
        BetaStopDetails value = new BetaRefusalStopDetails()
        {
            Category = Category.Cyber,
            Explanation =
                "This request was declined because it conflicts with Anthropic's Usage Policy.",
            FallbackCreditToken = "QW50aHJvcGljL0NsYXVkZQ==",
            FallbackHasPrefillClaim = true,
            RecommendedModel = "claude-opus-4-8",
            Resumption = new BetaResumptionAvailableOnOtherModel("token"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaStopDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PauseSerializationRoundtripWorks()
    {
        BetaStopDetails value = new BetaPauseStopDetails(new BetaResumptionAvailable("token"));
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaStopDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void MaxTokensSerializationRoundtripWorks()
    {
        BetaStopDetails value = new BetaMaxTokensStopDetails(new BetaResumptionAvailable("token"));
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaStopDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ServerTimeoutSerializationRoundtripWorks()
    {
        BetaStopDetails value = new BetaServerTimeoutStopDetails(
            new BetaResumptionAvailable("token")
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaStopDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EndTurnSerializationRoundtripWorks()
    {
        BetaStopDetails value = new BetaEndTurnStopDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaStopDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ToolUseSerializationRoundtripWorks()
    {
        BetaStopDetails value = new BetaToolUseStopDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaStopDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SequenceSerializationRoundtripWorks()
    {
        BetaStopDetails value = new BetaStopSequenceStopDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaStopDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CompactionSerializationRoundtripWorks()
    {
        BetaStopDetails value = new BetaCompactionStopDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaStopDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ModelContextWindowExceededSerializationRoundtripWorks()
    {
        BetaStopDetails value = new BetaModelContextWindowExceededStopDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaStopDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SchemaEnforcementFailedSerializationRoundtripWorks()
    {
        BetaStopDetails value = new BetaSchemaEnforcementFailedStopDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaStopDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RefusalTypeWorks()
    {
        BetaStopDetails value = new BetaRefusalStopDetails()
        {
            Category = Category.Cyber,
            Explanation =
                "This request was declined because it conflicts with Anthropic's Usage Policy.",
            FallbackCreditToken = "QW50aHJvcGljL0NsYXVkZQ==",
            FallbackHasPrefillClaim = true,
            RecommendedModel = "claude-opus-4-8",
            Resumption = new BetaResumptionAvailableOnOtherModel("token"),
        };
        Assert.Equal(BetaStopDetailsType.Refusal, value.Type.Value());
    }

    [Fact]
    public void PauseTypeWorks()
    {
        BetaStopDetails value = new BetaPauseStopDetails(new BetaResumptionAvailable("token"));
        Assert.Equal(BetaStopDetailsType.PauseTurn, value.Type.Value());
    }

    [Fact]
    public void MaxTokensTypeWorks()
    {
        BetaStopDetails value = new BetaMaxTokensStopDetails(new BetaResumptionAvailable("token"));
        Assert.Equal(BetaStopDetailsType.MaxTokens, value.Type.Value());
    }

    [Fact]
    public void ServerTimeoutTypeWorks()
    {
        BetaStopDetails value = new BetaServerTimeoutStopDetails(
            new BetaResumptionAvailable("token")
        );
        Assert.Equal(BetaStopDetailsType.ServerTimeout, value.Type.Value());
    }

    [Fact]
    public void EndTurnTypeWorks()
    {
        BetaStopDetails value = new BetaEndTurnStopDetails();
        Assert.Equal(BetaStopDetailsType.EndTurn, value.Type.Value());
    }

    [Fact]
    public void ToolUseTypeWorks()
    {
        BetaStopDetails value = new BetaToolUseStopDetails();
        Assert.Equal(BetaStopDetailsType.ToolUse, value.Type.Value());
    }

    [Fact]
    public void SequenceTypeWorks()
    {
        BetaStopDetails value = new BetaStopSequenceStopDetails();
        Assert.Equal(BetaStopDetailsType.StopSequence, value.Type.Value());
    }

    [Fact]
    public void CompactionTypeWorks()
    {
        BetaStopDetails value = new BetaCompactionStopDetails();
        Assert.Equal(BetaStopDetailsType.Compaction, value.Type.Value());
    }

    [Fact]
    public void ModelContextWindowExceededTypeWorks()
    {
        BetaStopDetails value = new BetaModelContextWindowExceededStopDetails();
        Assert.Equal(BetaStopDetailsType.ModelContextWindowExceeded, value.Type.Value());
    }

    [Fact]
    public void SchemaEnforcementFailedTypeWorks()
    {
        BetaStopDetails value = new BetaSchemaEnforcementFailedStopDetails();
        Assert.Equal(BetaStopDetailsType.SchemaEnforcementFailed, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaStopDetails value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "refusal"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaStopDetailsType> expectedType = BetaStopDetailsType.Refusal;

        Assert.Equal(expectedType, value.Type);

        BetaStopDetails emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaStopDetailsTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaStopDetailsType.Refusal)]
    [InlineData(BetaStopDetailsType.PauseTurn)]
    [InlineData(BetaStopDetailsType.MaxTokens)]
    [InlineData(BetaStopDetailsType.ServerTimeout)]
    [InlineData(BetaStopDetailsType.EndTurn)]
    [InlineData(BetaStopDetailsType.ToolUse)]
    [InlineData(BetaStopDetailsType.StopSequence)]
    [InlineData(BetaStopDetailsType.Compaction)]
    [InlineData(BetaStopDetailsType.ModelContextWindowExceeded)]
    [InlineData(BetaStopDetailsType.SchemaEnforcementFailed)]
    public void Validation_Works(BetaStopDetailsType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaStopDetailsType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaStopDetailsType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaStopDetailsType.Refusal, 117811672, "refusal")]
    [InlineData(BetaStopDetailsType.PauseTurn, 1509223684, "pause_turn")]
    [InlineData(BetaStopDetailsType.MaxTokens, 615415234, "max_tokens")]
    [InlineData(BetaStopDetailsType.ServerTimeout, 129584179, "server_timeout")]
    [InlineData(BetaStopDetailsType.EndTurn, 741332489, "end_turn")]
    [InlineData(BetaStopDetailsType.ToolUse, 391132939, "tool_use")]
    [InlineData(BetaStopDetailsType.StopSequence, 2038714588, "stop_sequence")]
    [InlineData(BetaStopDetailsType.Compaction, 1303449302, "compaction")]
    [InlineData(
        BetaStopDetailsType.ModelContextWindowExceeded,
        1850872432,
        "model_context_window_exceeded"
    )]
    [InlineData(
        BetaStopDetailsType.SchemaEnforcementFailed,
        938449583,
        "schema_enforcement_failed"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaStopDetailsType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaStopDetailsType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BetaStopDetailsType>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaStopDetailsType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BetaStopDetailsType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
