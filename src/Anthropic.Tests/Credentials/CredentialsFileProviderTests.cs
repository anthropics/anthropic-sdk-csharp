#pragma warning disable xUnit1051
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core.SecureFileSystem;
using Anthropic.Credentials;
using Anthropic.Exceptions;

namespace Anthropic.Tests.Credentials;

[Collection("console stderr")]
public class CredentialsFileProviderTests : IDisposable
{
    private readonly string _tempDir;

    public CredentialsFileProviderTests()
    {
        _tempDir = Path.Combine(
            Path.GetTempPath(),
            "anthropic_test_" + Guid.NewGuid().ToString("N")
        );
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        try
        {
            Directory.Delete(_tempDir, true);
        }
        catch
        {
            // best effort
        }
        GC.SuppressFinalize(this);
    }

    private string WriteCredentialsFile(object data)
    {
        var path = Path.Combine(_tempDir, "credentials.json");
        OwnerOnlyFile.Write(path, JsonSerializer.Serialize(data));
        return path;
    }

    [Fact]
    public async Task ReadsValidCredentialsFile()
    {
        var path = WriteCredentialsFile(
            new
            {
                version = "1.0",
                type = "oauth_token",
                access_token = "sk-ant-oat01-test",
                expires_at = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 600,
            }
        );

        using var provider = new CredentialsFileProvider(path, "https://api.anthropic.com");

        var token = await provider.GetTokenAsync();

        Assert.Equal("sk-ant-oat01-test", token.Token);
    }

    [Fact]
    public async Task ReadsAccessTokenTypeCredentialsFile()
    {
        var path = WriteCredentialsFile(
            new
            {
                type = "access_token",
                access_token = "sk-ant-cached-test",
                expires_at = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 600,
                refresh_token = "rt-test",
            }
        );

        using var provider = new CredentialsFileProvider(path, "https://api.anthropic.com");

        var token = await provider.GetTokenAsync();

        Assert.Equal("sk-ant-cached-test", token.Token);
    }

    [Fact]
    public async Task ThrowsOnUnknownCredentialsType()
    {
        var path = WriteCredentialsFile(
            new
            {
                type = "api_key",
                access_token = "sk-ant-test",
                expires_at = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 600,
            }
        );

        using var provider = new CredentialsFileProvider(path, "https://api.anthropic.com");

        var exception = await Assert.ThrowsAsync<WorkloadIdentityException>(async () =>
            await provider.GetTokenAsync()
        );

        Assert.Contains("Unexpected credentials type 'api_key'", exception.Message);
    }

    [Fact]
    public async Task RefreshesExpiredToken()
    {
        var path = WriteCredentialsFile(
            new
            {
                version = "1.0",
                type = "oauth_token",
                access_token = "expired-token",
                expires_at = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 100,
                refresh_token = "refresh-tok",
            }
        );

        string? capturedBody = null;
        var handler = new FakeHandler(async req =>
        {
            capturedBody = await req.Content!.ReadAsStringAsync();
            var json = JsonSerializer.Serialize(
                new
                {
                    access_token = "refreshed-token",
                    expires_in = 600,
                    refresh_token = "new-refresh-tok",
                }
            );
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json"),
            };
        });

        using var httpClient = new HttpClient(handler);
        using var provider = new CredentialsFileProvider(
            path,
            "https://api.anthropic.com",
            httpClient
        );

        var token = await provider.GetTokenAsync();

        Assert.Equal("refreshed-token", token.Token);

        // Verify refresh request body
        Assert.NotNull(capturedBody);
        using var doc = JsonDocument.Parse(capturedBody!);
        Assert.Equal("refresh_token", doc.RootElement.GetProperty("grant_type").GetString());
        Assert.Equal("refresh-tok", doc.RootElement.GetProperty("refresh_token").GetString());

