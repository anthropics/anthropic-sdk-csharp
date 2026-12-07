using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.RbacGroups;
using Anthropic.Services.Beta.Organization.RbacGroups;

namespace Anthropic.Services.Beta.Organization;

/// <inheritdoc/>
public sealed class RbacGroupService : IRbacGroupService
{
    readonly Lazy<RbacGroupServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IRbacGroupServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IRbacGroupService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new RbacGroupService(this._client.WithOptions(modifier));
    }

    public RbacGroupService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new RbacGroupServiceWithRawResponse(client.WithRawResponse));
        _members = new(() => new MemberService(client));
    }

    readonly Lazy<IMemberService> _members;
    public IMemberService Members
    {
        get { return _members.Value; }
    }

    /// <inheritdoc/>
    public async Task<BetaRbacGroup> Create(
        RbacGroupCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaRbacGroup> Retrieve(
        RbacGroupRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaRbacGroup> Retrieve(
        string rbacGroupID,
        RbacGroupRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { RbacGroupID = rbacGroupID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaRbacGroup> Update(
        RbacGroupUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaRbacGroup> Update(
        string rbacGroupID,
        RbacGroupUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { RbacGroupID = rbacGroupID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<RbacGroupListPage> List(
        RbacGroupListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaDeletedRbacGroup> Delete(
        RbacGroupDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.DeleteCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaDeletedRbacGroup> Delete(
        string rbacGroupID,
        RbacGroupDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { RbacGroupID = rbacGroupID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class RbacGroupServiceWithRawResponse : IRbacGroupServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IRbacGroupServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new RbacGroupServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public RbacGroupServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;

        _members = new(() => new MemberServiceWithRawResponse(client));
    }

    readonly Lazy<IMemberServiceWithRawResponse> _members;
    public IMemberServiceWithRawResponse Members
    {
        get { return _members.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaRbacGroup>> Create(
        RbacGroupCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<RbacGroupCreateParams, BetaRbacGroup> CreateCall(
        RbacGroupCreateParams parameters
    )
    {
        HttpRequest<RbacGroupCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.rbac_groups.create",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaRbacGroup = await response
                    .Deserialize<BetaRbacGroup>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaRbacGroup.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.organization.rbac_group.id",
                    betaRbacGroup,
                    static created => created.ID
                );
                return betaRbacGroup;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaRbacGroup>> Retrieve(
        RbacGroupRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<RbacGroupRetrieveParams, BetaRbacGroup> RetrieveCall(
        RbacGroupRetrieveParams parameters
    )
    {
        if (parameters.RbacGroupID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.RbacGroupID' cannot be null");
        }

        HttpRequest<RbacGroupRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.rbac_groups.retrieve",
            SpanResourceIds = [new("anthropic.organization.rbac_group.id", parameters.RbacGroupID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaRbacGroup = await response
                    .Deserialize<BetaRbacGroup>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaRbacGroup.Validate();
                }
                return betaRbacGroup;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaRbacGroup>> Retrieve(
        string rbacGroupID,
        RbacGroupRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { RbacGroupID = rbacGroupID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaRbacGroup>> Update(
        RbacGroupUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<RbacGroupUpdateParams, BetaRbacGroup> UpdateCall(
        RbacGroupUpdateParams parameters
    )
    {
        if (parameters.RbacGroupID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.RbacGroupID' cannot be null");
        }

        HttpRequest<RbacGroupUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.rbac_groups.update",
            SpanResourceIds = [new("anthropic.organization.rbac_group.id", parameters.RbacGroupID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaRbacGroup = await response
                    .Deserialize<BetaRbacGroup>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaRbacGroup.Validate();
                }
                return betaRbacGroup;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaRbacGroup>> Update(
        string rbacGroupID,
        RbacGroupUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { RbacGroupID = rbacGroupID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<RbacGroupListPage>> List(
        RbacGroupListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<RbacGroupListParams, RbacGroupListPage> ListCall(
        RbacGroupListParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<RbacGroupListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.rbac_groups.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<RbacGroupListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new RbacGroupListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaDeletedRbacGroup>> Delete(
        RbacGroupDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.DeleteCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<RbacGroupDeleteParams, BetaDeletedRbacGroup> DeleteCall(
        RbacGroupDeleteParams parameters
    )
    {
        if (parameters.RbacGroupID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.RbacGroupID' cannot be null");
        }

        HttpRequest<RbacGroupDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.rbac_groups.delete",
            SpanResourceIds = [new("anthropic.organization.rbac_group.id", parameters.RbacGroupID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaDeletedRbacGroup = await response
                    .Deserialize<BetaDeletedRbacGroup>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaDeletedRbacGroup.Validate();
                }
                return betaDeletedRbacGroup;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaDeletedRbacGroup>> Delete(
        string rbacGroupID,
        RbacGroupDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { RbacGroupID = rbacGroupID }, cancellationToken);
    }
}
