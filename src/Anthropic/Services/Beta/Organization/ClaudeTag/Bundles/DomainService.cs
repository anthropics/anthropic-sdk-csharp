using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

namespace Anthropic.Services.Beta.Organization.ClaudeTag.Bundles;

/// <inheritdoc/>
public sealed class DomainService : IDomainService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "experimental-claude-tag-2026-10-21");
    }

    readonly Lazy<DomainServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IDomainServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IDomainService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new DomainService(this._client.WithOptions(modifier));
    }

    public DomainService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new DomainServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<BetaClaudeTagBundleDomain> Create(
        DomainCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaClaudeTagBundleDomain> Create(
        string bundleID,
        DomainCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Create(parameters with { BundleID = bundleID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaClaudeTagBundleDomain> Retrieve(
        DomainRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaClaudeTagBundleDomain> Retrieve(
        string domainID,
        DomainRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(parameters with { DomainID = domainID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaClaudeTagBundleDomain> Update(
        DomainUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaClaudeTagBundleDomain> Update(
        string domainID,
        DomainUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with { DomainID = domainID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<DomainListPage> List(
        DomainListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<DomainListPage> List(
        string bundleID,
        DomainListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { BundleID = bundleID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaClaudeTagDeletedBundleDomain> Delete(
        DomainDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.DeleteCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaClaudeTagDeletedBundleDomain> Delete(
        string domainID,
        DomainDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Delete(parameters with { DomainID = domainID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class DomainServiceWithRawResponse : IDomainServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IDomainServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new DomainServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public DomainServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaClaudeTagBundleDomain>> Create(
        DomainCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<DomainCreateParams, BetaClaudeTagBundleDomain> CreateCall(
        DomainCreateParams parameters
    )
    {
        if (parameters.BundleID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.BundleID' cannot be null");
        }

        HttpRequest<DomainCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.claude_tag.bundles.domains.create",
            SpanResourceIds =
            [
                new("anthropic.organization.claude_tag.bundle.id", parameters.BundleID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaClaudeTagBundleDomain = await response
                    .Deserialize<BetaClaudeTagBundleDomain>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaClaudeTagBundleDomain.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.organization.claude_tag.bundle.domain.id",
                    betaClaudeTagBundleDomain,
                    static created => created.ID
                );
                return betaClaudeTagBundleDomain;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaClaudeTagBundleDomain>> Create(
        string bundleID,
        DomainCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Create(parameters with { BundleID = bundleID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaClaudeTagBundleDomain>> Retrieve(
        DomainRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<DomainRetrieveParams, BetaClaudeTagBundleDomain> RetrieveCall(
        DomainRetrieveParams parameters
    )
    {
        if (parameters.DomainID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.DomainID' cannot be null");
        }

        HttpRequest<DomainRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.claude_tag.bundles.domains.retrieve",
            SpanResourceIds =
            [
                new("anthropic.organization.claude_tag.bundle.id", parameters.BundleID),
                new("anthropic.organization.claude_tag.bundle.domain.id", parameters.DomainID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaClaudeTagBundleDomain = await response
                    .Deserialize<BetaClaudeTagBundleDomain>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaClaudeTagBundleDomain.Validate();
                }
                return betaClaudeTagBundleDomain;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaClaudeTagBundleDomain>> Retrieve(
        string domainID,
        DomainRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(parameters with { DomainID = domainID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaClaudeTagBundleDomain>> Update(
        DomainUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<DomainUpdateParams, BetaClaudeTagBundleDomain> UpdateCall(
        DomainUpdateParams parameters
    )
    {
        if (parameters.DomainID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.DomainID' cannot be null");
        }

        HttpRequest<DomainUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.claude_tag.bundles.domains.update",
            SpanResourceIds =
            [
                new("anthropic.organization.claude_tag.bundle.id", parameters.BundleID),
                new("anthropic.organization.claude_tag.bundle.domain.id", parameters.DomainID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaClaudeTagBundleDomain = await response
                    .Deserialize<BetaClaudeTagBundleDomain>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaClaudeTagBundleDomain.Validate();
                }
                return betaClaudeTagBundleDomain;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaClaudeTagBundleDomain>> Update(
        string domainID,
        DomainUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with { DomainID = domainID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<DomainListPage>> List(
        DomainListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<DomainListParams, DomainListPage> ListCall(DomainListParams parameters)
    {
        if (parameters.BundleID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.BundleID' cannot be null");
        }

        HttpRequest<DomainListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.claude_tag.bundles.domains.list",
            SpanResourceIds =
            [
                new("anthropic.organization.claude_tag.bundle.id", parameters.BundleID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<DomainListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new DomainListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<DomainListPage>> List(
        string bundleID,
        DomainListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { BundleID = bundleID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaClaudeTagDeletedBundleDomain>> Delete(
        DomainDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.DeleteCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<DomainDeleteParams, BetaClaudeTagDeletedBundleDomain> DeleteCall(
        DomainDeleteParams parameters
    )
    {
        if (parameters.DomainID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.DomainID' cannot be null");
        }

        HttpRequest<DomainDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.claude_tag.bundles.domains.delete",
            SpanResourceIds =
            [
                new("anthropic.organization.claude_tag.bundle.id", parameters.BundleID),
                new("anthropic.organization.claude_tag.bundle.domain.id", parameters.DomainID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaClaudeTagDeletedBundleDomain = await response
                    .Deserialize<BetaClaudeTagDeletedBundleDomain>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaClaudeTagDeletedBundleDomain.Validate();
                }
                return betaClaudeTagDeletedBundleDomain;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaClaudeTagDeletedBundleDomain>> Delete(
        string domainID,
        DomainDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Delete(parameters with { DomainID = domainID }, cancellationToken);
    }
}