        // Verify refresh request uses oauth beta only (NOT federation)
        var tokenRequest = handler.Requests[0];
        var betaHeader = string.Join(",", tokenRequest.Headers.GetValues("anthropic-beta"));
        Assert.Contains("oauth-2025-04-20", betaHeader);
        Assert.DoesNotContain("oidc-federation", betaHeader);
    }

    [Fact]
    public async Task Refresh_DoesNotFollowRedirects()
    {
        var path = WriteCredentialsFile(
            new
            {
                version = "1.0",
                type = "oauth_token",
                access_token = "expired-token",
                expires_at = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 100,
                refresh_token = "refresh-tok",
            }
        );

        using var server = new RedirectingServer();
        using var provider = new CredentialsFileProvider(path, server.BaseUrl);

        var ex = await Assert.ThrowsAsync<WorkloadIdentityException>(async () =>
            await provider.GetTokenAsync()
        );
        Assert.Equal(HttpStatusCode.TemporaryRedirect, ex.StatusCode);
    }

    [Fact]
    public async Task Refresh_DroppedConnection_ThrowsIOException()
    {
        var path = WriteCredentialsFile(
            new
            {
                version = "1.0",
                type = "oauth_token",
                access_token = "expired-token",
                expires_at = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 100,
                refresh_token = "refresh-tok",
            }
        );

        var cause = new HttpRequestException("reset");
        using var httpClient = new HttpClient(
            new FakeHandler(_ => Task.FromException<HttpResponseMessage>(cause))
        );
        using var provider = new CredentialsFileProvider(
            path,
            "https://api.anthropic.com",
            httpClient: httpClient
        );

        var ex = await Assert.ThrowsAsync<AnthropicIOException>(async () =>
            await provider.GetTokenAsync(cancellationToken: TestContext.Current.CancellationToken)
        );
        Assert.Same(cause, ex.InnerException);
    }

    [Fact]
    public async Task Refresh_DroppedResponseBody_ThrowsIOException()
    {
        var path = WriteCredentialsFile(
            new
            {
                version = "1.0",
                type = "oauth_token",
                access_token = "expired-token",
                expires_at = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 100,
                refresh_token = "refresh-tok",
            }
        );

        using var httpClient = new HttpClient(
            new FakeHandler(_ =>
                Task.FromResult(
                    new HttpResponseMessage(HttpStatusCode.OK) { Content = new DroppedContent() }
                )
            )
        );
        using var provider = new CredentialsFileProvider(
            path,
            "https://api.anthropic.com",
            httpClient: httpClient
        );

        await Assert.ThrowsAsync<AnthropicIOException>(async () =>
            await provider.GetTokenAsync(cancellationToken: TestContext.Current.CancellationToken)
        );
    }

    [Fact]
    public async Task ThrowsWhenFileNotFound()
    {
        var missing = Path.Combine(_tempDir, "does-not-exist.json");
        using var provider = new CredentialsFileProvider(missing, "https://api.anthropic.com");

        await Assert.ThrowsAsync<FileNotFoundException>(async () => await provider.GetTokenAsync());
    }

#if NET
    [Theory]
    [InlineData(UnixFileMode.UserRead | UnixFileMode.GroupRead, "chmod 600")]
    [InlineData(UnixFileMode.None, "EACCES")]
    public async Task ThrowsOnWrongMode(UnixFileMode mode, string error)
    {
        if (
            OperatingSystem.IsWindows()
            || (mode == UnixFileMode.None && Environment.IsPrivilegedProcess)
        )
        {
            return;
        }

        var path = WriteCredentialsFile(new { type = "oauth_token", access_token = "tok" });
        File.SetUnixFileMode(path, mode);

        using var provider = new CredentialsFileProvider(path, "https://api.anthropic.com");

        var exception = await Assert.ThrowsAsync<WorkloadIdentityException>(async () =>
            await provider.GetTokenAsync(cancellationToken: TestContext.Current.CancellationToken)
        );

        Assert.Contains(error, exception.Message);
        Assert.IsType<SecureFsException>(exception.InnerException);
    }

    [Fact]
    public async Task ThrowsRetryableExceptionOnIOError()
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        // A file that only its owner can access, and whose first byte can't be read.
        using var provider = new CredentialsFileProvider("/proc/self/mem");

        await Assert.ThrowsAsync<AnthropicIOException>(async () =>
            await provider.GetTokenAsync(cancellationToken: TestContext.Current.CancellationToken)
        );
    }
