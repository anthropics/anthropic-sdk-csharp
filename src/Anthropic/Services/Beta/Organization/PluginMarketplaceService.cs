using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.PluginMarketplaces;

namespace Anthropic.Services.Beta.Organization;

/// <inheritdoc/>
public sealed class PluginMarketplaceService : IPluginMarketplaceService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "ce-plugins-2026-09-01");
    }

    readonly Lazy<PluginMarketplaceServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IPluginMarketplaceServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IPluginMarketplaceService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new PluginMarketplaceService(this._client.WithOptions(modifier));
    }

    public PluginMarketplaceService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new PluginMarketplaceServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<BetaPluginMarketplace> Retrieve(
        PluginMarketplaceRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaPluginMarketplace> Retrieve(
        string marketplaceID,
        PluginMarketplaceRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { MarketplaceID = marketplaceID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaPluginMarketplace> Update(
        PluginMarketplaceUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaPluginMarketplace> Update(
        string marketplaceID,
        PluginMarketplaceUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with { MarketplaceID = marketplaceID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<PluginMarketplaceListPage> List(
        PluginMarketplaceListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaPluginMarketplaceValidationReport> ValidateArchive(
        PluginMarketplaceValidateArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ValidateArchiveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaPluginMarketplaceValidationReport> ValidateRepository(
        PluginMarketplaceValidateRepositoryParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ValidateRepositoryCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }
}

/// <inheritdoc/>
public sealed class PluginMarketplaceServiceWithRawResponse
    : IPluginMarketplaceServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IPluginMarketplaceServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new PluginMarketplaceServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public PluginMarketplaceServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaPluginMarketplace>> Retrieve(
        PluginMarketplaceRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<PluginMarketplaceRetrieveParams, BetaPluginMarketplace> RetrieveCall(
        PluginMarketplaceRetrieveParams parameters
    )
    {
        if (parameters.MarketplaceID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.MarketplaceID' cannot be null");
        }

        HttpRequest<PluginMarketplaceRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.plugin_marketplaces.retrieve",
            SpanResourceIds =
            [
                new("anthropic.organization.plugin_marketplace.id", parameters.MarketplaceID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaPluginMarketplace = await response
                    .Deserialize<BetaPluginMarketplace>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaPluginMarketplace.Validate();
                }
                return betaPluginMarketplace;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaPluginMarketplace>> Retrieve(
        string marketplaceID,
        PluginMarketplaceRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { MarketplaceID = marketplaceID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaPluginMarketplace>> Update(
        PluginMarketplaceUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<PluginMarketplaceUpdateParams, BetaPluginMarketplace> UpdateCall(
        PluginMarketplaceUpdateParams parameters
    )
    {
        if (parameters.MarketplaceID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.MarketplaceID' cannot be null");
        }

        HttpRequest<PluginMarketplaceUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.plugin_marketplaces.update",
            SpanResourceIds =
            [
                new("anthropic.organization.plugin_marketplace.id", parameters.MarketplaceID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaPluginMarketplace = await response
                    .Deserialize<BetaPluginMarketplace>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaPluginMarketplace.Validate();
                }
                return betaPluginMarketplace;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaPluginMarketplace>> Update(
        string marketplaceID,
        PluginMarketplaceUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with { MarketplaceID = marketplaceID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<PluginMarketplaceListPage>> List(
        PluginMarketplaceListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<PluginMarketplaceListParams, PluginMarketplaceListPage> ListCall(
        PluginMarketplaceListParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<PluginMarketplaceListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.plugin_marketplaces.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<PluginMarketplaceListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new PluginMarketplaceListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaPluginMarketplaceValidationReport>> ValidateArchive(
        PluginMarketplaceValidateArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ValidateArchiveCall(parameters)
            .Send(cancellationToken)
            .ConfigureAwait(false);
    }

    internal HttpCall<
        PluginMarketplaceValidateArchiveParams,
        BetaPluginMarketplaceValidationReport
    > ValidateArchiveCall(PluginMarketplaceValidateArchiveParams parameters)
    {
        HttpRequest<PluginMarketplaceValidateArchiveParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.plugin_marketplaces.validate_archive",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaPluginMarketplaceValidationReport = await response
                    .Deserialize<BetaPluginMarketplaceValidationReport>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaPluginMarketplaceValidationReport.Validate();
                }
                return betaPluginMarketplaceValidationReport;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaPluginMarketplaceValidationReport>> ValidateRepository(
        PluginMarketplaceValidateRepositoryParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ValidateRepositoryCall(parameters)
            .Send(cancellationToken)
            .ConfigureAwait(false);
    }

    internal HttpCall<
        PluginMarketplaceValidateRepositoryParams,
        BetaPluginMarketplaceValidationReport
    > ValidateRepositoryCall(PluginMarketplaceValidateRepositoryParams parameters)
    {
        HttpRequest<PluginMarketplaceValidateRepositoryParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.plugin_marketplaces.validate_repository",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaPluginMarketplaceValidationReport = await response
                    .Deserialize<BetaPluginMarketplaceValidationReport>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaPluginMarketplaceValidationReport.Validate();
                }
                return betaPluginMarketplaceValidationReport;
            }
        );
    }
}
