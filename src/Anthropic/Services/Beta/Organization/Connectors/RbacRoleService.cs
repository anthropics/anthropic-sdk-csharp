using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Connectors.RbacRoles;

namespace Anthropic.Services.Beta.Organization.Connectors;

/// <inheritdoc/>
public sealed class RbacRoleService : IRbacRoleService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "ce-connectors-2026-09-16");
    }

    readonly Lazy<RbacRoleServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IRbacRoleServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IRbacRoleService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new RbacRoleService(this._client.WithOptions(modifier));
    }

    public RbacRoleService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new RbacRoleServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<RbacRoleListPage> List(
        RbacRoleListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<RbacRoleListPage> List(
        string connectorID,
        RbacRoleListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { ConnectorID = connectorID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class RbacRoleServiceWithRawResponse : IRbacRoleServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IRbacRoleServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new RbacRoleServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public RbacRoleServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<RbacRoleListPage>> List(
        RbacRoleListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<RbacRoleListParams, RbacRoleListPage> ListCall(RbacRoleListParams parameters)
    {
        if (parameters.ConnectorID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ConnectorID' cannot be null");
        }

        HttpRequest<RbacRoleListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.connectors.rbac_roles.list",
            SpanResourceIds = [new("anthropic.organization.connector.id", parameters.ConnectorID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<RbacRoleListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new RbacRoleListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<RbacRoleListPage>> List(
        string connectorID,
        RbacRoleListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { ConnectorID = connectorID }, cancellationToken);
    }
}