#endif

    [Fact]
    public async Task ThrowsWhenExpiredAndNoRefreshToken()
    {
        var path = WriteCredentialsFile(
            new
            {
                version = "1.0",
                type = "oauth_token",
                access_token = "expired",
                expires_at = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 100,
            }
        );

        using var provider = new CredentialsFileProvider(path, "https://api.anthropic.com");

        await Assert.ThrowsAsync<WorkloadIdentityException>(async () =>
            await provider.GetTokenAsync()
        );
    }

    [Fact]
    public async Task ForceRefresh_SkipsValidTokenAndRefreshes()
    {
        // On-disk token is unexpired, but forceRefresh=true should still hit the
        // refresh endpoint (the server just rejected this token with a 401).
        var path = WriteCredentialsFile(
            new
            {
                version = "1.0",
                type = "oauth_token",
                access_token = "rejected-but-unexpired",
                expires_at = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 600,
                refresh_token = "refresh-tok",
            }
        );

        var handler = new FakeHandler(_ =>
        {
            var json = JsonSerializer.Serialize(
                new { access_token = "force-refreshed", expires_in = 600 }
            );
            return Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json"),
                }
            );
        });

        using var httpClient = new HttpClient(handler);
        using var provider = new CredentialsFileProvider(
            path,
            "https://api.anthropic.com",
            httpClient
        );

        // Normal call returns the on-disk token without contacting the server.
        var t1 = await provider.GetTokenAsync();
        Assert.Equal("rejected-but-unexpired", t1.Token);
        Assert.Empty(handler.Requests);

        // Force-refresh bypasses the short-circuit.
        var t2 = await provider.GetTokenAsync(forceRefresh: true);
        Assert.Equal("force-refreshed", t2.Token);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task ForceRefresh_UsesTokenAnotherProcessWrote_UntilItIsRejectedToo()
    {
        var ct = TestContext.Current.CancellationToken;
        var path = WriteTokens("at-1", expiresIn: 600, "rt-1");
        var spent = new List<string?>();
        using var httpClient = new HttpClient(RecordingRefreshHandler(spent));
        using var provider = new CredentialsFileProvider(
            path,
            "https://api.anthropic.com",
            httpClient
        );
        await provider.GetTokenAsync(cancellationToken: ct);

        WriteTokens("at-2", expiresIn: 600, "rt-2");

        Assert.Equal("at-2", (await provider.GetTokenAsync(forceRefresh: true, ct)).Token);
        Assert.Empty(spent);

        Assert.Equal("refreshed-1", (await provider.GetTokenAsync(forceRefresh: true, ct)).Token);
        Assert.Equal("refreshed-2", (await provider.GetTokenAsync(forceRefresh: true, ct)).Token);
        Assert.Equal(["rt-2", "rotated-1"], spent);
    }

    [Fact]
    public async Task CachedTokenFromAnotherProcess_NearExpiry_IsKeptAfterLateRejection()
    {
        var ct = TestContext.Current.CancellationToken;
        var path = WriteTokens("at-2", expiresIn: 100, "rt-2");
        var spent = new List<string?>();
        using var httpClient = new HttpClient(RecordingRefreshHandler(spent));
        using var cache = new TokenCache(
            new CredentialsFileProvider(path, "https://api.anthropic.com", httpClient)
        );
        await cache.GetTokenAsync(cancellationToken: ct);

        var token = await cache.ReplaceAsync("at-1", ct);

        Assert.Equal("at-2", token.Token);
        Assert.Empty(spent);
    }

    [Fact]
    public async Task ForceRefresh_OnFirstCall_Refreshes()
    {
        var ct = TestContext.Current.CancellationToken;
        var path = WriteTokens("at-1", expiresIn: 600, "rt-1");
        using var httpClient = new HttpClient(RecordingRefreshHandler([]));
        using var provider = new CredentialsFileProvider(
            path,
            "https://api.anthropic.com",
            httpClient
        );

        Assert.Equal("refreshed-1", (await provider.GetTokenAsync(forceRefresh: true, ct)).Token);
    }

    [Fact]
    public async Task ForceRefresh_ExpiredTokenFromAnotherProcess_RefreshesWithItsRefreshToken()
    {
        var ct = TestContext.Current.CancellationToken;
        var path = WriteTokens("at-1", expiresIn: 600, "rt-1");
        var spent = new List<string?>();
        using var httpClient = new HttpClient(RecordingRefreshHandler(spent));
        using var provider = new CredentialsFileProvider(
            path,
            "https://api.anthropic.com",
            httpClient
        );
        await provider.GetTokenAsync(cancellationToken: ct);

        WriteTokens("at-2", expiresIn: -100, "rt-2");

        Assert.Equal("refreshed-1", (await provider.GetTokenAsync(forceRefresh: true, ct)).Token);
        Assert.Equal(["rt-2"], spent);
    }

    [Theory]
    [InlineData(600)]
    [InlineData(null)]
    public async Task ForceRefresh_NoRefreshToken_UsesTokenAnotherProcessWrote(int? expiresIn)
    {
        var ct = TestContext.Current.CancellationToken;
        var path = WriteTokens("at-1", expiresIn, refreshToken: null);
        using var provider = new CredentialsFileProvider(path, "https://api.anthropic.com");
        await provider.GetTokenAsync(cancellationToken: ct);

        WriteTokens("at-2", expiresIn, refreshToken: null);

        Assert.Equal("at-2", (await provider.GetTokenAsync(forceRefresh: true, ct)).Token);

        var ex = await Assert.ThrowsAsync<WorkloadIdentityException>(async () =>
            await provider.GetTokenAsync(forceRefresh: true, ct)
        );
        Assert.DoesNotContain("at-2", ex.ToString());
    }

    [Fact]
    public async Task ForceRefresh_TwoProvidersOnOneFile_RefreshOnce()
    {
        var ct = TestContext.Current.CancellationToken;
        var path = WriteTokens("at-1", expiresIn: 600, "rt-1");
        var spent = new List<string?>();
        var gate = new TaskCompletionSource<bool>();
        using var httpClient = new HttpClient(RecordingRefreshHandler(spent, gate.Task));
        using var first = new CredentialsFileProvider(
            path,
            "https://api.anthropic.com",
            httpClient
        );
        using var second = new CredentialsFileProvider(
            path,
            "https://api.anthropic.com",
            httpClient
        );
        await first.GetTokenAsync(cancellationToken: ct);
        await second.GetTokenAsync(cancellationToken: ct);

        var firstToken = first.GetTokenAsync(forceRefresh: true, ct).AsTask();
        var secondToken = second.GetTokenAsync(forceRefresh: true, ct).AsTask();
        gate.SetResult(true);

        Assert.All(
            await Task.WhenAll(firstToken, secondToken),
            t => Assert.Equal("refreshed-1", t.Token)
        );
        Assert.Equal(["rt-1"], spent);
    }

    [Theory]
    [InlineData(true, null)]
    [InlineData(true, "rt-2")]
    [InlineData(false, null)]
    [InlineData(false, "rt-2")]
    public async Task TokenWithNoExpiry_WrittenDuringTheWaitForTheFileLock_IsServed(
        bool forceRefresh,
        string? refreshToken
    )
    {
        var ct = TestContext.Current.CancellationToken;
        var path = WriteTokens("at-1", expiresIn: forceRefresh ? 600 : -100, "rt-1");
        var refreshing = new TaskCompletionSource<bool>();
        var gate = new TaskCompletionSource<bool>();
        var handler = new FakeHandler(async _ =>
        {
            refreshing.TrySetResult(true);
            await gate.Task;
            return new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent("{\"error\":\"invalid_grant\"}"),
            };
        });
        using var httpClient = new HttpClient(handler);
        using var holder = new CredentialsFileProvider(
            path,
            "https://api.anthropic.com",
            httpClient
        );
        using var waiter = new CredentialsFileProvider(
            path,
            "https://api.anthropic.com",
            httpClient
        );

        if (forceRefresh)
        {
            await waiter.GetTokenAsync(cancellationToken: ct);
        }
        var holderToken = holder.GetTokenAsync(forceRefresh, ct).AsTask();
        await refreshing.Task;
        var waiterToken = waiter.GetTokenAsync(forceRefresh, ct).AsTask();
        // Long enough for the waiter to reach the lock. The test passes even if it doesn't.
        await Task.Delay(100, ct);
        WriteTokens("at-2", expiresIn: null, refreshToken);
        gate.SetResult(true);

        await Assert.ThrowsAsync<WorkloadIdentityException>(() => holderToken);
        Assert.Equal("at-2", (await waiterToken).Token);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task Refresh_WritesUpdatedCredentialsFile()
    {
        var path = WriteCredentialsFile(
            new
            {
                version = "1.0",
                type = "oauth_token",
                access_token = "expired-token",
                expires_at = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 100,
                refresh_token = "rt-original",
            }
        );

        var handler = OkRefreshHandler(
            new
            {
                access_token = "at-new",
                expires_in = 3600,
                refresh_token = "rt-rotated",
            }
        );

        using var httpClient = new HttpClient(handler);
        using var provider = new CredentialsFileProvider(
            path,
            "https://api.anthropic.com",
            httpClient
        );

        var beforeRefresh = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var token = await provider.GetTokenAsync();
        Assert.Equal("at-new", token.Token);

        // Read what was written back to disk.
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        var root = doc.RootElement;
        Assert.Equal("1.0", root.GetProperty("version").GetString());
        Assert.Equal("oauth_token", root.GetProperty("type").GetString());
        Assert.Equal("at-new", root.GetProperty("access_token").GetString());
        Assert.Equal("rt-rotated", root.GetProperty("refresh_token").GetString());

        var expiresAt = root.GetProperty("expires_at").GetInt64();
        Assert.InRange(expiresAt, beforeRefresh + 3600 - 60, beforeRefresh + 3600 + 60);
    }

    [Fact]
    public async Task Refresh_PreservesRefreshTokenWhenResponseOmitsIt()
    {
        var path = WriteCredentialsFile(
            new
            {
                version = "1.0",
                type = "oauth_token",
                access_token = "expired-token",
                expires_at = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 100,
                refresh_token = "rt-original",
            }
        );

        // Server response intentionally omits refresh_token.
        var handler = OkRefreshHandler(new { access_token = "at-new", expires_in = 3600 });

        using var httpClient = new HttpClient(handler);
        using var provider = new CredentialsFileProvider(
            path,
            "https://api.anthropic.com",
            httpClient
        );

        await provider.GetTokenAsync();

        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        var root = doc.RootElement;
        Assert.Equal("at-new", root.GetProperty("access_token").GetString());
        // The original refresh_token must be carried forward, not dropped.
        Assert.Equal("rt-original", root.GetProperty("refresh_token").GetString());
    }

