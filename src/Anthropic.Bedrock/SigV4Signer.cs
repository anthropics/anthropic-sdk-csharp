using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using Anthropic.Core.Telemetry;

namespace Anthropic.Bedrock;

internal struct SigningRequest
{
    public required string Service;
    public required string Region;
    public required string HttpMethod;
    public required Uri Uri;
    public required DateTime Now;
    public required IDictionary<string, string> Headers;
    public required string PayloadHash;
    public required string AwsAccessKey;
    public required string AwsSecretKey;
}

/// <summary>
/// AWS Signature Version 4 signing helper.
/// </summary>
/// <remarks>
/// <para>
/// This is a self-contained SigV4 implementation rather than a wrapper around
/// <c>AWSSDK.Core</c>'s <c>AWS4Signer</c>, because that class's canonicalization
/// helpers are protected and its public surface expects the SDK's own
/// <c>IRequest</c> pipeline objects — not raw <see cref="HttpRequestMessage"/>s.
/// </para>
/// <para>
/// SigV4 requires every request element (path, query string, headers) to be
/// reduced to a single deterministic "canonical request" string before signing.
/// This ensures the signature is stable regardless of superficial differences
/// like query-parameter ordering or inconsistent percent-encoding.
/// See: https://docs.aws.amazon.com/general/latest/gr/sigv4-create-canonical-request.html
/// </para>
/// </remarks>
internal static class SigV4Signer
{
    /// <summary>
    /// Adds to a request the headers that sign it for AWS.
    /// </summary>
    /// <param name="request">The request, with every other header that it is sent with.</param>
    /// <param name="body">The body of the request.</param>
    /// <param name="keys">The keys to sign with.</param>
    /// <param name="service">The name of the AWS service that gets the request.</param>
    /// <param name="region">The AWS region of the service.</param>
    /// <param name="contentHeaders">The headers of the request's content, if the signature covers them.</param>
    public static void Sign(
        HttpRequestMessage request,
        byte[] body,
        AwsKeys keys,
        string service,
        string region,
        HttpContentHeaders? contentHeaders = null
    )
    {
        var now = DateTime.UtcNow;
        var payloadHash = CalculateHash(body);

        request.Headers.TryAddWithoutValidation("Host", request.RequestUri!.Host);
        request.Headers.TryAddWithoutValidation("x-amz-date", ToAmzDate(now));
        request.Headers.TryAddWithoutValidation("x-amz-content-sha256", payloadHash);
        if (keys.SessionToken != null)
        {
            request.Headers.TryAddWithoutValidation("x-amz-security-token", keys.SessionToken);
        }

        var authHeader = GetAuthorizationHeader(
            new SigningRequest
            {
                Service = service,
                Region = region,
                HttpMethod = request.Method.ToString(),
                Uri = request.RequestUri!,
                Now = now,
                // The trace-context headers stay unsigned: an HTTP instrumentation may
                // replace them after signing.
                Headers = TraceContextHeaders
                    .Signed(request.Headers.Concat(contentHeaders?.AsEnumerable() ?? []))
                    // User-Agent stays unsigned: .NET joins its values with a space, not ", ".
                    .Where(e => !e.Key.Equals("User-Agent", StringComparison.OrdinalIgnoreCase))
                    .ToDictionary(
                        e => e.Key,
                        e => string.Join(", ", e.Value),
                        StringComparer.InvariantCultureIgnoreCase
                    ),
                PayloadHash = payloadHash,
                AwsAccessKey = keys.AccessKey,
                AwsSecretKey = keys.SecretKey,
            }
        );
        request.Headers.TryAddWithoutValidation("Authorization", authHeader);
    }

    /// <summary>
    /// Computes the AWS SigV4 Authorization header value.
    /// </summary>
    public static string GetAuthorizationHeader(SigningRequest request)
    {
        const string Algorithm = "AWS4-HMAC-SHA256";

        var amzDate = ToAmzDate(request.Now);
        var datestamp = request.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture);

        var canonicalQuerystring = CanonicalizeQueryString(request.Uri);
        var canonicalHeaders = CanonicalizeHeaders(request.Headers);
        var canonicalHeaderNames = CanonicalizeHeaderNames(request.Headers);
        // Each path segment is re-encoded to normalize percent-encoding, same as query params.
        var canonicalPath = string.Join(
            "/",
            request
                .Uri.AbsolutePath.Split('/')
                .Select(s => Uri.EscapeDataString(Uri.UnescapeDataString(s)))
        );
        var canonicalRequest =
            $"{request.HttpMethod}\n{canonicalPath}\n{canonicalQuerystring}\n{canonicalHeaders}\n{canonicalHeaderNames}\n{request.PayloadHash}";

        var credentialScope = $"{datestamp}/{request.Region}/{request.Service}/aws4_request";
        var hashedCanonicalRequest = CalculateHash(canonicalRequest);
        var stringToSign = $"{Algorithm}\n{amzDate}\n{credentialScope}\n{hashedCanonicalRequest}";

        var signingKey = GetSignatureKey(
            request.AwsSecretKey,
            datestamp,
            request.Region,
            request.Service
        );
        var signature = CalculateHmacHex(signingKey, stringToSign);

