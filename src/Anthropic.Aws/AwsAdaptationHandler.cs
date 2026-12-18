using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Exceptions;

namespace Anthropic.Aws;

/// <summary>
/// Adapts requests for the AWS external Anthropic gateway: signs them with AWS SigV4
/// when SigV4 auth is active.
///
/// <para>Attached as the innermost handler so user handlers observe the request before
/// signing, and any mutation they perform is covered by the request signature.</para>
/// </summary>
internal sealed class AwsAdaptationHandler : DelegatingHandler
{
    private readonly AwsClientOptions _awsConfig;
    private readonly AwsKeySource _awsKeys;

    public AwsAdaptationHandler(AwsClientOptions awsConfig)
    {
        _awsConfig = awsConfig;
        _awsKeys = new(
            awsConfig.AwsAccessKey,
            awsConfig.AwsSecretAccessKey,
            awsConfig.AwsSessionToken,
            awsConfig.AwsProfile
        );
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage requestMessage,
        CancellationToken cancellationToken
    )
    {
        await AdaptRequest(requestMessage, cancellationToken).ConfigureAwait(false);
        return await base.SendAsync(requestMessage, cancellationToken).ConfigureAwait(false);
    }

    private async Task AdaptRequest(
        HttpRequestMessage requestMessage,
        CancellationToken cancellationToken
    )
    {
        var segments = requestMessage.RequestUri!.Segments;
        var last = segments.Length - 1;
        if (last >= 2 && segments[last - 2] is "user_profiles/" && segments[last] is "action_urls")
        {
            throw new NotSupportedException(
                "The UserProfiles.ActionUrls resource is not supported on the AWS gateway."
            );
        }

        // Backstop for the workspace ID: the client ctor merges it into ExtraHeaders so
        // user handlers can observe it, but a WithOptions modifier that replaces
        // ExtraHeaders would drop it. Re-add here (before signing) when missing.
        if (
            _awsConfig.WorkspaceId != null
            && !requestMessage.Headers.Contains("anthropic-workspace-id")
        )
        {
            requestMessage.Headers.TryAddWithoutValidation(
                "anthropic-workspace-id",
                _awsConfig.WorkspaceId
            );
        }

        if (_awsConfig.SkipAuth || !_awsConfig.UseSigV4)
        {
            return;
        }

        if (_awsConfig.AwsRegion == null)
        {
            throw new AnthropicException(
                "AWS region is required when using SigV4 authentication. "
                    + "Set the awsRegion constructor argument or the AWS_REGION / AWS_DEFAULT_REGION "
                    + "environment variable."
            );
        }

        // Capture the original Content-Type (including any multipart boundary) before we
        // replace the content below — replacing Content discards its headers.
        var originalContentType = requestMessage.Content?.Headers.ContentType?.ToString();

        // Read the body as raw bytes and replace the content with a fresh MemoryStream so
        // it can be consumed again after we read it for signing. Reading bytes (rather than
        // a string) preserves binary payloads such as multipart/form-data file uploads.
        var bodyBytes = Array.Empty<byte>();
        if (requestMessage.Content != null)
        {
            bodyBytes = await requestMessage
                .Content.ReadAsByteArrayAsync(
#if NET
                    cancellationToken
#endif
                )
                .ConfigureAwait(false);
        }

        // .NET Framework refuses to send a GET that has content, even empty content. Other methods
        // get empty content, because .NET resends a request without content if the server closes
        // the connection without a reply, and a resent POST can run twice.
        if (requestMessage.Content != null || requestMessage.Method != HttpMethod.Get)
        {
            var bodyStream = new MemoryStream(bodyBytes);
            var newContent = new StreamContent(bodyStream);
            // Content-Type and Content-Length are content headers per the HTTP spec and must be
            // set on Content.Headers (HttpClient may strip or reject them on request headers).
            if (originalContentType != null)
            {
                newContent.Headers.TryAddWithoutValidation("Content-Type", originalContentType);
            }
            newContent.Headers.TryAddWithoutValidation(
                "Content-Length",
                bodyBytes.Length.ToString()
            );
            requestMessage.Content = newContent;
        }

        SigV4Signer.Sign(
            requestMessage,
            bodyBytes,
            await _awsKeys.GetKeysAsync().ConfigureAwait(false),
            _awsConfig.ServiceName,
            _awsConfig.AwsRegion,
            // Content-Type and Content-Length are signed too.
            requestMessage.Content?.Headers
        );
    }
}
