#pragma warning disable xUnit1051
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Credentials;
using Anthropic.Exceptions;

namespace Anthropic.Tests.Credentials;

public class WorkloadIdentityCredentialsTests
{
    private class FakeHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, Task<HttpResponseMessage>> _handler;
        public List<HttpRequestMessage> Requests { get; } = new();

        public FakeHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> handler)
        {
            _handler = handler;
        }

        public FakeHandler(Func<HttpRequestMessage, HttpResponseMessage> handler)
        {
            _handler = r => Task.FromResult(handler(r));
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            // Clone the request details we want to inspect since content may be disposed
            Requests.Add(request);
            return await _handler(request);
        }
    }

    private static HttpResponseMessage OkTokenResponse(int expiresIn = 600)
    {
        var json = JsonSerializer.Serialize(
            new { access_token = "sk-ant-oat01-test", expires_in = expiresIn }
        );
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        };
    }

    [Fact]
    public async Task ExchangeToken_SendsCorrectRequest()
    {
        string? capturedBody = null;

        var handler = new FakeHandler(async req =>
        {
            capturedBody = await req.Content!.ReadAsStringAsync();
            return OkTokenResponse();
        });

        using var httpClient = new HttpClient(handler);
        using var creds = new WorkloadIdentityCredentials(
            new WorkloadIdentityOptions
            {
                FederationRuleId = "fdrl_01test",
                OrganizationId = "00000000-0000-0000-0000-000000000001",
                ServiceAccountId = "svac_01test",
                IdentityTokenProvider = new StaticIdentityTokenProvider("jwt-token-here"),
                BaseUrl = "https://api.anthropic.com",
                HttpClient = httpClient,
            }
        );

        var token = await creds.GetTokenAsync();

        // Verify the returned token
        Assert.Equal("sk-ant-oat01-test", token.Token);

        // Verify the token exchange request
        Assert.Single(handler.Requests);
        var tokenRequest = handler.Requests[0];
        Assert.Equal(HttpMethod.Post, tokenRequest.Method);
        Assert.Equal(
            "https://api.anthropic.com/v1/oauth/token",
            tokenRequest.RequestUri!.ToString()
        );

        // Verify token exchange has BOTH beta headers
        var betaHeader = string.Join(",", tokenRequest.Headers.GetValues("anthropic-beta"));
        Assert.Contains("oauth-2025-04-20", betaHeader);
        Assert.Contains("oidc-federation-2026-04-01", betaHeader);

        // Verify request body
        Assert.NotNull(capturedBody);
        using var doc = JsonDocument.Parse(capturedBody!);
        var root = doc.RootElement;
        Assert.Equal(
            "urn:ietf:params:oauth:grant-type:jwt-bearer",
            root.GetProperty("grant_type").GetString()
        );
        Assert.Equal("jwt-token-here", root.GetProperty("assertion").GetString());
        Assert.Equal("fdrl_01test", root.GetProperty("federation_rule_id").GetString());
        Assert.Equal(
            "00000000-0000-0000-0000-000000000001",
            root.GetProperty("organization_id").GetString()
        );
        Assert.Equal("svac_01test", root.GetProperty("service_account_id").GetString());
        // workspace_id must be omitted when not configured.
        Assert.False(root.TryGetProperty("workspace_id", out _));
    }

    [Fact]
    public async Task ExchangeToken_IncludesWorkspaceId()
    {
        string? capturedBody = null;
        var handler = new FakeHandler(async req =>
        {
            capturedBody = await req.Content!.ReadAsStringAsync();
            return OkTokenResponse();
        });

        using var httpClient = new HttpClient(handler);
        using var creds = new WorkloadIdentityCredentials(
            new WorkloadIdentityOptions
            {
                FederationRuleId = "fdrl_01test",
                OrganizationId = "org",
                WorkspaceId = "wrkspc_01abc",
                IdentityTokenProvider = new StaticIdentityTokenProvider("jwt"),
                BaseUrl = "https://api.anthropic.com",
                HttpClient = httpClient,
            }
        );

        await creds.GetTokenAsync();

        Assert.NotNull(capturedBody);
        using var doc = JsonDocument.Parse(capturedBody!);
        Assert.Equal("wrkspc_01abc", doc.RootElement.GetProperty("workspace_id").GetString());
    }

    [Fact]
    public async Task ExchangeToken_IncludesWorkspaceIdDefaultSentinel()
    {
        string? capturedBody = null;
        var handler = new FakeHandler(async req =>
        {
            capturedBody = await req.Content!.ReadAsStringAsync();
            return OkTokenResponse();
        });

        using var httpClient = new HttpClient(handler);
        using var creds = new WorkloadIdentityCredentials(
            new WorkloadIdentityOptions
            {
                FederationRuleId = "fdrl_01test",
                OrganizationId = "org",
                WorkspaceId = "default",
                IdentityTokenProvider = new StaticIdentityTokenProvider("jwt"),
                BaseUrl = "https://api.anthropic.com",
                HttpClient = httpClient,
            }
        );

        await creds.GetTokenAsync();

        Assert.NotNull(capturedBody);
        using var doc = JsonDocument.Parse(capturedBody!);
        Assert.Equal("default", doc.RootElement.GetProperty("workspace_id").GetString());
    }

    [Fact]
    public async Task ExchangeToken_ParsesExpiresIn()
    {
        var handler = new FakeHandler(_ => OkTokenResponse(300));

        using var httpClient = new HttpClient(handler);
        using var creds = new WorkloadIdentityCredentials(
            new WorkloadIdentityOptions
            {
                FederationRuleId = "fdrl_01test",
                IdentityTokenProvider = new StaticIdentityTokenProvider("jwt"),
                BaseUrl = "https://api.anthropic.com",
                HttpClient = httpClient,
            }
        );

        var token = await creds.GetTokenAsync();

        Assert.Equal("sk-ant-oat01-test", token.Token);
        Assert.NotNull(token.ExpiresAt);
    }

    [Fact]
    public async Task ExchangeToken_ErrorResponse_ThrowsWithRedactedBody()
    {
        var handler = new FakeHandler(_ =>
        {
            var json = JsonSerializer.Serialize(
                new
                {
                    error = "invalid_grant",
                    error_description = "Bad JWT",
                    secret = "should-not-appear",
                }
            );
            return new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json"),
            };
        });

        using var httpClient = new HttpClient(handler);
        using var creds = new WorkloadIdentityCredentials(
            new WorkloadIdentityOptions
            {
                FederationRuleId = "fdrl_01test",
                IdentityTokenProvider = new StaticIdentityTokenProvider("jwt"),
                BaseUrl = "https://api.anthropic.com",
                HttpClient = httpClient,
            }
        );

        var ex = await Assert.ThrowsAsync<WorkloadIdentityException>(async () =>
            await creds.GetTokenAsync()
        );

        Assert.Equal(HttpStatusCode.BadRequest, ex.StatusCode);
        Assert.Contains("invalid_grant", ex.ResponseBody!);
        Assert.DoesNotContain("should-not-appear", ex.ResponseBody!);
    }

    [Fact]
    public async Task ExchangeToken_DoesNotFollowRedirects()
    {
        using var server = new RedirectingServer();
        using var creds = new WorkloadIdentityCredentials(
            new WorkloadIdentityOptions
            {
                FederationRuleId = "fdrl_01test",
                OrganizationId = "org",
                IdentityTokenProvider = new StaticIdentityTokenProvider("jwt"),
                BaseUrl = server.BaseUrl,
            }
        );

        var ex = await Assert.ThrowsAsync<WorkloadIdentityException>(async () =>
            await creds.GetTokenAsync()
        );
        Assert.Equal(HttpStatusCode.TemporaryRedirect, ex.StatusCode);
    }

    [Fact]
    public async Task ExchangeToken_401WithoutWorkspaceId_IncludesFullHint()
    {
        // Without a workspace_id, the hint should include the federation-rule
        // guidance, the workspace_id remediation, and the auth-event pointer.
        var handler = new FakeHandler(_ => new HttpResponseMessage(HttpStatusCode.Unauthorized)
        {
            Content = new StringContent(
                "{\"error\":\"unauthorized\"}",
                Encoding.UTF8,
                "application/json"
            ),
        });

        using var httpClient = new HttpClient(handler);
        using var creds = new WorkloadIdentityCredentials(
            new WorkloadIdentityOptions
            {
                FederationRuleId = "fdrl_01test",
                OrganizationId = "org",
                IdentityTokenProvider = new StaticIdentityTokenProvider("jwt"),
                BaseUrl = "https://api.anthropic.com",
                HttpClient = httpClient,
            }
        );

        var ex = await Assert.ThrowsAsync<WorkloadIdentityException>(async () =>
            await creds.GetTokenAsync()
        );
        Assert.Contains("Ensure your federation rule matches your identity token", ex.Message);
        Assert.Contains("ANTHROPIC_WORKSPACE_ID", ex.Message);
        Assert.Contains("View your authentication events", ex.Message);
    }

    [Fact]
    public async Task ExchangeToken_401WithWorkspaceIdSet_OmitsWorkspaceIdHint()
    {
        // When workspace_id is already set, the workspace_id remediation is noise —
        // but the federation-rule and auth-event guidance still applies.
        var handler = new FakeHandler(_ => new HttpResponseMessage(HttpStatusCode.Unauthorized)
        {
            Content = new StringContent(
                "{\"error\":\"unauthorized\"}",
                Encoding.UTF8,
                "application/json"
            ),
        });

        using var httpClient = new HttpClient(handler);
        using var creds = new WorkloadIdentityCredentials(
            new WorkloadIdentityOptions
            {
                FederationRuleId = "fdrl_01test",
                OrganizationId = "org",
                WorkspaceId = "wrkspc_x",
                IdentityTokenProvider = new StaticIdentityTokenProvider("jwt"),
                BaseUrl = "https://api.anthropic.com",
                HttpClient = httpClient,
            }
        );

        var ex = await Assert.ThrowsAsync<WorkloadIdentityException>(async () =>
            await creds.GetTokenAsync()
        );
        Assert.Contains("Ensure your federation rule", ex.Message);
        Assert.Contains("View your authentication events", ex.Message);
        Assert.DoesNotContain("ANTHROPIC_WORKSPACE_ID", ex.Message);
    }

    [Fact]
    public async Task ExchangeToken_Non401WithoutWorkspaceId_OmitsHint()
    {
        // The hint is 401-specific; a 5xx or 400 shouldn't suggest a config change.
        var handler = new FakeHandler(_ => new HttpResponseMessage(
            HttpStatusCode.InternalServerError
        )
        {
            Content = new StringContent(
                "{\"error\":\"server_error\"}",
                Encoding.UTF8,
                "application/json"
            ),
        });

        using var httpClient = new HttpClient(handler);
        using var creds = new WorkloadIdentityCredentials(
            new WorkloadIdentityOptions
            {
                FederationRuleId = "fdrl_01test",
                OrganizationId = "org",
                IdentityTokenProvider = new StaticIdentityTokenProvider("jwt"),
                BaseUrl = "https://api.anthropic.com",
                HttpClient = httpClient,
            }
        );

        var ex = await Assert.ThrowsAsync<WorkloadIdentityException>(async () =>
            await creds.GetTokenAsync()
        );
        Assert.DoesNotContain("Ensure your federation rule", ex.Message);
        Assert.DoesNotContain("ANTHROPIC_WORKSPACE_ID", ex.Message);
        Assert.DoesNotContain("View your authentication events", ex.Message);
    }

    [Fact]
    public async Task ExchangeToken_DroppedConnection_ThrowsIOException()
    {
        var cause = new HttpRequestException("reset");
        using var httpClient = new HttpClient(
            new FakeHandler(_ => Task.FromException<HttpResponseMessage>(cause))
        );
        using var creds = new WorkloadIdentityCredentials(
            new WorkloadIdentityOptions
            {
                FederationRuleId = "fdrl_01test",
                IdentityTokenProvider = new StaticIdentityTokenProvider("jwt"),
                BaseUrl = "https://api.anthropic.com",
                HttpClient = httpClient,
            }
        );

        var ex = await Assert.ThrowsAsync<AnthropicIOException>(async () =>
            await creds.GetTokenAsync(cancellationToken: TestContext.Current.CancellationToken)
        );
        Assert.Same(cause, ex.InnerException);
    }

    [Fact]
    public async Task ExchangeToken_DroppedResponseBody_ThrowsIOException()
    {
        using var httpClient = new HttpClient(
            new FakeHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new DroppedContent(),
            })
        );
        using var creds = new WorkloadIdentityCredentials(
            new WorkloadIdentityOptions
            {
                FederationRuleId = "fdrl_01test",
                IdentityTokenProvider = new StaticIdentityTokenProvider("jwt"),
                BaseUrl = "https://api.anthropic.com",
                HttpClient = httpClient,
            }
        );

        await Assert.ThrowsAsync<AnthropicIOException>(async () =>
            await creds.GetTokenAsync(cancellationToken: TestContext.Current.CancellationToken)
        );
    }

    [Fact]
    public async Task ExchangeToken_RejectsNonBearerTokenType()
    {
        var handler = new FakeHandler(_ =>
        {
            var json = JsonSerializer.Serialize(
                new
                {
                    access_token = "x",
                    token_type = "mac",
                    expires_in = 3600,
                }
            );
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json"),
            };
        });

        using var httpClient = new HttpClient(handler);
        using var creds = new WorkloadIdentityCredentials(
            new WorkloadIdentityOptions
            {
                FederationRuleId = "fdrl_01test",
                IdentityTokenProvider = new StaticIdentityTokenProvider("jwt"),
                BaseUrl = "https://api.anthropic.com",
                HttpClient = httpClient,
            }
        );

        var ex = await Assert.ThrowsAsync<WorkloadIdentityException>(async () =>
            await creds.GetTokenAsync()
        );
        Assert.Contains("token_type", ex.Message);
        Assert.Contains("mac", ex.Message);
    }

    [Fact]
    public async Task ExchangeToken_AllowsMissingTokenType()
    {
        // No token_type field — must be tolerated.
        var handler = new FakeHandler(_ => OkTokenResponse());

        using var httpClient = new HttpClient(handler);
        using var creds = new WorkloadIdentityCredentials(
            new WorkloadIdentityOptions
            {
                FederationRuleId = "fdrl_01test",
                IdentityTokenProvider = new StaticIdentityTokenProvider("jwt"),
                BaseUrl = "https://api.anthropic.com",
                HttpClient = httpClient,
            }
        );

        var token = await creds.GetTokenAsync();
        Assert.Equal("sk-ant-oat01-test", token.Token);
    }

    [Fact]
    public async Task ExchangeToken_AcceptsBearerCaseInsensitive()
    {
        var handler = new FakeHandler(_ =>
        {
            var json = JsonSerializer.Serialize(
                new
                {
                    access_token = "x",
                    token_type = "bearer",
                    expires_in = 3600,
                }
            );
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json"),
            };
        });

        using var httpClient = new HttpClient(handler);
        using var creds = new WorkloadIdentityCredentials(
            new WorkloadIdentityOptions
            {
                FederationRuleId = "fdrl_01test",
                IdentityTokenProvider = new StaticIdentityTokenProvider("jwt"),
                BaseUrl = "https://api.anthropic.com",
                HttpClient = httpClient,
            }
        );

        var token = await creds.GetTokenAsync();
        Assert.Equal("x", token.Token);
    }

    [Fact]
    public void RejectsHttpBaseUrl()
    {
        Assert.Throws<ArgumentException>(() =>
            new WorkloadIdentityCredentials(
                new WorkloadIdentityOptions
                {
                    FederationRuleId = "fdrl_01test",
                    IdentityTokenProvider = new StaticIdentityTokenProvider("jwt"),
                    BaseUrl = "http://evil.example.com",
                }
            )
        );
    }

    [Fact]
    public void AllowsLocalhostHttp()
    {
        using var creds = new WorkloadIdentityCredentials(
            new WorkloadIdentityOptions
            {
                FederationRuleId = "fdrl_01test",
                IdentityTokenProvider = new StaticIdentityTokenProvider("jwt"),
                BaseUrl = "http://localhost:4010",
            }
        );
    }

    [Fact]
    public async Task GetTokenAsync_AlwaysExchangesFresh()
    {
        // WorkloadIdentityCredentials does not cache internally; the client wraps it
        // in a TokenCache. Every direct call performs a fresh exchange.
        var callCount = 0;
        var handler = new FakeHandler(_ =>
        {
            callCount++;
            var json = JsonSerializer.Serialize(
                new { access_token = $"tok-{callCount}", expires_in = 600 }
            );
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json"),
            };
        });

        using var httpClient = new HttpClient(handler);
        using var creds = new WorkloadIdentityCredentials(
            new WorkloadIdentityOptions
            {
                FederationRuleId = "fdrl_01test",
                IdentityTokenProvider = new StaticIdentityTokenProvider("jwt"),
                BaseUrl = "https://api.anthropic.com",
                HttpClient = httpClient,
            }
        );

        var token1 = await creds.GetTokenAsync();
        Assert.Equal("tok-1", token1.Token);

        var token2 = await creds.GetTokenAsync();
        Assert.Equal("tok-2", token2.Token);
    }
}
