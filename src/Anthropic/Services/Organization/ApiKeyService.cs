using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.ApiKeys;

namespace Anthropic.Services.Organization;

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
    public async Task<ApiKey> Retrieve(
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
    public Task<ApiKey> Retrieve(
        string apiKeyID,
        ApiKeyRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { ApiKeyID = apiKeyID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<ApiKey> Update(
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
    public Task<ApiKey> Update(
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
    public async Task<DeletedApiKey> Delete(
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
    public Task<DeletedApiKey> Delete(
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
    public async Task<HttpResponse<ApiKey>> Retrieve(
        ApiKeyRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ApiKeyRetrieveParams, ApiKey> RetrieveCall(ApiKeyRetrieveParams parameters)
    {
        if (parameters.ApiKeyID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ApiKeyID' cannot be null");
        }

        HttpRequest<ApiKeyRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            SpanName = "anthropic.organization.api_keys.retrieve",
            SpanResourceIds = [new("anthropic.organization.api_key.id", parameters.ApiKeyID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var apiKey = await response.Deserialize<ApiKey>(token).ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    apiKey.Validate();
                }
                return apiKey;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<ApiKey>> Retrieve(
        string apiKeyID,
        ApiKeyRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { ApiKeyID = apiKeyID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<ApiKey>> Update(
        ApiKeyUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ApiKeyUpdateParams, ApiKey> UpdateCall(ApiKeyUpdateParams parameters)
    {
        if (parameters.ApiKeyID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ApiKeyID' cannot be null");
        }

        HttpRequest<ApiKeyUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            SpanName = "anthropic.organization.api_keys.update",
            SpanResourceIds = [new("anthropic.organization.api_key.id", parameters.ApiKeyID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var apiKey = await response.Deserialize<ApiKey>(token).ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    apiKey.Validate();
                }
                return apiKey;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<ApiKey>> Update(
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
    public async Task<HttpResponse<DeletedApiKey>> Delete(
        ApiKeyDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.DeleteCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ApiKeyDeleteParams, DeletedApiKey> DeleteCall(ApiKeyDeleteParams parameters)
    {
        if (parameters.ApiKeyID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ApiKeyID' cannot be null");
        }

        HttpRequest<ApiKeyDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            SpanName = "anthropic.organization.api_keys.delete",
            SpanResourceIds = [new("anthropic.organization.api_key.id", parameters.ApiKeyID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var deletedApiKey = await response
                    .Deserialize<DeletedApiKey>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    deletedApiKey.Validate();
                }
                return deletedApiKey;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<DeletedApiKey>> Delete(
        string apiKeyID,
        ApiKeyDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { ApiKeyID = apiKeyID }, cancellationToken);
    }
}
