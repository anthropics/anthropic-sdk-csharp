using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.RbacRoles.Permissions;

namespace Anthropic.Services.Beta.Organization.RbacRoles;

/// <inheritdoc/>
public sealed class PermissionService : IPermissionService
{
    readonly Lazy<PermissionServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IPermissionServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IPermissionService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new PermissionService(this._client.WithOptions(modifier));
    }

    public PermissionService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new PermissionServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<PermissionListPage> List(
        PermissionListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<PermissionListPage> List(
        string rbacRoleID,
        PermissionListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { RbacRoleID = rbacRoleID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class PermissionServiceWithRawResponse : IPermissionServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IPermissionServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new PermissionServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public PermissionServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<PermissionListPage>> List(
        PermissionListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<PermissionListParams, PermissionListPage> ListCall(
        PermissionListParams parameters
    )
    {
        if (parameters.RbacRoleID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.RbacRoleID' cannot be null");
        }

        HttpRequest<PermissionListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.rbac_roles.permissions.list",
            SpanResourceIds = [new("anthropic.organization.rbac_role.id", parameters.RbacRoleID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<PermissionListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new PermissionListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<PermissionListPage>> List(
        string rbacRoleID,
        PermissionListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { RbacRoleID = rbacRoleID }, cancellationToken);
    }
}
