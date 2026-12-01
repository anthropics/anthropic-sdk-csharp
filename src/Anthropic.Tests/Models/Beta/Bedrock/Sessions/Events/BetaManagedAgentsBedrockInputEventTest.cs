using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Bedrock.Sessions;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;
using Events = Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BetaManagedAgentsBedrockInputEventTest : TestBase
{
    [Fact]
    public void UserMessageValidationWorks()
    {
        BetaManagedAgentsBedrockInputEvent value = new BetaManagedAgentsBedrockUserMessageEvent()
        {
            ID = "sevt_011CZkZGPp1iBcp4kaQSihUm",
            Content = [new Events::BetaManagedAgentsTextBlock("Summarize claim 2291.")],
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };
        value.Validate();
    }

    [Fact]
    public void UserInterruptValidationWorks()
    {
        BetaManagedAgentsBedrockInputEvent value = new BetaManagedAgentsBedrockUserInterruptEvent()
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };
        value.Validate();
    }

    [Fact]
    public void UserToolConfirmationValidationWorks()
    {
        BetaManagedAgentsBedrockInputEvent value =
            new BetaManagedAgentsBedrockUserToolConfirmationEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Result = Result.Allow,
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                ToolUseID = "sevt_c",
                DenyMessage = "deny_message",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        value.Validate();
    }

    [Fact]
    public void UserCustomToolResultValidationWorks()
    {
        BetaManagedAgentsBedrockInputEvent value =
            new BetaManagedAgentsBedrockUserCustomToolResultEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                CustomToolUseID = "custom_tool_use_id",
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        value.Validate();
    }

    [Fact]
    public void SystemMessageValidationWorks()
    {
        BetaManagedAgentsBedrockInputEvent value = new BetaManagedAgentsBedrockSystemMessageEvent()
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Content = [new("Where is my order #1234?")],
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void UserMcpElicitationResponseValidationWorks()
    {
        BetaManagedAgentsBedrockInputEvent value =
            new BetaManagedAgentsBedrockUserMcpElicitationResponseEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                McpElicitationID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Response = new BetaManagedAgentsBedrockMcpElicitationAccept(),
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        value.Validate();
    }

    [Fact]
    public void UserMessageSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockInputEvent value = new BetaManagedAgentsBedrockUserMessageEvent()
        {
            ID = "sevt_011CZkZGPp1iBcp4kaQSihUm",
            Content = [new Events::BetaManagedAgentsTextBlock("Summarize claim 2291.")],
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockInputEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserInterruptSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockInputEvent value = new BetaManagedAgentsBedrockUserInterruptEvent()
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockInputEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserToolConfirmationSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockInputEvent value =
            new BetaManagedAgentsBedrockUserToolConfirmationEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Result = Result.Allow,
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                ToolUseID = "sevt_c",
                DenyMessage = "deny_message",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockInputEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserCustomToolResultSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockInputEvent value =
            new BetaManagedAgentsBedrockUserCustomToolResultEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                CustomToolUseID = "custom_tool_use_id",
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockInputEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SystemMessageSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockInputEvent value = new BetaManagedAgentsBedrockSystemMessageEvent()
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Content = [new("Where is my order #1234?")],
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockInputEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserMcpElicitationResponseSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockInputEvent value =
            new BetaManagedAgentsBedrockUserMcpElicitationResponseEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                McpElicitationID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Response = new BetaManagedAgentsBedrockMcpElicitationAccept(),
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockInputEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserMessageTypeWorks()
    {
        BetaManagedAgentsBedrockInputEvent value = new BetaManagedAgentsBedrockUserMessageEvent()
        {
            ID = "sevt_011CZkZGPp1iBcp4kaQSihUm",
            Content = [new Events::BetaManagedAgentsTextBlock("Summarize claim 2291.")],
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };
        Assert.Equal(BetaManagedAgentsBedrockInputEventType.UserMessage, value.Type.Value());
    }

    [Fact]
    public void UserInterruptTypeWorks()
    {
        BetaManagedAgentsBedrockInputEvent value = new BetaManagedAgentsBedrockUserInterruptEvent()
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };
        Assert.Equal(BetaManagedAgentsBedrockInputEventType.UserInterrupt, value.Type.Value());
    }

    [Fact]
    public void UserToolConfirmationTypeWorks()
    {
        BetaManagedAgentsBedrockInputEvent value =
            new BetaManagedAgentsBedrockUserToolConfirmationEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Result = Result.Allow,
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                ToolUseID = "sevt_c",
                DenyMessage = "deny_message",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        Assert.Equal(
            BetaManagedAgentsBedrockInputEventType.UserToolConfirmation,
            value.Type.Value()
        );
    }

    [Fact]
    public void UserCustomToolResultTypeWorks()
    {
        BetaManagedAgentsBedrockInputEvent value =
            new BetaManagedAgentsBedrockUserCustomToolResultEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                CustomToolUseID = "custom_tool_use_id",
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        Assert.Equal(
            BetaManagedAgentsBedrockInputEventType.UserCustomToolResult,
            value.Type.Value()
        );
    }

    [Fact]
    public void SystemMessageTypeWorks()
    {
        BetaManagedAgentsBedrockInputEvent value = new BetaManagedAgentsBedrockSystemMessageEvent()
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Content = [new("Where is my order #1234?")],
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        Assert.Equal(BetaManagedAgentsBedrockInputEventType.SystemMessage, value.Type.Value());
    }

    [Fact]
    public void UserMcpElicitationResponseTypeWorks()
    {
        BetaManagedAgentsBedrockInputEvent value =
            new BetaManagedAgentsBedrockUserMcpElicitationResponseEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                McpElicitationID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Response = new BetaManagedAgentsBedrockMcpElicitationAccept(),
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        Assert.Equal(
            BetaManagedAgentsBedrockInputEventType.UserMcpElicitationResponse,
            value.Type.Value()
        );
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsBedrockInputEvent value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "id": "sevt_011CZkZGPp1iBcp4kaQSihUm",
                  "sent_by": {
                    "arn": "arn:aws:iam::111122223333:role/ExampleRole",
                    "role_id": "AROAEXAMPLEID",
                    "type": "role_actor"
                  },
                  "type": "user.message",
                  "processed_at": "2026-03-15T10:00:00+00:00",
                  "session_thread_id": "sthr_012LX7dNApLCnCkFdLAa4pCh"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        string expectedID = "sevt_011CZkZGPp1iBcp4kaQSihUm";
        BetaManagedAgentsCallerIdentity expectedSentBy = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn:aws:iam::111122223333:role/ExampleRole",
            RoleID = "AROAEXAMPLEID",
        };
        ApiEnum<string, BetaManagedAgentsBedrockInputEventType> expectedType =
            BetaManagedAgentsBedrockInputEventType.UserMessage;
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00+00:00");
        string expectedSessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh";

        Assert.Equal(expectedID, value.ID);
        Assert.Equal(expectedSentBy, value.SentBy);
        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedProcessedAt, value.ProcessedAt);
        Assert.Equal(expectedSessionThreadID, value.SessionThreadID);

        BetaManagedAgentsBedrockInputEvent emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.ID);
        Assert.Null(emptyValue.SentBy);
        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.ProcessedAt);
        Assert.Null(emptyValue.SessionThreadID);

        BetaManagedAgentsBedrockInputEvent mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "id": [
                    "invalid"
                  ],
                  "processed_at": [
                    "invalid"
                  ],
                  "session_thread_id": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Throws<AnthropicInvalidDataException>(() => mismatchedValue.ID);
        Assert.Null(mismatchedValue.ProcessedAt);
        Assert.Null(mismatchedValue.SessionThreadID);
    }
}

public class BetaManagedAgentsBedrockInputEventTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockInputEventType.UserMessage)]
    [InlineData(BetaManagedAgentsBedrockInputEventType.UserInterrupt)]
    [InlineData(BetaManagedAgentsBedrockInputEventType.UserToolConfirmation)]
    [InlineData(BetaManagedAgentsBedrockInputEventType.UserCustomToolResult)]
    [InlineData(BetaManagedAgentsBedrockInputEventType.SystemMessage)]
    [InlineData(BetaManagedAgentsBedrockInputEventType.UserMcpElicitationResponse)]
    public void Validation_Works(BetaManagedAgentsBedrockInputEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockInputEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockInputEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsBedrockInputEventType.UserMessage, 1141805294, "user.message")]
    [InlineData(BetaManagedAgentsBedrockInputEventType.UserInterrupt, 1549801020, "user.interrupt")]
    [InlineData(
        BetaManagedAgentsBedrockInputEventType.UserToolConfirmation,
        1860202315,
        "user.tool_confirmation"
    )]
    [InlineData(
        BetaManagedAgentsBedrockInputEventType.UserCustomToolResult,
        649671870,
        "user.custom_tool_result"
    )]
    [InlineData(BetaManagedAgentsBedrockInputEventType.SystemMessage, 668319283, "system.message")]
    [InlineData(
        BetaManagedAgentsBedrockInputEventType.UserMcpElicitationResponse,
        1485303173,
        "user.mcp_elicitation_response"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockInputEventType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockInputEventType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockInputEventType>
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
            ApiEnum<string, BetaManagedAgentsBedrockInputEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockInputEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
