using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Aws;
using Anthropic.Core;
using Anthropic.Credentials;
using Anthropic.Exceptions;
using Anthropic.Models.Files;
using Moq;
using Moq.Protected;
using Messages = Anthropic.Models.Messages;

namespace Anthropic.Tests.Aws;

[Collection("EnvVarMutating")]
public class AnthropicAwsClientTests : IDisposable
{
    private readonly string? _origAwsApiKey;
    private readonly string? _origAwsWorkspaceId;
    private readonly string? _origAwsRegion;
    private readonly string? _origAwsDefaultRegion;
    private readonly string? _origAnthropicApiKey;
    private readonly string? _origAnthropicAuthToken;
    private readonly string? _origAwsBaseUrl;

    public AnthropicAwsClientTests()
    {
        _origAwsApiKey = Environment.GetEnvironmentVariable("ANTHROPIC_AWS_API_KEY");
        _origAwsWorkspaceId = Environment.GetEnvironmentVariable("ANTHROPIC_AWS_WORKSPACE_ID");
        _origAwsRegion = Environment.GetEnvironmentVariable("AWS_REGION");
        _origAwsDefaultRegion = Environment.GetEnvironmentVariable("AWS_DEFAULT_REGION");
        _origAnthropicApiKey = Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY");
        _origAnthropicAuthToken = Environment.GetEnvironmentVariable("ANTHROPIC_AUTH_TOKEN");
        _origAwsBaseUrl = Environment.GetEnvironmentVariable("ANTHROPIC_AWS_BASE_URL");

        // Clear env so tests don't pick up ambient state
        Environment.SetEnvironmentVariable("ANTHROPIC_AWS_API_KEY", null);
        Environment.SetEnvironmentVariable("ANTHROPIC_AWS_WORKSPACE_ID", null);
        Environment.SetEnvironmentVariable("AWS_REGION", null);
        Environment.SetEnvironmentVariable("AWS_DEFAULT_REGION", null);
        Environment.SetEnvironmentVariable("ANTHROPIC_API_KEY", null);
        Environment.SetEnvironmentVariable("ANTHROPIC_AUTH_TOKEN", null);
        Environment.SetEnvironmentVariable("ANTHROPIC_AWS_BASE_URL", null);
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        Environment.SetEnvironmentVariable("ANTHROPIC_AWS_API_KEY", _origAwsApiKey);
        Environment.SetEnvironmentVariable("ANTHROPIC_AWS_WORKSPACE_ID", _origAwsWorkspaceId);
        Environment.SetEnvironmentVariable("AWS_REGION", _origAwsRegion);
        Environment.SetEnvironmentVariable("AWS_DEFAULT_REGION", _origAwsDefaultRegion);
        Environment.SetEnvironmentVariable("ANTHROPIC_API_KEY", _origAnthropicApiKey);
        Environment.SetEnvironmentVariable("ANTHROPIC_AUTH_TOKEN", _origAnthropicAuthToken);
        Environment.SetEnvironmentVariable("ANTHROPIC_AWS_BASE_URL", _origAwsBaseUrl);
    }

    /// <summary>
    /// A minimal <see cref="ParamsBase"/> that targets the gateway URL so we can
    /// exercise the gateway adaptation via <c>WithRawResponse.Execute</c>.
    /// </summary>
    record class BlankParams : ParamsBase
    {
        internal override void AddHeadersToRequest(
            HttpRequestMessage _request,
            ClientOptions _options
        )
        {
            AddDefaultHeaders(_request, _options);
        }

        public override Uri Url(ClientOptions options)
        {
            return new Uri($"{options.BaseUrl}/v1/messages");
        }
    }

