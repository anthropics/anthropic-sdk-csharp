using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.ConnectorRequests.Requesters;

namespace Anthropic.Services.Beta.Organization.ConnectorRequests;

/// <inheritdoc/>
public sealed class RequesterService : IRequesterService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "ce-connectors-2026-09-16");
    }

    readonly Lazy<RequesterServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IRequesterServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IRequesterService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new RequesterService(this._client.WithOptions(modifier));
    }

    public RequesterService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new RequesterServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<RequesterListPage> List(
        RequesterListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<RequesterListPage> List(
        string directoryConnectorID,
        RequesterListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(
            parameters with
            {
                DirectoryConnectorID = directoryConnectorID,
            },
            cancellationToken
        );
    }
}

/// <inheritdoc/>
public sealed class RequesterServiceWithRawResponse : IRequesterServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IRequesterServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new RequesterServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public RequesterServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<RequesterListPage>> List(
        RequesterListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<RequesterListParams, RequesterListPage> ListCall(
        RequesterListParams parameters
    )
    {
        if (parameters.DirectoryConnectorID == null)
        {
            throw new AnthropicInvalidDataException(
                "'parameters.DirectoryConnectorID' cannot be null"
            );
        }

        HttpRequest<RequesterListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.connector_requests.requesters.list",
            SpanResourceIds =
            [
                new("anthropic.organization.connector_request.id", parameters.DirectoryConnectorID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<RequesterListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new RequesterListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<RequesterListPage>> List(
        string directoryConnectorID,
        RequesterListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(
            parameters with
            {
                DirectoryConnectorID = directoryConnectorID,
            },
            cancellationToken
        );
    }
}
