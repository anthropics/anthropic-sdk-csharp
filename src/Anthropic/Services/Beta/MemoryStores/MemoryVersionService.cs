using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.MemoryStores.MemoryVersions;

namespace Anthropic.Services.Beta.MemoryStores;

/// <inheritdoc/>
public sealed class MemoryVersionService : IMemoryVersionService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "agent-memory-2026-07-22");
    }

    readonly Lazy<MemoryVersionServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IMemoryVersionServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IMemoryVersionService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new MemoryVersionService(this._client.WithOptions(modifier));
    }

    public MemoryVersionService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new MemoryVersionServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsMemoryVersion> Retrieve(
        MemoryVersionRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsMemoryVersion> Retrieve(
        string memoryVersionID,
        MemoryVersionRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(
            parameters with
            {
                MemoryVersionID = memoryVersionID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<MemoryVersionListPage> List(
        MemoryVersionListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<MemoryVersionListPage> List(
        string memoryStoreID,
        MemoryVersionListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { MemoryStoreID = memoryStoreID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsMemoryVersion> Redact(
        MemoryVersionRedactParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RedactCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsMemoryVersion> Redact(
        string memoryVersionID,
        MemoryVersionRedactParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Redact(
            parameters with
            {
                MemoryVersionID = memoryVersionID,
            },
            cancellationToken
        );
    }
}

/// <inheritdoc/>
public sealed class MemoryVersionServiceWithRawResponse : IMemoryVersionServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IMemoryVersionServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new MemoryVersionServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public MemoryVersionServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsMemoryVersion>> Retrieve(
        MemoryVersionRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<MemoryVersionRetrieveParams, BetaManagedAgentsMemoryVersion> RetrieveCall(
        MemoryVersionRetrieveParams parameters
    )
    {
        if (parameters.MemoryVersionID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.MemoryVersionID' cannot be null");
        }

        HttpRequest<MemoryVersionRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.memory_stores.memory_versions.retrieve",
            SpanResourceIds =
            [
                new("gen_ai.memory.store.id", parameters.MemoryStoreID),
                new("anthropic.memory_store.memory_version.id", parameters.MemoryVersionID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaManagedAgentsMemoryVersion = await response
                    .Deserialize<BetaManagedAgentsMemoryVersion>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsMemoryVersion.Validate();
                }
                return betaManagedAgentsMemoryVersion;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsMemoryVersion>> Retrieve(
        string memoryVersionID,
        MemoryVersionRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(
            parameters with
            {
                MemoryVersionID = memoryVersionID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<MemoryVersionListPage>> List(
        MemoryVersionListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<MemoryVersionListParams, MemoryVersionListPage> ListCall(
        MemoryVersionListParams parameters
    )
    {
        if (parameters.MemoryStoreID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.MemoryStoreID' cannot be null");
        }

        HttpRequest<MemoryVersionListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.memory_stores.memory_versions.list",
            SpanResourceIds = [new("gen_ai.memory.store.id", parameters.MemoryStoreID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<MemoryVersionListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new MemoryVersionListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<MemoryVersionListPage>> List(
        string memoryStoreID,
        MemoryVersionListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { MemoryStoreID = memoryStoreID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsMemoryVersion>> Redact(
        MemoryVersionRedactParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RedactCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<MemoryVersionRedactParams, BetaManagedAgentsMemoryVersion> RedactCall(
        MemoryVersionRedactParams parameters
    )
    {
        if (parameters.MemoryVersionID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.MemoryVersionID' cannot be null");
        }

        HttpRequest<MemoryVersionRedactParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>() { ["beta"] = "true" },
            SpanName = "anthropic.memory_stores.memory_versions.redact",
            SpanResourceIds =
            [
                new("gen_ai.memory.store.id", parameters.MemoryStoreID),
                new("anthropic.memory_store.memory_version.id", parameters.MemoryVersionID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaManagedAgentsMemoryVersion = await response
                    .Deserialize<BetaManagedAgentsMemoryVersion>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsMemoryVersion.Validate();
                }
                return betaManagedAgentsMemoryVersion;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsMemoryVersion>> Redact(
        string memoryVersionID,
        MemoryVersionRedactParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Redact(
            parameters with
            {
                MemoryVersionID = memoryVersionID,
            },
            cancellationToken
        );
    }
}
