using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.Workspaces.ServiceAccounts;
using ServiceAccounts = Anthropic.Models.Organization.ServiceAccounts;

namespace Anthropic.Services.Organization.Workspaces;

/// <inheritdoc/>
public sealed class ServiceAccountService : IServiceAccountService
{
    readonly Lazy<ServiceAccountServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IServiceAccountServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IServiceAccountService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new ServiceAccountService(this._client.WithOptions(modifier));
    }

    public ServiceAccountService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new ServiceAccountServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<ServiceAccounts::ServiceAccountWorkspaceMember> Retrieve(
        ServiceAccountRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<ServiceAccounts::ServiceAccountWorkspaceMember> Retrieve(
        string serviceAccountID,
        ServiceAccountRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(
            parameters with
            {
                ServiceAccountID = serviceAccountID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<ServiceAccounts::ServiceAccountWorkspaceMember> Update(
        ServiceAccountUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<ServiceAccounts::ServiceAccountWorkspaceMember> Update(
        string serviceAccountID,
        ServiceAccountUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(
            parameters with
            {
                ServiceAccountID = serviceAccountID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<ServiceAccountListPage> List(
        ServiceAccountListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<ServiceAccountListPage> List(
        string workspaceID,
        ServiceAccountListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { WorkspaceID = workspaceID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<ServiceAccounts::ServiceAccountWorkspaceMember> Add(
        ServiceAccountAddParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.AddCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<ServiceAccounts::ServiceAccountWorkspaceMember> Add(
        string workspaceID,
        ServiceAccountAddParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Add(parameters with { WorkspaceID = workspaceID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<ServiceAccountRemoveResponse> Remove(
        ServiceAccountRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RemoveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<ServiceAccountRemoveResponse> Remove(
        string serviceAccountID,
        ServiceAccountRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Remove(
            parameters with
            {
                ServiceAccountID = serviceAccountID,
            },
            cancellationToken
        );
    }
}

/// <inheritdoc/>
public sealed class ServiceAccountServiceWithRawResponse : IServiceAccountServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IServiceAccountServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new ServiceAccountServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public ServiceAccountServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<ServiceAccounts::ServiceAccountWorkspaceMember>> Retrieve(
        ServiceAccountRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<
        ServiceAccountRetrieveParams,
        ServiceAccounts::ServiceAccountWorkspaceMember
    > RetrieveCall(ServiceAccountRetrieveParams parameters)
    {
        if (parameters.ServiceAccountID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ServiceAccountID' cannot be null");
        }

        HttpRequest<ServiceAccountRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            SpanName = "anthropic.organization.workspaces.service_accounts.retrieve",
            SpanResourceIds =
            [
                new("anthropic.organization.workspace.id", parameters.WorkspaceID),
                new(
                    "anthropic.organization.workspace.service_account.id",
                    parameters.ServiceAccountID
                ),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var serviceAccountWorkspaceMember = await response
                    .Deserialize<ServiceAccounts::ServiceAccountWorkspaceMember>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    serviceAccountWorkspaceMember.Validate();
                }
                return serviceAccountWorkspaceMember;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<ServiceAccounts::ServiceAccountWorkspaceMember>> Retrieve(
        string serviceAccountID,
        ServiceAccountRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(
            parameters with
            {
                ServiceAccountID = serviceAccountID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<ServiceAccounts::ServiceAccountWorkspaceMember>> Update(
        ServiceAccountUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<
        ServiceAccountUpdateParams,
        ServiceAccounts::ServiceAccountWorkspaceMember
    > UpdateCall(ServiceAccountUpdateParams parameters)
    {
        if (parameters.ServiceAccountID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ServiceAccountID' cannot be null");
        }

        HttpRequest<ServiceAccountUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            SpanName = "anthropic.organization.workspaces.service_accounts.update",
            SpanResourceIds =
            [
                new("anthropic.organization.workspace.id", parameters.WorkspaceID),
                new(
                    "anthropic.organization.workspace.service_account.id",
                    parameters.ServiceAccountID
                ),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var serviceAccountWorkspaceMember = await response
                    .Deserialize<ServiceAccounts::ServiceAccountWorkspaceMember>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    serviceAccountWorkspaceMember.Validate();
                }
                return serviceAccountWorkspaceMember;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<ServiceAccounts::ServiceAccountWorkspaceMember>> Update(
        string serviceAccountID,
        ServiceAccountUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(
            parameters with
            {
                ServiceAccountID = serviceAccountID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<ServiceAccountListPage>> List(
        ServiceAccountListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ServiceAccountListParams, ServiceAccountListPage> ListCall(
        ServiceAccountListParams parameters
    )
    {
        if (parameters.WorkspaceID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.WorkspaceID' cannot be null");
        }

        HttpRequest<ServiceAccountListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            SpanName = "anthropic.organization.workspaces.service_accounts.list",
            SpanResourceIds = [new("anthropic.organization.workspace.id", parameters.WorkspaceID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<ServiceAccountListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new ServiceAccountListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<ServiceAccountListPage>> List(
        string workspaceID,
        ServiceAccountListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { WorkspaceID = workspaceID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<ServiceAccounts::ServiceAccountWorkspaceMember>> Add(
        ServiceAccountAddParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.AddCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<
        ServiceAccountAddParams,
        ServiceAccounts::ServiceAccountWorkspaceMember
    > AddCall(ServiceAccountAddParams parameters)
    {
        if (parameters.WorkspaceID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.WorkspaceID' cannot be null");
        }

        HttpRequest<ServiceAccountAddParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            SpanName = "anthropic.organization.workspaces.service_accounts.add",
            SpanResourceIds = [new("anthropic.organization.workspace.id", parameters.WorkspaceID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var serviceAccountWorkspaceMember = await response
                    .Deserialize<ServiceAccounts::ServiceAccountWorkspaceMember>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    serviceAccountWorkspaceMember.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.organization.workspace.service_account.id",
                    serviceAccountWorkspaceMember,
                    static created => created.ServiceAccountID
                );
                return serviceAccountWorkspaceMember;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<ServiceAccounts::ServiceAccountWorkspaceMember>> Add(
        string workspaceID,
        ServiceAccountAddParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Add(parameters with { WorkspaceID = workspaceID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<ServiceAccountRemoveResponse>> Remove(
        ServiceAccountRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RemoveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ServiceAccountRemoveParams, ServiceAccountRemoveResponse> RemoveCall(
        ServiceAccountRemoveParams parameters
    )
    {
        if (parameters.ServiceAccountID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ServiceAccountID' cannot be null");
        }

        HttpRequest<ServiceAccountRemoveParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            SpanName = "anthropic.organization.workspaces.service_accounts.remove",
            SpanResourceIds =
            [
                new("anthropic.organization.workspace.id", parameters.WorkspaceID),
                new(
                    "anthropic.organization.workspace.service_account.id",
                    parameters.ServiceAccountID
                ),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var serviceAccount = await response
                    .Deserialize<ServiceAccountRemoveResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    serviceAccount.Validate();
                }
                return serviceAccount;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<ServiceAccountRemoveResponse>> Remove(
        string serviceAccountID,
        ServiceAccountRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Remove(
            parameters with
            {
                ServiceAccountID = serviceAccountID,
            },
            cancellationToken
        );
    }
}
