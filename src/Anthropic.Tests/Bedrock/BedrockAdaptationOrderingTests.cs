using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Bedrock;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Messages;
using Moq;
using Moq.Protected;
using BetaMessages = Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Bedrock;

/// <summary>
/// Verifies that user handlers wrap the Bedrock adaptation: handlers observe
/// Anthropic-shaped requests, SSE responses and token counts, while the wire carries
/// the rewritten, signed Bedrock request and Bedrock's raw response.
/// </summary>
public class BedrockAdaptationOrderingTests
{
    private sealed class FakeBedrockCredentials : IAnthropicBedrockCredentials
    {
        public string Region => "us-east-1";

        public Task Apply(HttpRequestMessage requestMessage)
        {
            requestMessage.Headers.TryAddWithoutValidation(
                "Authorization",
                "AWS4-HMAC-SHA256 test-signature"
            );
            return Task.CompletedTask;
        }
    }

    private record class JsonBodyParams : ParamsBase
    {
        public string? VersionHeader { get; set; }

        internal override void AddHeadersToRequest(
            HttpRequestMessage request,
            ClientOptions _options
        )
        {
            // Skip the other default headers so ambient ANTHROPIC_* env vars can't interfere.
            if (VersionHeader is not null)
            {
                request.Headers.TryAddWithoutValidation("anthropic-version", VersionHeader);
            }
        }

        public override Uri Url(ClientOptions options) => new($"{options.BaseUrl}/v1/messages");

        internal override HttpContent? BodyContent() =>
            new StringContent(
                "{\"model\":\"claude-sonnet-4-5\",\"stream\":true,\"max_tokens\":1024}"
            );
    }

    [Theory]
    [InlineData("2000-01-01", null, "2000-01-01")]
    [InlineData("2000-01-01", "2000-01-02", "2000-01-02")]
    [InlineData(null, null, null)]
    public async Task UserHandlers_ObserveAnthropicShape_WireObservesBedrockShape(
        string? versionHeader,
        string? callerVersionHeader,
        string? expectedBodyVersion
    )
    {
        HttpRequestMessage? wireRequest = null;
        string? wireBody = null;
        string? wireContentType = null;
        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .Callback<HttpRequestMessage, CancellationToken>(
                (req, cancellationToken) =>
                {
                    // Clone what we assert on — the request is disposed after SendAsync.
                    wireBody = req.Content!.ReadAsStringAsync(
#if NET
                            cancellationToken
#endif
                        )
                        .GetAwaiter()
                        .GetResult();
                    wireContentType = req.Content.Headers.ContentType?.ToString();
                    var clone = new HttpRequestMessage(req.Method, req.RequestUri);
                    foreach (var header in req.Headers)
                    {
                        clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
                    }
                    wireRequest = clone;
                }
            )
            .ReturnsAsync(() =>
            {
                // A Bedrock streaming response: AWS EventStream framing on the wire.
                var response = new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new ByteArrayContent([]),
                };
                response.Content.Headers.ContentType = new("application/vnd.amazon.eventstream");
                response.Headers.TryAddWithoutValidation(
                    "x-amzn-bedrock-content-type",
                    "application/json"
                );
                return response;
            });

        Uri? observedUri = null;
        string? observedBody = null;
        var observedAuthorization = true;
        string? observedResponseContentType = null;

        var client = new AnthropicBedrockClient(new FakeBedrockCredentials())
        {
            HttpClient = new HttpClient(handlerMock.Object),
            ExtraHeaders = callerVersionHeader is null
                ? null
                : new Dictionary<string, string> { ["anthropic-version"] = callerVersionHeader },
            Handlers =
            [
                Handler.Create(
                    async (request, next, cancellationToken) =>
                    {
                        observedUri = request.RequestUri;
                        observedBody = await request.Content!.ReadAsStringAsync(
#if NET
                            cancellationToken
#endif
                        );
                        observedAuthorization = request.Headers.Contains("Authorization");
                        var response = await next(request, cancellationToken);
                        observedResponseContentType = response
                            .Content
                            .Headers
                            .ContentType
                            ?.MediaType;
                        return response;
                    }
                ),
            ],
        };

