using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Plugins;

namespace Anthropic.Services.Beta.Organization.ClaudeTag.Bundles;

/// <inheritdoc/>
public sealed class PluginService : IPluginService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "experimental-claude-tag-2026-10-21");
    }

    readonly Lazy<PluginServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IPluginServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IPluginService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new PluginService(this._client.WithOptions(modifier));
    }

    public PluginService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new PluginServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<BetaClaudeTagBundlePlugins> Retrieve(
        PluginRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaClaudeTagBundlePlugins> Retrieve(
        string bundleID,
        PluginRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { BundleID = bundleID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaClaudeTagBundlePlugins> Update(
        PluginUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaClaudeTagBundlePlugins> Update(
        string bundleID,
        PluginUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { BundleID = bundleID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class PluginServiceWithRawResponse : IPluginServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IPluginServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new PluginServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public PluginServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaClaudeTagBundlePlugins>> Retrieve(
        PluginRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<PluginRetrieveParams, BetaClaudeTagBundlePlugins> RetrieveCall(
        PluginRetrieveParams parameters
    )
    {
        if (parameters.BundleID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.BundleID' cannot be null");
        }

        HttpRequest<PluginRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.claude_tag.bundles.plugins.retrieve",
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
                var betaClaudeTagBundlePlugins = await response
                    .Deserialize<BetaClaudeTagBundlePlugins>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaClaudeTagBundlePlugins.Validate();
                }
                return betaClaudeTagBundlePlugins;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaClaudeTagBundlePlugins>> Retrieve(
        string bundleID,
        PluginRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { BundleID = bundleID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaClaudeTagBundlePlugins>> Update(
        PluginUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<PluginUpdateParams, BetaClaudeTagBundlePlugins> UpdateCall(
        PluginUpdateParams parameters
    )
    {
        if (parameters.BundleID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.BundleID' cannot be null");
        }

        HttpRequest<PluginUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.claude_tag.bundles.plugins.update",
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
                var betaClaudeTagBundlePlugins = await response
                    .Deserialize<BetaClaudeTagBundlePlugins>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaClaudeTagBundlePlugins.Validate();
                }
                return betaClaudeTagBundlePlugins;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaClaudeTagBundlePlugins>> Update(
        string bundleID,
        PluginUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { BundleID = bundleID }, cancellationToken);
    }
}
