using System.Diagnostics.CodeAnalysis;
using Amazon.Runtime;
using Anthropic.Core.Telemetry;

namespace Anthropic.Bedrock;

/// <summary>
/// Provides AWS private key-based credentials for authenticating requests to Amazon Bedrock's Anthropic models.
/// </summary>
/// <remarks>
/// This class implements the AWS Signature Version 4 signing process to authenticate HTTP requests
/// to Amazon Bedrock using AWS access key and secret key credentials. The credentials are applied
/// to each request by adding the necessary AWS authentication headers including the authorization
/// signature, date, and content hash.
/// </remarks>
public sealed class AnthropicBedrockPrivateKeyCredentials : IAnthropicBedrockCredentials
{
    /// <summary>
    /// Gets the Aws Region.
    /// </summary>
    public required string Region { get; init; }

    /// <summary>
    /// Gets the ApiSecret.
    /// </summary>
    public required string ApiSecret { get; init; }

    /// <summary>
    /// Gets the ApiKey.
    /// </summary>
    public required string ApiAccessKey { get; init; }

    /// <summary>
    /// Gets the session token of temporary credentials, or <c>null</c> for long-term ones.
    /// </summary>
    internal string? SessionToken { get; init; }

    internal static AnthropicBedrockPrivateKeyCredentials FromKeys(
        ImmutableCredentials keys,
        string region
    ) =>
        new()
        {
            ApiAccessKey = keys.AccessKey,
            ApiSecret = keys.SecretKey,
            SessionToken = keys.UseToken ? keys.Token : null,
            Region = region,
        };

    /// <inheritdoc />
    public async Task Apply(HttpRequestMessage requestMessage)
    {
        var now = DateTime.UtcNow;
        var amzDate = AWSSigner.ToAmzDate(now);
        requestMessage.Headers.TryAddWithoutValidation("x-amz-date", amzDate);
        var content = requestMessage.Content is null
            ? ""
            : await requestMessage.Content.ReadAsStringAsync().ConfigureAwait(false);
        var payloadHash = AWSSigner.CalculateHash(content);
        requestMessage.Headers.TryAddWithoutValidation("x-amz-content-sha256", payloadHash);
        if (SessionToken != null)
        {
            requestMessage.Headers.TryAddWithoutValidation("x-amz-security-token", SessionToken);
        }

        var authorizationHeader = AWSSigner.GetAuthorizationHeader(
            "bedrock",
            Region,
            requestMessage.Method.ToString(),
            requestMessage.RequestUri!,
            now,
            // The trace-context headers stay unsigned: an HTTP instrumentation may replace
            // them after signing. User-Agent stays unsigned too: .NET joins its values with a
            // space rather than ", ", and nothing needs it signed.
            TraceContextHeaders
                .Signed(requestMessage.Headers)
                .Where(e => !e.Key.Equals("User-Agent", StringComparison.OrdinalIgnoreCase))
                .ToDictionary(
                    e => e.Key,
                    e => string.Join(", ", e.Value),
                    StringComparer.InvariantCultureIgnoreCase
                ),
            payloadHash,
            ApiAccessKey,
            ApiSecret
        );

        requestMessage.Headers.TryAddWithoutValidation("Authorization", authorizationHeader);
    }
}
