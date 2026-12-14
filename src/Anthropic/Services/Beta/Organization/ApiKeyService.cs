using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.ApiKeys;

namespace Anthropic.Services.Beta.Organization;

/// <inheritdoc/>
public sealed class ApiKeyService : IApiKeyService
{
    readonly Lazy<ApiKeyServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IApiKeyServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IApiKeyService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new ApiKeyService(this._client.WithOptions(modifier));
    }

    public ApiKeyService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new ApiKeyServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<BetaApiKey> Retrieve(
        ApiKeyRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaApiKey> Retrieve(
        string apiKeyID,
        ApiKeyRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { ApiKeyID = apiKeyID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaApiKey> Update(
        ApiKeyUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaApiKey> Update(
        string apiKeyID,
        ApiKeyUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { ApiKeyID = apiKeyID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<ApiKeyListPage> List(
        ApiKeyListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaDeletedApiKey> Delete(
        ApiKeyDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.DeleteCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaDeletedApiKey> Delete(
        string apiKeyID,
        ApiKeyDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { ApiKeyID = apiKeyID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class ApiKeyServiceWithRawResponse : IApiKeyServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IApiKeyServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new ApiKeyServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public ApiKeyServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaApiKey>> Retrieve(
        ApiKeyRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ApiKeyRetrieveParams, BetaApiKey> RetrieveCall(
        ApiKeyRetrieveParams parameters
    )
    {
        if (parameters.ApiKeyID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ApiKeyID' cannot be null");
        }

        HttpRequest<ApiKeyRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.api_keys.retrieve",
            SpanResourceIds = [new("anthropic.organization.api_key.id", parameters.ApiKeyID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaApiKey = await response
                    .Deserialize<BetaApiKey>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaApiKey.Validate();
                }
                return betaApiKey;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaApiKey>> Retrieve(
        string apiKeyID,
        ApiKeyRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { ApiKeyID = apiKeyID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaApiKey>> Update(
        ApiKeyUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ApiKeyUpdateParams, BetaApiKey> UpdateCall(ApiKeyUpdateParams parameters)
    {
        if (parameters.ApiKeyID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ApiKeyID' cannot be null");
        }

        HttpRequest<ApiKeyUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.api_keys.update",
            SpanResourceIds = [new("anthropic.organization.api_key.id", parameters.ApiKeyID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaApiKey = await response
                    .Deserialize<BetaApiKey>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaApiKey.Validate();
                }
                return betaApiKey;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaApiKey>> Update(
        string apiKeyID,
        ApiKeyUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { ApiKeyID = apiKeyID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<ApiKeyListPage>> List(
        ApiKeyListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ApiKeyListParams, ApiKeyListPage> ListCall(ApiKeyListParams? parameters)
    {
        parameters ??= new();

        HttpRequest<ApiKeyListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.api_keys.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<ApiKeyListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new ApiKeyListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaDeletedApiKey>> Delete(
        ApiKeyDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.DeleteCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ApiKeyDeleteParams, BetaDeletedApiKey> DeleteCall(
        ApiKeyDeleteParams parameters
    )
    {
        if (parameters.ApiKeyID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ApiKeyID' cannot be null");
        }

        HttpRequest<ApiKeyDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.api_keys.delete",
            SpanResourceIds = [new("anthropic.organization.api_key.id", parameters.ApiKeyID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaDeletedApiKey = await response
                    .Deserialize<BetaDeletedApiKey>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaDeletedApiKey.Validate();
                }
                return betaDeletedApiKey;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaDeletedApiKey>> Delete(
        string apiKeyID,
        ApiKeyDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { ApiKeyID = apiKeyID }, cancellationToken);
    }
}
