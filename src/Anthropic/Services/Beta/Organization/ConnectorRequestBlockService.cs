using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.ConnectorRequestBlocks;

namespace Anthropic.Services.Beta.Organization;

/// <inheritdoc/>
public sealed class ConnectorRequestBlockService : IConnectorRequestBlockService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "ce-connectors-2026-09-16");
    }

    readonly Lazy<ConnectorRequestBlockServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IConnectorRequestBlockServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IConnectorRequestBlockService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new ConnectorRequestBlockService(this._client.WithOptions(modifier));
    }

    public ConnectorRequestBlockService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new ConnectorRequestBlockServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<BetaConnectorRequestBlock> Retrieve(
        ConnectorRequestBlockRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaConnectorRequestBlock> Retrieve(
        string directoryConnectorID,
        ConnectorRequestBlockRetrieveParams? parameters = null,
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
    public async Task<ConnectorRequestBlockListPage> List(
        ConnectorRequestBlockListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaDeletedConnectorRequestBlock> Delete(
        ConnectorRequestBlockDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.DeleteCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaDeletedConnectorRequestBlock> Delete(
        string directoryConnectorID,
        ConnectorRequestBlockDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(
            parameters with
            {
                DirectoryConnectorID = directoryConnectorID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<BetaConnectorRequestBlock> Set(
        ConnectorRequestBlockSetParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.SetCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaConnectorRequestBlock> Set(
        string directoryConnectorID,
        ConnectorRequestBlockSetParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Set(
            parameters with
            {
                DirectoryConnectorID = directoryConnectorID,
            },
            cancellationToken
        );
    }
}

/// <inheritdoc/>
public sealed class ConnectorRequestBlockServiceWithRawResponse
    : IConnectorRequestBlockServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IConnectorRequestBlockServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new ConnectorRequestBlockServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public ConnectorRequestBlockServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaConnectorRequestBlock>> Retrieve(
        ConnectorRequestBlockRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ConnectorRequestBlockRetrieveParams, BetaConnectorRequestBlock> RetrieveCall(
        ConnectorRequestBlockRetrieveParams parameters
    )
    {
        if (parameters.DirectoryConnectorID == null)
        {
            throw new AnthropicInvalidDataException(
                "'parameters.DirectoryConnectorID' cannot be null"
            );
        }

        HttpRequest<ConnectorRequestBlockRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.connector_request_blocks.retrieve",
            SpanResourceIds =
            [
                new(
                    "anthropic.organization.connector_request_block.id",
                    parameters.DirectoryConnectorID
                ),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaConnectorRequestBlock = await response
                    .Deserialize<BetaConnectorRequestBlock>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaConnectorRequestBlock.Validate();
                }
                return betaConnectorRequestBlock;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaConnectorRequestBlock>> Retrieve(
        string directoryConnectorID,
        ConnectorRequestBlockRetrieveParams? parameters = null,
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
    public async Task<HttpResponse<ConnectorRequestBlockListPage>> List(
        ConnectorRequestBlockListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ConnectorRequestBlockListParams, ConnectorRequestBlockListPage> ListCall(
        ConnectorRequestBlockListParams? parameters
    )
    {
        parameters ??= new();

        HttpRequest<ConnectorRequestBlockListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.connector_request_blocks.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<ConnectorRequestBlockListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new ConnectorRequestBlockListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaDeletedConnectorRequestBlock>> Delete(
        ConnectorRequestBlockDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.DeleteCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<
        ConnectorRequestBlockDeleteParams,
        BetaDeletedConnectorRequestBlock
    > DeleteCall(ConnectorRequestBlockDeleteParams parameters)
    {
        if (parameters.DirectoryConnectorID == null)
        {
            throw new AnthropicInvalidDataException(
                "'parameters.DirectoryConnectorID' cannot be null"
            );
        }

        HttpRequest<ConnectorRequestBlockDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.connector_request_blocks.delete",
            SpanResourceIds =
            [
                new(
                    "anthropic.organization.connector_request_block.id",
                    parameters.DirectoryConnectorID
                ),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaDeletedConnectorRequestBlock = await response
                    .Deserialize<BetaDeletedConnectorRequestBlock>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaDeletedConnectorRequestBlock.Validate();
                }
                return betaDeletedConnectorRequestBlock;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaDeletedConnectorRequestBlock>> Delete(
        string directoryConnectorID,
        ConnectorRequestBlockDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(
            parameters with
            {
                DirectoryConnectorID = directoryConnectorID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaConnectorRequestBlock>> Set(
        ConnectorRequestBlockSetParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.SetCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<ConnectorRequestBlockSetParams, BetaConnectorRequestBlock> SetCall(
        ConnectorRequestBlockSetParams parameters
    )
    {
        if (parameters.DirectoryConnectorID == null)
        {
            throw new AnthropicInvalidDataException(
                "'parameters.DirectoryConnectorID' cannot be null"
            );
        }

        HttpRequest<ConnectorRequestBlockSetParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.organization.connector_request_blocks.set",
            SpanResourceIds =
            [
                new(
                    "anthropic.organization.connector_request_block.id",
                    parameters.DirectoryConnectorID
                ),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaConnectorRequestBlock = await response
                    .Deserialize<BetaConnectorRequestBlock>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaConnectorRequestBlock.Validate();
                }
                return betaConnectorRequestBlock;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaConnectorRequestBlock>> Set(
        string directoryConnectorID,
        ConnectorRequestBlockSetParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Set(
            parameters with
            {
                DirectoryConnectorID = directoryConnectorID,
            },
            cancellationToken
        );
    }
}