        var response = await client.WithRawResponse.Execute(
            new HttpRequest<JsonBodyParams>
            {
                Method = HttpMethod.Post,
                Params = new() { VersionHeader = versionHeader },
            },
            TestContext.Current.CancellationToken
        );

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        // The user handler observed the Anthropic-shaped request, before signing.
        Assert.NotNull(observedUri);
        Assert.Equal("/v1/messages", observedUri!.AbsolutePath);
        Assert.Contains("\"model\"", observedBody);
        Assert.Contains("\"stream\"", observedBody);
        Assert.False(observedAuthorization);

        // The wire carried the rewritten, signed Bedrock request.
        Assert.NotNull(wireRequest);
        Assert.Equal(
            "/model/claude-sonnet-4-5/invoke-with-response-stream",
            wireRequest!.RequestUri!.AbsolutePath
        );
        Assert.DoesNotContain("\"model\"", wireBody);
        Assert.DoesNotContain("\"stream\"", wireBody);
        Assert.Equal("application/json", wireContentType);
        var wireVersion = JsonNode.Parse(wireBody!)!["anthropic_version"];
        Assert.Equal(expectedBodyVersion, (string?)wireVersion);
        Assert.False(wireRequest.Headers.Contains("anthropic-version"));
        Assert.True(wireRequest.Headers.Contains("Authorization"));

