using System.Text;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Bedrock;

/// <summary>
/// Adapts requests for the Bedrock Mantle gateway: (when SigV4 is active) request
/// signing, otherwise API-key bearer authorization.
///
/// <para>Attached as the innermost handler so user handlers observe Anthropic-shaped
/// requests, and any mutation they perform is covered by the request signature.</para>
/// </summary>
internal sealed class MantleAwsAdaptationHandler : DelegatingHandler
{
    private const string HeaderUserProfileID = "anthropic-user-profile-id";

    private readonly MantleAwsClientOptions _awsOptions;
    private readonly AwsKeySource _awsKeys;

    public MantleAwsAdaptationHandler(MantleAwsClientOptions awsOptions)
    {
        _awsOptions = awsOptions;
        _awsKeys = new(
            awsOptions.AwsAccessKey,
            awsOptions.AwsSecretAccessKey,
            awsOptions.AwsSessionToken,
            awsOptions.AwsProfile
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
        var path = requestMessage.RequestUri?.AbsolutePath ?? "";
        if (path.Contains("/v1/user_profiles"))
        {
            throw new NotSupportedException(
                "The UserProfiles resource is not supported on Bedrock Mantle. "
                    + "Only Messages and Beta.Messages are available."
            );
        }

        if (path.Contains("/v1/organizations/"))
        {
            throw new NotSupportedException(
                "The Organization resource is not supported on Bedrock Mantle. "
                    + "Only Messages and Beta.Messages are available."
            );
        }

        await MoveUserProfileIDToBody(requestMessage, cancellationToken).ConfigureAwait(false);

        if (requestMessage.Content != null)
        {
            requestMessage.Content.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
        }

        if (_awsOptions.SkipAuth)
        {
            return;
        }

        // API key mode: send as Authorization: Bearer header
        if (!_awsOptions.UseSigV4)
        {
            if (_awsOptions.ResolvedApiKey != null)
            {
                requestMessage.Headers.TryAddWithoutValidation(
                    "Authorization",
                    $"Bearer {_awsOptions.ResolvedApiKey}"
                );
            }
            return;
        }

        if (_awsOptions.AwsRegion == null)
        {
            throw new AnthropicInvalidDataException(
                "AWS region is required when using SigV4 authentication. "
                    + "Set the awsRegion constructor argument or the AWS_REGION / AWS_DEFAULT_REGION "
                    + "environment variable."
            );
        }

        var bodyTask =
            requestMessage.Content != null
                ? requestMessage.Content.ReadAsStringAsync(
#if NET
                    cancellationToken
#endif
                )
                : Task.FromResult("");

        var keysTask = _awsKeys.GetKeysAsync();

        await Task.WhenAll(bodyTask, keysTask).ConfigureAwait(false);

        var bodyBytes = Encoding.UTF8.GetBytes(bodyTask.Result);

        // .NET Framework refuses to send a GET that has content, even empty content. Other methods
        // get empty content, because .NET resends a request without content if the server closes
        // the connection without a reply, and a resent POST can run twice.
        if (requestMessage.Content != null || requestMessage.Method != HttpMethod.Get)
        {
            var bodyStream = new MemoryStream(bodyBytes);
            requestMessage.Content = new StreamContent(bodyStream);
            requestMessage.Content.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
        }

        SigV4Signer.Sign(
            requestMessage,
            bodyBytes,
            keysTask.Result,
            _awsOptions.ServiceName,
            _awsOptions.AwsRegion
        );
    }

    // Mantle doesn't pass custom request headers through, so the user profile ID goes in the
    // body of a Messages or count tokens request.
    private static async Task MoveUserProfileIDToBody(
        HttpRequestMessage requestMessage,
        CancellationToken cancellationToken
    )
    {
        var path = requestMessage.RequestUri?.AbsolutePath ?? "";
        if (
            requestMessage.Method != HttpMethod.Post
            || requestMessage.Content is null
            || !(
                path.EndsWith("/v1/messages", StringComparison.Ordinal)
                || path.EndsWith("/v1/messages/count_tokens", StringComparison.Ordinal)
            )
            || !requestMessage.Headers.TryGetValues(HeaderUserProfileID, out var headerValues)
        )
        {
            return;
        }

        var body = JsonNodes.ParseObject(
            await requestMessage.Content.ReadAsStringAsync(
#if NET
                cancellationToken
#endif
            ).ConfigureAwait(false)
        );
        if (body is null)
        {
            return;
        }

        if (!body.ContainsKey("user_profile_id"))
        {
            body["user_profile_id"] = string.Join(",", headerValues);
            requestMessage.Content = new StringContent(
                body.ToJsonString(ModelBase.SerializerOptions),
                Encoding.UTF8,
                "application/json"
            );
        }
        requestMessage.Headers.Remove(HeaderUserProfileID);
    }
}
