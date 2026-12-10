using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Analytics.Connectors;

namespace Anthropic.Services.Beta.Organization.Analytics;

/// <inheritdoc/>
public sealed class ConnectorService : IConnectorService
{
    readonly Lazy<ConnectorServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IConnectorServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IConnectorService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new ConnectorService(this._client.WithOptions(modifier));
    }

    public ConnectorService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new ConnectorServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<ConnectorListPage> List(
        ConnectorListParams? parameters = null,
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
public sealed class ConnectorServiceWithRawResponse : IConnectorServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IConnectorServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new ConnectorServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public ConnectorServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<ConnectorListPage>> List(
        ConnectorListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ConnectorListParams, ConnectorListPage> ListCall(
        ConnectorListParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<ConnectorListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.analytics.connectors.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<ConnectorListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new ConnectorListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }
}
