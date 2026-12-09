using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Tunnels.Certificates;

namespace Anthropic.Services.Beta.Tunnels;

/// <inheritdoc/>
public sealed class CertificateService : ICertificateService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "mcp-tunnels-2026-06-22");
    }

    readonly Lazy<CertificateServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public ICertificateServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public ICertificateService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new CertificateService(this._client.WithOptions(modifier));
    }

    public CertificateService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new CertificateServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<BetaTunnelCertificate> Create(
        CertificateCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaTunnelCertificate> Create(
        string tunnelID,
        CertificateCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Create(parameters with { TunnelID = tunnelID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaTunnelCertificate> Retrieve(
        CertificateRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaTunnelCertificate> Retrieve(
        string certificateID,
        CertificateRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(parameters with { CertificateID = certificateID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<CertificateListPage> List(
        CertificateListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<CertificateListPage> List(
        string tunnelID,
        CertificateListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { TunnelID = tunnelID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaTunnelCertificate> Archive(
        CertificateArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ArchiveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaTunnelCertificate> Archive(
        string certificateID,
        CertificateArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Archive(parameters with { CertificateID = certificateID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class CertificateServiceWithRawResponse : ICertificateServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public ICertificateServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new CertificateServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public CertificateServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaTunnelCertificate>> Create(
        CertificateCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<CertificateCreateParams, BetaTunnelCertificate> CreateCall(
        CertificateCreateParams parameters
    )
    {
        if (parameters.TunnelID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.TunnelID' cannot be null");
        }

        HttpRequest<CertificateCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.tunnels.certificates.create",
            SpanResourceIds = [new("anthropic.tunnel.id", parameters.TunnelID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaTunnelCertificate = await response
                    .Deserialize<BetaTunnelCertificate>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaTunnelCertificate.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.tunnel.certificate.id",
                    betaTunnelCertificate,
                    static created => created.ID
                );
                return betaTunnelCertificate;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaTunnelCertificate>> Create(
        string tunnelID,
        CertificateCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Create(parameters with { TunnelID = tunnelID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaTunnelCertificate>> Retrieve(
        CertificateRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<CertificateRetrieveParams, BetaTunnelCertificate> RetrieveCall(
        CertificateRetrieveParams parameters
    )
    {
        if (parameters.CertificateID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.CertificateID' cannot be null");
        }

        HttpRequest<CertificateRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.tunnels.certificates.retrieve",
            SpanResourceIds =
            [
                new("anthropic.tunnel.id", parameters.TunnelID),
                new("anthropic.tunnel.certificate.id", parameters.CertificateID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaTunnelCertificate = await response
                    .Deserialize<BetaTunnelCertificate>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaTunnelCertificate.Validate();
                }
                return betaTunnelCertificate;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaTunnelCertificate>> Retrieve(
        string certificateID,
        CertificateRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(parameters with { CertificateID = certificateID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<CertificateListPage>> List(
        CertificateListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<CertificateListParams, CertificateListPage> ListCall(
        CertificateListParams parameters
    )
    {
        if (parameters.TunnelID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.TunnelID' cannot be null");
        }

        HttpRequest<CertificateListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.tunnels.certificates.list",
            SpanResourceIds = [new("anthropic.tunnel.id", parameters.TunnelID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<CertificateListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new CertificateListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<CertificateListPage>> List(
        string tunnelID,
        CertificateListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { TunnelID = tunnelID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaTunnelCertificate>> Archive(
        CertificateArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ArchiveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<CertificateArchiveParams, BetaTunnelCertificate> ArchiveCall(
        CertificateArchiveParams parameters
    )
    {
        if (parameters.CertificateID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.CertificateID' cannot be null");
        }

        HttpRequest<CertificateArchiveParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.tunnels.certificates.archive",
            SpanResourceIds =
            [
                new("anthropic.tunnel.id", parameters.TunnelID),
                new("anthropic.tunnel.certificate.id", parameters.CertificateID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaTunnelCertificate = await response
                    .Deserialize<BetaTunnelCertificate>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaTunnelCertificate.Validate();
                }
                return betaTunnelCertificate;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaTunnelCertificate>> Archive(
        string certificateID,
        CertificateArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Archive(parameters with { CertificateID = certificateID }, cancellationToken);
    }
}
