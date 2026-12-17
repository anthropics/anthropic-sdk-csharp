using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Sessions.Events;

public class BetaManagedAgentsSessionErrorEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsSessionErrorEvent
        {
            ID = "id",
            Error = new BetaManagedAgentsToolUseLimitReachedError()
            {
                Message =
                    "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
                RetryStatus = new BetaManagedAgentsRetryStatusExhausted(),
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedID = "id";
        Error expectedError = new BetaManagedAgentsToolUseLimitReachedError()
        {
            Message =
                "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
            RetryStatus = new BetaManagedAgentsRetryStatusExhausted(),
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
        var model = new BetaManagedAgentsSessionErrorEvent
        {
            ID = "id",
            Error = new BetaManagedAgentsToolUseLimitReachedError()
            {
                Message =
                    "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
                RetryStatus = new BetaManagedAgentsRetryStatusExhausted(),
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsSessionErrorEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsSessionErrorEvent
        {
            ID = "id",
            Error = new BetaManagedAgentsToolUseLimitReachedError()
            {
                Message =
                    "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
                RetryStatus = new BetaManagedAgentsRetryStatusExhausted(),
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsSessionErrorEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        Error expectedError = new BetaManagedAgentsToolUseLimitReachedError()
        {
            Message =
                "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
            RetryStatus = new BetaManagedAgentsRetryStatusExhausted(),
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
        var model = new BetaManagedAgentsSessionErrorEvent
        {
            ID = "id",
            Error = new BetaManagedAgentsToolUseLimitReachedError()
            {
                Message =
                    "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
                RetryStatus = new BetaManagedAgentsRetryStatusExhausted(),
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsSessionErrorEvent
        {
            ID = "id",
            Error = new BetaManagedAgentsToolUseLimitReachedError()
            {
                Message =
                    "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
                RetryStatus = new BetaManagedAgentsRetryStatusExhausted(),
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        BetaManagedAgentsSessionErrorEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ErrorTest : TestBase
{
    [Fact]
    public void BetaManagedAgentsUnknownValidationWorks()
    {
        Error value = new BetaManagedAgentsUnknownError()
        {
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsModelOverloadedValidationWorks()
    {
        Error value = new BetaManagedAgentsModelOverloadedError()
        {
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsModelRateLimitedValidationWorks()
    {
        Error value = new BetaManagedAgentsModelRateLimitedError()
        {
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsModelRequestFailedValidationWorks()
    {
        Error value = new BetaManagedAgentsModelRequestFailedError()
        {
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsMcpConnectionFailedValidationWorks()
    {
        Error value = new BetaManagedAgentsMcpConnectionFailedError()
        {
            McpServerName = "mcp_server_name",
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsMcpAuthenticationFailedValidationWorks()
    {
        Error value = new BetaManagedAgentsMcpAuthenticationFailedError()
        {
            McpServerName = "mcp_server_name",
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsBillingValidationWorks()
    {
        Error value = new BetaManagedAgentsBillingError()
        {
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsCredentialHostUnreachableValidationWorks()
    {
        Error value = new BetaManagedAgentsCredentialHostUnreachableError()
        {
            CredentialID = "credential_id",
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
            VaultID = "vault_id",
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsToolUseLimitReachedValidationWorks()
    {
        Error value = new BetaManagedAgentsToolUseLimitReachedError()
        {
            Message =
                "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
            RetryStatus = new BetaManagedAgentsRetryStatusExhausted(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsCompactionLimitReachedValidationWorks()
    {
        Error value = new BetaManagedAgentsCompactionLimitReachedError()
        {
            Message =
                "This turn stopped because the context was compacted the maximum number of times in a row without the model producing a message or a tool call. Nothing failed. This can happen when content sent with every request, such as a large system prompt, leaves too little room for the conversation. Send the session a new message to continue; nothing from the stopped turn is discarded.",
            RetryStatus = new BetaManagedAgentsRetryStatusExhausted(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsRepositoryAuthenticationValidationWorks()
    {
        Error value = new BetaManagedAgentsRepositoryAuthenticationError()
        {
            Message =
                "The repository host rejected the credentials for the repository, or required credentials and received none.",
            RepositoryUrl = "https://github.com/example-org/example-repo",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsRepositoryForbiddenValidationWorks()
    {
        Error value = new BetaManagedAgentsRepositoryForbiddenError()
        {
            Message = "The repository host refused access to the repository.",
            RepositoryUrl = "https://github.com/example-org/example-repo",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsRepositoryNotFoundValidationWorks()
    {
        Error value = new BetaManagedAgentsRepositoryNotFoundError()
        {
            Message = "The repository host reported the repository as not found.",
            RepositoryUrl = "https://github.com/example-org/example-repo",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsRepositoryCheckoutValidationWorks()
    {
        Error value = new BetaManagedAgentsRepositoryCheckoutError()
        {
            Message = "The requested branch or commit does not exist in the repository.",
            RepositoryUrl = "https://github.com/example-org/example-repo",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsRepositoryCloneValidationWorks()
    {
        Error value = new BetaManagedAgentsRepositoryCloneError()
        {
            Message = "The repository could not be cloned.",
            RepositoryUrl = "https://github.com/example-org/example-repo",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsMediaDownloadFailedValidationWorks()
    {
        Error value = new BetaManagedAgentsMediaDownloadFailedError()
        {
            ContentIndex = 1,
            EventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU",
            Message =
                "The agent went on without an image or document that could not be downloaded.",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsMediaProcessingFailedValidationWorks()
    {
        Error value = new BetaManagedAgentsMediaProcessingFailedError()
        {
            ContentIndex = 1,
            EventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU",
            Message = "The agent went on without an image or document that could not be read.",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsImageDimensionsTooLargeValidationWorks()
    {
        Error value = new BetaManagedAgentsImageDimensionsTooLargeError()
        {
            ContentIndex = 1,
            EventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU",
            Message =
                "The agent went on without an image that is over the limit on its width or height.",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsFileNotFoundValidationWorks()
    {
        Error value = new BetaManagedAgentsFileNotFoundError()
        {
            ContentIndex = 1,
            EventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU",
            Message =
                "The agent went on without an image or document whose File no longer exists or cannot be accessed.",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsMediaRejectedValidationWorks()
    {
        Error value = new BetaManagedAgentsMediaRejectedError()
        {
            ContentIndex = 1,
            EventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU",
            Message =
                "The agent went on without an image or document after a model request was rejected. The image or document may be fine.",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsMcpSkillsSkippedValidationWorks()
    {
        Error value = new BetaManagedAgentsMcpSkillsSkippedError()
        {
            McpServerName = "mcp_server_name",
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsUnknownSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsUnknownError()
        {
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsModelOverloadedSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsModelOverloadedError()
        {
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsModelRateLimitedSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsModelRateLimitedError()
        {
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsModelRequestFailedSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsModelRequestFailedError()
        {
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsMcpConnectionFailedSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsMcpConnectionFailedError()
        {
            McpServerName = "mcp_server_name",
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsMcpAuthenticationFailedSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsMcpAuthenticationFailedError()
        {
            McpServerName = "mcp_server_name",
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsBillingSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsBillingError()
        {
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsCredentialHostUnreachableSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsCredentialHostUnreachableError()
        {
            CredentialID = "credential_id",
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
            VaultID = "vault_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsToolUseLimitReachedSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsToolUseLimitReachedError()
        {
            Message =
                "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
            RetryStatus = new BetaManagedAgentsRetryStatusExhausted(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsCompactionLimitReachedSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsCompactionLimitReachedError()
        {
            Message =
                "This turn stopped because the context was compacted the maximum number of times in a row without the model producing a message or a tool call. Nothing failed. This can happen when content sent with every request, such as a large system prompt, leaves too little room for the conversation. Send the session a new message to continue; nothing from the stopped turn is discarded.",
            RetryStatus = new BetaManagedAgentsRetryStatusExhausted(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsRepositoryAuthenticationSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsRepositoryAuthenticationError()
        {
            Message =
                "The repository host rejected the credentials for the repository, or required credentials and received none.",
            RepositoryUrl = "https://github.com/example-org/example-repo",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsRepositoryForbiddenSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsRepositoryForbiddenError()
        {
            Message = "The repository host refused access to the repository.",
            RepositoryUrl = "https://github.com/example-org/example-repo",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsRepositoryNotFoundSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsRepositoryNotFoundError()
        {
            Message = "The repository host reported the repository as not found.",
            RepositoryUrl = "https://github.com/example-org/example-repo",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsRepositoryCheckoutSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsRepositoryCheckoutError()
        {
            Message = "The requested branch or commit does not exist in the repository.",
            RepositoryUrl = "https://github.com/example-org/example-repo",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsRepositoryCloneSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsRepositoryCloneError()
        {
            Message = "The repository could not be cloned.",
            RepositoryUrl = "https://github.com/example-org/example-repo",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsMediaDownloadFailedSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsMediaDownloadFailedError()
        {
            ContentIndex = 1,
            EventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU",
            Message =
                "The agent went on without an image or document that could not be downloaded.",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsMediaProcessingFailedSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsMediaProcessingFailedError()
        {
            ContentIndex = 1,
            EventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU",
            Message = "The agent went on without an image or document that could not be read.",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsImageDimensionsTooLargeSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsImageDimensionsTooLargeError()
        {
            ContentIndex = 1,
            EventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU",
            Message =
                "The agent went on without an image that is over the limit on its width or height.",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsFileNotFoundSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsFileNotFoundError()
        {
            ContentIndex = 1,
            EventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU",
            Message =
                "The agent went on without an image or document whose File no longer exists or cannot be accessed.",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsMediaRejectedSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsMediaRejectedError()
        {
            ContentIndex = 1,
            EventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU",
            Message =
                "The agent went on without an image or document after a model request was rejected. The image or document may be fine.",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsMcpSkillsSkippedSerializationRoundtripWorks()
    {
        Error value = new BetaManagedAgentsMcpSkillsSkippedError()
        {
            McpServerName = "mcp_server_name",
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsUnknownTypeWorks()
    {
        Error value = new BetaManagedAgentsUnknownError()
        {
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.UnknownError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsModelOverloadedTypeWorks()
    {
        Error value = new BetaManagedAgentsModelOverloadedError()
        {
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.ModelOverloadedError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsModelRateLimitedTypeWorks()
    {
        Error value = new BetaManagedAgentsModelRateLimitedError()
        {
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.ModelRateLimitedError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsModelRequestFailedTypeWorks()
    {
        Error value = new BetaManagedAgentsModelRequestFailedError()
        {
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.ModelRequestFailedError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsMcpConnectionFailedTypeWorks()
    {
        Error value = new BetaManagedAgentsMcpConnectionFailedError()
        {
            McpServerName = "mcp_server_name",
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.McpConnectionFailedError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsMcpAuthenticationFailedTypeWorks()
    {
        Error value = new BetaManagedAgentsMcpAuthenticationFailedError()
        {
            McpServerName = "mcp_server_name",
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.McpAuthenticationFailedError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsBillingTypeWorks()
    {
        Error value = new BetaManagedAgentsBillingError()
        {
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.BillingError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsCredentialHostUnreachableTypeWorks()
    {
        Error value = new BetaManagedAgentsCredentialHostUnreachableError()
        {
            CredentialID = "credential_id",
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
            VaultID = "vault_id",
        };
        Assert.Equal(ErrorType.CredentialHostUnreachableError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsToolUseLimitReachedTypeWorks()
    {
        Error value = new BetaManagedAgentsToolUseLimitReachedError()
        {
            Message =
                "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
            RetryStatus = new BetaManagedAgentsRetryStatusExhausted(),
        };
        Assert.Equal(ErrorType.ToolUseLimitReachedError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsCompactionLimitReachedTypeWorks()
    {
        Error value = new BetaManagedAgentsCompactionLimitReachedError()
        {
            Message =
                "This turn stopped because the context was compacted the maximum number of times in a row without the model producing a message or a tool call. Nothing failed. This can happen when content sent with every request, such as a large system prompt, leaves too little room for the conversation. Send the session a new message to continue; nothing from the stopped turn is discarded.",
            RetryStatus = new BetaManagedAgentsRetryStatusExhausted(),
        };
        Assert.Equal(ErrorType.CompactionLimitReachedError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsRepositoryAuthenticationTypeWorks()
    {
        Error value = new BetaManagedAgentsRepositoryAuthenticationError()
        {
            Message =
                "The repository host rejected the credentials for the repository, or required credentials and received none.",
            RepositoryUrl = "https://github.com/example-org/example-repo",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.RepositoryAuthenticationError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsRepositoryForbiddenTypeWorks()
    {
        Error value = new BetaManagedAgentsRepositoryForbiddenError()
        {
            Message = "The repository host refused access to the repository.",
            RepositoryUrl = "https://github.com/example-org/example-repo",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.RepositoryForbiddenError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsRepositoryNotFoundTypeWorks()
    {
        Error value = new BetaManagedAgentsRepositoryNotFoundError()
        {
            Message = "The repository host reported the repository as not found.",
            RepositoryUrl = "https://github.com/example-org/example-repo",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.RepositoryNotFoundError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsRepositoryCheckoutTypeWorks()
    {
        Error value = new BetaManagedAgentsRepositoryCheckoutError()
        {
            Message = "The requested branch or commit does not exist in the repository.",
            RepositoryUrl = "https://github.com/example-org/example-repo",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.RepositoryCheckoutError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsRepositoryCloneTypeWorks()
    {
        Error value = new BetaManagedAgentsRepositoryCloneError()
        {
            Message = "The repository could not be cloned.",
            RepositoryUrl = "https://github.com/example-org/example-repo",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.RepositoryCloneError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsMediaDownloadFailedTypeWorks()
    {
        Error value = new BetaManagedAgentsMediaDownloadFailedError()
        {
            ContentIndex = 1,
            EventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU",
            Message =
                "The agent went on without an image or document that could not be downloaded.",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.MediaDownloadFailedError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsMediaProcessingFailedTypeWorks()
    {
        Error value = new BetaManagedAgentsMediaProcessingFailedError()
        {
            ContentIndex = 1,
            EventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU",
            Message = "The agent went on without an image or document that could not be read.",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.MediaProcessingFailedError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsImageDimensionsTooLargeTypeWorks()
    {
        Error value = new BetaManagedAgentsImageDimensionsTooLargeError()
        {
            ContentIndex = 1,
            EventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU",
            Message =
                "The agent went on without an image that is over the limit on its width or height.",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.ImageDimensionsTooLargeError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsFileNotFoundTypeWorks()
    {
        Error value = new BetaManagedAgentsFileNotFoundError()
        {
            ContentIndex = 1,
            EventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU",
            Message =
                "The agent went on without an image or document whose File no longer exists or cannot be accessed.",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.FileNotFoundError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsMediaRejectedTypeWorks()
    {
        Error value = new BetaManagedAgentsMediaRejectedError()
        {
            ContentIndex = 1,
            EventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU",
            Message =
                "The agent went on without an image or document after a model request was rejected. The image or document may be fine.",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.MediaRejectedError, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsMcpSkillsSkippedTypeWorks()
    {
        Error value = new BetaManagedAgentsMcpSkillsSkippedError()
        {
            McpServerName = "mcp_server_name",
            Message = "message",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };
        Assert.Equal(ErrorType.McpSkillsSkippedError, value.Type.Value());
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
                  "repository_url": "https://github.com/example-org/example-repo",
                  "content_index": 1,
                  "event_id": "sevt_011CZkZXy8kGbPEW7fRoP1vU"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        string expectedMessage = "message";
        ApiEnum<string, ErrorType> expectedType = ErrorType.UnknownError;
        string expectedMcpServerName = "mcp_server_name";
        string expectedRepositoryUrl = "https://github.com/example-org/example-repo";
        int expectedContentIndex = 1;
        string expectedEventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU";

        Assert.Equal(expectedMessage, value.Message);
        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedMcpServerName, value.McpServerName);
        Assert.Equal(expectedRepositoryUrl, value.RepositoryUrl);
        Assert.Equal(expectedContentIndex, value.ContentIndex);
        Assert.Equal(expectedEventID, value.EventID);

        Error emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Message);
        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.McpServerName);
        Assert.Null(emptyValue.RepositoryUrl);
        Assert.Null(emptyValue.ContentIndex);
        Assert.Null(emptyValue.EventID);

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
                  "repository_url": [
                    "invalid"
                  ],
                  "content_index": [
                    "invalid"
                  ],
                  "event_id": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Throws<AnthropicInvalidDataException>(() => mismatchedValue.Message);
        Assert.Null(mismatchedValue.McpServerName);
        Assert.Null(mismatchedValue.RepositoryUrl);
        Assert.Null(mismatchedValue.ContentIndex);
        Assert.Null(mismatchedValue.EventID);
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
    [InlineData(ErrorType.BillingError)]
    [InlineData(ErrorType.CredentialHostUnreachableError)]
    [InlineData(ErrorType.ToolUseLimitReachedError)]
    [InlineData(ErrorType.CompactionLimitReachedError)]
    [InlineData(ErrorType.RepositoryAuthenticationError)]
    [InlineData(ErrorType.RepositoryForbiddenError)]
    [InlineData(ErrorType.RepositoryNotFoundError)]
    [InlineData(ErrorType.RepositoryCheckoutError)]
    [InlineData(ErrorType.RepositoryCloneError)]
    [InlineData(ErrorType.MediaDownloadFailedError)]
    [InlineData(ErrorType.MediaProcessingFailedError)]
    [InlineData(ErrorType.ImageDimensionsTooLargeError)]
    [InlineData(ErrorType.FileNotFoundError)]
    [InlineData(ErrorType.MediaRejectedError)]
    [InlineData(ErrorType.McpSkillsSkippedError)]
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
    [InlineData(ErrorType.UnknownError, 0, "unknown_error")]
    [InlineData(ErrorType.ModelOverloadedError, 1, "model_overloaded_error")]
    [InlineData(ErrorType.ModelRateLimitedError, 2, "model_rate_limited_error")]
    [InlineData(ErrorType.ModelRequestFailedError, 3, "model_request_failed_error")]
    [InlineData(ErrorType.McpConnectionFailedError, 4, "mcp_connection_failed_error")]
    [InlineData(ErrorType.McpAuthenticationFailedError, 5, "mcp_authentication_failed_error")]
    [InlineData(ErrorType.BillingError, 6, "billing_error")]
    [InlineData(ErrorType.CredentialHostUnreachableError, 7, "credential_host_unreachable_error")]
    [InlineData(ErrorType.ToolUseLimitReachedError, 8, "tool_use_limit_reached_error")]
    [InlineData(ErrorType.CompactionLimitReachedError, 9, "compaction_limit_reached_error")]
    [InlineData(ErrorType.RepositoryAuthenticationError, 10, "repository_authentication_error")]
    [InlineData(ErrorType.RepositoryForbiddenError, 11, "repository_forbidden_error")]
    [InlineData(ErrorType.RepositoryNotFoundError, 12, "repository_not_found_error")]
    [InlineData(ErrorType.RepositoryCheckoutError, 13, "repository_checkout_error")]
    [InlineData(ErrorType.RepositoryCloneError, 14, "repository_clone_error")]
    [InlineData(ErrorType.MediaDownloadFailedError, 889799414, "media_download_failed_error")]
    [InlineData(ErrorType.MediaProcessingFailedError, 1448039711, "media_processing_failed_error")]
    [InlineData(
        ErrorType.ImageDimensionsTooLargeError,
        698863716,
        "image_dimensions_too_large_error"
    )]
    [InlineData(ErrorType.FileNotFoundError, 65662917, "file_not_found_error")]
    [InlineData(ErrorType.MediaRejectedError, 1615579847, "media_rejected_error")]
    [InlineData(ErrorType.McpSkillsSkippedError, 48956828, "mcp_skills_skipped_error")]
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
