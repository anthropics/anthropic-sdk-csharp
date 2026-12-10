using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.ConnectorRequests;
using Anthropic.Services.Beta.Organization.ConnectorRequests;

namespace Anthropic.Services.Beta.Organization;

/// <inheritdoc/>
public sealed class ConnectorRequestService : IConnectorRequestService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "ce-connectors-2026-09-16");
    }

    readonly Lazy<ConnectorRequestServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IConnectorRequestServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IConnectorRequestService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new ConnectorRequestService(this._client.WithOptions(modifier));
    }

    public ConnectorRequestService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new ConnectorRequestServiceWithRawResponse(client.WithRawResponse)
        );
        _requesters = new(() => new RequesterService(client));
    }

    readonly Lazy<IRequesterService> _requesters;
    public IRequesterService Requesters
    {
        get { return _requesters.Value; }
    }

    /// <inheritdoc/>
    public async Task<BetaConnectorRequest> Retrieve(
        ConnectorRequestRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaConnectorRequest> Retrieve(
        string directoryConnectorID,
        ConnectorRequestRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                DirectoryConnectorID = directoryConnectorID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<ConnectorRequestListPage> List(
        ConnectorRequestListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaConnectorRequest> Approve(
        ConnectorRequestApproveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ApproveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaConnectorRequest> Approve(
        string directoryConnectorID,
        ConnectorRequestApproveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Approve(
            parameters with
            {
                DirectoryConnectorID = directoryConnectorID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<BetaConnectorRequest> Deny(
        ConnectorRequestDenyParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.DenyCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaConnectorRequest> Deny(
        string directoryConnectorID,
        ConnectorRequestDenyParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Deny(
            parameters with
            {
                DirectoryConnectorID = directoryConnectorID,
            },
            cancellationToken
        );
    }
}

/// <inheritdoc/>
public sealed class ConnectorRequestServiceWithRawResponse : IConnectorRequestServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IConnectorRequestServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new ConnectorRequestServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public ConnectorRequestServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;

        _requesters = new(() => new RequesterServiceWithRawResponse(client));
    }

    readonly Lazy<IRequesterServiceWithRawResponse> _requesters;
    public IRequesterServiceWithRawResponse Requesters
    {
        get { return _requesters.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaConnectorRequest>> Retrieve(
        ConnectorRequestRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ConnectorRequestRetrieveParams, BetaConnectorRequest> RetrieveCall(
        ConnectorRequestRetrieveParams parameters
    )
    {
        if (parameters.DirectoryConnectorID == null)
        {
            throw new AnthropicInvalidDataException(
                "'parameters.DirectoryConnectorID' cannot be null"
            );
        }

        HttpRequest<ConnectorRequestRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.connector_requests.retrieve",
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
                var betaConnectorRequest = await response
                    .Deserialize<BetaConnectorRequest>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaConnectorRequest.Validate();
                }
                return betaConnectorRequest;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaConnectorRequest>> Retrieve(
        string directoryConnectorID,
        ConnectorRequestRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                DirectoryConnectorID = directoryConnectorID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<ConnectorRequestListPage>> List(
        ConnectorRequestListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ConnectorRequestListParams, ConnectorRequestListPage> ListCall(
        ConnectorRequestListParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<ConnectorRequestListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.connector_requests.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<ConnectorRequestListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new ConnectorRequestListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaConnectorRequest>> Approve(
        ConnectorRequestApproveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ApproveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ConnectorRequestApproveParams, BetaConnectorRequest> ApproveCall(
        ConnectorRequestApproveParams parameters
    )
    {
        if (parameters.DirectoryConnectorID == null)
        {
            throw new AnthropicInvalidDataException(
                "'parameters.DirectoryConnectorID' cannot be null"
            );
        }

        HttpRequest<ConnectorRequestApproveParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.connector_requests.approve",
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
                var betaConnectorRequest = await response
                    .Deserialize<BetaConnectorRequest>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaConnectorRequest.Validate();
                }
                return betaConnectorRequest;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaConnectorRequest>> Approve(
        string directoryConnectorID,
        ConnectorRequestApproveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Approve(
            parameters with
            {
                DirectoryConnectorID = directoryConnectorID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaConnectorRequest>> Deny(
        ConnectorRequestDenyParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.DenyCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ConnectorRequestDenyParams, BetaConnectorRequest> DenyCall(
        ConnectorRequestDenyParams parameters
    )
    {
        if (parameters.DirectoryConnectorID == null)
        {
            throw new AnthropicInvalidDataException(
                "'parameters.DirectoryConnectorID' cannot be null"
            );
        }

        HttpRequest<ConnectorRequestDenyParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.connector_requests.deny",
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
                var betaConnectorRequest = await response
                    .Deserialize<BetaConnectorRequest>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaConnectorRequest.Validate();
                }
                return betaConnectorRequest;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaConnectorRequest>> Deny(
        string directoryConnectorID,
        ConnectorRequestDenyParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Deny(
            parameters with
            {
                DirectoryConnectorID = directoryConnectorID,
            },
            cancellationToken
        );
    }
}
