using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Bedrock;

/// <summary>
/// Adapts requests and responses for AWS Bedrock: rewrites the Anthropic-shaped URL
/// and body into Bedrock's wire shape, signs the request, and translates streaming
/// responses from the AWS <i>EventStream</i> framing back into SSE and token counts
/// back into the Anthropic shape.
///
/// <para>Attached as the innermost handler so user handlers observe Anthropic-shaped
/// requests and responses, and any mutation they perform is covered by the
/// request signature.</para>
/// </summary>
internal sealed class BedrockAdaptationHandler : DelegatingHandler
{
    private const string HeaderAnthropicBeta = "anthropic-beta";
    private const string HeaderAnthropicVersion = "anthropic-version";
    private const string HeaderUserProfileID = "anthropic-user-profile-id";

    /// <summary>
    /// The name of the header that identifies the content type for the "payloads" of AWS
    /// <i>EventStream</i> messages in streaming responses from Bedrock.
    /// </summary>
    private const string HeaderPayloadContentType = "x-amzn-bedrock-content-type";

    /// <summary>
    /// The content type for Bedrock responses containing data in the AWS <i>EventStream</i> format.
    /// The value of the <c>Content-Type</c> header identifies the content type of the
    /// "payloads" in this stream.
    /// </summary>
    private const string ContentTypeAwsEventStream = "application/vnd.amazon.eventstream";

    /// <summary>
    /// The content type for Anthropic responses containing Bedrock data after it has been
    /// translated into the Server-Sent Events (SSE) stream format.
    /// </summary>
    private const string ContentTypeSseStreamMediaType = "text/event-stream";

    private readonly IAnthropicBedrockCredentials _credentials;