    /// <summary>
    /// Creates a mock <see cref="HttpMessageHandler"/> that captures every request and
    /// returns a canned 200 OK.
    /// </summary>
    static (HttpClient httpClient, List<HttpRequestMessage> captured) CreateCapturingClient()
    {
        var captured = new List<HttpRequestMessage>();
        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .Callback<HttpRequestMessage, CancellationToken>(
                (req, _) =>
                {
                    // Clone the headers we care about — the request object is disposed after SendAsync.
                    var clone = new HttpRequestMessage(req.Method, req.RequestUri);
                    foreach (var h in req.Headers)
                    {
                        clone.Headers.TryAddWithoutValidation(h.Key, h.Value);
                    }
                    captured.Add(clone);
                }
            )
            .ReturnsAsync(
                new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("{}"),
                }
            );
        return (new HttpClient(handlerMock.Object), captured);
    }

    static async Task<HttpRequestMessage> SendOneRequest(AnthropicAwsClient client)
    {
        var (httpClient, captured) = CreateCapturingClient();
        var rawClient = client
            .WithOptions(opts =>
            {
                opts.HttpClient = httpClient;
                return opts;
            })
            .WithRawResponse;

        await rawClient.Execute(
            new HttpRequest<BlankParams> { Method = HttpMethod.Post, Params = new() },
            TestContext.Current.CancellationToken
        );

        Assert.Single(captured);
        return captured[0];
    }

    #region Validation

    [Fact]
    public void Constructor_WithoutWorkspaceId_Throws()
    {
        var ex = Assert.Throws<AnthropicException>(() =>
            new AnthropicAwsClient(new() { ApiKey = "test-key", BaseUrl = "http://localhost" })
        );
        Assert.Contains("workspace ID", ex.Message);
    }

    [Fact]
    public void Constructor_WithoutBaseUrlOrRegion_Throws()
    {
        var ex = Assert.Throws<AnthropicException>(() =>
            new AnthropicAwsClient(new() { ApiKey = "test-key", WorkspaceId = "default" })
        );
        Assert.Contains("base URL", ex.Message);
    }

    [Fact]
    public void Constructor_WithWorkspaceIdArg_Succeeds()
    {
        var client = new AnthropicAwsClient(
            new()
            {
                ApiKey = "test-key",
                WorkspaceId = "ws-123",
                BaseUrl = "http://localhost",
            }
        );
        Assert.NotNull(client);
    }

    [Fact]
    public void Constructor_WithWorkspaceIdEnvVar_Succeeds()
    {
        Environment.SetEnvironmentVariable("ANTHROPIC_AWS_WORKSPACE_ID", "ws-env");
        var client = new AnthropicAwsClient(
            new() { ApiKey = "test-key", BaseUrl = "http://localhost" }
        );
        Assert.NotNull(client);
    }

    #endregion

    #region Region Resolution

    [Fact]
    public void Constructor_WithAwsRegionArg_DerivesBaseUrl()
    {
        var client = new AnthropicAwsClient(
            new()
            {
                ApiKey = "test-key",
                WorkspaceId = "default",
                AwsRegion = "us-west-2",
            }
        );
        Assert.NotNull(client);
    }

    [Fact]
    public void Constructor_WithAwsRegionEnvVar_DerivesBaseUrl()
    {
        Environment.SetEnvironmentVariable("AWS_REGION", "eu-west-1");
        var client = new AnthropicAwsClient(new() { ApiKey = "test-key", WorkspaceId = "default" });
        Assert.NotNull(client);
    }

    [Fact]
    public void Constructor_WithAwsDefaultRegionEnvVar_DerivesBaseUrl()
    {
        Environment.SetEnvironmentVariable("AWS_DEFAULT_REGION", "ap-southeast-1");
        var client = new AnthropicAwsClient(new() { ApiKey = "test-key", WorkspaceId = "default" });
        Assert.NotNull(client);
    }

    [Fact]
    public void Constructor_AwsRegionEnvVarTakesPrecedenceOverDefault()
    {
        Environment.SetEnvironmentVariable("AWS_REGION", "us-east-1");
        Environment.SetEnvironmentVariable("AWS_DEFAULT_REGION", "us-west-2");
        var client = new AnthropicAwsClient(new() { ApiKey = "test-key", WorkspaceId = "default" });
        Assert.NotNull(client);
    }

    #endregion

    #region Request Headers — API Key Mode

    [Fact]
    public async Task ApiKeyMode_SendsBearerAuthHeader()
    {
        var client = new AnthropicAwsClient(
            new()
            {
                ApiKey = "sk-test-key",
                WorkspaceId = "default",
                BaseUrl = "http://localhost",
            }
        );
        var req = await AnthropicAwsClientTests.SendOneRequest(client);

        Assert.True(req.Headers.Contains("Authorization"));
        Assert.Equal("Bearer sk-test-key", req.Headers.GetValues("Authorization").Single());
        Assert.False(req.Headers.Contains("X-Api-Key"));
    }

    [Fact]
    public async Task ApiKeyMode_SendsWorkspaceIdHeader()
    {
        var client = new AnthropicAwsClient(
            new()
            {
                ApiKey = "sk-test-key",
                WorkspaceId = "ws-abc",
                BaseUrl = "http://localhost",
            }
        );
        var req = await AnthropicAwsClientTests.SendOneRequest(client);

        Assert.True(req.Headers.Contains("anthropic-workspace-id"));
        Assert.Equal("ws-abc", req.Headers.GetValues("anthropic-workspace-id").Single());
    }

    [Fact]
    public async Task PerRequestWorkspaceId_OverridesClientWorkspaceId()
    {
        var client = new AnthropicAwsClient(
            new()
            {
                ApiKey = "sk-test-key",
                WorkspaceId = "ws-client",
                BaseUrl = "http://localhost",
            }
        );
        var (httpClient, captured) = CreateCapturingClient();
        var rawClient = client
            .WithOptions(opts =>
            {
                opts.HttpClient = httpClient;
                return opts;
            })
            .WithRawResponse;

        await rawClient.Execute(
            new HttpRequest<Messages::MessageCreateParams>
            {
                Method = HttpMethod.Post,
                Params = new()
                {
                    MaxTokens = 1,
                    Model = "claude-test",
                    Messages = [new Messages::UserMessageParam { Content = "hi" }],
                    WorkspaceID = "ws-request",
                },
            },
            TestContext.Current.CancellationToken
        );

        Assert.Single(captured);
        Assert.Equal(
            "ws-request",
            captured[0].Headers.GetValues("anthropic-workspace-id").Single()
        );
    }

    [Fact]
    public async Task ApiKeyMode_DoesNotSendSigV4Headers()
    {
        var client = new AnthropicAwsClient(
            new()
            {
                ApiKey = "sk-test-key",
                WorkspaceId = "default",
                BaseUrl = "http://localhost",
            }
        );
        var req = await AnthropicAwsClientTests.SendOneRequest(client);

        Assert.False(req.Headers.Contains("x-amz-date"));
        Assert.False(req.Headers.Contains("x-amz-content-sha256"));
        var authHeader = req.Headers.GetValues("Authorization").Single();
        Assert.StartsWith("Bearer ", authHeader);
    }

    #endregion

    #region Request Headers — SigV4 Mode

    [Fact]
    public async Task SigV4Mode_EnvAuthTokenNotSentAsBearer()
    {
        Environment.SetEnvironmentVariable("ANTHROPIC_AUTH_TOKEN", "first-party-auth-token");
        var client = new AnthropicAwsClient(
            new()
            {
                AwsAccessKey = "AKIAIOSFODNN7EXAMPLE",
                AwsSecretAccessKey = "wJalrXUtnFEMI/K7MDENG/bPxRfiCYEXAMPLEKEY",
                AwsRegion = "us-east-1",
                WorkspaceId = "default",
                BaseUrl = "http://localhost",
            }
        );
        var req = await AnthropicAwsClientTests.SendOneRequest(client);

        // Exactly one Authorization value — the SigV4 signature, never the ambient
        // first-party bearer token.
        Assert.False(req.Headers.Contains("X-Api-Key"));
        Assert.StartsWith(
            "AWS4-HMAC-SHA256 Credential=AKIAIOSFODNN7EXAMPLE/",
            req.Headers.GetValues("Authorization").Single()
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SigV4Mode_EnvCredentialsNotSentAsBearer(bool freshOptions)
    {
        Environment.SetEnvironmentVariable("ANTHROPIC_API_KEY", "first-party-api-key");
        Environment.SetEnvironmentVariable("ANTHROPIC_AUTH_TOKEN", "first-party-auth-token");
        var client = new AnthropicAwsClient(
            new()
            {
                AwsAccessKey = "AKIAIOSFODNN7EXAMPLE",
                AwsSecretAccessKey = "wJalrXUtnFEMI/K7MDENG/bPxRfiCYEXAMPLEKEY",
                AwsRegion = "us-east-1",
                WorkspaceId = "default",
                BaseUrl = "http://localhost",
            }
        );
        if (freshOptions)
        {
            client = Assert.IsType<AnthropicAwsClient>(
                client.WithOptions(opts => new ClientOptions { BaseUrl = opts.BaseUrl })
            );
        }
        var req = await AnthropicAwsClientTests.SendOneRequest(client);

        // Exactly one Authorization value — the SigV4 signature, never an ambient
        // first-party credential.
        Assert.StartsWith(
            "AWS4-HMAC-SHA256 Credential=AKIAIOSFODNN7EXAMPLE/",
            req.Headers.GetValues("Authorization").Single()
        );
    }

    [Fact]
    public async Task ApiKeyMode_EnvAuthTokenNotSentAsBearer()
    {
        Environment.SetEnvironmentVariable("ANTHROPIC_AUTH_TOKEN", "first-party-auth-token");
        var client = new AnthropicAwsClient(
            new()
            {
                ApiKey = "sk-test-key",
                WorkspaceId = "default",
                BaseUrl = "http://localhost",
            }
        );
        var req = await AnthropicAwsClientTests.SendOneRequest(client);

        Assert.Equal("Bearer sk-test-key", req.Headers.GetValues("Authorization").Single());
        Assert.False(req.Headers.Contains("X-Api-Key"));
    }

    [Fact]
    public async Task ApiKeyMode_FreshOptions_KeepsApiKey()
    {
        Environment.SetEnvironmentVariable("ANTHROPIC_API_KEY", "first-party-api-key");
        var client = new AnthropicAwsClient(
            new()
            {
                ApiKey = "sk-test-key",
                WorkspaceId = "default",
                BaseUrl = "http://localhost",
            }
        );
        client = Assert.IsType<AnthropicAwsClient>(
            client.WithOptions(opts => new ClientOptions { BaseUrl = opts.BaseUrl })
        );
        var req = await AnthropicAwsClientTests.SendOneRequest(client);

        Assert.Equal("Bearer sk-test-key", req.Headers.GetValues("Authorization").Single());
    }

    [Fact]
    public async Task ApiKeyMode_FreshOptions_KeepsBaseUrl()
    {
        var client = new AnthropicAwsClient(
            new()
            {
                ApiKey = "sk-test-key",
                WorkspaceId = "default",
                BaseUrl = "http://localhost",
            }
        );
        client = Assert.IsType<AnthropicAwsClient>(client.WithOptions(_ => new ClientOptions()));
        var req = await AnthropicAwsClientTests.SendOneRequest(client);

        Assert.Equal("localhost", req.RequestUri?.Host);
        Assert.Equal("Bearer sk-test-key", req.Headers.GetValues("Authorization").Single());
    }

    [Fact]
    public async Task SigV4Mode_SendsSigV4Headers()
    {
        var client = new AnthropicAwsClient(
            new()
            {
                AwsAccessKey = "AKIAIOSFODNN7EXAMPLE",
                AwsSecretAccessKey = "wJalrXUtnFEMI/K7MDENG/bPxRfiCYEXAMPLEKEY",
                AwsRegion = "us-east-1",
                WorkspaceId = "default",
                BaseUrl = "http://localhost",
            }
        );
        var req = await AnthropicAwsClientTests.SendOneRequest(client);

        Assert.True(req.Headers.Contains("x-amz-date"));
        Assert.True(req.Headers.Contains("x-amz-content-sha256"));
        Assert.True(req.Headers.Contains("Authorization"));
        Assert.StartsWith(
            "AWS4-HMAC-SHA256 Credential=AKIAIOSFODNN7EXAMPLE/",
            req.Headers.GetValues("Authorization").Single()
        );
    }

    [Fact]
    public async Task SigV4Mode_NonGregorianCulture_SignsGregorianDate()
    {
        var client = new AnthropicAwsClient(
            new()
            {
                AwsAccessKey = "AKIAIOSFODNN7EXAMPLE",
                AwsSecretAccessKey = "wJalrXUtnFEMI/K7MDENG/bPxRfiCYEXAMPLEKEY",
                AwsRegion = "us-east-1",
                WorkspaceId = "default",
                BaseUrl = "http://localhost",
            }
        );

        var originalCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("th-TH");
        try
        {
            var req = await AnthropicAwsClientTests.SendOneRequest(client);

            var year = DateTime.UtcNow.Year.ToString(CultureInfo.InvariantCulture);
            Assert.StartsWith(year, req.Headers.GetValues("x-amz-date").Single());
            Assert.StartsWith(
                $"AWS4-HMAC-SHA256 Credential=AKIAIOSFODNN7EXAMPLE/{year}",
                req.Headers.GetValues("Authorization").Single()
            );
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Fact]
    public async Task SigV4Mode_SendsWorkspaceIdHeader()
    {
        var client = new AnthropicAwsClient(
            new()
            {
                AwsAccessKey = "AKIAIOSFODNN7EXAMPLE",
                AwsSecretAccessKey = "wJalrXUtnFEMI/K7MDENG/bPxRfiCYEXAMPLEKEY",
                AwsRegion = "us-east-1",
                WorkspaceId = "ws-sigv4",
                BaseUrl = "http://localhost",
            }
        );
        var req = await AnthropicAwsClientTests.SendOneRequest(client);

        Assert.True(req.Headers.Contains("anthropic-workspace-id"));
        Assert.Equal("ws-sigv4", req.Headers.GetValues("anthropic-workspace-id").Single());
    }

    [Fact]
    public async Task SigV4Mode_DoesNotSendApiKeyHeader()
    {
        var client = new AnthropicAwsClient(
            new()
            {
                AwsAccessKey = "AKIAIOSFODNN7EXAMPLE",
                AwsSecretAccessKey = "wJalrXUtnFEMI/K7MDENG/bPxRfiCYEXAMPLEKEY",
                AwsRegion = "us-east-1",
                WorkspaceId = "default",
                BaseUrl = "http://localhost",
            }
        );
        var req = await AnthropicAwsClientTests.SendOneRequest(client);

        Assert.False(req.Headers.Contains("X-Api-Key"));
    }

    [Fact]
    public async Task SigV4Mode_WithSessionToken_SendsSecurityTokenHeader()
    {
        var client = new AnthropicAwsClient(
            new()
            {
                AwsAccessKey = "AKIAIOSFODNN7EXAMPLE",
                AwsSecretAccessKey = "wJalrXUtnFEMI/K7MDENG/bPxRfiCYEXAMPLEKEY",
                AwsSessionToken = "FwoGZXIvYXdzEA_SESSION_TOKEN",
                AwsRegion = "us-east-1",
                WorkspaceId = "default",
                BaseUrl = "http://localhost",
            }
        );
        var req = await AnthropicAwsClientTests.SendOneRequest(client);

        Assert.True(req.Headers.Contains("x-amz-security-token"));
        Assert.Equal(
            "FwoGZXIvYXdzEA_SESSION_TOKEN",
            req.Headers.GetValues("x-amz-security-token").Single()
        );
    }

    #endregion

    #region Request Headers — skipAuth Mode

    [Fact]
    public void SkipAuth_DoesNotRequireWorkspaceId()
    {
        var client = new AnthropicAwsClient(
            new() { SkipAuth = true, BaseUrl = "http://localhost" }
        );
        Assert.NotNull(client);
    }

    [Fact]
    public void SkipAuth_WithWorkspaceId_Succeeds()
    {
        var client = new AnthropicAwsClient(
            new()
            {
                SkipAuth = true,
                WorkspaceId = "ws-123",
                BaseUrl = "http://localhost",
            }
        );
        Assert.NotNull(client);
    }

    [Fact]
    public async Task SkipAuth_DoesNotSendApiKeyHeader()
    {
        var client = new AnthropicAwsClient(
            new() { SkipAuth = true, BaseUrl = "http://localhost" }
        );
        var req = await AnthropicAwsClientTests.SendOneRequest(client);

        Assert.False(req.Headers.Contains("X-Api-Key"));
    }

    [Fact]
    public async Task SkipAuth_DoesNotSendSigV4Headers()
    {
        var client = new AnthropicAwsClient(
            new() { SkipAuth = true, BaseUrl = "http://localhost" }
        );
        var req = await AnthropicAwsClientTests.SendOneRequest(client);

        Assert.False(req.Headers.Contains("x-amz-date"));
        Assert.False(req.Headers.Contains("x-amz-content-sha256"));
        Assert.False(req.Headers.Contains("Authorization"));
        Assert.False(req.Headers.Contains("x-amz-security-token"));
    }

    [Fact]
    public async Task SkipAuth_DoesNotSendWorkspaceIdHeader_WhenNotProvided()
    {
        var client = new AnthropicAwsClient(
            new() { SkipAuth = true, BaseUrl = "http://localhost" }
        );
        var req = await AnthropicAwsClientTests.SendOneRequest(client);

        Assert.False(req.Headers.Contains("anthropic-workspace-id"));
    }

    [Fact]
    public async Task SkipAuth_SendsWorkspaceIdHeader_WhenProvided()
    {
        var client = new AnthropicAwsClient(
            new()
            {
                SkipAuth = true,
                WorkspaceId = "ws-proxy",
                BaseUrl = "http://localhost",
            }
        );
        var req = await AnthropicAwsClientTests.SendOneRequest(client);

        Assert.True(req.Headers.Contains("anthropic-workspace-id"));
        Assert.Equal("ws-proxy", req.Headers.GetValues("anthropic-workspace-id").Single());
    }

    [Fact]
    public void SkipAuth_PreservesWithOptions()
    {
        var client = new AnthropicAwsClient(
            new() { SkipAuth = true, BaseUrl = "http://localhost" }
        );
        var modified = client.WithOptions(opts => opts);
        Assert.NotNull(modified);
    }

    [Fact]
    public void SkipAuth_PreservesWithRawResponse()
    {
        var client = new AnthropicAwsClient(
            new() { SkipAuth = true, BaseUrl = "http://localhost" }
        );
        var raw = client.WithRawResponse;
        Assert.NotNull(raw);
    }

    #endregion

    #region SigV4 Signature Verification

    const string SigV4AccessKey = "AKIAIOSFODNN7EXAMPLE";
    const string SigV4SecretKey = "wJalrXUtnFEMI/K7MDENG/bPxRfiCYEXAMPLEKEY";

    static AnthropicAwsClient CreateSigV4ClientAgainst(HttpMessageHandler gateway) =>
        new(
            new()
            {
                AwsAccessKey = SigV4AccessKey,
                AwsSecretAccessKey = SigV4SecretKey,
                AwsRegion = "us-east-1",
                WorkspaceId = "default",
                BaseUrl = "https://aws-external-anthropic.us-east-1.api.aws",
                ClientOptions = new() { HttpClient = new HttpClient(gateway) },
            }
        );

    [Fact]
    public async Task SigV4Mode_SingleValueQuery_SignatureVerifies()
    {
        var gateway = new SigV4VerifyingHandler(SigV4SecretKey, """{"data":[],"next_page":null}""");
        var client = CreateSigV4ClientAgainst(gateway);

        var page = await client.Files.List(
            new FileListParams { Ids = ["file_a"] },
            TestContext.Current.CancellationToken
        );

        Assert.Empty(page.Items);
        Assert.Equal("?ids%5B%5D=file_a", gateway.VerifiedRequestUris.Single().Query);
    }

    [Fact]
    public async Task SigV4Mode_RepeatedQueryKey_SignatureVerifies()
    {
        var gateway = new SigV4VerifyingHandler(SigV4SecretKey, """{"data":[],"next_page":null}""");
        var client = CreateSigV4ClientAgainst(gateway);

        var page = await client.Files.List(
            new FileListParams { Ids = ["file_a", "file_b"] },
            TestContext.Current.CancellationToken
        );

        Assert.Empty(page.Items);
        Assert.Equal(
            "?ids%5B%5D=file_a&ids%5B%5D=file_b",
            gateway.VerifiedRequestUris.Single().Query
        );
    }

    [Fact]
    public async Task SigV4Mode_AcceptLanguageInExtraHeaders_SignatureVerifies()
    {
        var gateway = new SigV4VerifyingHandler(SigV4SecretKey, "{}");
        Dictionary<string, string> extraHeaders = new() { ["Accept-Language"] = "en, fr" };
        var client = CreateSigV4ClientAgainst(gateway)
            .WithOptions(options => options with { ExtraHeaders = extraHeaders });

        await client.WithRawResponse.Execute(
            new HttpRequest<BlankParams> { Method = HttpMethod.Post, Params = new() },
            TestContext.Current.CancellationToken
        );

        Assert.Single(gateway.VerifiedRequestUris);
    }

    [Fact]
    public async Task SigV4Mode_GetWithoutBody_IsSentWithoutContent()
    {
        var gateway = new SigV4VerifyingHandler(SigV4SecretKey, "{}");
        var client = CreateSigV4ClientAgainst(gateway);

        await client.WithRawResponse.Execute(
            new HttpRequest<BlankParams> { Method = HttpMethod.Get, Params = new() },
            TestContext.Current.CancellationToken
        );

        Assert.Null(gateway.VerifiedRequestContents.Single());
    }

    [Theory]
    [InlineData("POST")]
    [InlineData("DELETE")]
    public async Task SigV4Mode_PostOrDeleteWithoutBody_IsSentWithEmptyContent(string method)
    {
        var gateway = new SigV4VerifyingHandler(SigV4SecretKey, "{}");
        var wire = new WireRecordingHandler(gateway);
        var client = CreateSigV4ClientAgainst(wire);

        await client.WithRawResponse.Execute(
            new HttpRequest<BlankParams> { Method = new HttpMethod(method), Params = new() },
            TestContext.Current.CancellationToken
        );

        var content = gateway.VerifiedRequestContents.Single();
        Assert.NotNull(content);
        Assert.Null(content.Headers.ContentType);
        Assert.Equal("", wire.Requests.Single().Body);
        Assert.Contains(";content-length;", wire.Requests.Single().Headers["Authorization"]);
    }

    [Fact]
    public async Task SigV4Mode_UserAgent_IsSentUnsigned()
    {
        var client = new AnthropicAwsClient(
            new()
            {
                AwsAccessKey = SigV4AccessKey,
                AwsSecretAccessKey = SigV4SecretKey,
                AwsRegion = "us-east-1",
                WorkspaceId = "default",
            }
        );

        var req = await SendOneRequest(client);

        Assert.Matches("^AnthropicClient/C# [^ ,]+$", req.Headers.UserAgent.ToString());
        Assert.DoesNotContain("user-agent", req.Headers.GetValues("Authorization").Single());
    }

    #endregion

    #region Auth Precedence

    [Fact]
    public void Constructor_ExplicitSigV4Creds_Succeeds()
    {
        var client = new AnthropicAwsClient(
            new()
            {
                AwsAccessKey = "AKIA_TEST",
                AwsSecretAccessKey = "secret",
                AwsRegion = "us-east-1",
                WorkspaceId = "default",
            }
        );
        Assert.NotNull(client);
    }

    [Fact]
    public void Constructor_EnvApiKey_Succeeds()
    {
        Environment.SetEnvironmentVariable("ANTHROPIC_AWS_API_KEY", "env-key");
        var client = new AnthropicAwsClient(
            new() { WorkspaceId = "default", BaseUrl = "http://localhost" }
        );
        Assert.NotNull(client);
    }

    [Fact]
    public async Task ApiKeyArg_TakesPrecedenceOverEnvApiKey()
    {
        Environment.SetEnvironmentVariable("ANTHROPIC_AWS_API_KEY", "env-key");
        var client = new AnthropicAwsClient(
            new()
            {
                ApiKey = "arg-key",
                WorkspaceId = "default",
                BaseUrl = "http://localhost",
            }
        );
        var req = await AnthropicAwsClientTests.SendOneRequest(client);

        Assert.Equal("Bearer arg-key", req.Headers.GetValues("Authorization").Single());
    }

    [Fact]
    public async Task ApiKeyArg_ReplacesFirstPartyCredentialsInClientOptions()
    {
        var client = new AnthropicAwsClient(
            new()
            {
                ApiKey = "arg-key",
                WorkspaceId = "default",
                BaseUrl = "http://localhost",
                ClientOptions = new ClientOptions
                {
                    Credentials = new StaticTokenCredentials("first-party-token"),
                },
            }
        );
        var req = await AnthropicAwsClientTests.SendOneRequest(client);

        Assert.Equal("Bearer arg-key", req.Headers.GetValues("Authorization").Single());
    }

    private sealed class DisposableCredentials : IAccessTokenProvider
    {
        public bool Disposed { get; private set; }

        public ValueTask<AccessToken> GetTokenAsync(
            bool forceRefresh = false,
            CancellationToken cancellationToken = default
        ) => new(new AccessToken("first-party-token"));

        public void Dispose() => Disposed = true;
    }

    [Fact]
    public void Dispose_DisposesFirstPartyCredentialsReplacedByApiKeyArg()
    {
        var credentials = new DisposableCredentials();
        var client = new AnthropicAwsClient(
            new()
            {
                ApiKey = "arg-key",
                WorkspaceId = "default",
                BaseUrl = "http://localhost",
                ClientOptions = new ClientOptions { Credentials = credentials },
            }
        );

        client.Dispose();

        Assert.True(credentials.Disposed);
    }

    #endregion
}
