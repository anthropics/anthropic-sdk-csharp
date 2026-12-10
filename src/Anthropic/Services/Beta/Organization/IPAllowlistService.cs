using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.IPAllowlist;

namespace Anthropic.Services.Beta.Organization;

/// <inheritdoc/>
public sealed class IPAllowlistService : IIPAllowlistService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "admin-ip-allowlist-2026-10-22");
    }

    readonly Lazy<IPAllowlistServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IIPAllowlistServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IIPAllowlistService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new IPAllowlistService(this._client.WithOptions(modifier));
    }

    public IPAllowlistService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new IPAllowlistServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<BetaIPAllowlist> Retrieve(
        IPAllowlistRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaIPAllowlist> Update(
        IPAllowlistUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }
}

/// <inheritdoc/>
public sealed class IPAllowlistServiceWithRawResponse : IIPAllowlistServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IIPAllowlistServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new IPAllowlistServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public IPAllowlistServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaIPAllowlist>> Retrieve(
        IPAllowlistRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<IPAllowlistRetrieveParams, BetaIPAllowlist> RetrieveCall(
        IPAllowlistRetrieveParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<IPAllowlistRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.ip_allowlist.retrieve",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaIPAllowlist = await response
                    .Deserialize<BetaIPAllowlist>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaIPAllowlist.Validate();
                }
                return betaIPAllowlist;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaIPAllowlist>> Update(
        IPAllowlistUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<IPAllowlistUpdateParams, BetaIPAllowlist> UpdateCall(
        IPAllowlistUpdateParams parameters
    )
    {
        HttpRequest<IPAllowlistUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.ip_allowlist.update",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaIPAllowlist = await response
                    .Deserialize<BetaIPAllowlist>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaIPAllowlist.Validate();
                }
                return betaIPAllowlist;
            }
        );
    }
}
