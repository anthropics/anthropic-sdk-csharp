using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Core.SecureFileSystem;
using Anthropic.Exceptions;

namespace Anthropic.Credentials;

/// <summary>
/// Reads cached OAuth tokens from a credentials file on disk and handles refresh_token
/// exchanges when the access token has expired.
///
/// <para>On Linux and macOS, a file that other users can access is refused.</para>
/// </summary>
public sealed class CredentialsFileProvider : IAccessTokenProvider
{
    // Per-file lock prevents concurrent refresh races when multiple CredentialsFileProvider
    // instances (or callers) target the same credentials file within one process.
    private static readonly ConcurrentDictionary<string, SemaphoreSlim> s_fileLocks = new();

    private readonly string _credentialsFilePath;
    private readonly string _tokenEndpointUrl;
    private readonly string? _clientId;
    private readonly HttpClient _tokenHttpClient;
    private readonly bool _ownsHttpClient;

    // The file's token this provider last returned. Unchanged when a refresh can't be saved.
    private volatile string? _lastServedToken;

    public CredentialsFileProvider(
        string credentialsFilePath,
        string? baseUrl = null,
        HttpClient? httpClient = null,
        string? clientId = null
    )
    {
        _credentialsFilePath =
            credentialsFilePath ?? throw new ArgumentNullException(nameof(credentialsFilePath));
        _clientId = clientId;

        var effectiveBaseUrl = baseUrl ?? EnvironmentUrl.Production;
        SecurityHelpers.EnforceHttps(effectiveBaseUrl);
        _tokenEndpointUrl = effectiveBaseUrl.TrimEnd('/') + CredentialsConstants.TokenEndpointPath;

        if (httpClient != null)
        {
            _tokenHttpClient = httpClient;
            _ownsHttpClient = false;
        }
        else
        {
            _tokenHttpClient = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false });
            _ownsHttpClient = true;
        }
    }

    public async ValueTask<AccessToken> GetTokenAsync(
        bool forceRefresh = false,
        CancellationToken cancellationToken = default
    )
    {
        return await LoadOrRefreshAsync(forceRefresh, cancellationToken).ConfigureAwait(false);
    }

    private async Task<AccessToken> LoadOrRefreshAsync(
        bool forceRefresh,
        CancellationToken cancellationToken
    )
    {
        var data = await ReadCredentialsFileAsync().ConfigureAwait(false);

        if (data.AccessToken == null)
        {
            throw new WorkloadIdentityException(
                $"Credentials file {_credentialsFilePath} does not contain an access_token."
            );
        }

        // If the token has not expired, return it. On forceRefresh (after a 401), return it only
        // if another process has replaced the rejected one, since a refresh would revoke it.
        var rejectedToken = forceRefresh ? _lastServedToken ?? data.AccessToken : null;
        if (data.AccessToken != rejectedToken)
        {
            if (data.ExpiresAt != null)
            {
                var remaining = data.ExpiresAt.Value - DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                if (remaining > CredentialsConstants.MandatoryRefreshSeconds)
                {
                    return Serve(data.AccessToken, data.ExpiresAt);
                }
            }
            else
            {
                // No expiration — treat as valid
                return Serve(data.AccessToken, null);
            }
        }

        // Token expired or about to expire: acquire per-file lock so that concurrent
        // callers sharing the same credentials file don't race on read-refresh-write.
        var fileLock = s_fileLocks.GetOrAdd(_credentialsFilePath, _ => new SemaphoreSlim(1, 1));
        await fileLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            // Re-read: another caller may have already refreshed the token while we waited.
            data = await ReadCredentialsFileAsync().ConfigureAwait(false);
            if (data.AccessToken != rejectedToken && data.AccessToken != null)
            {
                var remaining = data.ExpiresAt - DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                if (remaining is null or > CredentialsConstants.MandatoryRefreshSeconds)
                {
                    return Serve(data.AccessToken, data.ExpiresAt);
                }
            }

            if (data.RefreshToken == null)
            {
                throw new WorkloadIdentityException(
                    $"Access token in {_credentialsFilePath} is expired and no refresh_token is available."
                );
            }

            return await RefreshTokenAsync(data, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            fileLock.Release();
        }
    }

    private AccessToken Serve(string accessToken, long? expiresAt)
    {
        _lastServedToken = accessToken;
        return new AccessToken(accessToken, expiresAt);
    }

    private async Task<CredentialsFileData> ReadCredentialsFileAsync()
    {
        byte[]? bytes;
        try
        {
            bytes = await SecureFs
                .ReadSecretFileAsync(TrustedPath.Trust(_credentialsFilePath))
                .ConfigureAwait(false);
        }
        catch (SecureFsException ex)
        {
            throw SecurityHelpers.ReadFailure("credentials file", ex);
        }
        if (bytes == null)
        {
            throw new FileNotFoundException(
                $"Credentials file not found: {_credentialsFilePath}",
                _credentialsFilePath
            );
        }

        CredentialsFileData? data;
        try
        {
            data = JsonSerializer.Deserialize<CredentialsFileData>(
                SecurityHelpers.Decode(bytes),
                CredentialsFileData.JsonOptions
            );
        }
        catch (JsonException ex)
        {
            throw new WorkloadIdentityException(
                $"Failed to parse credentials file {_credentialsFilePath}.",
                ex
            );
        }
        if (data == null)
        {
            throw new WorkloadIdentityException(
                $"Failed to parse credentials file: {_credentialsFilePath}"
            );
        }

        if (data.Type != "oauth_token" && data.Type != "access_token")
        {
            throw new WorkloadIdentityException(
                $"Unexpected credentials type '{data.Type}' in {_credentialsFilePath}. "
                    + "Expected 'oauth_token' or 'access_token'."
            );
        }

        return data;
    }

    private async Task<AccessToken> RefreshTokenAsync(
        CredentialsFileData data,
        CancellationToken cancellationToken
    )
    {
        var refreshToken = data.RefreshToken!;

        var requestBody = new Dictionary<string, string>
        {
            ["grant_type"] = CredentialsConstants.RefreshTokenGrantType,
            ["refresh_token"] = refreshToken,
        };

        if (_clientId != null)
        {
            requestBody["client_id"] = _clientId;
        }

        var jsonContent = JsonSerializer.Serialize(requestBody);
        using var request = new HttpRequestMessage(HttpMethod.Post, _tokenEndpointUrl)
        {
            Content = new StringContent(jsonContent, Encoding.UTF8, "application/json"),
        };

        // Refresh uses oauth beta only (NOT the federation beta)
        request.Headers.TryAddWithoutValidation(
            "anthropic-beta",
            CredentialsConstants.RefreshBetaValue
        );

        HttpResponseMessage response;
        try
        {
            response = await _tokenHttpClient
                .SendAsync(request, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (HttpRequestException ex)
        {
            throw new AnthropicIOException(request.RequestUri, ex);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new WorkloadIdentityException("Token endpoint request timed out.", ex);
        }

        using (response)
        {
            var responseBody = await response
                .Content
#if NET
                .ReadAsStringAsync(cancellationToken)
#else
            .ReadAsStringAsync()
#endif
                .ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                var redacted = SecurityHelpers.RedactErrorBody(responseBody);
                throw new WorkloadIdentityException(
                    $"Token refresh failed with status {(int)response.StatusCode}: {redacted}",
                    response.StatusCode,
                    redacted
                );
            }

            var tokenResponse = ParseTokenResponse(responseBody, out string? newRefreshToken);

            // Write the refreshed token back to the credentials file. Mutate the
            // deserialized instance so unknown fields captured via [JsonExtensionData]
            // round-trip rather than being dropped. A write failure must not discard
            // the just-obtained token — warn and serve it from memory.
            try
            {
                await WriteRefreshedCredentialsAsync(
                        data,
                        tokenResponse,
                        newRefreshToken ?? refreshToken
                    )
                    .ConfigureAwait(false);
                _lastServedToken = tokenResponse.Token;
            }
            catch (SecureFsException ex)
            {
                Console.Error.WriteLine(
                    $"anthropic: failed to persist refreshed credentials: {ex.Message}. "
                        + "Token will be used in-memory only."
                );
            }

            return tokenResponse;
        }
    }

    private static AccessToken ParseTokenResponse(string responseBody, out string? newRefreshToken)
    {
        var root = SecurityHelpers.DeserializeTokenResponse(responseBody);

        SecurityHelpers.RequireBearerTokenType(root);

        if (
            !root.TryGetProperty("access_token", out var accessTokenElement)
            || accessTokenElement.ValueKind != JsonValueKind.String
        )
        {
            throw new WorkloadIdentityException(
                "Token refresh response missing 'access_token' field."
            );
        }

        var accessToken =
            accessTokenElement.GetString()
            ?? throw new WorkloadIdentityException(
                "Token refresh response 'access_token' is null."
            );

        var expiresAt = SecurityHelpers.ParseExpiresIn(root);

        if (
            root.TryGetProperty("refresh_token", out var rtElement)
            && rtElement.ValueKind == JsonValueKind.String
        )
        {
            newRefreshToken = rtElement.GetString();
        }
        else
        {
            newRefreshToken = null;
        }

        return new AccessToken(accessToken, expiresAt);
    }

    private async Task WriteRefreshedCredentialsAsync(
        CredentialsFileData existing,
        AccessToken token,
        string refreshToken
    )
    {
        existing.Version = "1.0";
        existing.Type = "oauth_token";
        existing.AccessToken = token.Token;
        existing.ExpiresAt = token.ExpiresAt;
        existing.RefreshToken = refreshToken;

        var json = JsonSerializer.SerializeToUtf8Bytes(existing, CredentialsFileData.JsonOptions);
        await SecureFs
            .WriteSecretFileAsync(TrustedPath.Trust(_credentialsFilePath), json)
            .ConfigureAwait(false);
    }

    public void Dispose()
    {
        if (_ownsHttpClient)
        {
            _tokenHttpClient.Dispose();
        }
    }
}
