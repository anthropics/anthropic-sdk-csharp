using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Compliance.Review.Cases;

namespace Anthropic.Services.Beta.Compliance.Review;

/// <inheritdoc/>
public sealed class CaseService : ICaseService
{
    readonly Lazy<CaseServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public ICaseServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public ICaseService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new CaseService(this._client.WithOptions(modifier));
    }

    public CaseService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new CaseServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<BetaComplianceReviewCase> Retrieve(
        CaseRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaComplianceReviewCase> Retrieve(
        string caseID,
        CaseRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { CaseID = caseID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<CaseListPage> List(
        CaseListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaComplianceReviewCase> Respond(
        CaseRespondParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RespondCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaComplianceReviewCase> Respond(
        string caseID,
        CaseRespondParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Respond(parameters with { CaseID = caseID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class CaseServiceWithRawResponse : ICaseServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public ICaseServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new CaseServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public CaseServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaComplianceReviewCase>> Retrieve(
        CaseRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<CaseRetrieveParams, BetaComplianceReviewCase> RetrieveCall(
        CaseRetrieveParams parameters
    )
    {
        if (parameters.CaseID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.CaseID' cannot be null");
        }

        HttpRequest<CaseRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.compliance.review.cases.retrieve",
            SpanResourceIds = [new("anthropic.compliance.review.case.id", parameters.CaseID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaComplianceReviewCase = await response
                    .Deserialize<BetaComplianceReviewCase>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaComplianceReviewCase.Validate();
                }
                return betaComplianceReviewCase;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaComplianceReviewCase>> Retrieve(
        string caseID,
        CaseRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { CaseID = caseID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<CaseListPage>> List(
        CaseListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<CaseListParams, CaseListPage> ListCall(CaseListParams? parameters)
    {
        parameters ??= new();

        HttpRequest<CaseListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.compliance.review.cases.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<CaseListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new CaseListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaComplianceReviewCase>> Respond(
        CaseRespondParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RespondCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<CaseRespondParams, BetaComplianceReviewCase> RespondCall(
        CaseRespondParams parameters
    )
    {
        if (parameters.CaseID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.CaseID' cannot be null");
        }

        HttpRequest<CaseRespondParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.compliance.review.cases.respond",
            SpanResourceIds = [new("anthropic.compliance.review.case.id", parameters.CaseID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaComplianceReviewCase = await response
                    .Deserialize<BetaComplianceReviewCase>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaComplianceReviewCase.Validate();
                }
                return betaComplianceReviewCase;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaComplianceReviewCase>> Respond(
        string caseID,
        CaseRespondParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Respond(parameters with { CaseID = caseID }, cancellationToken);
    }
}
