using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Compliance.Review.Notices;

namespace Anthropic.Services.Beta.Compliance.Review;

/// <inheritdoc/>
public sealed class NoticeService : INoticeService
{
    readonly Lazy<NoticeServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public INoticeServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public INoticeService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new NoticeService(this._client.WithOptions(modifier));
    }

    public NoticeService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new NoticeServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<NoticeListPage> List(
        NoticeListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }
}

/// <inheritdoc/>
public sealed class NoticeServiceWithRawResponse : INoticeServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public INoticeServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new NoticeServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public NoticeServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<NoticeListPage>> List(
        NoticeListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<NoticeListParams, NoticeListPage> ListCall(NoticeListParams? parameters)
    {
        parameters ??= new();

        HttpRequest<NoticeListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.compliance.review.notices.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<NoticeListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new NoticeListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }
}