        // The user handler observed the response already translated to SSE.
        Assert.Equal("text/event-stream", observedResponseContentType);
    }

    private const string CountableModel = "anthropic.claude-haiku-4-5-20251001-v1:0";

    private const string SigV4SecretKey = "test-secret-key";

    private const string ProfileHeader = "anthropic-user-profile-id";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>Answers each request with the next of <paramref name="responses"/>.</summary>
    private sealed class Gateway(params HttpResponseMessage[] responses) : HttpMessageHandler
    {
        private int _count;

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        ) => Task.FromResult(responses[_count++]);
    }

    private static HttpResponseMessage Response(
        string body,
        HttpStatusCode statusCode = HttpStatusCode.OK
    ) => new(statusCode) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    private static Gateway CountGateway() => new(Response("{\"inputTokens\":42}"));

    private static AnthropicBedrockClient CreateClient(
        HttpMessageHandler wire,
        IAnthropicBedrockCredentials? credentials = null
    ) => new(credentials ?? new FakeBedrockCredentials()) { HttpClient = new HttpClient(wire) };

    private static MessageCountTokensParams CountParams(
        string extraBody = "{}",
        string model = CountableModel
    ) =>
        new(
            rawHeaderData: new Dictionary<string, JsonElement>(),
            rawQueryData: new Dictionary<string, JsonElement>(),
            rawBodyData: JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(extraBody)!
        )
        {
            Messages = [new UserMessageParam { Content = "hello" }],
            Model = model,
        };

    /// <summary>
    /// Unwraps <c>{"input":{"invokeModel":{"body":"&lt;base64&gt;"}}}</c>, which must hold nothing else.
    /// </summary>
    private static JsonObject InvokeModelBody(WireRequest request)
    {
        var input = Assert.Single(request.JsonBody);
        Assert.Equal("input", input.Key);
        var invokeModel = Assert.Single(input.Value!.AsObject());
        Assert.Equal("invokeModel", invokeModel.Key);
        var body = Assert.Single(invokeModel.Value!.AsObject());
        Assert.Equal("body", body.Key);
        return JsonNode.Parse(Convert.FromBase64String(body.Value!.GetValue<string>()))!.AsObject();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task CountTokens_UserHandlersObserveAnthropicShape_WireObservesBedrockShape(
        bool beta
    )
    {
        Uri? observedUri = null;
        string? observedBody = null;
        string? observedVersion = null;
        string? observedResponseBody = null;
        long? observedResponseLength = null;
        string? wireContentType = null;
        var wire = new WireRecordingHandler(
            Handler.Create(
                (request, _, _) =>
                {
                    wireContentType = request.Content!.Headers.ContentType?.ToString();
                    return Task.FromResult(Response("{\"inputTokens\":42}"));
                }
            )
        );
        var client = new AnthropicBedrockClient(new FakeBedrockCredentials())
        {
            HttpClient = new HttpClient(wire),
            Handlers =
            [
                Handler.Create(
                    async (request, next, cancellationToken) =>
                    {
                        observedUri = request.RequestUri;
                        observedBody = await request.Content!.ReadAsStringAsync(
#if NET
                            cancellationToken
#endif
                        );
                        observedVersion = request.Headers.GetValues("anthropic-version").Single();
                        var response = await next(request, cancellationToken);
                        observedResponseBody = await response.Content.ReadAsStringAsync(
#if NET
                            cancellationToken
#endif
                        );
                        observedResponseLength = response.Content.Headers.ContentLength;
                        return response;
                    }
                ),
            ],
        };

        var inputTokens = beta
            ? (
                await client.Beta.Messages.CountTokens(
                    new()
                    {
                        Messages =
                        [
                            new BetaMessages::BetaUserMessageParam
                            {
                                Content = "h\u00e9llo \u4e16\u754c",
                            },
                        ],
                        Model = CountableModel,
                        System = "Be brief.",
                        Tools =
                        [
                            new BetaMessages::BetaTool
                            {
                                Name = "get_weather",
                                InputSchema = new(),
                            },
                        ],
                    },
                    Ct
                )
            ).InputTokens
            : (
                await client.Messages.CountTokens(
                    new()
                    {
                        Messages = [new UserMessageParam { Content = "h\u00e9llo \u4e16\u754c" }],
                        Model = CountableModel,
                        System = "Be brief.",
                        Tools = [new Tool { Name = "get_weather", InputSchema = new() }],
                    },
                    Ct
                )
            ).InputTokens;

        Assert.Equal(42, inputTokens);

        Assert.Equal("/v1/messages/count_tokens", observedUri!.AbsolutePath);
        Assert.Equal(CountableModel, (string?)JsonNode.Parse(observedBody!)!["model"]);
        Assert.Equal("{\"input_tokens\":42}", observedResponseBody);
        Assert.Equal(observedResponseBody!.Length, observedResponseLength);

        var request = Assert.Single(wire.Requests);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal(
            $"https://bedrock-runtime.us-east-1.amazonaws.com/model/{CountableModel}/count-tokens",
            request.Uri.AbsoluteUri
        );
        Assert.Equal("application/json", wireContentType);
        Assert.False(request.Headers.ContainsKey("anthropic-version"));
        Assert.Equal("AWS4-HMAC-SHA256 test-signature", request.Headers["Authorization"]);
        var expected = new JsonObject
        {
            ["messages"] = new JsonArray(
                new JsonObject { ["content"] = "h\u00e9llo \u4e16\u754c", ["role"] = "user" }
            ),
            ["system"] = "Be brief.",
            ["tools"] = new JsonArray(
                new JsonObject
                {
                    ["name"] = "get_weather",
                    ["input_schema"] = new JsonObject { ["type"] = "object" },
                }
            ),
            ["anthropic_version"] = observedVersion,
            ["max_tokens"] = 1024,
        };
        var actual = InvokeModelBody(request);
        Assert.True(JsonNode.DeepEquals(expected, actual), actual.ToJsonString());
    }

    [Fact]
    public async Task CountTokens_Betas_SentInTheInvokeModelBodyOnly()
    {
        var wire = new WireRecordingHandler(CountGateway());

        await CreateClient(wire)
            .Beta.Messages.CountTokens(
                new()
                {
                    Messages = [new BetaMessages::BetaUserMessageParam { Content = "hello" }],
                    Model = CountableModel,
                    Betas = ["beta-a", "beta-b"],
                },
                Ct
            );

        var request = Assert.Single(wire.Requests);
        Assert.Equal(
            ["beta-a", "beta-b"],
            InvokeModelBody(request)["anthropic_beta"]!.AsArray().Select(beta => (string?)beta)
        );
        Assert.False(request.Headers.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public async Task CountTokens_CallerVersionHeader_Wins()
    {
        var wire = new WireRecordingHandler(CountGateway());
        var client = new AnthropicBedrockClient(new FakeBedrockCredentials())
        {
            HttpClient = new HttpClient(wire),
            ExtraHeaders = new Dictionary<string, string> { ["anthropic-version"] = "2000-01-02" },
        };

        await client.Messages.CountTokens(CountParams(), Ct);

        var body = InvokeModelBody(Assert.Single(wire.Requests));
        Assert.Equal("2000-01-02", (string?)body["anthropic_version"]);
    }

    [Theory]
    [InlineData("request")]
    [InlineData("beta request")]
    [InlineData("client")]
    public async Task CountTokens_UserProfileID_IsNotSent(string setOn)
    {
        var wire = new WireRecordingHandler(CountGateway());
        var client = new AnthropicBedrockClient(new FakeBedrockCredentials())
        {
            HttpClient = new HttpClient(wire),
            ExtraHeaders =
                setOn == "client"
                    ? new Dictionary<string, string> { [ProfileHeader] = "uprof_test" }
                    : null,
        };

        if (setOn == "beta request")
        {
            await client.Beta.Messages.CountTokens(
                new()
                {
                    Messages = [new BetaMessages::BetaUserMessageParam { Content = "hello" }],
                    Model = CountableModel,
                    UserProfileID = "uprof_test",
                },
                Ct
            );
        }
        else
        {
            await client.Messages.CountTokens(
                CountParams() with
                {
                    UserProfileID = setOn == "request" ? "uprof_test" : null,
                },
                Ct
            );
        }

        var request = Assert.Single(wire.Requests);
        Assert.False(request.Headers.ContainsKey(ProfileHeader));
        Assert.False(InvokeModelBody(request).ContainsKey("user_profile_id"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("uprof_header")]
    public async Task CountTokens_UserProfileIDInTheBody_PassesThrough(string? headerValue)
    {
        var wire = new WireRecordingHandler(CountGateway());

        await CreateClient(wire)
            .Messages.CountTokens(
                CountParams("{\"user_profile_id\":\"uprof_body\"}") with
                {
                    UserProfileID = headerValue,
                },
                Ct
            );

        var request = Assert.Single(wire.Requests);
        Assert.False(request.Headers.ContainsKey(ProfileHeader));
        Assert.Equal("uprof_body", (string?)InvokeModelBody(request)["user_profile_id"]);
    }

    [Theory]
    [InlineData(false, "/invoke")]
    [InlineData(true, "/invoke-with-response-stream")]
    public async Task Create_UserProfileID_SentInTheBody(bool streaming, string expectedAction)
    {
        var wire = new WireRecordingHandler(new Gateway(Response("{}")));
        var client = CreateClient(wire).WithRawResponse;
        var parameters = new MessageCreateParams
        {
            MaxTokens = 16,
            Messages = [new UserMessageParam { Content = "hello" }],
            Model = CountableModel,
            UserProfileID = "uprof_test",
        };

        using HttpResponse response = streaming
            ? await client.Messages.CreateStreaming(parameters, Ct)
            : await client.Messages.Create(parameters, Ct);

        var request = Assert.Single(wire.Requests);
        Assert.EndsWith(expectedAction, request.Uri.AbsolutePath);
        Assert.False(request.Headers.ContainsKey(ProfileHeader));
        Assert.Equal("uprof_test", (string?)request.JsonBody["user_profile_id"]);
    }

    [Theory]
    [InlineData("{}", 1024)]
    [InlineData("{\"max_tokens\":null}", 1024)]
    [InlineData("{\"max_tokens\":1}", 1)]
    [InlineData("{\"max_tokens\":1,\"thinking\":{\"type\":\"enabled\",\"budget_tokens\":2048}}", 1)]
    [InlineData("{\"thinking\":{\"type\":\"enabled\",\"budget_tokens\":2048}}", 2049)]
    [InlineData("{\"thinking\":{\"type\":\"enabled\",\"budget_tokens\":1024}}", 1025)]
    [InlineData("{\"thinking\":{\"type\":\"enabled\",\"budget_tokens\":1000}}", 1024)]
    [InlineData("{\"thinking\":{\"type\":\"adaptive\"}}", 1024)]
    [InlineData("{\"thinking\":{\"type\":\"disabled\"}}", 1024)]
    public async Task CountTokens_MaxTokens_DefaultsAboveTheThinkingBudget(
        string extraBody,
        long expectedMaxTokens
    )
    {
        var wire = new WireRecordingHandler(CountGateway());

        await CreateClient(wire).Messages.CountTokens(CountParams(extraBody), Ct);

        var body = InvokeModelBody(Assert.Single(wire.Requests));
        Assert.Equal(expectedMaxTokens, (long?)body["max_tokens"]);
    }

    [Fact]
    public async Task CountTokens_SigV4_SignsTheWrappedBody()
    {
        var wire = new WireRecordingHandler(
            new SigV4VerifyingHandler(SigV4SecretKey, "{\"inputTokens\":42}")
        );
        var client = CreateClient(
            wire,
            new AnthropicBedrockPrivateKeyCredentials
            {
                Region = "us-east-1",
                ApiAccessKey = "AKIDEXAMPLE",
                ApiSecret = SigV4SecretKey,
            }
        );

        var count = await client.Messages.CountTokens(CountParams(), Ct);

        Assert.Equal(42, count.InputTokens);
        var request = Assert.Single(wire.Requests);
        Assert.Contains("/us-east-1/bedrock/aws4_request", request.Headers["Authorization"]);
        Assert.NotNull(InvokeModelBody(request)["messages"]);
    }

    [Fact]
    public async Task CountTokens_BearerToken_IsNotSigned()
    {
        var wire = new WireRecordingHandler(CountGateway());
        var client = CreateClient(
            wire,
            new AnthropicBedrockApiTokenCredentials
            {
                Region = "us-east-1",
                BearerToken = "test-token",
            }
        );

        await client.Messages.CountTokens(CountParams(), Ct);

        var request = Assert.Single(wire.Requests);
        Assert.Equal("Bearer test-token", request.Headers["Authorization"]);
        Assert.DoesNotContain(
            request.Headers.Keys,
            name => name.StartsWith("x-amz-", StringComparison.OrdinalIgnoreCase)
        );
    }

    [Fact]
    public async Task CountTokens_BadRequest_ThrowsWithTheBodyIntact()
    {
        const string Body = "{\"message\":\"The provided model doesn't support counting tokens.\"}";
        var wire = new Gateway(Response(Body, HttpStatusCode.BadRequest));

        var exception = await Assert.ThrowsAsync<AnthropicBadRequestException>(() =>
            CreateClient(wire).Messages.CountTokens(CountParams(), Ct)
        );

        Assert.Equal(Body, exception.ResponseBody);
    }

    [Fact]
    public async Task CountTokens_Retry_WrapsTheBodyOnce()
    {
        var unavailable = new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
        unavailable.Headers.TryAddWithoutValidation("Retry-After-Ms", "1");
        var wire = new WireRecordingHandler(
            new Gateway(unavailable, Response("{\"inputTokens\":42}"))
        );

        var count = await CreateClient(wire).Messages.CountTokens(CountParams(), Ct);

        Assert.Equal(42, count.InputTokens);
        Assert.Equal(2, wire.Requests.Count);
        Assert.Equal(wire.Requests[0].Body, wire.Requests[1].Body);
        Assert.NotNull(InvokeModelBody(wire.Requests[1])["messages"]);
    }

    [Fact]
    public async Task CountTokens_Model_GoesIntoThePathAsOnInvoke()
    {
        const string Arn =
            "arn:aws:bedrock:us-east-1:123456789012:inference-profile/us.anthropic.claude-haiku-4-5-20251001-v1:0";
        var wire = new WireRecordingHandler(new Gateway(Response("{}"), Response("{}")));
        var client = CreateClient(wire).WithRawResponse;

        await client.Messages.Create(
            new()
            {
                MaxTokens = 16,
                Messages = [new UserMessageParam { Content = "hello" }],
                Model = Arn,
            },
            Ct
        );
        await client.Messages.CountTokens(CountParams(model: Arn), Ct);

        var countTokens = wire.Requests[1].Uri.AbsoluteUri;
        Assert.EndsWith(
            ":inference-profile%2Fus.anthropic.claude-haiku-4-5-20251001-v1:0/count-tokens",
            countTokens
        );
        Assert.Equal(
            wire.Requests[0].Uri.AbsoluteUri,
            countTokens.Replace("/count-tokens", "/invoke")
        );
    }

    [Theory]
    [InlineData("")]
    [InlineData(".")]
    [InlineData("..")]
    [InlineData(";x")]
    [InlineData(".;x")]
    [InlineData("..;x")]
    public async Task CountTokens_EmptyOrDotSegmentModel_ThrowsBeforeSending(string model)
    {
        var wire = new WireRecordingHandler(CountGateway());

        var exception = await Assert.ThrowsAsync<AnthropicInvalidDataException>(() =>
            CreateClient(wire).Messages.CountTokens(CountParams(model: model), Ct)
        );

        Assert.Contains("model", exception.Message);
        Assert.Empty(wire.Requests);
    }

    [Fact]
    public async Task Batches_ThrowsBeforeSending()
    {
        var wire = new WireRecordingHandler(CountGateway());

        var exception = await Assert.ThrowsAsync<AnthropicInvalidDataException>(() =>
            CreateClient(wire).Messages.Batches.List(cancellationToken: Ct)
        );

        Assert.Contains("batches", exception.Message);
        Assert.Empty(wire.Requests);
    }
}
