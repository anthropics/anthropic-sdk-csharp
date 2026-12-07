using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Federation.Rules;
using Rules = Anthropic.Services.Beta.Organization.Federation.Rules;

namespace Anthropic.Services.Beta.Organization.Federation;

/// <inheritdoc/>
public sealed class RuleService : IRuleService
{
    readonly Lazy<RuleServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IRuleServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IRuleService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new RuleService(this._client.WithOptions(modifier));
    }

    public RuleService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new RuleServiceWithRawResponse(client.WithRawResponse));
        _workspaces = new(() => new Rules::WorkspaceService(client));
    }

    readonly Lazy<Rules::IWorkspaceService> _workspaces;
    public Rules::IWorkspaceService Workspaces
    {
        get { return _workspaces.Value; }
    }

    /// <inheritdoc/>
    public async Task<BetaFederationRule> Create(
        RuleCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaFederationRule> Retrieve(
        RuleRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaFederationRule> Retrieve(
        string federationRuleID,
        RuleRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                FederationRuleID = federationRuleID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<BetaFederationRule> Update(
        RuleUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaFederationRule> Update(
        string federationRuleID,
        RuleUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(
            parameters with
            {
                FederationRuleID = federationRuleID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<RuleListPage> List(
        RuleListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaFederationRule> Archive(
        RuleArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ArchiveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaFederationRule> Archive(
        string federationRuleID,
        RuleArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Archive(
            parameters with
            {
                FederationRuleID = federationRuleID,
            },
            cancellationToken
        );
    }
}

/// <inheritdoc/>
public sealed class RuleServiceWithRawResponse : IRuleServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IRuleServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new RuleServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public RuleServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;

        _workspaces = new(() => new Rules::WorkspaceServiceWithRawResponse(client));
    }

    readonly Lazy<Rules::IWorkspaceServiceWithRawResponse> _workspaces;
    public Rules::IWorkspaceServiceWithRawResponse Workspaces
    {
        get { return _workspaces.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaFederationRule>> Create(
        RuleCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<RuleCreateParams, BetaFederationRule> CreateCall(RuleCreateParams parameters)
    {
        HttpRequest<RuleCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.federation.rules.create",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaFederationRule = await response
                    .Deserialize<BetaFederationRule>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaFederationRule.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.organization.federation_rule.id",
                    betaFederationRule,
                    static created => created.ID
                );
                return betaFederationRule;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaFederationRule>> Retrieve(
        RuleRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<RuleRetrieveParams, BetaFederationRule> RetrieveCall(
        RuleRetrieveParams parameters
    )
    {
        if (parameters.FederationRuleID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.FederationRuleID' cannot be null");
        }

        HttpRequest<RuleRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.federation.rules.retrieve",
            SpanResourceIds =
            [
                new("anthropic.organization.federation_rule.id", parameters.FederationRuleID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaFederationRule = await response
                    .Deserialize<BetaFederationRule>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaFederationRule.Validate();
                }
                return betaFederationRule;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaFederationRule>> Retrieve(
        string federationRuleID,
        RuleRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                FederationRuleID = federationRuleID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaFederationRule>> Update(
        RuleUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<RuleUpdateParams, BetaFederationRule> UpdateCall(RuleUpdateParams parameters)
    {
        if (parameters.FederationRuleID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.FederationRuleID' cannot be null");
        }

        HttpRequest<RuleUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.federation.rules.update",
            SpanResourceIds =
            [
                new("anthropic.organization.federation_rule.id", parameters.FederationRuleID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaFederationRule = await response
                    .Deserialize<BetaFederationRule>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaFederationRule.Validate();
                }
                return betaFederationRule;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaFederationRule>> Update(
        string federationRuleID,
        RuleUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(
            parameters with
            {
                FederationRuleID = federationRuleID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<RuleListPage>> List(
        RuleListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<RuleListParams, RuleListPage> ListCall(RuleListParams? parameters)
    {
        parameters ??= new();

        HttpRequest<RuleListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.federation.rules.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<RuleListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new RuleListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaFederationRule>> Archive(
        RuleArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ArchiveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<RuleArchiveParams, BetaFederationRule> ArchiveCall(
        RuleArchiveParams parameters
    )
    {
        if (parameters.FederationRuleID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.FederationRuleID' cannot be null");
        }

        HttpRequest<RuleArchiveParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.federation.rules.archive",
            SpanResourceIds =
            [
                new("anthropic.organization.federation_rule.id", parameters.FederationRuleID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaFederationRule = await response
                    .Deserialize<BetaFederationRule>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaFederationRule.Validate();
                }
                return betaFederationRule;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaFederationRule>> Archive(
        string federationRuleID,
        RuleArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Archive(
            parameters with
            {
                FederationRuleID = federationRuleID,
            },
            cancellationToken
        );
    }
}
