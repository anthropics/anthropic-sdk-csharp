using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core.Telemetry;
using Anthropic.Credentials;
using Anthropic.Exceptions;

namespace Anthropic.Core;

/// <summary>
/// Sends a request, and sends it again for as long as the retry policy allows.
/// </summary>
internal sealed class RetryingExecutor
{
#if NET
    static readonly Random Random = Random.Shared;
#else
    static readonly ThreadLocal<Random> _threadLocalRandom = new(() => new Random());

    static Random Random
    {
        get { return _threadLocalRandom.Value!; }
    }
#endif

    readonly AnthropicClientWithRawResponse _client;

    internal RetryingExecutor(AnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <summary>
    /// Sends the request, and returns what <paramref name="read"/> makes of the response. Each
    /// attempt covers both, so a connection that drops while the body is read is retried too.
    /// </summary>
    internal async Task<T> Execute<P, T>(
        HttpRequest<P> request,
        Func<HttpResponse, CancellationToken, Task<T>> read,
        CancellationToken cancellationToken
    )
        where P : ParamsBase
    {
        // One span covers every attempt of the call, and ends when its response has been read.
        // A request that was not made through an SDK method has no span name, and no span. The
        // attributes are built only for a span that would be emitted.
        var span =
            request.Span
            ?? (
                request.SpanName == null || !Tracing.IsEnabled(this._client.Options)
                    ? null
                    : Tracing.StartApiCallSpan(
                        this._client.Options.ResolvedOpenTelemetry,
                        request.SpanName,
                        Tracing.StartAttributes(this._client.Options, request),
                        this._client.Options.OpenTelemetrySource
                    )
            );
        try
        {
            return await this.ExecuteWithRetries(request, read, span, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (Exception e) when (span != null)
        {
            Tracing.EndApiCallSpan(span, e, cancellationToken);
            throw;
        }
    }

    async Task<T> ExecuteWithRetries<P, T>(
        HttpRequest<P> request,
        Func<HttpResponse, CancellationToken, Task<T>> read,
        Activity? span,
        CancellationToken cancellationToken,
        NextHandler? send = null
    )
        where P : ParamsBase
    {
        // A body that reads from a caller's stream can only be sent once, so such a request gets no retries.
        var maxRetries = request.Params.IsBodyRepeatable()
            ? this._client.Options.MaxRetries ?? ClientOptions.DefaultMaxRetries
            : 0;
        var authRetryConsumed = false;
        for (var retries = 0; ; retries++)
        {
            HttpResponse? response = null;
            using CancellationTokenSource timeoutCts = new();
            try
            {
                response = await ExecuteOnce(
                        request,
                        retries,
                        span,
                        timeoutCts,
                        () => maxRetries = 0,
                        send,
                        cancellationToken
                    )
                    .ConfigureAwait(false);

                // 401 with token credentials: replace the rejected token and retry once.
                // Gated on retries == 0 so an auth retry never stacks on top of a transport
                // retry, and on IsBodyRepeatable because a multipart body reads from the caller's
                // streams, which the first attempt has already consumed.
                if (
                    response.StatusCode == HttpStatusCode.Unauthorized
                    && this._client.ActiveTokenCache is { } tokenCache
                )
                {
                    var failedToken = response.SentToken;
                    if (!authRetryConsumed && retries == 0 && request.Params.IsBodyRepeatable())
                    {
                        authRetryConsumed = true;
                        // Prime the cache so the retry's BeforeSend picks up the fresh token.
                        var fresh = await tokenCache
                            .ReplaceAsync(failedToken, cancellationToken)
                            .ConfigureAwait(false);
                        // Only retry if the refresh actually produced a different token —
                        // StaticTokenCredentials / ANTHROPIC_AUTH_TOKEN can't change, so
                        // skipping avoids one wasted round-trip.
                        if (!string.Equals(fresh.Token, failedToken, StringComparison.Ordinal))
                        {
                            response.Dispose();
                            continue;
                        }
                    }
                    else
                    {
                        // Not retrying: drop the rejected token so the next request asks the provider.
                        tokenCache.Invalidate(failedToken);
                    }
                }

                if (retries >= maxRetries || !ShouldRetry(response))
                {
                    if (span != null)
                    {
                        // The span records the final attempt's response.
                        SpanAttributes.SetResponseHeaderAttributes(span, response.RawMessage);
                        Tracing.SetResponseStatusCode(span, response.RawMessage);
                        response.Span = span;
                    }
                    using var cts = CancellationTokenSource.CreateLinkedTokenSource(
                        timeoutCts.Token,
                        cancellationToken
                    );
                    try
                    {
                        return response.IsSuccessStatusCode
                            ? await read(response, cts.Token).ConfigureAwait(false)
                            : throw await ToException(response, cts.Token, cancellationToken)
                                .ConfigureAwait(false);
                    }
                    catch (OperationCanceledException canceled)
                        when (timeoutCts.IsCancellationRequested
                            && !cancellationToken.IsCancellationRequested
                        )
                    {
                        throw TimedOut(canceled);
                    }
                }
            }
            catch (Exception e)
            {
                if (retries >= maxRetries || !ShouldRetry(e, response, cancellationToken))
                {
                    // Disposing of the response itself would end the call's span.
                    response?.RawMessage.Dispose();
                    throw;
                }

                if (span != null)
                {
                    // This attempt was not the final one.
                    SpanAttributes.SetResponseHeaderAttributes(span, null);
                    Tracing.SetResponseStatusCode(span, null);
                }
            }

            response?.RawMessage.Dispose();
            await Task.Delay(ComputeRetryBackoff(retries + 1, response), cancellationToken)
                .ConfigureAwait(false);
        }
    }

    async Task<HttpResponse> ExecuteOnce<T>(
        HttpRequest<T> request,
        int retryCount,
        Activity? span,
        CancellationTokenSource timeoutCts,
        Action stopRetries,
        NextHandler? send = null,
        CancellationToken cancellationToken = default
    )
        where T : ParamsBase
    {
        using HttpRequestMessage requestMessage = new(
            request.Method,
            request.Params.Url(this._client.Options)
        )
        {
            Content = request.Params.BodyContent(),
        };
        Qualifiers.Attach(requestMessage, request.Qualifiers);
        // Wire parity with the other SDKs: bare media type, no charset suffix
        // (JSON is UTF-8 by definition per RFC 8259).
        if (requestMessage.Content?.Headers.ContentType is { CharSet: not null } contentType)
        {
            contentType.CharSet = null;
        }
        request.Params.AddHeadersToRequest(requestMessage, this._client.Options);
        if (!requestMessage.Headers.Contains("x-stainless-retry-count"))
        {
            requestMessage.Headers.Add(
                "x-stainless-retry-count",
                retryCount.ToString(CultureInfo.InvariantCulture)
            );
        }
        var timeout = this._client.Options.Timeout ?? ClientOptions.DefaultTimeout;
        timeoutCts.CancelAfter(timeout);
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(
            timeoutCts.Token,
            cancellationToken
        );
        ApiCall call = new()
        {
            Params = request.Params,
            PauseTimeout = () => timeoutCts.CancelAfter(Timeout.InfiniteTimeSpan),
            RestartTimeout = () => timeoutCts.CancelAfter(timeout),
            StopRetries = stopRetries,
            Execute = (sendAttempt, token) =>
                ExecuteWithRetries(
                    request,
                    (response, _) => Task.FromResult(response),
                    null,
                    token,
                    sendAttempt
                ),
        };
        call.Attach(requestMessage);
        HttpResponseMessage responseMessage;
        string? sentToken;
        try
        {
            await this
                ._client.SendingRequest(request, requestMessage, cts.Token)
                .ConfigureAwait(false);
            call.Authorization = requestMessage.Headers.Authorization;
            sentToken = AttachedToken.Take(requestMessage);
            if (span != null)
            {
                Tracing.InjectTraceHeaders(span, requestMessage.Headers);
                Tracing.TrackRequest(
                    requestMessage,
                    span,
                    request.Params,
                    Content.IsRecorded(this._client.Options.ResolvedOpenTelemetry)
                );
            }
            responseMessage = await (send ?? this._client.Options.SendRequestAsync)(
                requestMessage,
                cts.Token
            )
                .ConfigureAwait(false);
            await this
                ._client.ReceivedResponse(request, responseMessage, cts.Token)
                .ConfigureAwait(false);
        }
        catch (HttpRequestException e)
            when (!request.Params.IsBodyRepeatable()
                && e.InnerException is IOException { InnerException: null }
            )
        {
            // A caller's stream that fails to read isn't a connection failure. A failed write to the connection
            // carries a SocketException, so it doesn't match.
            throw new AnthropicIOException("I/O exception", e);
        }
        catch (HttpRequestException e)
        {
            throw new AnthropicIOException(requestMessage.RequestUri, e);
        }
        catch (OperationCanceledException e)
            when (timeoutCts.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            throw TimedOut(e);
        }
        // `cts` is disposed as this method returns, before any of the body has been read, so its
        // token must not travel with the response: every body read links against the response's
        // token, and linking against a disposed source throws on .NET Framework in <=4.5.2
        // compatibility mode (and is inert everywhere else). Body reads are governed by the
        // tokens handed to them instead.
        return new() { RawMessage = responseMessage, SentToken = sentToken };
    }

    static async Task<Exception> ToException(
        HttpResponse response,
        CancellationToken readToken,
        CancellationToken cancellationToken
    )
    {
        string responseBody;
        try
        {
            responseBody = await response.ReadAsString(readToken).ConfigureAwait(false);
        }
        catch (Exception e)
            when (e is AnthropicIOException
                || (e is OperationCanceledException && !cancellationToken.IsCancellationRequested)
            )
        {
            // The status arrived, so the call failed with that, whatever became of the body.
            responseBody = "";
        }
        return AnthropicExceptionFactory.CreateApiException(
            response.StatusCode,
            responseBody,
            response
        );
    }

    TaskCanceledException TimedOut(Exception e) =>
        new(
            string.Format(
                "The request was canceled due to the configured client timeout of {0} elapsing.",
                this._client.Options.Timeout ?? ClientOptions.DefaultTimeout
            ),
            new TimeoutException(e.Message, e)
        );

    static TimeSpan ComputeRetryBackoff(int retries, HttpResponse? response)
    {
        TimeSpan? apiBackoff = ParseRetryAfterMsHeader(response) ?? ParseRetryAfterHeader(response);
        if (apiBackoff != null && apiBackoff > TimeSpan.Zero)
        {
            // If the API asks us to wait a certain amount of time, then just do what it says.
            // `Task.Delay` throws for delays above `int.MaxValue` milliseconds, so wait at most that long.
            var maxDelay = TimeSpan.FromMilliseconds(int.MaxValue);
            return apiBackoff < maxDelay ? (TimeSpan)apiBackoff : maxDelay;
        }

        // Apply exponential backoff, but not more than the max.
        var backoffSeconds = Math.Min(0.5 * Math.Pow(2.0, retries - 1), 8.0);
        var jitter = 1.0 - 0.25 * Random.NextDouble();
        return TimeSpan.FromSeconds(backoffSeconds * jitter);
    }

    static TimeSpan? ParseRetryAfterMsHeader(HttpResponse? response)
    {
        IEnumerable<string>? headerValues = null;
        response?.TryGetHeaderValues("Retry-After-Ms", out headerValues);
        var headerValue = headerValues == null ? null : Enumerable.FirstOrDefault(headerValues);
        if (headerValue == null)
        {
            return null;
        }

        if (
            float.TryParse(
                headerValue,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var retryAfterMs
            )
        )
        {
            // NaN, infinite or out-of-range values can't be converted to a TimeSpan (the conversion
            // throws), so treat them like an unparsable header.
            if (
                float.IsNaN(retryAfterMs)
                || Math.Abs(retryAfterMs) >= TimeSpan.MaxValue.TotalMilliseconds
            )
            {
                return null;
            }

            return TimeSpan.FromMilliseconds(retryAfterMs);
        }

        return null;
    }

    static TimeSpan? ParseRetryAfterHeader(HttpResponse? response)
    {
        IEnumerable<string>? headerValues = null;
        response?.TryGetHeaderValues("Retry-After", out headerValues);
        var headerValue = headerValues == null ? null : Enumerable.FirstOrDefault(headerValues);
        if (headerValue == null)
        {
            return null;
        }

        if (
            float.TryParse(
                headerValue,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var retryAfterSeconds
            )
        )
        {
            // NaN, infinite or out-of-range values can't be converted to a TimeSpan (the conversion
            // throws), so treat them like an unparsable header.
            if (
                float.IsNaN(retryAfterSeconds)
                || Math.Abs(retryAfterSeconds) >= TimeSpan.MaxValue.TotalSeconds
            )
            {
                return null;
            }

            return TimeSpan.FromSeconds(retryAfterSeconds);
        }
        else if (
            DateTimeOffset.TryParse(
                headerValue,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal,
                out var retryAfterDate
            )
        )
        {
            return retryAfterDate - DateTimeOffset.Now;
        }

        return null;
    }

    static bool ShouldRetry(HttpResponse response)
    {
        // If the server explicitly says whether to retry, then we obey.
        return ServerAllowsRetry(response)
            ?? (int)response.StatusCode switch
            {
                // Retry on request timeouts
                408
                or
                // Retry on lock timeouts
                409
                or
                // Retry on rate limits
                429
                or
                // Retry internal errors
                >= 500 => true,
                _ => false,
            };
    }

    static bool ShouldRetry(
        Exception e,
        HttpResponse? response,
        CancellationToken cancellationToken
    )
    {
        if (cancellationToken.IsCancellationRequested)
        {
            // The caller cancelled the request, so don't retry.
            return false;
        }

        if (
            response != null
            && (!response.IsSuccessStatusCode || ServerAllowsRetry(response) == false)
        )
        {
            // The response itself says not to retry, whatever became of its body.
            return false;
        }

        // Retry connection errors and attempts that hit the per-attempt timeout.
        return (
                e is IOException
                && e is not FileNotFoundException
                && e is not DirectoryNotFoundException
            )
            || e is AnthropicIOException
            || e is OperationCanceledException;
    }

    static bool? ServerAllowsRetry(HttpResponse response) =>
        response.TryGetHeaderValues("X-Should-Retry", out var headerValues)
        && bool.TryParse(Enumerable.FirstOrDefault(headerValues), out var shouldRetry)
            ? shouldRetry
            : null;
}