#if NET
    [Fact]
    public async Task Refresh_PreservesRestrictiveFilePermissions()
    {
        if (!OperatingSystem.IsLinux() && !OperatingSystem.IsMacOS())
        {
            // POSIX file modes are not applicable on Windows.
            return;
        }

        var path = WriteCredentialsFile(
            new
            {
                version = "1.0",
                type = "oauth_token",
                access_token = "expired-token",
                expires_at = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 100,
                refresh_token = "rt-original",
            }
        );

        var handler = OkRefreshHandler(
            new
            {
                access_token = "at-new",
                expires_in = 3600,
                refresh_token = "rt-rotated",
            }
        );

        using var httpClient = new HttpClient(handler);
        using var provider = new CredentialsFileProvider(
            path,
            "https://api.anthropic.com",
            httpClient
        );

        await provider.GetTokenAsync();

        var mode = File.GetUnixFileMode(path);
        Assert.True(
            (mode & UnixFileMode.UserRead) != 0 && (mode & UnixFileMode.UserWrite) != 0,
            $"expected user rw, got {mode}"
        );
        const UnixFileMode forbidden =
            UnixFileMode.GroupRead
            | UnixFileMode.GroupWrite
            | UnixFileMode.OtherRead
            | UnixFileMode.OtherWrite;
        Assert.True(
            (mode & forbidden) == 0,
            $"credentials file is readable/writable by group or other after refresh: {mode}"
        );
    }
