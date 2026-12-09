using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.Invites;

namespace Anthropic.Services.Organization;

/// <inheritdoc/>
public sealed class InviteService : IInviteService
{
    readonly Lazy<InviteServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IInviteServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IInviteService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new InviteService(this._client.WithOptions(modifier));
    }

    public InviteService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new InviteServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<OrganizationInvite> Create(
        InviteCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<OrganizationInvite> Retrieve(
        InviteRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<OrganizationInvite> Retrieve(
        string inviteID,
        InviteRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { InviteID = inviteID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<InviteListPage> List(
        InviteListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<InviteDeleteResponse> Delete(
        InviteDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.DeleteCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<InviteDeleteResponse> Delete(
        string inviteID,
        InviteDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { InviteID = inviteID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class InviteServiceWithRawResponse : IInviteServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IInviteServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new InviteServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public InviteServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<OrganizationInvite>> Create(
        InviteCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<InviteCreateParams, OrganizationInvite> CreateCall(
        InviteCreateParams parameters
    )
    {
        HttpRequest<InviteCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            SpanName = "anthropic.organization.invites.create",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var organizationInvite = await response
                    .Deserialize<OrganizationInvite>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    organizationInvite.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.organization.invite.id",
                    organizationInvite,
                    static created => created.ID
                );
                return organizationInvite;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<OrganizationInvite>> Retrieve(
        InviteRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<InviteRetrieveParams, OrganizationInvite> RetrieveCall(
        InviteRetrieveParams parameters
    )
    {
        if (parameters.InviteID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.InviteID' cannot be null");
        }

        HttpRequest<InviteRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            SpanName = "anthropic.organization.invites.retrieve",
            SpanResourceIds = [new("anthropic.organization.invite.id", parameters.InviteID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var organizationInvite = await response
                    .Deserialize<OrganizationInvite>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    organizationInvite.Validate();
                }
                return organizationInvite;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<OrganizationInvite>> Retrieve(
        string inviteID,
        InviteRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { InviteID = inviteID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<InviteListPage>> List(
        InviteListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<InviteListParams, InviteListPage> ListCall(InviteListParams? parameters)
    {
        parameters ??= new();

        HttpRequest<InviteListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            SpanName = "anthropic.organization.invites.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<InviteListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new InviteListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<InviteDeleteResponse>> Delete(
        InviteDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.DeleteCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<InviteDeleteParams, InviteDeleteResponse> DeleteCall(
        InviteDeleteParams parameters
    )
    {
        if (parameters.InviteID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.InviteID' cannot be null");
        }

        HttpRequest<InviteDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            SpanName = "anthropic.organization.invites.delete",
            SpanResourceIds = [new("anthropic.organization.invite.id", parameters.InviteID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var invite = await response
                    .Deserialize<InviteDeleteResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    invite.Validate();
                }
                return invite;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<InviteDeleteResponse>> Delete(
        string inviteID,
        InviteDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { InviteID = inviteID }, cancellationToken);
    }
}