        return $"{Algorithm} Credential={request.AwsAccessKey}/{credentialScope}, SignedHeaders={canonicalHeaderNames}, Signature={signature}";
    }

    public static string ToAmzDate(DateTime date)
    {
        return date.ToString("yyyyMMddTHHmmssZ", CultureInfo.InvariantCulture);
    }

    // SigV4 requires query parameters to be sorted by key, then value, and
    // percent-encoded using RFC 3986. We round-trip through unescape/escape to
    // normalize any inconsistent encoding (e.g. %2f → %2F) before sorting.
    internal static string CanonicalizeQueryString(Uri uri)
    {
        var query = uri.Query;
        if (string.IsNullOrEmpty(query) || query == "?")
        {
            return "";
        }

        // Strip leading '?'
        if (query.StartsWith("?"))
        {
            query = query.Substring(1);
        }

        // Repeated keys each contribute a pair; SigV4 orders pairs by key, then value.
        var pairs = new List<(string Key, string Value)>();
        foreach (var segment in query.Split('&'))
        {
            var eqIndex = segment.IndexOf('=');
            if (eqIndex >= 0)
            {
#if NET9_0_OR_GREATER
                pairs.Add(
                    (
                        Uri.EscapeDataString(Uri.UnescapeDataString(segment.AsSpan(0, eqIndex))),
                        Uri.EscapeDataString(Uri.UnescapeDataString(segment.AsSpan(eqIndex + 1)))
                    )
                );
#else
                pairs.Add(
                    (
                        Uri.EscapeDataString(Uri.UnescapeDataString(segment.Substring(0, eqIndex))),
                        Uri.EscapeDataString(Uri.UnescapeDataString(segment.Substring(eqIndex + 1)))
                    )
                );
#endif
            }
            else
            {
                pairs.Add((Uri.EscapeDataString(Uri.UnescapeDataString(segment)), ""));
            }
        }
        pairs.Sort(
            (a, b) =>
            {
                var byKey = string.CompareOrdinal(a.Key, b.Key);
                return byKey != 0 ? byKey : string.CompareOrdinal(a.Value, b.Value);
            }
        );

        var sb = new StringBuilder();
        foreach (var (key, value) in pairs)
        {
            if (sb.Length > 0)
            {
                sb.Append('&');
            }
            sb.Append(key);
            sb.Append('=');
            sb.Append(value);
        }
        return sb.ToString();
    }

    // SigV4 requires signed header names to be lowercased and sorted
    // case-insensitively, then joined with semicolons. This list is included
    // in the Authorization header so the verifier knows which headers were signed.
    static string CanonicalizeHeaderNames(IDictionary<string, string> headers) =>
        string.Join(
            ";",
            headers
                .Keys.OrderBy(k => k, StringComparer.OrdinalIgnoreCase)
                .Select(k => k.ToLowerInvariant())
        );

    // SigV4 canonical headers must be lowercased, sorted case-insensitively,
    // trimmed, and have interior whitespace collapsed to single spaces.
    // Each header ends with a newline. This normalization ensures the signature
    // is stable regardless of how the HTTP library formats header values.
    static string CanonicalizeHeaders(IDictionary<string, string> headers) =>
        string.Join(
            "",
            headers
                .OrderBy(h => h.Key, StringComparer.OrdinalIgnoreCase)
                .Select(h => $"{h.Key.ToLowerInvariant()}:{CollapseWhitespace(h.Value.Trim())}\n")
        );

    static string CollapseWhitespace(string value)
    {
        var sb = new StringBuilder(value.Length);
        var prevWasSpace = false;
        foreach (var c in value)
        {
            if (char.IsWhiteSpace(c))
            {
                if (!prevWasSpace)
                {
                    sb.Append(' ');
                    prevWasSpace = true;
                }
            }
            else
            {
                sb.Append(c);
                prevWasSpace = false;
            }
        }
        return sb.ToString();
    }

    static byte[] GetSignatureKey(
        string key,
        string dateStamp,
        string regionName,
        string serviceName
    )
    {
        var kSecret = Encoding.UTF8.GetBytes($"AWS4{key}");
        var kDate = HmacSha256(kSecret, dateStamp);
        var kRegion = HmacSha256(kDate, regionName);
        var kService = HmacSha256(kRegion, serviceName);
        return HmacSha256(kService, "aws4_request");
    }

    static string CalculateHmacHex(byte[] key, string data)
    {
        var hash = HmacSha256(key, data);
#if NET9_0_OR_GREATER
        return Convert.ToHexStringLower(hash);
#else
        return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
#endif
    }

    static byte[] HmacSha256(byte[] key, string data)
    {
        using HMACSHA256 hmac = new(key);
        return hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
    }

    public static string CalculateHash(string data) => CalculateHash(Encoding.UTF8.GetBytes(data));

    static string CalculateHash(byte[] data)
    {
#if NET9_0_OR_GREATER
        return Convert.ToHexStringLower(SHA256.HashData(data));
#elif NET
        var hash = SHA256.HashData(data);
        return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
#else
        using SHA256 sha256 = SHA256.Create();
        var hash = sha256.ComputeHash(data);
        return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
#endif
    }
}
