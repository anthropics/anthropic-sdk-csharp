using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles;
using Bundles = Anthropic.Services.Beta.Organization.ClaudeTag.Bundles;

namespace Anthropic.Services.Beta.Organization.ClaudeTag;

/// <inheritdoc/>
public sealed class BundleService : IBundleService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "experimental-claude-tag-2026-10-21");
    }

    readonly Lazy<BundleServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IBundleServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IBundleService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new BundleService(this._client.WithOptions(modifier));
    }

    public BundleService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new BundleServiceWithRawResponse(client.WithRawResponse));
        _plugins = new(() => new Bundles::PluginService(client));
        _repositories = new(() => new Bundles::RepositoryService(client));
        _credentials = new(() => new Bundles::CredentialService(client));
        _domains = new(() => new Bundles::DomainService(client));
        _targets = new(() => new Bundles::TargetService(client));
    }

    readonly Lazy<Bundles::IPluginService> _plugins;
    public Bundles::IPluginService Plugins
    {
        get { return _plugins.Value; }
    }

    readonly Lazy<Bundles::IRepositoryService> _repositories;
    public Bundles::IRepositoryService Repositories
    {
        get { return _repositories.Value; }
    }

    readonly Lazy<Bundles::ICredentialService> _credentials;
    public Bundles::ICredentialService Credentials
    {
        get { return _credentials.Value; }
    }

    readonly Lazy<Bundles::IDomainService> _domains;
    public Bundles::IDomainService Domains
    {
        get { return _domains.Value; }
    }

    readonly Lazy<Bundles::ITargetService> _targets;
    public Bundles::ITargetService Targets
    {
        get { return _targets.Value; }
    }

    /// <inheritdoc/>
    public async Task<BetaClaudeTagBundle> Create(
        BundleCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaClaudeTagBundle> Retrieve(
        BundleRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaClaudeTagBundle> Retrieve(
        string bundleID,
        BundleRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { BundleID = bundleID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaClaudeTagBundle> Update(
        BundleUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaClaudeTagBundle> Update(
        string bundleID,
        BundleUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { BundleID = bundleID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BundleListPage> List(
        BundleListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }
}

/// <inheritdoc/>
public sealed class BundleServiceWithRawResponse : IBundleServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IBundleServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new BundleServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public BundleServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;

        _plugins = new(() => new Bundles::PluginServiceWithRawResponse(client));
        _repositories = new(() => new Bundles::RepositoryServiceWithRawResponse(client));
        _credentials = new(() => new Bundles::CredentialServiceWithRawResponse(client));
        _domains = new(() => new Bundles::DomainServiceWithRawResponse(client));
        _targets = new(() => new Bundles::TargetServiceWithRawResponse(client));
    }

    readonly Lazy<Bundles::IPluginServiceWithRawResponse> _plugins;
    public Bundles::IPluginServiceWithRawResponse Plugins
    {
        get { return _plugins.Value; }
    }

    readonly Lazy<Bundles::IRepositoryServiceWithRawResponse> _repositories;
    public Bundles::IRepositoryServiceWithRawResponse Repositories
    {
        get { return _repositories.Value; }
    }

    readonly Lazy<Bundles::ICredentialServiceWithRawResponse> _credentials;
    public Bundles::ICredentialServiceWithRawResponse Credentials
    {
        get { return _credentials.Value; }
    }

    readonly Lazy<Bundles::IDomainServiceWithRawResponse> _domains;
    public Bundles::IDomainServiceWithRawResponse Domains
    {
        get { return _domains.Value; }
    }

    readonly Lazy<Bundles::ITargetServiceWithRawResponse> _targets;
    public Bundles::ITargetServiceWithRawResponse Targets
    {
        get { return _targets.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaClaudeTagBundle>> Create(
        BundleCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BundleCreateParams, BetaClaudeTagBundle> CreateCall(
        BundleCreateParams parameters
    )
    {
        HttpRequest<BundleCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.claude_tag.bundles.create",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaClaudeTagBundle = await response
                    .Deserialize<BetaClaudeTagBundle>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaClaudeTagBundle.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.organization.claude_tag.bundle.id",
                    betaClaudeTagBundle,
                    static created => created.ID
                );
                return betaClaudeTagBundle;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaClaudeTagBundle>> Retrieve(
        BundleRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BundleRetrieveParams, BetaClaudeTagBundle> RetrieveCall(
        BundleRetrieveParams parameters
    )
    {
        if (parameters.BundleID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.BundleID' cannot be null");
        }

        HttpRequest<BundleRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.claude_tag.bundles.retrieve",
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
                var betaClaudeTagBundle = await response
                    .Deserialize<BetaClaudeTagBundle>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaClaudeTagBundle.Validate();
                }
                return betaClaudeTagBundle;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaClaudeTagBundle>> Retrieve(
        string bundleID,
        BundleRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { BundleID = bundleID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaClaudeTagBundle>> Update(
        BundleUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BundleUpdateParams, BetaClaudeTagBundle> UpdateCall(
        BundleUpdateParams parameters
    )
    {
        if (parameters.BundleID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.BundleID' cannot be null");
        }

        HttpRequest<BundleUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.claude_tag.bundles.update",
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
                var betaClaudeTagBundle = await response
                    .Deserialize<BetaClaudeTagBundle>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaClaudeTagBundle.Validate();
                }
                return betaClaudeTagBundle;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaClaudeTagBundle>> Update(
        string bundleID,
        BundleUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { BundleID = bundleID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BundleListPage>> List(
        BundleListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BundleListParams, BundleListPage> ListCall(BundleListParams? parameters)
    {
        parameters ??= new();

        HttpRequest<BundleListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.claude_tag.bundles.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<BundleListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new BundleListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }
}
