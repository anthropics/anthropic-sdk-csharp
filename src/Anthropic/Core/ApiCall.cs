using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace Anthropic.Core;

internal sealed class ApiCall
{
    const string Option = "Anthropic.api_call";
    const string RetryCount = "x-stainless-retry-count";

    internal required ParamsBase Params { get; init; }

    internal required Action PauseTimeout { get; init; }

    internal required Action RestartTimeout { get; init; }

    internal AuthenticationHeaderValue? Authorization { private get; set; }

    internal required Action StopRetries { get; init; }

    internal required Func<NextHandler, CancellationToken, Task<HttpResponse>> Execute
    {
        private get;
        init;
    }

    /// <summary>The innermost handler that resumes this call.</summary>
    internal DelegatingHandler? ResumedBy { get; set; }

    internal static ApiCall? From(HttpRequestMessage request)
    {
#if NET
        request.Options.TryGetValue(new HttpRequestOptionsKey<ApiCall>(Option), out var call);
        return call;
#else
        return request.Properties.TryGetValue(Option, out var call) ? call as ApiCall : null;
#endif
    }

    internal void Attach(HttpRequestMessage request)
    {
#if NET
        request.Options.Set(new HttpRequestOptionsKey<ApiCall>(Option), this);
#else
        request.Properties[Option] = this;
#endif
    }

    internal Task<HttpResponse> Send(
        Func<HttpRequestMessage> createRequest,
        NextHandler next,
        CancellationToken cancellationToken
    ) =>
        Execute(
            (attempt, token) =>
            {
                var request = createRequest();
                request.Headers.Remove(RetryCount);
                request.Headers.Add(RetryCount, attempt.Headers.GetValues(RetryCount));
                if (Authorization != null && Authorization.Equals(request.Headers.Authorization))
                {
                    request.Headers.Authorization = attempt.Headers.Authorization;
                }
                From(attempt)?.Attach(request);
                return next(request, token);
            },
            cancellationToken
        );
}