#endif

    [Fact]
    public async Task Refresh_SendsClientIdInRequestBody()
    {
        var path = WriteExpiredFixture();

        string? capturedBody = null;
        var handler = new FakeHandler(async req =>
        {
            capturedBody = await req.Content!.ReadAsStringAsync();
            return Ok(new { access_token = "at-new", expires_in = 3600 });
        });

        using var httpClient = new HttpClient(handler);
        using var provider = new CredentialsFileProvider(
            path,
            "https://api.anthropic.com",
            httpClient,
            clientId: "test-client-123"
        );

        await provider.GetTokenAsync();

        Assert.NotNull(capturedBody);
        using var doc = JsonDocument.Parse(capturedBody!);
        var root = doc.RootElement;
        Assert.Equal("refresh_token", root.GetProperty("grant_type").GetString());
        Assert.Equal("rt-original", root.GetProperty("refresh_token").GetString());
        Assert.Equal("test-client-123", root.GetProperty("client_id").GetString());
    }

    [Fact]
    public async Task Refresh_OmitsClientIdWhenNotConfigured()
    {
        var path = WriteExpiredFixture();

        string? capturedBody = null;
        var handler = new FakeHandler(async req =>
        {
            capturedBody = await req.Content!.ReadAsStringAsync();
            return Ok(new { access_token = "at-new", expires_in = 3600 });
        });

        using var httpClient = new HttpClient(handler);
        using var provider = new CredentialsFileProvider(
            path,
            "https://api.anthropic.com",
            httpClient,
            clientId: null
        );

        await provider.GetTokenAsync();

        Assert.NotNull(capturedBody);
        using var doc = JsonDocument.Parse(capturedBody!);
        Assert.False(
            doc.RootElement.TryGetProperty("client_id", out _),
            "client_id key should be omitted entirely when not configured"
        );
    }

    [Fact]
    public async Task Refresh_PreservesUnknownCredentialsFileKeys()
    {
        var path = WriteCredentialsFile(
            new
            {
                version = "1.0",
                type = "oauth_token",
                access_token = "expired-token",
                expires_at = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 100,
                refresh_token = "rt-original",
                scope = "read write",
                organization_uuid = "org-abc",
                account_email = "x@y.z",
                some_future_field = new { nested = true },
            }
        );

        var handler = OkRefreshHandler(
            new
            {
                access_token = "at-new",
                expires_in = 3600,
                refresh_token = "rt-rotated",
            }
        );

        using var httpClient = new HttpClient(handler);
        using var provider = new CredentialsFileProvider(
            path,
            "https://api.anthropic.com",
            httpClient
        );

        await provider.GetTokenAsync();

        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        var root = doc.RootElement;

        // Known fields updated.
        Assert.Equal("at-new", root.GetProperty("access_token").GetString());
        Assert.Equal("rt-rotated", root.GetProperty("refresh_token").GetString());

        // Unknown fields round-tripped.
        Assert.Equal("read write", root.GetProperty("scope").GetString());
        Assert.Equal("org-abc", root.GetProperty("organization_uuid").GetString());
        Assert.Equal("x@y.z", root.GetProperty("account_email").GetString());
        Assert.True(root.GetProperty("some_future_field").GetProperty("nested").GetBoolean());
    }

