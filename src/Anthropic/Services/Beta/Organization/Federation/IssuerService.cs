using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Federation.Issuers;

namespace Anthropic.Services.Beta.Organization.Federation;

/// <inheritdoc/>
public sealed class IssuerService : IIssuerService
{
    readonly Lazy<IssuerServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IIssuerServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IIssuerService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new IssuerService(this._client.WithOptions(modifier));
    }

    public IssuerService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new IssuerServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<BetaFederationIssuer> Create(
        IssuerCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaFederationIssuer> Retrieve(
        IssuerRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaFederationIssuer> Retrieve(
        string federationIssuerID,
        IssuerRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                FederationIssuerID = federationIssuerID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<BetaFederationIssuer> Update(
        IssuerUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaFederationIssuer> Update(
        string federationIssuerID,
        IssuerUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(
            parameters with
            {
                FederationIssuerID = federationIssuerID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<IssuerListPage> List(
        IssuerListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaFederationIssuer> Archive(
        IssuerArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ArchiveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaFederationIssuer> Archive(
        string federationIssuerID,
        IssuerArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Archive(
            parameters with
            {
                FederationIssuerID = federationIssuerID,
            },
            cancellationToken
        );
    }
}

/// <inheritdoc/>
public sealed class IssuerServiceWithRawResponse : IIssuerServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IIssuerServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new IssuerServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public IssuerServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaFederationIssuer>> Create(
        IssuerCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<IssuerCreateParams, BetaFederationIssuer> CreateCall(
        IssuerCreateParams parameters
    )
    {
        HttpRequest<IssuerCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.federation.issuers.create",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaFederationIssuer = await response
                    .Deserialize<BetaFederationIssuer>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaFederationIssuer.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.organization.federation_issuer.id",
                    betaFederationIssuer,
                    static created => created.ID
                );
                return betaFederationIssuer;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaFederationIssuer>> Retrieve(
        IssuerRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<IssuerRetrieveParams, BetaFederationIssuer> RetrieveCall(
        IssuerRetrieveParams parameters
    )
    {
        if (parameters.FederationIssuerID == null)
        {
            throw new AnthropicInvalidDataException(
                "'parameters.FederationIssuerID' cannot be null"
            );
        }

        HttpRequest<IssuerRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.federation.issuers.retrieve",
            SpanResourceIds =
            [
                new("anthropic.organization.federation_issuer.id", parameters.FederationIssuerID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaFederationIssuer = await response
                    .Deserialize<BetaFederationIssuer>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaFederationIssuer.Validate();
                }
                return betaFederationIssuer;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaFederationIssuer>> Retrieve(
        string federationIssuerID,
        IssuerRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                FederationIssuerID = federationIssuerID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaFederationIssuer>> Update(
        IssuerUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<IssuerUpdateParams, BetaFederationIssuer> UpdateCall(
        IssuerUpdateParams parameters
    )
    {
        if (parameters.FederationIssuerID == null)
        {
            throw new AnthropicInvalidDataException(
                "'parameters.FederationIssuerID' cannot be null"
            );
        }

        HttpRequest<IssuerUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.federation.issuers.update",
            SpanResourceIds =
            [
                new("anthropic.organization.federation_issuer.id", parameters.FederationIssuerID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaFederationIssuer = await response
                    .Deserialize<BetaFederationIssuer>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaFederationIssuer.Validate();
                }
                return betaFederationIssuer;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaFederationIssuer>> Update(
        string federationIssuerID,
        IssuerUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(
            parameters with
            {
                FederationIssuerID = federationIssuerID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<IssuerListPage>> List(
        IssuerListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<IssuerListParams, IssuerListPage> ListCall(IssuerListParams? parameters)
    {
        parameters ??= new();

        HttpRequest<IssuerListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.federation.issuers.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<IssuerListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new IssuerListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaFederationIssuer>> Archive(
        IssuerArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ArchiveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<IssuerArchiveParams, BetaFederationIssuer> ArchiveCall(
        IssuerArchiveParams parameters
    )
    {
        if (parameters.FederationIssuerID == null)
        {
            throw new AnthropicInvalidDataException(
                "'parameters.FederationIssuerID' cannot be null"
            );
        }

        HttpRequest<IssuerArchiveParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.federation.issuers.archive",
            SpanResourceIds =
            [
                new("anthropic.organization.federation_issuer.id", parameters.FederationIssuerID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaFederationIssuer = await response
                    .Deserialize<BetaFederationIssuer>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaFederationIssuer.Validate();
                }
                return betaFederationIssuer;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaFederationIssuer>> Archive(
        string federationIssuerID,
        IssuerArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Archive(
            parameters with
            {
                FederationIssuerID = federationIssuerID,
            },
            cancellationToken
        );
    }
}
