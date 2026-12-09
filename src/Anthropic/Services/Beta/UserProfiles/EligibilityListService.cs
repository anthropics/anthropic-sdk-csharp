using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.UserProfiles.EligibilityLists;

namespace Anthropic.Services.Beta.UserProfiles;

/// <inheritdoc/>
public sealed class EligibilityListService : IEligibilityListService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "platform-efs-attestation-2026-11-05");
    }

    readonly Lazy<EligibilityListServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IEligibilityListServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IEligibilityListService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new EligibilityListService(this._client.WithOptions(modifier));
    }

    public EligibilityListService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new EligibilityListServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<BetaEligibilityList> Retrieve(
        EligibilityListRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaEligibilityList> Retrieve(
        string eligibilityListID,
        EligibilityListRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                EligibilityListID = eligibilityListID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<EligibilityListListPage> List(
        EligibilityListListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<HttpResponse> Download(
        EligibilityListDownloadParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.WithRawResponse.Download(parameters, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<HttpResponse> Download(
        string eligibilityListID,
        EligibilityListDownloadParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Download(
            parameters with
            {
                EligibilityListID = eligibilityListID,
            },
            cancellationToken
        );
    }
}

/// <inheritdoc/>
public sealed class EligibilityListServiceWithRawResponse : IEligibilityListServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IEligibilityListServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new EligibilityListServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public EligibilityListServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaEligibilityList>> Retrieve(
        EligibilityListRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<EligibilityListRetrieveParams, BetaEligibilityList> RetrieveCall(
        EligibilityListRetrieveParams parameters
    )
    {
        if (parameters.EligibilityListID == null)
        {
            throw new AnthropicInvalidDataException(
                "'parameters.EligibilityListID' cannot be null"
            );
        }

        HttpRequest<EligibilityListRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.user_profiles.eligibility_lists.retrieve",
            SpanResourceIds =
            [
                new("anthropic.user_profile.eligibility_list.id", parameters.EligibilityListID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaEligibilityList = await response
                    .Deserialize<BetaEligibilityList>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaEligibilityList.Validate();
                }
                return betaEligibilityList;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaEligibilityList>> Retrieve(
        string eligibilityListID,
        EligibilityListRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                EligibilityListID = eligibilityListID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<EligibilityListListPage>> List(
        EligibilityListListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<EligibilityListListParams, EligibilityListListPage> ListCall(
        EligibilityListListParams parameters
    )
    {
        HttpRequest<EligibilityListListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.user_profiles.eligibility_lists.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<EligibilityListListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new EligibilityListListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse> Download(
        EligibilityListDownloadParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.EligibilityListID == null)
        {
            throw new AnthropicInvalidDataException(
                "'parameters.EligibilityListID' cannot be null"
            );
        }

        HttpRequest<EligibilityListDownloadParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.user_profiles.eligibility_lists.download",
            SpanResourceIds =
            [
                new("anthropic.user_profile.eligibility_list.id", parameters.EligibilityListID),
            ],
        };
        return this._client.Execute(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<HttpResponse> Download(
        string eligibilityListID,
        EligibilityListDownloadParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Download(
            parameters with
            {
                EligibilityListID = eligibilityListID,
            },
            cancellationToken
        );
    }
}
