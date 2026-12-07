using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.RateLimits;

namespace Anthropic.Services.Beta.Organization;

/// <inheritdoc/>
public sealed class RateLimitService : IRateLimitService
{
    readonly Lazy<RateLimitServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IRateLimitServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IRateLimitService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new RateLimitService(this._client.WithOptions(modifier));
    }

    public RateLimitService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new RateLimitServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<RateLimitListPage> List(
        RateLimitListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }
}

/// <inheritdoc/>
public sealed class RateLimitServiceWithRawResponse : IRateLimitServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IRateLimitServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new RateLimitServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public RateLimitServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<RateLimitListPage>> List(
        RateLimitListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<RateLimitListParams, RateLimitListPage> ListCall(
        RateLimitListParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<RateLimitListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.rate_limits.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<RateLimitListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new RateLimitListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }
}