    public BedrockAdaptationHandler(IAnthropicBedrockCredentials credentials)
    {
        _credentials = credentials;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage requestMessage,
        CancellationToken cancellationToken
    )
    {
        var isCountTokensRequest = IsCountTokensRequest(requestMessage);
        if (Qualifiers.From(requestMessage) is { } qualifiers && qualifiers.ContainsKey("bedrock"))
        {
            requestMessage.Headers.TryAddWithoutValidation("Host", requestMessage.RequestUri!.Host);
            await ApplyCredentials(requestMessage, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await AdaptRequest(requestMessage, cancellationToken).ConfigureAwait(false);
        }
        var responseMessage = await base.SendAsync(requestMessage, cancellationToken)
            .ConfigureAwait(false);
        if (isCountTokensRequest)
        {
            await TranslateCountResponse(responseMessage, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await TranslateResponse(responseMessage, cancellationToken).ConfigureAwait(false);
        }
        return responseMessage;
    }

    private static bool IsCountTokensRequest(HttpRequestMessage requestMessage)
    {
        var path = requestMessage.RequestUri?.AbsolutePath ?? "";
        return path.EndsWith("/v1/messages/count_tokens", StringComparison.Ordinal);
    }

    private async Task AdaptRequest(
        HttpRequestMessage requestMessage,
        CancellationToken cancellationToken
    )
    {
        var basePath = ValidateRequest(requestMessage);
        var isCountTokensRequest = IsCountTokensRequest(requestMessage);

        // Bedrock takes the API version from the body. A caller's value follows the SDK's own.
        var version = requestMessage.Headers.TryGetValues(HeaderAnthropicVersion, out var values)
            ? values.Last()
            : null;
        requestMessage.Headers.Remove(HeaderAnthropicVersion);

        if (requestMessage.Content is not null)
        {
            var bodyContent = JsonNode.Parse(
                await requestMessage.Content!.ReadAsStringAsync(
#if NET
                        cancellationToken
#endif
                ).ConfigureAwait(false)
            )!;

            var betaVersions = requestMessage.Headers.Contains(HeaderAnthropicBeta)
                ? requestMessage
                    .Headers.GetValues(HeaderAnthropicBeta)
                    .SelectMany(v => v.Split(','))
                    .Select(v => v.Trim())
                    .Where(v => v.Length > 0)
                    .Distinct()
                    .ToArray()
                : [];
            if (betaVersions is not { Length: 0 })
            {
                bodyContent["anthropic_beta"] = new JsonArray(
                    [.. betaVersions.Select(v => JsonValue.Create(v))]
                );
            }

            if (version is not null)
            {
                bodyContent["anthropic_version"] = JsonValue.Create(version);
            }

            if (requestMessage.Headers.TryGetValues(HeaderUserProfileID, out var userProfileIDs))
            {
                if (!isCountTokensRequest && !bodyContent.AsObject().ContainsKey("user_profile_id"))
                {
                    bodyContent["user_profile_id"] = string.Join(",", userProfileIDs);
                }
                requestMessage.Headers.Remove(HeaderUserProfileID);
            }

            var modelValue =
                bodyContent["model"]
                ?? throw new AnthropicInvalidDataException(
                    "Expected to find property model in request json but found none."
                );
            var model = ParamsBase.EncodePathSegment(modelValue.ToString(), "model");
            bodyContent.Root.AsObject().Remove("model");
            var parsedStreamValue = ((bool?)bodyContent["stream"]?.AsValue()) ?? false;
            bodyContent.Root.AsObject().Remove("stream");

            if (isCountTokensRequest)
            {
                requestMessage.Headers.Remove(HeaderAnthropicBeta);
                bodyContent = WrapInCountTokensInput(bodyContent);
            }

            var contentStream = new MemoryStream();
            requestMessage.Content = new StreamContent(contentStream);
            requestMessage.Content.Headers.ContentType = new("application/json");
            using var writer = new Utf8JsonWriter(
                contentStream,
                new() { Encoder = ModelBase.SerializerOptions.Encoder }
            );
            {
                bodyContent.WriteTo(writer);
                await writer.FlushAsync(cancellationToken).ConfigureAwait(false);
            }
            contentStream.Seek(0, SeekOrigin.Begin);
            requestMessage.Headers.TryAddWithoutValidation(
                "content-length",
                contentStream.Length.ToString()
            );
            var action =
                isCountTokensRequest ? "count-tokens"
                : parsedStreamValue ? "invoke-with-response-stream"
                : "invoke";
            var strUri =
                $"{requestMessage.RequestUri!.Scheme}://{requestMessage.RequestUri.Authority}{basePath}model/{model}/{action}";

#if NET6_0_OR_GREATER
            // The UriCreationOptions and DangerousDisablePathAndQueryCanonicalization were added in .NET 6 and allows
            // us to turn off the Uri behavior of canonicalizing Uri. For example if the resource path was "foo/../bar.txt"
            // the URI class will change the canonicalize path to bar.txt. This behavior of changing the Uri after the
            // request has been signed will trigger a signature mismatch error. It is valid especially for S3 for the resource
            // path to contain ".." segments.

            // as this is only available in net8 or greater we can only enable it there. NetStandard may not support those paths
            var uriCreationOptions = new UriCreationOptions()
            {
                DangerousDisablePathAndQueryCanonicalization = true,
            };

            requestMessage.RequestUri = new Uri(strUri, uriCreationOptions);
#else
            requestMessage.RequestUri = new Uri(strUri);
#endif

            requestMessage.Headers.TryAddWithoutValidation("Host", requestMessage.RequestUri.Host);
            requestMessage.Headers.TryAddWithoutValidation(
                "X-Amzn-Bedrock-Accept",
                "application/json"
            );
            if (parsedStreamValue)
            {
                requestMessage.Headers.TryAddWithoutValidation("Accept-Encoding", "gzip");
            }
        }

        await ApplyCredentials(requestMessage, cancellationToken).ConfigureAwait(false);
    }

    private Task ApplyCredentials(
        HttpRequestMessage requestMessage,
        CancellationToken cancellationToken
    )
    {
        AnthropicBedrockProviderCredentials.AttachCancellationToken(
            requestMessage,
            cancellationToken
        );
        return _credentials.Apply(requestMessage);
    }

    private static JsonObject WrapInCountTokensInput(JsonNode invokeBody)
    {
        // Bedrock answers 400 unless max_tokens is present and above the thinking budget.
        if (invokeBody["max_tokens"] is null)
        {
            var budgetTokens = (long?)invokeBody["thinking"]?["budget_tokens"] ?? 0;
            invokeBody["max_tokens"] = Math.Max(1024, budgetTokens + 1);
        }

        return new JsonObject
        {
            ["input"] = new JsonObject
            {
                ["invokeModel"] = new JsonObject
                {
                    ["body"] = Convert.ToBase64String(
                        Encoding.UTF8.GetBytes(invokeBody.ToJsonString())
                    ),
                },
            },
        };
    }

    /// <returns>The path of the base URL, which ends with a slash.</returns>
    private static string ValidateRequest(HttpRequestMessage requestMessage)
    {
        var segments = requestMessage.RequestUri?.Segments ?? [];
        var v1 = Array.LastIndexOf(segments, "v1/");
        if (v1 < 0)
        {
            throw new AnthropicInvalidDataException(
                $"Request is missing required path segments. Expected a 'v1' segment, found '{requestMessage.RequestUri?.AbsolutePath}'."
            );
        }

        if (
            segments.Length >= v1 + 3
            && segments[v1 + 1].Trim('/') is "messages"
            && segments[v1 + 2].Trim('/') is not "count_tokens"
        )
        {
            throw new AnthropicInvalidDataException(
                $"The requested endpoint '{segments[v1 + 2].Trim('/')}' is not yet supported."
            );
        }

        if (segments.Length >= v1 + 2 && segments[v1 + 1].Trim('/') is "user_profiles")
        {
            throw new NotSupportedException(
                "The UserProfiles resource is not supported on Bedrock."
            );
        }

        if (segments.Length >= v1 + 2 && segments[v1 + 1].Trim('/') is "organizations")
        {
            throw new NotSupportedException(
                "The Organization resource is not supported on Bedrock."
            );
        }

        return string.Concat(segments.Take(v1));
    }

    private static async Task TranslateCountResponse(
        HttpResponseMessage httpResponseMessage,
        CancellationToken cancellationToken
    )
    {
        if (!httpResponseMessage.IsSuccessStatusCode)
        {
            return;
        }

        var body = await httpResponseMessage.Content.ReadAsStringAsync(
#if NET
                cancellationToken
#endif
        ).ConfigureAwait(false);
        var tokensCount = JsonNode.Parse(body)!.AsObject();
        var inputTokens = tokensCount["inputTokens"];
        tokensCount.Remove("inputTokens");
        tokensCount["input_tokens"] = inputTokens;
        var contentType = httpResponseMessage.Content.Headers.ContentType;
        httpResponseMessage.Content = new StringContent(tokensCount.ToJsonString());
        httpResponseMessage.Content.Headers.ContentType = contentType;
    }

    private static async Task TranslateResponse(
        HttpResponseMessage httpResponseMessage,
        CancellationToken cancellationToken
    )
    {
        if (!httpResponseMessage.IsSuccessStatusCode)
        {
            return;
        }

        if (
            !string.Equals(
                httpResponseMessage.Content.Headers.ContentType?.MediaType,
                ContentTypeAwsEventStream,
                StringComparison.CurrentCultureIgnoreCase
            )
        )
        {
            return;
        }

        var headerPayloads = httpResponseMessage.Headers.GetValues(HeaderPayloadContentType);

        if (
            !headerPayloads.Any(f =>
                f.Equals("application/json", StringComparison.OrdinalIgnoreCase)
            )
        )
        {
            throw new AnthropicInvalidDataException(
                $"Expected streaming bedrock events to have content type of application/json but found {string.Join(", ", headerPayloads)}"
            );
        }

        // A decoded AWS EventStream message's payload is JSON. It might look like this (abridged):
        //
        //   {"bytes":"eyJ0eXBlIjoi...ZXJlIn19","p":"abcdefghijkl"}
        //
        // The value of the "bytes" field is a base-64 encoded JSON string (UTF-8). When decoded, it
        // might look like this:
        //
        //   {"type":"content_block_delta","index":0,"delta":{"type":"text_delta","text":"Hello"}}
        //
        // Parse the "type" field to allow the construction of a server-sent event (SSE) that might
        // look like this:
        //
        //   event: content_block_delta
        //   data:
        // {"type":"content_block_delta","index":0,"delta":{"type":"text_delta","text":"Hello"}}
        //
        // Print the SSE (with a blank line after) to the piped output stream to complete the
        // translation process.

        var originalStream = await httpResponseMessage
            .Content.ReadAsStreamAsync(
#if NET
                cancellationToken
#endif
            )
            .ConfigureAwait(false);
        httpResponseMessage.Content = new SseEventContentWrapper(originalStream);

        // Set the charset via the property: the single-string MediaTypeHeaderValue
        // constructor rejects parameters (e.g. "; charset=utf-8") on .NET Framework.
        httpResponseMessage.Content.Headers.ContentType = new(ContentTypeSseStreamMediaType)
        {
            CharSet = "utf-8",
        };
    }
}
