using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Plugins.Shares;

namespace Anthropic.Services.Beta.Organization.Plugins;

/// <inheritdoc/>
public sealed class ShareService : IShareService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "ce-plugins-2026-09-01");
    }

    readonly Lazy<ShareServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IShareServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IShareService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new ShareService(this._client.WithOptions(modifier));
    }

    public ShareService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new ShareServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<ShareListPage> List(
        ShareListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<ShareListPage> List(
        string pluginID,
        ShareListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { PluginID = pluginID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class ShareServiceWithRawResponse : IShareServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IShareServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new ShareServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public ShareServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<ShareListPage>> List(
        ShareListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ShareListParams, ShareListPage> ListCall(ShareListParams parameters)
    {
        if (parameters.PluginID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.PluginID' cannot be null");
        }

        HttpRequest<ShareListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.plugins.shares.list",
            SpanResourceIds = [new("anthropic.organization.plugin.id", parameters.PluginID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<ShareListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new ShareListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<ShareListPage>> List(
        string pluginID,
        ShareListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { PluginID = pluginID }, cancellationToken);
    }
}
