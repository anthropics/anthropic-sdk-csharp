using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.SpendLimits.Effective;

namespace Anthropic.Services.Beta.Organization.SpendLimits;

/// <inheritdoc/>
public sealed class EffectiveService : IEffectiveService
{
    readonly Lazy<EffectiveServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IEffectiveServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IEffectiveService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new EffectiveService(this._client.WithOptions(modifier));
    }

    public EffectiveService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new EffectiveServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<EffectiveListPage> List(
        EffectiveListParams? parameters = null,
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
public sealed class EffectiveServiceWithRawResponse : IEffectiveServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IEffectiveServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new EffectiveServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public EffectiveServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<EffectiveListPage>> List(
        EffectiveListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<EffectiveListParams, EffectiveListPage> ListCall(
        EffectiveListParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<EffectiveListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.spend_limits.effective.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<EffectiveListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new EffectiveListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }
}
