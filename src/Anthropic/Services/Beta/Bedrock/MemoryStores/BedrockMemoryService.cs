using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.MemoryStores.Memories;
using Anthropic.Models.Beta.MemoryStores.Memories;

namespace Anthropic.Services.Beta.Bedrock.MemoryStores;

/// <inheritdoc/>
public sealed class BedrockMemoryService : IBedrockMemoryService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "managed-agents-2026-04-01");
    }

    readonly Lazy<BedrockMemoryServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IBedrockMemoryServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IBedrockMemoryService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new BedrockMemoryService(this._client.WithOptions(modifier));
    }

    public BedrockMemoryService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new BedrockMemoryServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsMemory> Create(
        BedrockMemoryCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsMemory> Create(
        string memoryStoreID,
        BedrockMemoryCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Create(parameters with { MemoryStoreID = memoryStoreID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsMemory> Retrieve(
        BedrockMemoryRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsMemory> Retrieve(
        string memoryID,
        BedrockMemoryRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(parameters with { MemoryID = memoryID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsMemory> Update(
        BedrockMemoryUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.UpdateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsMemory> Update(
        string memoryID,
        BedrockMemoryUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with { MemoryID = memoryID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BedrockMemoryListPage> List(
        BedrockMemoryListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BedrockMemoryListPage> List(
        string memoryStoreID,
        BedrockMemoryListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { MemoryStoreID = memoryStoreID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsDeletedMemory> Delete(
        BedrockMemoryDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.DeleteCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsDeletedMemory> Delete(
        string memoryID,
        BedrockMemoryDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Delete(parameters with { MemoryID = memoryID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class BedrockMemoryServiceWithRawResponse : IBedrockMemoryServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IBedrockMemoryServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new BedrockMemoryServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public BedrockMemoryServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsMemory>> Create(
        BedrockMemoryCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BedrockMemoryCreateParams, BetaManagedAgentsMemory> CreateCall(
        BedrockMemoryCreateParams parameters
    )
    {
        if (parameters.MemoryStoreID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.MemoryStoreID' cannot be null");
        }

        HttpRequest<BedrockMemoryCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.memory_stores.memories.create",
            SpanResourceIds = [new("gen_ai.memory.store.id", parameters.MemoryStoreID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaManagedAgentsMemory = await response
                    .Deserialize<BetaManagedAgentsMemory>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsMemory.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "gen_ai.memory.record.id",
                    betaManagedAgentsMemory,
                    static created => created.ID
                );
                return betaManagedAgentsMemory;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsMemory>> Create(
        string memoryStoreID,
        BedrockMemoryCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Create(parameters with { MemoryStoreID = memoryStoreID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsMemory>> Retrieve(
        BedrockMemoryRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BedrockMemoryRetrieveParams, BetaManagedAgentsMemory> RetrieveCall(
        BedrockMemoryRetrieveParams parameters
    )
    {
        if (parameters.MemoryID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.MemoryID' cannot be null");
        }

        HttpRequest<BedrockMemoryRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.memory_stores.memories.retrieve",
            SpanResourceIds =
            [
                new("gen_ai.memory.store.id", parameters.MemoryStoreID),
                new("gen_ai.memory.record.id", parameters.MemoryID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaManagedAgentsMemory = await response
                    .Deserialize<BetaManagedAgentsMemory>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsMemory.Validate();
                }
                return betaManagedAgentsMemory;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsMemory>> Retrieve(
        string memoryID,
        BedrockMemoryRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(parameters with { MemoryID = memoryID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsMemory>> Update(
        BedrockMemoryUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BedrockMemoryUpdateParams, BetaManagedAgentsMemory> UpdateCall(
        BedrockMemoryUpdateParams parameters
    )
    {
        if (parameters.MemoryID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.MemoryID' cannot be null");
        }

        HttpRequest<BedrockMemoryUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.memory_stores.memories.update",
            SpanResourceIds =
            [
                new("gen_ai.memory.store.id", parameters.MemoryStoreID),
                new("gen_ai.memory.record.id", parameters.MemoryID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaManagedAgentsMemory = await response
                    .Deserialize<BetaManagedAgentsMemory>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsMemory.Validate();
                }
                return betaManagedAgentsMemory;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsMemory>> Update(
        string memoryID,
        BedrockMemoryUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with { MemoryID = memoryID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BedrockMemoryListPage>> List(
        BedrockMemoryListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BedrockMemoryListParams, BedrockMemoryListPage> ListCall(
        BedrockMemoryListParams parameters
    )
    {
        if (parameters.MemoryStoreID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.MemoryStoreID' cannot be null");
        }

        HttpRequest<BedrockMemoryListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.memory_stores.memories.list",
            SpanResourceIds = [new("gen_ai.memory.store.id", parameters.MemoryStoreID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<BedrockMemoryListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new BedrockMemoryListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BedrockMemoryListPage>> List(
        string memoryStoreID,
        BedrockMemoryListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { MemoryStoreID = memoryStoreID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsDeletedMemory>> Delete(
        BedrockMemoryDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.DeleteCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BedrockMemoryDeleteParams, BetaManagedAgentsDeletedMemory> DeleteCall(
        BedrockMemoryDeleteParams parameters
    )
    {
        if (parameters.MemoryID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.MemoryID' cannot be null");
        }

        HttpRequest<BedrockMemoryDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.memory_stores.memories.delete",
            SpanResourceIds =
            [
                new("gen_ai.memory.store.id", parameters.MemoryStoreID),
                new("gen_ai.memory.record.id", parameters.MemoryID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaManagedAgentsDeletedMemory = await response
                    .Deserialize<BetaManagedAgentsDeletedMemory>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsDeletedMemory.Validate();
                }
                return betaManagedAgentsDeletedMemory;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsDeletedMemory>> Delete(
        string memoryID,
        BedrockMemoryDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Delete(parameters with { MemoryID = memoryID }, cancellationToken);
    }
}