#if NET
    [Fact]
    public async Task Refresh_WriteFailure_StillReturnsToken()
    {
        if (!OperatingSystem.IsLinux() && !OperatingSystem.IsMacOS())
        {
            // POSIX-only fixture; on Windows the read-only-dir trick doesn't apply.
            return;
        }

        // Create the credentials file inside a subdirectory, then make that
        // directory read-only so the write of the refreshed file fails.
        var subdir = Path.Combine(_tempDir, "ro");
        var path = Path.Combine(subdir, "credentials.json");
        OwnerOnlyFile.Write(
            path,
            JsonSerializer.Serialize(
                new
                {
                    version = "1.0",
                    type = "oauth_token",
                    access_token = "expired-token",
                    expires_at = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 100,
                    refresh_token = "rt-original",
                }
            )
        );
        // Directory: r-x only — file is still readable, but creating the
        // sibling temp file fails.
        File.SetUnixFileMode(subdir, UnixFileMode.UserRead | UnixFileMode.UserExecute);

        var handler = OkRefreshHandler(new { access_token = "at-new", expires_in = 3600 });

        using var httpClient = new HttpClient(handler);
        using var provider = new CredentialsFileProvider(
            path,
            "https://api.anthropic.com",
            httpClient
        );

        var originalErr = Console.Error;
        var captured = new StringWriter();
        Console.SetError(captured);
        AccessToken token;
        try
        {
            token = await provider.GetTokenAsync();
        }
        finally
        {
            Console.SetError(originalErr);
            // Restore permissions so test cleanup can delete the directory.
            File.SetUnixFileMode(
                subdir,
                UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute
            );
        }

        // The fresh token is returned despite the persist failure.
        Assert.Equal("at-new", token.Token);
        Assert.Contains("failed to persist refreshed credentials", captured.ToString());
        Assert.Contains("in-memory only", captured.ToString());
    }

    [Fact]
    public async Task ForceRefresh_AfterWriteFailure_DoesNotGoBackToTheTokenInTheFile()
    {
        var ct = TestContext.Current.CancellationToken;
        if (!OperatingSystem.IsLinux() && !OperatingSystem.IsMacOS())
        {
            return;
        }

        var path = WriteTokens("at-1", expiresIn: 600, "rt-1");
        using var httpClient = new HttpClient(RecordingRefreshHandler([]));
        using var provider = new CredentialsFileProvider(
            path,
            "https://api.anthropic.com",
            httpClient
        );
        await provider.GetTokenAsync(cancellationToken: ct);

        var originalErr = Console.Error;
        Console.SetError(new StringWriter());
        File.SetUnixFileMode(_tempDir, UnixFileMode.UserRead | UnixFileMode.UserExecute);
        try
        {
            Assert.Equal(
                "refreshed-1",
                (await provider.GetTokenAsync(forceRefresh: true, ct)).Token
            );
            Assert.Equal(
                "refreshed-2",
                (await provider.GetTokenAsync(forceRefresh: true, ct)).Token
            );
        }
        finally
        {
            Console.SetError(originalErr);
            File.SetUnixFileMode(
                _tempDir,
                UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute
            );
        }
    }
