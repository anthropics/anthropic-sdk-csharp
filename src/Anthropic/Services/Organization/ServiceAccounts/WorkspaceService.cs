using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.ServiceAccounts;
using Anthropic.Models.Organization.ServiceAccounts.Workspaces;

namespace Anthropic.Services.Organization.ServiceAccounts;

/// <inheritdoc/>
public sealed class WorkspaceService : IWorkspaceService
{
    readonly Lazy<WorkspaceServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IWorkspaceServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IWorkspaceService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new WorkspaceService(this._client.WithOptions(modifier));
    }

    public WorkspaceService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new WorkspaceServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<WorkspaceListPage> List(
        WorkspaceListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<WorkspaceListPage> List(
        string serviceAccountID,
        WorkspaceListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(
            parameters with
            {
                ServiceAccountID = serviceAccountID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<ServiceAccountWorkspaceMember> Add(
        WorkspaceAddParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.AddCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<ServiceAccountWorkspaceMember> Add(
        string serviceAccountID,
        WorkspaceAddParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Add(parameters with { ServiceAccountID = serviceAccountID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<WorkspaceRemoveResponse> Remove(
        WorkspaceRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RemoveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<WorkspaceRemoveResponse> Remove(
        string workspaceID,
        WorkspaceRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Remove(parameters with { WorkspaceID = workspaceID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class WorkspaceServiceWithRawResponse : IWorkspaceServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IWorkspaceServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new WorkspaceServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public WorkspaceServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<WorkspaceListPage>> List(
        WorkspaceListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<WorkspaceListParams, WorkspaceListPage> ListCall(
        WorkspaceListParams parameters
    )
    {
        if (parameters.ServiceAccountID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ServiceAccountID' cannot be null");
        }

        HttpRequest<WorkspaceListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            SpanName = "anthropic.organization.service_accounts.workspaces.list",
            SpanResourceIds =
            [
                new("anthropic.organization.service_account.id", parameters.ServiceAccountID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<WorkspaceListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new WorkspaceListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<WorkspaceListPage>> List(
        string serviceAccountID,
        WorkspaceListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(
            parameters with
            {
                ServiceAccountID = serviceAccountID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<ServiceAccountWorkspaceMember>> Add(
        WorkspaceAddParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.AddCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<WorkspaceAddParams, ServiceAccountWorkspaceMember> AddCall(
        WorkspaceAddParams parameters
    )
    {
        if (parameters.ServiceAccountID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ServiceAccountID' cannot be null");
        }

        HttpRequest<WorkspaceAddParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            SpanName = "anthropic.organization.service_accounts.workspaces.add",
            SpanResourceIds =
            [
                new("anthropic.organization.service_account.id", parameters.ServiceAccountID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var serviceAccountWorkspaceMember = await response
                    .Deserialize<ServiceAccountWorkspaceMember>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    serviceAccountWorkspaceMember.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.organization.service_account.workspace.id",
                    serviceAccountWorkspaceMember,
                    static created => created.WorkspaceID
                );
                return serviceAccountWorkspaceMember;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<ServiceAccountWorkspaceMember>> Add(
        string serviceAccountID,
        WorkspaceAddParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Add(parameters with { ServiceAccountID = serviceAccountID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<WorkspaceRemoveResponse>> Remove(
        WorkspaceRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RemoveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<WorkspaceRemoveParams, WorkspaceRemoveResponse> RemoveCall(
        WorkspaceRemoveParams parameters
    )
    {
        if (parameters.WorkspaceID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.WorkspaceID' cannot be null");
        }

        HttpRequest<WorkspaceRemoveParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            SpanName = "anthropic.organization.service_accounts.workspaces.remove",
            SpanResourceIds =
            [
                new("anthropic.organization.service_account.id", parameters.ServiceAccountID),
                new("anthropic.organization.service_account.workspace.id", parameters.WorkspaceID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var workspace = await response
                    .Deserialize<WorkspaceRemoveResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    workspace.Validate();
                }
                return workspace;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<WorkspaceRemoveResponse>> Remove(
        string workspaceID,
        WorkspaceRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Remove(parameters with { WorkspaceID = workspaceID }, cancellationToken);
    }
}
