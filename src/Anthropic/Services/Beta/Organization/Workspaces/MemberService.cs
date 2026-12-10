using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Workspaces;
using Anthropic.Models.Beta.Organization.Workspaces.Members;

namespace Anthropic.Services.Beta.Organization.Workspaces;

/// <inheritdoc/>
public sealed class MemberService : IMemberService
{
    readonly Lazy<MemberServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IMemberServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IMemberService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new MemberService(this._client.WithOptions(modifier));
    }

    public MemberService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new MemberServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<BetaWorkspaceMember> Retrieve(
        MemberRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaWorkspaceMember> Retrieve(
        string userID,
        MemberRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(parameters with { UserID = userID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaWorkspaceMember> Update(
        MemberUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaWorkspaceMember> Update(
        string userID,
        MemberUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with { UserID = userID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<MemberListPage> List(
        MemberListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<MemberListPage> List(
        string workspaceID,
        MemberListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { WorkspaceID = workspaceID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaWorkspaceMember> Add(
        MemberAddParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.AddCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaWorkspaceMember> Add(
        string workspaceID,
        MemberAddParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Add(parameters with { WorkspaceID = workspaceID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<MemberRemoveResponse> Remove(
        MemberRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RemoveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<MemberRemoveResponse> Remove(
        string userID,
        MemberRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Remove(parameters with { UserID = userID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class MemberServiceWithRawResponse : IMemberServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IMemberServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new MemberServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public MemberServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaWorkspaceMember>> Retrieve(
        MemberRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<MemberRetrieveParams, BetaWorkspaceMember> RetrieveCall(
        MemberRetrieveParams parameters
    )
    {
        if (parameters.UserID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.UserID' cannot be null");
        }

        HttpRequest<MemberRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.workspaces.members.retrieve",
            SpanResourceIds =
            [
                new("anthropic.organization.workspace.id", parameters.WorkspaceID),
                new("anthropic.organization.workspace.member.id", parameters.UserID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaWorkspaceMember = await response
                    .Deserialize<BetaWorkspaceMember>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaWorkspaceMember.Validate();
                }
                return betaWorkspaceMember;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaWorkspaceMember>> Retrieve(
        string userID,
        MemberRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(parameters with { UserID = userID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaWorkspaceMember>> Update(
        MemberUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<MemberUpdateParams, BetaWorkspaceMember> UpdateCall(
        MemberUpdateParams parameters
    )
    {
        if (parameters.UserID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.UserID' cannot be null");
        }

        HttpRequest<MemberUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.workspaces.members.update",
            SpanResourceIds =
            [
                new("anthropic.organization.workspace.id", parameters.WorkspaceID),
                new("anthropic.organization.workspace.member.id", parameters.UserID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaWorkspaceMember = await response
                    .Deserialize<BetaWorkspaceMember>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaWorkspaceMember.Validate();
                }
                return betaWorkspaceMember;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaWorkspaceMember>> Update(
        string userID,
        MemberUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with { UserID = userID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<MemberListPage>> List(
        MemberListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<MemberListParams, MemberListPage> ListCall(MemberListParams parameters)
    {
        if (parameters.WorkspaceID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.WorkspaceID' cannot be null");
        }

        HttpRequest<MemberListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.workspaces.members.list",
            SpanResourceIds = [new("anthropic.organization.workspace.id", parameters.WorkspaceID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<MemberListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new MemberListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<MemberListPage>> List(
        string workspaceID,
        MemberListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { WorkspaceID = workspaceID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaWorkspaceMember>> Add(
        MemberAddParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.AddCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<MemberAddParams, BetaWorkspaceMember> AddCall(MemberAddParams parameters)
    {
        if (parameters.WorkspaceID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.WorkspaceID' cannot be null");
        }

        HttpRequest<MemberAddParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.workspaces.members.add",
            SpanResourceIds = [new("anthropic.organization.workspace.id", parameters.WorkspaceID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaWorkspaceMember = await response
                    .Deserialize<BetaWorkspaceMember>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaWorkspaceMember.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.organization.workspace.member.id",
                    betaWorkspaceMember,
                    static created => created.UserID
                );
                return betaWorkspaceMember;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaWorkspaceMember>> Add(
        string workspaceID,
        MemberAddParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Add(parameters with { WorkspaceID = workspaceID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<MemberRemoveResponse>> Remove(
        MemberRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RemoveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<MemberRemoveParams, MemberRemoveResponse> RemoveCall(
        MemberRemoveParams parameters
    )
    {
        if (parameters.UserID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.UserID' cannot be null");
        }

        HttpRequest<MemberRemoveParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.workspaces.members.remove",
            SpanResourceIds =
            [
                new("anthropic.organization.workspace.id", parameters.WorkspaceID),
                new("anthropic.organization.workspace.member.id", parameters.UserID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var member = await response
                    .Deserialize<MemberRemoveResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    member.Validate();
                }
                return member;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<MemberRemoveResponse>> Remove(
        string userID,
        MemberRemoveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Remove(parameters with { UserID = userID }, cancellationToken);
    }
}