#endif

    private string WriteTokens(string accessToken, int? expiresIn, string? refreshToken)
    {
        return WriteCredentialsFile(
            new
            {
                version = "1.0",
                type = "oauth_token",
                access_token = accessToken,
                expires_at = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + expiresIn,
                refresh_token = refreshToken,
            }
        );
    }

    private static FakeHandler RecordingRefreshHandler(List<string?> spent, Task? gate = null)
    {
        return new FakeHandler(async request =>
        {
            using var body = JsonDocument.Parse(await request.Content!.ReadAsStringAsync());
            spent.Add(body.RootElement.GetProperty("refresh_token").GetString());
            await (gate ?? Task.CompletedTask);
            return Ok(
                new
                {
                    access_token = $"refreshed-{spent.Count}",
                    expires_in = 600,
                    refresh_token = $"rotated-{spent.Count}",
                }
            );
        });
    }

    private string WriteExpiredFixture()
    {
        return WriteCredentialsFile(
            new
            {
                version = "1.0",
                type = "oauth_token",
                access_token = "expired-token",
                expires_at = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 100,
                refresh_token = "rt-original",
            }
        );
    }

    private static HttpResponseMessage Ok(object body)
    {
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(body),
                Encoding.UTF8,
                "application/json"
            ),
        };
    }

    private static FakeHandler OkRefreshHandler(object responseBody)
    {
        var json = JsonSerializer.Serialize(responseBody);
        return new FakeHandler(_ =>
            Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json"),
                }
            )
        );
    }

    private class FakeHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, Task<HttpResponseMessage>> _handler;
        public List<HttpRequestMessage> Requests { get; } = [];

        public FakeHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> handler)
        {
            _handler = handler;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            Requests.Add(request);
            return await _handler(request);
        }
    }
}
