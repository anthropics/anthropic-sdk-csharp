using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Dreams;

namespace Anthropic.Services.Beta;

/// <inheritdoc/>
public sealed class DreamService : IDreamService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "dreaming-2026-04-21");
    }

    readonly Lazy<DreamServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IDreamServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IDreamService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new DreamService(this._client.WithOptions(modifier));
    }

    public DreamService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new DreamServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<BetaDream> Create(
        DreamCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaDream> Retrieve(
        DreamRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaDream> Retrieve(
        string dreamID,
        DreamRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { DreamID = dreamID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<DreamListPage> List(
        DreamListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaDream> Archive(
        DreamArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ArchiveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaDream> Archive(
        string dreamID,
        DreamArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Archive(parameters with { DreamID = dreamID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaDream> Cancel(
        DreamCancelParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CancelCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaDream> Cancel(
        string dreamID,
        DreamCancelParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Cancel(parameters with { DreamID = dreamID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class DreamServiceWithRawResponse : IDreamServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IDreamServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new DreamServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public DreamServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaDream>> Create(
        DreamCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<DreamCreateParams, BetaDream> CreateCall(DreamCreateParams parameters)
    {
        HttpRequest<DreamCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.dreams.create",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaDream = await response.Deserialize<BetaDream>(token).ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaDream.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.dream.id",
                    betaDream,
                    static created => created.ID
                );
                return betaDream;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaDream>> Retrieve(
        DreamRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<DreamRetrieveParams, BetaDream> RetrieveCall(DreamRetrieveParams parameters)
    {
        if (parameters.DreamID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.DreamID' cannot be null");
        }

        HttpRequest<DreamRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.dreams.retrieve",
            SpanResourceIds = [new("anthropic.dream.id", parameters.DreamID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaDream = await response.Deserialize<BetaDream>(token).ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaDream.Validate();
                }
                return betaDream;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaDream>> Retrieve(
        string dreamID,
        DreamRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { DreamID = dreamID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<DreamListPage>> List(
        DreamListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<DreamListParams, DreamListPage> ListCall(DreamListParams? parameters)
    {
        parameters ??= new();

        HttpRequest<DreamListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.dreams.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<DreamListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new DreamListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaDream>> Archive(
        DreamArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ArchiveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<DreamArchiveParams, BetaDream> ArchiveCall(DreamArchiveParams parameters)
    {
        if (parameters.DreamID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.DreamID' cannot be null");
        }

        HttpRequest<DreamArchiveParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.dreams.archive",
            SpanResourceIds = [new("anthropic.dream.id", parameters.DreamID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaDream = await response.Deserialize<BetaDream>(token).ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaDream.Validate();
                }
                return betaDream;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaDream>> Archive(
        string dreamID,
        DreamArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Archive(parameters with { DreamID = dreamID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaDream>> Cancel(
        DreamCancelParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CancelCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<DreamCancelParams, BetaDream> CancelCall(DreamCancelParams parameters)
    {
        if (parameters.DreamID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.DreamID' cannot be null");
        }

        HttpRequest<DreamCancelParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.dreams.cancel",
            SpanResourceIds = [new("anthropic.dream.id", parameters.DreamID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaDream = await response.Deserialize<BetaDream>(token).ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaDream.Validate();
                }
                return betaDream;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaDream>> Cancel(
        string dreamID,
        DreamCancelParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Cancel(parameters with { DreamID = dreamID }, cancellationToken);
    }
}
