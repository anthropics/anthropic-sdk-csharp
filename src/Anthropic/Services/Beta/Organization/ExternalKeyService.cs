using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.ExternalKeys;

namespace Anthropic.Services.Beta.Organization;

/// <inheritdoc/>
public sealed class ExternalKeyService : IExternalKeyService
{
    readonly Lazy<ExternalKeyServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IExternalKeyServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IExternalKeyService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new ExternalKeyService(this._client.WithOptions(modifier));
    }

    public ExternalKeyService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new ExternalKeyServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<BetaExternalKey> Create(
        ExternalKeyCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaExternalKey> Retrieve(
        ExternalKeyRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaExternalKey> Retrieve(
        string externalKeyID,
        ExternalKeyRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { ExternalKeyID = externalKeyID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaExternalKey> Update(
        ExternalKeyUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaExternalKey> Update(
        string externalKeyID,
        ExternalKeyUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { ExternalKeyID = externalKeyID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<ExternalKeyListPage> List(
        ExternalKeyListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<ExternalKeyDeleteResponse> Delete(
        ExternalKeyDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.DeleteCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<ExternalKeyDeleteResponse> Delete(
        string externalKeyID,
        ExternalKeyDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { ExternalKeyID = externalKeyID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<ExternalKeyValidateResponse> Validate(
        ExternalKeyValidateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ValidateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<ExternalKeyValidateResponse> Validate(
        string externalKeyID,
        ExternalKeyValidateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Validate(parameters with { ExternalKeyID = externalKeyID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class ExternalKeyServiceWithRawResponse : IExternalKeyServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IExternalKeyServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new ExternalKeyServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public ExternalKeyServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaExternalKey>> Create(
        ExternalKeyCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ExternalKeyCreateParams, BetaExternalKey> CreateCall(
        ExternalKeyCreateParams parameters
    )
    {
        HttpRequest<ExternalKeyCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.external_keys.create",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaExternalKey = await response
                    .Deserialize<BetaExternalKey>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaExternalKey.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.organization.external_key.id",
                    betaExternalKey,
                    static created => created.ID
                );
                return betaExternalKey;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaExternalKey>> Retrieve(
        ExternalKeyRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ExternalKeyRetrieveParams, BetaExternalKey> RetrieveCall(
        ExternalKeyRetrieveParams parameters
    )
    {
        if (parameters.ExternalKeyID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ExternalKeyID' cannot be null");
        }

        HttpRequest<ExternalKeyRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.external_keys.retrieve",
            SpanResourceIds =
            [
                new("anthropic.organization.external_key.id", parameters.ExternalKeyID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaExternalKey = await response
                    .Deserialize<BetaExternalKey>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaExternalKey.Validate();
                }
                return betaExternalKey;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaExternalKey>> Retrieve(
        string externalKeyID,
        ExternalKeyRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { ExternalKeyID = externalKeyID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaExternalKey>> Update(
        ExternalKeyUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ExternalKeyUpdateParams, BetaExternalKey> UpdateCall(
        ExternalKeyUpdateParams parameters
    )
    {
        if (parameters.ExternalKeyID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ExternalKeyID' cannot be null");
        }

        HttpRequest<ExternalKeyUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.external_keys.update",
            SpanResourceIds =
            [
                new("anthropic.organization.external_key.id", parameters.ExternalKeyID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaExternalKey = await response
                    .Deserialize<BetaExternalKey>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaExternalKey.Validate();
                }
                return betaExternalKey;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaExternalKey>> Update(
        string externalKeyID,
        ExternalKeyUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { ExternalKeyID = externalKeyID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<ExternalKeyListPage>> List(
        ExternalKeyListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ExternalKeyListParams, ExternalKeyListPage> ListCall(
        ExternalKeyListParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<ExternalKeyListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.external_keys.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<ExternalKeyListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new ExternalKeyListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<ExternalKeyDeleteResponse>> Delete(
        ExternalKeyDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.DeleteCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ExternalKeyDeleteParams, ExternalKeyDeleteResponse> DeleteCall(
        ExternalKeyDeleteParams parameters
    )
    {
        if (parameters.ExternalKeyID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ExternalKeyID' cannot be null");
        }

        HttpRequest<ExternalKeyDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.external_keys.delete",
            SpanResourceIds =
            [
                new("anthropic.organization.external_key.id", parameters.ExternalKeyID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var externalKey = await response
                    .Deserialize<ExternalKeyDeleteResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    externalKey.Validate();
                }
                return externalKey;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<ExternalKeyDeleteResponse>> Delete(
        string externalKeyID,
        ExternalKeyDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { ExternalKeyID = externalKeyID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<ExternalKeyValidateResponse>> Validate(
        ExternalKeyValidateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ValidateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ExternalKeyValidateParams, ExternalKeyValidateResponse> ValidateCall(
        ExternalKeyValidateParams parameters
    )
    {
        if (parameters.ExternalKeyID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.ExternalKeyID' cannot be null");
        }

        HttpRequest<ExternalKeyValidateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.external_keys.validate",
            SpanResourceIds =
            [
                new("anthropic.organization.external_key.id", parameters.ExternalKeyID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var deserializedResponse = await response
                    .Deserialize<ExternalKeyValidateResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    deserializedResponse.Validate();
                }
                return deserializedResponse;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<ExternalKeyValidateResponse>> Validate(
        string externalKeyID,
        ExternalKeyValidateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Validate(parameters with { ExternalKeyID = externalKeyID }, cancellationToken);
    }
}
