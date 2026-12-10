using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;
using Events = Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BetaManagedAgentsBedrockSessionErrorEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionErrorEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Error = new Events::BetaManagedAgentsToolUseLimitReachedError()
            {
                Message =
                    "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
                RetryStatus = new Events::BetaManagedAgentsRetryStatusExhausted(),
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        Error expectedError = new Events::BetaManagedAgentsToolUseLimitReachedError()
        {
            Message =
                "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusExhausted(),
        };
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement("session.error");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedError, model.Error);
        Assert.Equal(expectedProcessedAt, model.ProcessedAt);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionErrorEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Error = new Events::BetaManagedAgentsToolUseLimitReachedError()
            {
                Message =
                    "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
                RetryStatus = new Events::BetaManagedAgentsRetryStatusExhausted(),
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionErrorEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionErrorEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Error = new Events::BetaManagedAgentsToolUseLimitReachedError()
            {
                Message =
                    "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
                RetryStatus = new Events::BetaManagedAgentsRetryStatusExhausted(),
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionErrorEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        Error expectedError = new Events::BetaManagedAgentsToolUseLimitReachedError()
        {
            Message =
                "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusExhausted(),
        };
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement("session.error");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedError, deserialized.Error);
        Assert.Equal(expectedProcessedAt, deserialized.ProcessedAt);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionErrorEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Error = new Events::BetaManagedAgentsToolUseLimitReachedError()
            {
                Message =
                    "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
                RetryStatus = new Events::BetaManagedAgentsRetryStatusExhausted(),
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionErrorEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Error = new Events::BetaManagedAgentsToolUseLimitReachedError()
            {
                Message =
                    "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
                RetryStatus = new Events::BetaManagedAgentsRetryStatusExhausted(),
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        BetaManagedAgentsBedrockSessionErrorEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ErrorTest : TestBase
{
    [Fact]
    public void BetaManagedAgentsUnknownValidationWorks()
    {
        Error value = new Events::BetaManagedAgentsUnknownError()
        {
            Message = "message",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsModelOverloadedValidationWorks()
    {
        Error value = new Events::BetaManagedAgentsModelOverloadedError()
        {
            Message = "message",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsModelRateLimitedValidationWorks()
    {
        Error value = new Events::BetaManagedAgentsModelRateLimitedError()
        {
            Message = "message",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsModelRequestFailedValidationWorks()
    {
        Error value = new Events::BetaManagedAgentsModelRequestFailedError()
        {
            Message = "message",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsMcpConnectionFailedValidationWorks()
    {
        Error value = new Events::BetaManagedAgentsMcpConnectionFailedError()
        {
            McpServerName = "mcp_server_name",
            Message = "message",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsMcpAuthenticationFailedValidationWorks()
    {
        Error value = new Events::BetaManagedAgentsMcpAuthenticationFailedError()
        {
            McpServerName = "mcp_server_name",
            Message = "message",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsToolUseLimitReachedValidationWorks()
    {
        Error value = new Events::BetaManagedAgentsToolUseLimitReachedError()
        {
            Message =
                "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusExhausted(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsCompactionLimitReachedValidationWorks()
    {
        Error value = new Events::BetaManagedAgentsCompactionLimitReachedError()
        {
            Message =
                "This turn stopped because the context was compacted the maximum number of times in a row without the model producing a message or a tool call. Nothing failed. This can happen when content sent with every request, such as a large system prompt, leaves too little room for the conversation. Send the session a new message to continue; nothing from the stopped turn is discarded.",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusExhausted(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsS3AccessDeniedErrorObjectValidationWorks()
    {
        Error value = new BetaManagedAgentsS3AccessDeniedErrorObject()
        {
            Message = "S3 refused the execution role of the sandbox.",
            Path = "/mnt/claim",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusExhausted(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsS3NotFoundErrorObjectValidationWorks()
    {
        Error value = new BetaManagedAgentsS3NotFoundErrorObject()
        {
            Message = "message",
            Path = "path",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsS3MountErrorObjectValidationWorks()
    {
        Error value = new BetaManagedAgentsS3MountErrorObject()
        {
            Message = "message",
            Path = "path",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsS3CopyErrorObjectValidationWorks()
    {
        Error value = new BetaManagedAgentsS3CopyErrorObject()
        {
            Message = "message",
            Path = "path",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsMountPathConflictErrorObjectValidationWorks()
    {
        Error value = new BetaManagedAgentsMountPathConflictErrorObject()
        {
            Message = "message",
            Path = "path",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsWorkingDirectoryErrorObjectValidationWorks()
    {
        Error value = new BetaManagedAgentsWorkingDirectoryErrorObject()
        {
            Message = "message",
            Path = "path",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsUnknownSerializationRoundtripWorks()
    {
        Error value = new Events::BetaManagedAgentsUnknownError()
        {
            Message = "message",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsModelOverloadedSerializationRoundtripWorks()
    {
        Error value = new Events::BetaManagedAgentsModelOverloadedError()
        {
            Message = "message",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsModelRateLimitedSerializationRoundtripWorks()
    {
        Error value = new Events::BetaManagedAgentsModelRateLimitedError()
        {
            Message = "message",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsModelRequestFailedSerializationRoundtripWorks()
    {
        Error value = new Events::BetaManagedAgentsModelRequestFailedError()
        {
            Message = "message",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsMcpConnectionFailedSerializationRoundtripWorks()
    {
        Error value = new Events::BetaManagedAgentsMcpConnectionFailedError()
        {
            McpServerName = "mcp_server_name",
            Message = "message",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsMcpAuthenticationFailedSerializationRoundtripWorks()
    {
        Error value = new Events::BetaManagedAgentsMcpAuthenticationFailedError()
        {
            McpServerName = "mcp_server_name",
            Message = "message",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsToolUseLimitReachedSerializationRoundtripWorks()
    {
        Error value = new Events::BetaManagedAgentsToolUseLimitReachedError()
        {
            Message =
                "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusExhausted(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsCompactionLimitReachedSerializationRoundtripWorks()
    {
        Error value = new Events::BetaManagedAgentsCompactionLimitReachedError()
        {
            Message =
                "This turn stopped because the context was compacted the maximum number of times in a row without the model producing a message or a tool call. Nothing failed. This can happen when content sent with every request, such as a large system prompt, leaves too little room for the conversation. Send the session a new message to continue; nothing from the stopped turn is discarded.",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusExhausted(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsS3AccessDeniedErrorObjectSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsS3AccessDeniedErrorObject()
        {
            Message = "S3 refused the execution role of the sandbox.",
            Path = "/mnt/claim",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusExhausted(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsS3NotFoundErrorObjectSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsS3NotFoundErrorObject()
        {
            Message = "message",
            Path = "path",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsS3MountErrorObjectSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsS3MountErrorObject()
        {
            Message = "message",
            Path = "path",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsS3CopyErrorObjectSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsS3CopyErrorObject()
        {
            Message = "message",
            Path = "path",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsMountPathConflictErrorObjectSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsMountPathConflictErrorObject()
        {
            Message = "message",
            Path = "path",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsWorkingDirectoryErrorObjectSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsWorkingDirectoryErrorObject()
        {
            Message = "message",
            Path = "path",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsUnknownTypeWorks()
    {
        Error value = new Events::BetaManagedAgentsUnknownError()
        {
            Message = "message",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.UnknownError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsModelOverloadedTypeWorks()
    {
        Error value = new Events::BetaManagedAgentsModelOverloadedError()
        {
            Message = "message",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.ModelOverloadedError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsModelRateLimitedTypeWorks()
    {
        Error value = new Events::BetaManagedAgentsModelRateLimitedError()
        {
            Message = "message",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.ModelRateLimitedError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsModelRequestFailedTypeWorks()
    {
        Error value = new Events::BetaManagedAgentsModelRequestFailedError()
        {
            Message = "message",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.ModelRequestFailedError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsMcpConnectionFailedTypeWorks()
    {
        Error value = new Events::BetaManagedAgentsMcpConnectionFailedError()
        {
            McpServerName = "mcp_server_name",
            Message = "message",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.McpConnectionFailedError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsMcpAuthenticationFailedTypeWorks()
    {
        Error value = new Events::BetaManagedAgentsMcpAuthenticationFailedError()
        {
            McpServerName = "mcp_server_name",
            Message = "message",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.McpAuthenticationFailedError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsToolUseLimitReachedTypeWorks()
    {
        Error value = new Events::BetaManagedAgentsToolUseLimitReachedError()
        {
            Message =
                "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusExhausted(),
        };
        Assert.Equal(ErrorType.ToolUseLimitReachedError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsCompactionLimitReachedTypeWorks()
    {
        Error value = new Events::BetaManagedAgentsCompactionLimitReachedError()
        {
            Message =
                "This turn stopped because the context was compacted the maximum number of times in a row without the model producing a message or a tool call. Nothing failed. This can happen when content sent with every request, such as a large system prompt, leaves too little room for the conversation. Send the session a new message to continue; nothing from the stopped turn is discarded.",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusExhausted(),
        };
        Assert.Equal(ErrorType.CompactionLimitReachedError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsS3AccessDeniedErrorObjectTypeWorks()
    {
        Error value = new BetaManagedAgentsS3AccessDeniedErrorObject()
        {
            Message = "S3 refused the execution role of the sandbox.",
            Path = "/mnt/claim",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusExhausted(),
        };
        Assert.Equal(ErrorType.S3AccessDeniedError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsS3NotFoundErrorObjectTypeWorks()
    {
        Error value = new BetaManagedAgentsS3NotFoundErrorObject()
        {
            Message = "message",
            Path = "path",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.S3NotFoundError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsS3MountErrorObjectTypeWorks()
    {
        Error value = new BetaManagedAgentsS3MountErrorObject()
        {
            Message = "message",
            Path = "path",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.S3MountError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsS3CopyErrorObjectTypeWorks()
    {
        Error value = new BetaManagedAgentsS3CopyErrorObject()
        {
            Message = "message",
            Path = "path",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.S3CopyError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsMountPathConflictErrorObjectTypeWorks()
    {
        Error value = new BetaManagedAgentsMountPathConflictErrorObject()
        {
            Message = "message",
            Path = "path",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.MountPathConflictError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsWorkingDirectoryErrorObjectTypeWorks()
    {
        Error value = new BetaManagedAgentsWorkingDirectoryErrorObject()
        {
            Message = "message",
            Path = "path",
            RetryStatus = new Events::BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.WorkingDirectoryError, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        Error value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "message": "message",
                  "type": "unknown_error",
                  "mcp_server_name": "mcp_server_name",
                  "path": "/mnt/claim"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        string expectedMessage = "message";
        ApiEnum<string, ErrorType> expectedType = ErrorType.UnknownError;
        string expectedMcpServerName = "mcp_server_name";
        string expectedPath = "/mnt/claim";

        Assert.Equal(expectedMessage, value.Message);
        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedMcpServerName, value.McpServerName);
        Assert.Equal(expectedPath, value.Path);

        Error emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Message);
        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.McpServerName);
        Assert.Null(emptyValue.Path);

        Error mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "message": [
                    "invalid"
                  ],
                  "mcp_server_name": [
                    "invalid"
                  ],
                  "path": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Throws<AnthropicInvalidDataException>(() => mismatchedValue.Message);
        Assert.Null(mismatchedValue.McpServerName);
        Assert.Null(mismatchedValue.Path);
    }
}

public class ErrorTypeTest : TestBase
{
    [Theory]
    [InlineData(ErrorType.UnknownError)]
    [InlineData(ErrorType.ModelOverloadedError)]
    [InlineData(ErrorType.ModelRateLimitedError)]
    [InlineData(ErrorType.ModelRequestFailedError)]
    [InlineData(ErrorType.McpConnectionFailedError)]
    [InlineData(ErrorType.McpAuthenticationFailedError)]
    [InlineData(ErrorType.ToolUseLimitReachedError)]
    [InlineData(ErrorType.CompactionLimitReachedError)]
    [InlineData(ErrorType.S3AccessDeniedError)]
    [InlineData(ErrorType.S3NotFoundError)]
    [InlineData(ErrorType.S3MountError)]
    [InlineData(ErrorType.S3CopyError)]
    [InlineData(ErrorType.MountPathConflictError)]
    [InlineData(ErrorType.WorkingDirectoryError)]
    public void Validation_Works(ErrorType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ErrorType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ErrorType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ErrorType.UnknownError, 220001853, "unknown_error")]
    [InlineData(ErrorType.ModelOverloadedError, 1642884437, "model_overloaded_error")]
    [InlineData(ErrorType.ModelRateLimitedError, 1962427431, "model_rate_limited_error")]
    [InlineData(ErrorType.ModelRequestFailedError, 1771096463, "model_request_failed_error")]
    [InlineData(ErrorType.McpConnectionFailedError, 677835431, "mcp_connection_failed_error")]
    [InlineData(
        ErrorType.McpAuthenticationFailedError,
        1271090377,
        "mcp_authentication_failed_error"
    )]
    [InlineData(ErrorType.ToolUseLimitReachedError, 996335092, "tool_use_limit_reached_error")]
    [InlineData(
        ErrorType.CompactionLimitReachedError,
        2123117002,
        "compaction_limit_reached_error"
    )]
    [InlineData(ErrorType.S3AccessDeniedError, 1872264744, "s3_access_denied_error")]
    [InlineData(ErrorType.S3NotFoundError, 178312615, "s3_not_found_error")]
    [InlineData(ErrorType.S3MountError, 653265374, "s3_mount_error")]
    [InlineData(ErrorType.S3CopyError, 59752058, "s3_copy_error")]
    [InlineData(ErrorType.MountPathConflictError, 1762586285, "mount_path_conflict_error")]
    [InlineData(ErrorType.WorkingDirectoryError, 1588718226, "working_directory_error")]
    public void EnumMemberSerializationRoundtrip_Works(
        ErrorType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ErrorType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ErrorType>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, ErrorType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ErrorType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
