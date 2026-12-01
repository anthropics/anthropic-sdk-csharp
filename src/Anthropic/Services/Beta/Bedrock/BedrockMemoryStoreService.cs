using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.MemoryStores;
using Anthropic.Models.Beta.MemoryStores;
using Anthropic.Services.Beta.Bedrock.MemoryStores;

namespace Anthropic.Services.Beta.Bedrock;

/// <inheritdoc/>
public sealed class BedrockMemoryStoreService : IBedrockMemoryStoreService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "managed-agents-2026-04-01");
    }

    readonly Lazy<IBedrockMemoryStoreServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IBedrockMemoryStoreServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IBedrockMemoryStoreService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new BedrockMemoryStoreService(this._client.WithOptions(modifier));
    }

    public BedrockMemoryStoreService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new BedrockMemoryStoreServiceWithRawResponse(client.WithRawResponse)
        );
        _memories = new(() => new BedrockMemoryService(client));
        _memoryVersions = new(() => new BedrockMemoryVersionService(client));
    }

    readonly Lazy<IBedrockMemoryService> _memories;
    public IBedrockMemoryService Memories
    {
        get { return _memories.Value; }
    }

    readonly Lazy<IBedrockMemoryVersionService> _memoryVersions;
    public IBedrockMemoryVersionService MemoryVersions
    {
        get { return _memoryVersions.Value; }
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsBedrockMemoryStore> Create(
        BedrockMemoryStoreCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Create(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsBedrockMemoryStore> Retrieve(
        BedrockMemoryStoreRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Retrieve(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsBedrockMemoryStore> Retrieve(
        string memoryStoreID,
        BedrockMemoryStoreRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { MemoryStoreID = memoryStoreID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsBedrockMemoryStore> Update(
        BedrockMemoryStoreUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Update(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsBedrockMemoryStore> Update(
        string memoryStoreID,
        BedrockMemoryStoreUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { MemoryStoreID = memoryStoreID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BedrockMemoryStoreListPage> List(
        BedrockMemoryStoreListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.List(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsDeletedMemoryStore> Delete(
        BedrockMemoryStoreDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Delete(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsDeletedMemoryStore> Delete(
        string memoryStoreID,
        BedrockMemoryStoreDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { MemoryStoreID = memoryStoreID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsBedrockMemoryStore> Archive(
        BedrockMemoryStoreArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Archive(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsBedrockMemoryStore> Archive(
        string memoryStoreID,
        BedrockMemoryStoreArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Archive(parameters with { MemoryStoreID = memoryStoreID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class BedrockMemoryStoreServiceWithRawResponse
    : IBedrockMemoryStoreServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IBedrockMemoryStoreServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new BedrockMemoryStoreServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public BedrockMemoryStoreServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;

        _memories = new(() => new BedrockMemoryServiceWithRawResponse(client));
        _memoryVersions = new(() => new BedrockMemoryVersionServiceWithRawResponse(client));
    }

    readonly Lazy<IBedrockMemoryServiceWithRawResponse> _memories;
    public IBedrockMemoryServiceWithRawResponse Memories
    {
        get { return _memories.Value; }
    }

    readonly Lazy<IBedrockMemoryVersionServiceWithRawResponse> _memoryVersions;
    public IBedrockMemoryVersionServiceWithRawResponse MemoryVersions
    {
        get { return _memoryVersions.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsBedrockMemoryStore>> Create(
        BedrockMemoryStoreCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        HttpRequest<BedrockMemoryStoreCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.memory_stores.create",
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var betaManagedAgentsBedrockMemoryStore = await response
                    .Deserialize<BetaManagedAgentsBedrockMemoryStore>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsBedrockMemoryStore.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "gen_ai.memory.store.id",
                    betaManagedAgentsBedrockMemoryStore,
                    static created => created.ID
                );
                return betaManagedAgentsBedrockMemoryStore;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsBedrockMemoryStore>> Retrieve(
        BedrockMemoryStoreRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.MemoryStoreID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.MemoryStoreID' cannot be null");
        }

        HttpRequest<BedrockMemoryStoreRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.memory_stores.retrieve",
            SpanResourceIds = [new("gen_ai.memory.store.id", parameters.MemoryStoreID)],
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var betaManagedAgentsBedrockMemoryStore = await response
                    .Deserialize<BetaManagedAgentsBedrockMemoryStore>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsBedrockMemoryStore.Validate();
                }
                return betaManagedAgentsBedrockMemoryStore;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsBedrockMemoryStore>> Retrieve(
        string memoryStoreID,
        BedrockMemoryStoreRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { MemoryStoreID = memoryStoreID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsBedrockMemoryStore>> Update(
        BedrockMemoryStoreUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.MemoryStoreID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.MemoryStoreID' cannot be null");
        }

        HttpRequest<BedrockMemoryStoreUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.memory_stores.update",
            SpanResourceIds = [new("gen_ai.memory.store.id", parameters.MemoryStoreID)],
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var betaManagedAgentsBedrockMemoryStore = await response
                    .Deserialize<BetaManagedAgentsBedrockMemoryStore>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsBedrockMemoryStore.Validate();
                }
                return betaManagedAgentsBedrockMemoryStore;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsBedrockMemoryStore>> Update(
        string memoryStoreID,
        BedrockMemoryStoreUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { MemoryStoreID = memoryStoreID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BedrockMemoryStoreListPage>> List(
        BedrockMemoryStoreListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<BedrockMemoryStoreListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.memory_stores.list",
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var page = await response
                    .Deserialize<BedrockMemoryStoreListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new BedrockMemoryStoreListPage(this, parameters, page);
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsDeletedMemoryStore>> Delete(
        BedrockMemoryStoreDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.MemoryStoreID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.MemoryStoreID' cannot be null");
        }

        HttpRequest<BedrockMemoryStoreDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.memory_stores.delete",
            SpanResourceIds = [new("gen_ai.memory.store.id", parameters.MemoryStoreID)],
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var betaManagedAgentsDeletedMemoryStore = await response
                    .Deserialize<BetaManagedAgentsDeletedMemoryStore>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsDeletedMemoryStore.Validate();
                }
                return betaManagedAgentsDeletedMemoryStore;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsDeletedMemoryStore>> Delete(
        string memoryStoreID,
        BedrockMemoryStoreDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { MemoryStoreID = memoryStoreID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsBedrockMemoryStore>> Archive(
        BedrockMemoryStoreArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.MemoryStoreID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.MemoryStoreID' cannot be null");
        }

        HttpRequest<BedrockMemoryStoreArchiveParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.memory_stores.archive",
            SpanResourceIds = [new("gen_ai.memory.store.id", parameters.MemoryStoreID)],
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var betaManagedAgentsBedrockMemoryStore = await response
                    .Deserialize<BetaManagedAgentsBedrockMemoryStore>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsBedrockMemoryStore.Validate();
                }
                return betaManagedAgentsBedrockMemoryStore;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsBedrockMemoryStore>> Archive(
        string memoryStoreID,
        BedrockMemoryStoreArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Archive(parameters with { MemoryStoreID = memoryStoreID }, cancellationToken);
    }
}
