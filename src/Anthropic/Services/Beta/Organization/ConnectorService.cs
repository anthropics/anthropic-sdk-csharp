using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Connectors;
using Connectors = Anthropic.Services.Beta.Organization.Connectors;

namespace Anthropic.Services.Beta.Organization;

/// <inheritdoc/>
public sealed class ConnectorService : IConnectorService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "ce-connectors-2026-09-16");
    }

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
        _rbacRoles = new(() => new Connectors::RbacRoleService(client));
    }

    readonly Lazy<Connectors::IRbacRoleService> _rbacRoles;
    public Connectors::IRbacRoleService RbacRoles
    {
        get { return _rbacRoles.Value; }
    }

    /// <inheritdoc/>
    public async Task<BetaConnector> Retrieve(
        ConnectorRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaConnector> Retrieve(
        string connectorID,
        ConnectorRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { ConnectorID = connectorID }, cancellationToken);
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

        _rbacRoles = new(() => new Connectors::RbacRoleServiceWithRawResponse(client));
    }

    readonly Lazy<Connectors::IRbacRoleServiceWithRawResponse> _rbacRoles;
    public Connectors::IRbacRoleServiceWithRawResponse RbacRoles
    {
        get { return _rbacRoles.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaConnector>> Retrieve(
        ConnectorRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ConnectorRetrieveParams, BetaConnector> RetrieveCall(
        ConnectorRetrieveParams parameters
    )
    {
        if (parameters.ConnectorID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ConnectorID' cannot be null");
        }

        HttpRequest<ConnectorRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.connectors.retrieve",
            SpanResourceIds = [new("anthropic.organization.connector.id", parameters.ConnectorID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaConnector = await response
                    .Deserialize<BetaConnector>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaConnector.Validate();
                }
                return betaConnector;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaConnector>> Retrieve(
        string connectorID,
        ConnectorRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { ConnectorID = connectorID }, cancellationToken);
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
            SpanName = "anthropic.organization.connectors.list",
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
