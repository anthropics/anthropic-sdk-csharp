using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.MemoryStores.Memories;
using Anthropic.Models.Beta.MemoryStores.Memories;

namespace Anthropic.Services.Beta.Bedrock.MemoryStores;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IBedrockMemoryService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IBedrockMemoryServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBedrockMemoryService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Create a Memory
    /// </summary>
    Task<BetaManagedAgentsMemory> Create(
        BedrockMemoryCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Create(BedrockMemoryCreateParams, CancellationToken)"/>
    Task<BetaManagedAgentsMemory> Create(
        string memoryStoreID,
        BedrockMemoryCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieve a Memory
    /// </summary>
    Task<BetaManagedAgentsMemory> Retrieve(
        BedrockMemoryRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(BedrockMemoryRetrieveParams, CancellationToken)"/>
    Task<BetaManagedAgentsMemory> Retrieve(
        string memoryID,
        BedrockMemoryRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update a Memory
    /// </summary>
    Task<BetaManagedAgentsMemory> Update(
        BedrockMemoryUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(BedrockMemoryUpdateParams, CancellationToken)"/>
    Task<BetaManagedAgentsMemory> Update(
        string memoryID,
        BedrockMemoryUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List Memories
    /// </summary>
    Task<BedrockMemoryListPage> List(
        BedrockMemoryListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(BedrockMemoryListParams, CancellationToken)"/>
    Task<BedrockMemoryListPage> List(
        string memoryStoreID,
        BedrockMemoryListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete a Memory
    /// </summary>
    Task<BetaManagedAgentsDeletedMemory> Delete(
        BedrockMemoryDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(BedrockMemoryDeleteParams, CancellationToken)"/>
    Task<BetaManagedAgentsDeletedMemory> Delete(
        string memoryID,
        BedrockMemoryDeleteParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IBedrockMemoryService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IBedrockMemoryServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBedrockMemoryServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/memory_stores/{memory_store_id}/memories</c>, but is otherwise the
    /// same as <see cref="IBedrockMemoryService.Create(BedrockMemoryCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsMemory>> Create(
        BedrockMemoryCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Create(BedrockMemoryCreateParams, CancellationToken)"/>
    Task<HttpResponse<BetaManagedAgentsMemory>> Create(
        string memoryStoreID,
        BedrockMemoryCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/memory_stores/{memory_store_id}/memories/{memory_id}</c>, but is otherwise the
    /// same as <see cref="IBedrockMemoryService.Retrieve(BedrockMemoryRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsMemory>> Retrieve(
        BedrockMemoryRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(BedrockMemoryRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<BetaManagedAgentsMemory>> Retrieve(
        string memoryID,
        BedrockMemoryRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/memory_stores/{memory_store_id}/memories/{memory_id}</c>, but is otherwise the
    /// same as <see cref="IBedrockMemoryService.Update(BedrockMemoryUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsMemory>> Update(
        BedrockMemoryUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(BedrockMemoryUpdateParams, CancellationToken)"/>
    Task<HttpResponse<BetaManagedAgentsMemory>> Update(
        string memoryID,
        BedrockMemoryUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/memory_stores/{memory_store_id}/memories</c>, but is otherwise the
    /// same as <see cref="IBedrockMemoryService.List(BedrockMemoryListParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BedrockMemoryListPage>> List(
        BedrockMemoryListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(BedrockMemoryListParams, CancellationToken)"/>
    Task<HttpResponse<BedrockMemoryListPage>> List(
        string memoryStoreID,
        BedrockMemoryListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /v1/memory_stores/{memory_store_id}/memories/{memory_id}</c>, but is otherwise the
    /// same as <see cref="IBedrockMemoryService.Delete(BedrockMemoryDeleteParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsDeletedMemory>> Delete(
        BedrockMemoryDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(BedrockMemoryDeleteParams, CancellationToken)"/>
    Task<HttpResponse<BetaManagedAgentsDeletedMemory>> Delete(
        string memoryID,
        BedrockMemoryDeleteParams parameters,
        CancellationToken cancellationToken = default
    );
}
