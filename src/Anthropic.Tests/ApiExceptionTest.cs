using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic;
using Anthropic.Core;
using Anthropic.Exceptions;
using Moq;
using Moq.Protected;

namespace Anthropic.Tests;

public class ApiExceptionTest : TestBase
{
    record class BlankParams : ParamsBase
    {
        internal override void AddHeadersToRequest(
            HttpRequestMessage _request,
            ClientOptions _options
        )
        {
            // do nothing
        }

        public override Uri Url(ClientOptions _options)
        {
            return new Uri("http://localhost/something?query=value");
        }
    }

    [Theory]
    [InlineData("length limit exceeded", "413 length limit exceeded (path: /something)")]
    [InlineData("", "413 status code (no body) (path: /something)")]
    public async Task NonJsonErrorBody_Works(string body, string expectedMessage)
    {
        var response = new HttpResponseMessage()
        {
            StatusCode = HttpStatusCode.RequestEntityTooLarge,
            Content = new StringContent(body, null, "text/plain"),
        };

        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(
                (HttpRequestMessage request, CancellationToken _) =>
                {
                    response.RequestMessage = request;
                    return response;
                }
            );

        var httpClient = new HttpClient(handlerMock.Object);

        AnthropicClient client = new() { HttpClient = httpClient };

        var exception = await Assert.ThrowsAnyAsync<AnthropicApiException>(() =>
            client.WithRawResponse.Execute(
                new HttpRequest<BlankParams> { Method = HttpMethod.Get, Params = new() },
                TestContext.Current.CancellationToken
            )
        );

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, exception.StatusCode);
        Assert.Equal(body, exception.ResponseBody);
        Assert.Equal(expectedMessage, exception.Message);
        Assert.Null(exception.RequestID);
        Assert.Null(exception.WorkspaceID);
    }

    [Fact]
    public async Task ResponseHeaders_Work()
    {
        var response = new HttpResponseMessage()
        {
            StatusCode = HttpStatusCode.BadRequest,
            Content = new StringContent(""),
        };
        response.Headers.Add("request-id", "request_id");
        response.Headers.Add("anthropic-workspace-id", "workspace_id");

        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(
                (HttpRequestMessage request, CancellationToken _) =>
                {
                    response.RequestMessage = request;
                    return response;
                }
            );

        var httpClient = new HttpClient(handlerMock.Object);

        AnthropicClient client = new() { HttpClient = httpClient };

        var exception = await Assert.ThrowsAnyAsync<AnthropicApiException>(() =>
            client.WithRawResponse.Execute(
                new HttpRequest<BlankParams> { Method = HttpMethod.Get, Params = new() },
                TestContext.Current.CancellationToken
            )
        );

        Assert.Equal("request_id", exception.RequestID);
        Assert.Equal("workspace_id", exception.WorkspaceID);
    }

    public static TheoryData<string, string?, string> Messages
    {
        get
        {
            return new()
            {
                // message
                {
                    "{\"error\":{\"message\":\"Something went wrong.\",\"details\":{\"error_code\":\"example_error_code_in_body\",\"retry_after\":3},\"type\":\"example_type_in_body\"},\"request_id\":\"example_request_id_in_body\"}",
                    "example_request_id_in_header",
                    "400 Something went wrong. (error_code: example_error_code_in_body, request_id: example_request_id_in_header, path: /something, type: example_type_in_body)\n\n{\n  \"error_code\": \"example_error_code_in_body\",\n  \"retry_after\": 3\n}"
                },
                // message alone
                {
                    "{\"error\":{\"message\":\"Something went wrong.\"}}",
                    null,
                    "400 Something went wrong. (path: /something)"
                },
                // message with values only in the body
                {
                    "{\"error\":{\"message\":\"Something went wrong.\",\"details\":{\"error_code\":\"example_error_code_in_body\"},\"type\":\"example_type_in_body\"},\"request_id\":\"example_request_id_in_body\"}",
                    null,
                    "400 Something went wrong. (error_code: example_error_code_in_body, request_id: example_request_id_in_body, path: /something, type: example_type_in_body)"
                },
                // message with values only in headers
                {
                    "{\"error\":{\"message\":\"Something went wrong.\"}}",
                    "example_request_id_in_header",
                    "400 Something went wrong. (request_id: example_request_id_in_header, path: /something)"
                },
                // message with values that are numbers
                {
                    "{\"error\":{\"message\":\"Something went wrong.\",\"details\":{\"error_code\":5},\"type\":5},\"request_id\":5}",
                    null,
                    "400 Something went wrong. (path: /something)"
                },
                // message with empty values
                {
                    "{\"error\":{\"message\":\"Something went wrong.\",\"details\":{\"error_code\":\"\"},\"type\":\"\"},\"request_id\":\"\"}",
                    null,
                    "400 Something went wrong. (path: /something)"
                },
                // message that is a number
                {
                    "{\"error\":{\"message\":5,\"details\":{\"error_code\":\"example_error_code_in_body\",\"retry_after\":3},\"type\":\"example_type_in_body\"},\"request_id\":\"example_request_id_in_body\"}",
                    "example_request_id_in_header",
                    "400 {\"error\":{\"message\":5,\"details\":{\"error_code\":\"example_error_code_in_body\",\"retry_after\":3},\"type\":\"example_type_in_body\"},\"request_id\":\"example_request_id_in_body\"} (error_code: example_error_code_in_body, request_id: example_request_id_in_header, path: /something, type: example_type_in_body)"
                },
                // empty message
                {
                    "{\"error\":{\"message\":\"\",\"details\":{\"error_code\":\"example_error_code_in_body\"},\"type\":\"example_type_in_body\"},\"request_id\":\"example_request_id_in_body\"}",
                    "example_request_id_in_header",
                    "400 {\"error\":{\"message\":\"\",\"details\":{\"error_code\":\"example_error_code_in_body\"},\"type\":\"example_type_in_body\"},\"request_id\":\"example_request_id_in_body\"} (error_code: example_error_code_in_body, request_id: example_request_id_in_header, path: /something, type: example_type_in_body)"
                },
                // details with the code last
                {
                    "{\"error\":{\"message\":\"Something went wrong.\",\"details\":{\"retry_after\":3,\"error_code\":\"example_error_code_in_body\"},\"type\":\"example_type_in_body\"},\"request_id\":\"example_request_id_in_body\"}",
                    null,
                    "400 Something went wrong. (error_code: example_error_code_in_body, request_id: example_request_id_in_body, path: /something, type: example_type_in_body)\n\n{\n  \"retry_after\": 3,\n  \"error_code\": \"example_error_code_in_body\"\n}"
                },
                // details with nested values
                {
                    "{\"error\":{\"message\":\"Something went wrong.\",\"details\":{\"error_code\":\"example_error_code_in_body\",\"docs\":\"https://example.com/docs?a=1&b=2\",\"limits\":[{\"max\":3,\"strict\":true},null]},\"type\":\"example_type_in_body\"},\"request_id\":\"example_request_id_in_body\"}",
                    null,
                    "400 Something went wrong. (error_code: example_error_code_in_body, request_id: example_request_id_in_body, path: /something, type: example_type_in_body)\n\n{\n  \"error_code\": \"example_error_code_in_body\",\n  \"docs\": \"https://example.com/docs?a=1&b=2\",\n  \"limits\": [\n    {\n      \"max\": 3,\n      \"strict\": true\n    },\n    null\n  ]\n}"
                },
                // details without the code
                {
                    "{\"error\":{\"message\":\"Something went wrong.\",\"details\":{\"retry_after\":3}}}",
                    null,
                    "400 Something went wrong. (path: /something)\n\n{\n  \"retry_after\": 3\n}"
                },
                // empty details
                {
                    "{\"error\":{\"message\":\"Something went wrong.\",\"details\":{}}}",
                    null,
                    "400 Something went wrong. (path: /something)"
                },
                // details that are null
                {
                    "{\"error\":{\"message\":\"Something went wrong.\",\"details\":null}}",
                    null,
                    "400 Something went wrong. (path: /something)"
                },
                // details that are a string
                {
                    "{\"error\":{\"message\":\"Something went wrong.\",\"details\":\"oops\"}}",
                    null,
                    "400 Something went wrong. (path: /something)\n\n\"oops\""
                },
                // details that are an array
                {
                    "{\"error\":{\"message\":\"Something went wrong.\",\"details\":[{\"@type\":\"type.googleapis.com/google.rpc.ErrorInfo\",\"reason\":\"IAM_PERMISSION_DENIED\"}]}}",
                    null,
                    "400 Something went wrong. (path: /something)\n\n[\n  {\n    \"@type\": \"type.googleapis.com/google.rpc.ErrorInfo\",\n    \"reason\": \"IAM_PERMISSION_DENIED\"\n  }\n]"
                },
                // array of errors
                {
                    "[{\"error\":{\"message\":\"Something went wrong.\"}}]",
                    "example_request_id_in_header",
                    "400 [{\"error\":{\"message\":\"Something went wrong.\"}}] (request_id: example_request_id_in_header, path: /something)"
                },
                // top-level message
                {
                    "{\"message\":\"Something went wrong.\"}",
                    "example_request_id_in_header",
                    "400 {\"message\":\"Something went wrong.\"} (request_id: example_request_id_in_header, path: /something)"
                },
                // capitalized Message
                {
                    "{\"Message\":\"Something went wrong.\"}",
                    "example_request_id_in_header",
                    "400 {\"Message\":\"Something went wrong.\"} (request_id: example_request_id_in_header, path: /something)"
                },
                // plain text
                {
                    "Something went wrong.",
                    "example_request_id_in_header",
                    "400 Something went wrong. (request_id: example_request_id_in_header, path: /something)"
                },
                // JSON null
                {
                    "null",
                    "example_request_id_in_header",
                    "400 null (request_id: example_request_id_in_header, path: /something)"
                },
                // empty body
                {
                    "",
                    "example_request_id_in_header",
                    "400 status code (no body) (request_id: example_request_id_in_header, path: /something)"
                },
            };
        }
    }

    [Theory]
    [MemberData(nameof(Messages))]
    public async Task Message_Works(string body, string? requestID, string expectedMessage)
    {
        var response = new HttpResponseMessage()
        {
            StatusCode = HttpStatusCode.BadRequest,
            Content = new StringContent(body),
        };
        if (requestID != null)
        {
            response.Headers.Add("request-id", requestID);
        }

        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(
                (HttpRequestMessage request, CancellationToken _) =>
                {
                    response.RequestMessage = request;
                    return response;
                }
            );

        var httpClient = new HttpClient(handlerMock.Object);

        AnthropicClient client = new() { HttpClient = httpClient };

        var exception = await Assert.ThrowsAnyAsync<AnthropicApiException>(() =>
            client.WithRawResponse.Execute(
                new HttpRequest<BlankParams> { Method = HttpMethod.Get, Params = new() },
                TestContext.Current.CancellationToken
            )
        );

        Assert.Equal(expectedMessage, exception.Message);
    }

    [Fact]
    public void Message_WithoutRequest_HasNoPath()
    {
        var exception = AnthropicExceptionFactory.CreateApiException(
            HttpStatusCode.BadRequest,
            "{\"error\":{\"message\":\"Something went wrong.\"}}"
        );

        Assert.Equal("400 Something went wrong.", exception.Message);
    }
}
