using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BetaManagedAgentsBedrockEventParamsTest : TestBase
{
    [Fact]
    public void UserMessageValidationWorks()
    {
        BetaManagedAgentsBedrockEventParams value =
            new BetaManagedAgentsBedrockUserMessageEventParams(
                [new BetaManagedAgentsTextBlock("Where is my order #1234?")]
            );
        value.Validate();
    }

    [Fact]
    public void UserInterruptValidationWorks()
    {
        BetaManagedAgentsBedrockEventParams value = new BetaManagedAgentsUserInterruptEventParams()
        {
            SessionThreadID = "session_thread_id",
        };
        value.Validate();
    }

    [Fact]
    public void UserToolConfirmationValidationWorks()
    {
        BetaManagedAgentsBedrockEventParams value =
            new BetaManagedAgentsUserToolConfirmationEventParams()
            {
                Result = BetaManagedAgentsUserToolConfirmationEventParamsResult.Allow,
                ToolUseID = "x",
                DenyMessage = "deny_message",
            };
        value.Validate();
    }

    [Fact]
    public void UserCustomToolResultValidationWorks()
    {
        BetaManagedAgentsBedrockEventParams value =
            new BetaManagedAgentsUserCustomToolResultEventParams()
            {
                CustomToolUseID = "x",
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
            };
        value.Validate();
    }

    [Fact]
    public void SystemMessageValidationWorks()
    {
        BetaManagedAgentsBedrockEventParams value = new BetaManagedAgentsSystemMessageEventParams(
            [new("Where is my order #1234?")]
        );
        value.Validate();
    }

    [Fact]
    public void UserMcpElicitationResponseValidationWorks()
    {
        BetaManagedAgentsBedrockEventParams value =
            new BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams()
            {
                McpElicitationID = "sevt_",
                Response = new BetaManagedAgentsBedrockMcpElicitationAccept(),
            };
        value.Validate();
    }

    [Fact]
    public void UserMessageSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockEventParams value =
            new BetaManagedAgentsBedrockUserMessageEventParams(
                [new BetaManagedAgentsTextBlock("Where is my order #1234?")]
            );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockEventParams>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserInterruptSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockEventParams value = new BetaManagedAgentsUserInterruptEventParams()
        {
            SessionThreadID = "session_thread_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockEventParams>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserToolConfirmationSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockEventParams value =
            new BetaManagedAgentsUserToolConfirmationEventParams()
            {
                Result = BetaManagedAgentsUserToolConfirmationEventParamsResult.Allow,
                ToolUseID = "x",
                DenyMessage = "deny_message",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockEventParams>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserCustomToolResultSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockEventParams value =
            new BetaManagedAgentsUserCustomToolResultEventParams()
            {
                CustomToolUseID = "x",
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockEventParams>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SystemMessageSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockEventParams value = new BetaManagedAgentsSystemMessageEventParams(
            [new("Where is my order #1234?")]
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockEventParams>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserMcpElicitationResponseSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockEventParams value =
            new BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams()
            {
                McpElicitationID = "sevt_",
                Response = new BetaManagedAgentsBedrockMcpElicitationAccept(),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockEventParams>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserMessageTypeWorks()
    {
        BetaManagedAgentsBedrockEventParams value =
            new BetaManagedAgentsBedrockUserMessageEventParams(
                [new BetaManagedAgentsTextBlock("Where is my order #1234?")]
            );
        Assert.Equal(BetaManagedAgentsBedrockEventParamsType.UserMessage, value.Type.Value());
    }

    [Fact]
    public void UserInterruptTypeWorks()
    {
        BetaManagedAgentsBedrockEventParams value = new BetaManagedAgentsUserInterruptEventParams()
        {
            SessionThreadID = "session_thread_id",
        };
        Assert.Equal(BetaManagedAgentsBedrockEventParamsType.UserInterrupt, value.Type.Value());
    }

    [Fact]
    public void UserToolConfirmationTypeWorks()
    {
        BetaManagedAgentsBedrockEventParams value =
            new BetaManagedAgentsUserToolConfirmationEventParams()
            {
                Result = BetaManagedAgentsUserToolConfirmationEventParamsResult.Allow,
                ToolUseID = "x",
                DenyMessage = "deny_message",
            };
        Assert.Equal(
            BetaManagedAgentsBedrockEventParamsType.UserToolConfirmation,
            value.Type.Value()
        );
    }

    [Fact]
    public void UserCustomToolResultTypeWorks()
    {
        BetaManagedAgentsBedrockEventParams value =
            new BetaManagedAgentsUserCustomToolResultEventParams()
            {
                CustomToolUseID = "x",
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
            };
        Assert.Equal(
            BetaManagedAgentsBedrockEventParamsType.UserCustomToolResult,
            value.Type.Value()
        );
    }

    [Fact]
    public void SystemMessageTypeWorks()
    {
        BetaManagedAgentsBedrockEventParams value = new BetaManagedAgentsSystemMessageEventParams(
            [new("Where is my order #1234?")]
        );
        Assert.Equal(BetaManagedAgentsBedrockEventParamsType.SystemMessage, value.Type.Value());
    }

    [Fact]
    public void UserMcpElicitationResponseTypeWorks()
    {
        BetaManagedAgentsBedrockEventParams value =
            new BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams()
            {
                McpElicitationID = "sevt_",
                Response = new BetaManagedAgentsBedrockMcpElicitationAccept(),
            };
        Assert.Equal(
            BetaManagedAgentsBedrockEventParamsType.UserMcpElicitationResponse,
            value.Type.Value()
        );
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsBedrockEventParams value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "user.message"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsBedrockEventParamsType> expectedType =
            BetaManagedAgentsBedrockEventParamsType.UserMessage;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsBedrockEventParams emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsBedrockEventParamsTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockEventParamsType.UserMessage)]
    [InlineData(BetaManagedAgentsBedrockEventParamsType.UserInterrupt)]
    [InlineData(BetaManagedAgentsBedrockEventParamsType.UserToolConfirmation)]
    [InlineData(BetaManagedAgentsBedrockEventParamsType.UserCustomToolResult)]
    [InlineData(BetaManagedAgentsBedrockEventParamsType.SystemMessage)]
    [InlineData(BetaManagedAgentsBedrockEventParamsType.UserMcpElicitationResponse)]
    public void Validation_Works(BetaManagedAgentsBedrockEventParamsType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockEventParamsType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockEventParamsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsBedrockEventParamsType.UserMessage, 1141805294, "user.message")]
    [InlineData(
        BetaManagedAgentsBedrockEventParamsType.UserInterrupt,
        1549801020,
        "user.interrupt"
    )]
    [InlineData(
        BetaManagedAgentsBedrockEventParamsType.UserToolConfirmation,
        1860202315,
        "user.tool_confirmation"
    )]
    [InlineData(
        BetaManagedAgentsBedrockEventParamsType.UserCustomToolResult,
        649671870,
        "user.custom_tool_result"
    )]
    [InlineData(BetaManagedAgentsBedrockEventParamsType.SystemMessage, 668319283, "system.message")]
    [InlineData(
        BetaManagedAgentsBedrockEventParamsType.UserMcpElicitationResponse,
        1485303173,
        "user.mcp_elicitation_response"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockEventParamsType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockEventParamsType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockEventParamsType>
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
            ApiEnum<string, BetaManagedAgentsBedrockEventParamsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockEventParamsType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
