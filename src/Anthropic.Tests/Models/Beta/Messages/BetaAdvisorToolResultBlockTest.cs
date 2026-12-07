using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaAdvisorToolResultBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaAdvisorToolResultBlock
        {
            Content = new BetaAdvisorResultBlock()
            {
                StopReason = "end_turn",
                Text =
                    "Use a channel-based coordination pattern. Close the input channel first, then wait on a WaitGroup so that in-flight work drains before shutdown.",
            },
            ToolUseID = "srvtoolu_c",
        };

        Content expectedContent = new BetaAdvisorResultBlock()
        {
            StopReason = "end_turn",
            Text =
                "Use a channel-based coordination pattern. Close the input channel first, then wait on a WaitGroup so that in-flight work drains before shutdown.",
        };
        string expectedToolUseID = "srvtoolu_c";
        JsonElement expectedType = JsonSerializer.SerializeToElement("advisor_tool_result");

        Assert.Equal(expectedContent, model.Content);
        Assert.Equal(expectedToolUseID, model.ToolUseID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaAdvisorToolResultBlock
        {
            Content = new BetaAdvisorResultBlock()
            {
                StopReason = "end_turn",
                Text =
                    "Use a channel-based coordination pattern. Close the input channel first, then wait on a WaitGroup so that in-flight work drains before shutdown.",
            },
            ToolUseID = "srvtoolu_c",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaAdvisorToolResultBlock>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaAdvisorToolResultBlock
        {
            Content = new BetaAdvisorResultBlock()
            {
                StopReason = "end_turn",
                Text =
                    "Use a channel-based coordination pattern. Close the input channel first, then wait on a WaitGroup so that in-flight work drains before shutdown.",
            },
            ToolUseID = "srvtoolu_c",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaAdvisorToolResultBlock>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Content expectedContent = new BetaAdvisorResultBlock()
        {
            StopReason = "end_turn",
            Text =
                "Use a channel-based coordination pattern. Close the input channel first, then wait on a WaitGroup so that in-flight work drains before shutdown.",
        };
        string expectedToolUseID = "srvtoolu_c";
        JsonElement expectedType = JsonSerializer.SerializeToElement("advisor_tool_result");

        Assert.Equal(expectedContent, deserialized.Content);
        Assert.Equal(expectedToolUseID, deserialized.ToolUseID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaAdvisorToolResultBlock
        {
            Content = new BetaAdvisorResultBlock()
            {
                StopReason = "end_turn",
                Text =
                    "Use a channel-based coordination pattern. Close the input channel first, then wait on a WaitGroup so that in-flight work drains before shutdown.",
            },
            ToolUseID = "srvtoolu_c",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaAdvisorToolResultBlock
        {
            Content = new BetaAdvisorResultBlock()
            {
                StopReason = "end_turn",
                Text =
                    "Use a channel-based coordination pattern. Close the input channel first, then wait on a WaitGroup so that in-flight work drains before shutdown.",
            },
            ToolUseID = "srvtoolu_c",
        };

        BetaAdvisorToolResultBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ContentTest : TestBase
{
    [Fact]
    public void BetaAdvisorToolResultErrorValidationWorks()
    {
        Content value = new BetaAdvisorToolResultError(ErrorCode.MaxUsesExceeded);
        value.Validate();
    }

    [Fact]
    public void BetaAdvisorResultBlockValidationWorks()
    {
        Content value = new BetaAdvisorResultBlock()
        {
            StopReason = "end_turn",
            Text =
                "Use a channel-based coordination pattern. Close the input channel first, then wait on a WaitGroup so that in-flight work drains before shutdown.",
        };
        value.Validate();
    }

    [Fact]
    public void BetaAdvisorRedactedResultBlockValidationWorks()
    {
        Content value = new BetaAdvisorRedactedResultBlock()
        {
            EncryptedContent = "EqQBCkYIBRgCIiQ5ZjE0N2M2OC0yYWIxLTRkZTktYjA3ZC1hZTUyMzkxYjhkMmU",
            StopReason = "end_turn",
        };
        value.Validate();
    }

    [Fact]
    public void BetaAdvisorToolResultErrorSerializationRoundtripWorks()
    {
        Content value = new BetaAdvisorToolResultError(ErrorCode.MaxUsesExceeded);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Content>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaAdvisorResultBlockSerializationRoundtripWorks()
    {
        Content value = new BetaAdvisorResultBlock()
        {
            StopReason = "end_turn",
            Text =
                "Use a channel-based coordination pattern. Close the input channel first, then wait on a WaitGroup so that in-flight work drains before shutdown.",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Content>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaAdvisorRedactedResultBlockSerializationRoundtripWorks()
    {
        Content value = new BetaAdvisorRedactedResultBlock()
        {
            EncryptedContent = "EqQBCkYIBRgCIiQ5ZjE0N2M2OC0yYWIxLTRkZTktYjA3ZC1hZTUyMzkxYjhkMmU",
            StopReason = "end_turn",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Content>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        Content value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "advisor_tool_result_error",
                  "stop_reason": "end_turn"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        JsonElement expectedType = JsonSerializer.SerializeToElement("advisor_tool_result_error");
        string expectedStopReason = "end_turn";

        Assert.True(JsonElement.DeepEquals(expectedType, value.Type));
        Assert.Equal(expectedStopReason, value.StopReason);

        Content emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.StopReason);

        Content mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "stop_reason": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Null(mismatchedValue.StopReason);
    }
}
