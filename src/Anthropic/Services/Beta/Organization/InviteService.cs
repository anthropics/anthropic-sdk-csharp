using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Invites;

namespace Anthropic.Services.Beta.Organization;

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
    public async Task<BetaOrganizationInvite> Create(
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
    public async Task<BetaOrganizationInvite> Retrieve(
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
    public Task<BetaOrganizationInvite> Retrieve(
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
    public async Task<HttpResponse<BetaOrganizationInvite>> Create(
        InviteCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<InviteCreateParams, BetaOrganizationInvite> CreateCall(
        InviteCreateParams parameters
    )
    {
        HttpRequest<InviteCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.invites.create",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaOrganizationInvite = await response
                    .Deserialize<BetaOrganizationInvite>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaOrganizationInvite.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.organization.invite.id",
                    betaOrganizationInvite,
                    static created => created.ID
                );
                return betaOrganizationInvite;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaOrganizationInvite>> Retrieve(
        InviteRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<InviteRetrieveParams, BetaOrganizationInvite> RetrieveCall(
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
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.invites.retrieve",
            SpanResourceIds = [new("anthropic.organization.invite.id", parameters.InviteID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaOrganizationInvite = await response
                    .Deserialize<BetaOrganizationInvite>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaOrganizationInvite.Validate();
                }
                return betaOrganizationInvite;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaOrganizationInvite>> Retrieve(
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
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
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
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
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
