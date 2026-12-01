using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.MemoryStores;
using Anthropic.Models.Beta.MemoryStores;
using Anthropic.Services.Beta.Bedrock.MemoryStores;

namespace Anthropic.Services.Beta.Bedrock;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IBedrockMemoryStoreService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IBedrockMemoryStoreServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBedrockMemoryStoreService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    IBedrockMemoryService Memories { get; }

    IBedrockMemoryVersionService MemoryVersions { get; }

    /// <summary>
    /// Create a Memory Store
    /// </summary>
    Task<BetaManagedAgentsBedrockMemoryStore> Create(
        BedrockMemoryStoreCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieve a Memory Store
    /// </summary>
    Task<BetaManagedAgentsBedrockMemoryStore> Retrieve(
        BedrockMemoryStoreRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(BedrockMemoryStoreRetrieveParams, CancellationToken)"/>
    Task<BetaManagedAgentsBedrockMemoryStore> Retrieve(
        string memoryStoreID,
        BedrockMemoryStoreRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update a Memory Store
    /// </summary>
    Task<BetaManagedAgentsBedrockMemoryStore> Update(
        BedrockMemoryStoreUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(BedrockMemoryStoreUpdateParams, CancellationToken)"/>
    Task<BetaManagedAgentsBedrockMemoryStore> Update(
        string memoryStoreID,
        BedrockMemoryStoreUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List Memory Stores
    /// </summary>
    Task<BedrockMemoryStoreListPage> List(
        BedrockMemoryStoreListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete a Memory Store
    /// </summary>
    Task<BetaManagedAgentsDeletedMemoryStore> Delete(
        BedrockMemoryStoreDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(BedrockMemoryStoreDeleteParams, CancellationToken)"/>
    Task<BetaManagedAgentsDeletedMemoryStore> Delete(
        string memoryStoreID,
        BedrockMemoryStoreDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Archive a Memory Store
    /// </summary>
    Task<BetaManagedAgentsBedrockMemoryStore> Archive(
        BedrockMemoryStoreArchiveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Archive(BedrockMemoryStoreArchiveParams, CancellationToken)"/>
    Task<BetaManagedAgentsBedrockMemoryStore> Archive(
        string memoryStoreID,
        BedrockMemoryStoreArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IBedrockMemoryStoreService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IBedrockMemoryStoreServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBedrockMemoryStoreServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    );

    IBedrockMemoryServiceWithRawResponse Memories { get; }

    IBedrockMemoryVersionServiceWithRawResponse MemoryVersions { get; }

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/memory_stores</c>, but is otherwise the
    /// same as <see cref="IBedrockMemoryStoreService.Create(BedrockMemoryStoreCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsBedrockMemoryStore>> Create(
        BedrockMemoryStoreCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/memory_stores/{memory_store_id}</c>, but is otherwise the
    /// same as <see cref="IBedrockMemoryStoreService.Retrieve(BedrockMemoryStoreRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsBedrockMemoryStore>> Retrieve(
        BedrockMemoryStoreRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(BedrockMemoryStoreRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<BetaManagedAgentsBedrockMemoryStore>> Retrieve(
        string memoryStoreID,
        BedrockMemoryStoreRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/memory_stores/{memory_store_id}</c>, but is otherwise the
    /// same as <see cref="IBedrockMemoryStoreService.Update(BedrockMemoryStoreUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsBedrockMemoryStore>> Update(
        BedrockMemoryStoreUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(BedrockMemoryStoreUpdateParams, CancellationToken)"/>
    Task<HttpResponse<BetaManagedAgentsBedrockMemoryStore>> Update(
        string memoryStoreID,
        BedrockMemoryStoreUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/memory_stores</c>, but is otherwise the
    /// same as <see cref="IBedrockMemoryStoreService.List(BedrockMemoryStoreListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BedrockMemoryStoreListPage>> List(
        BedrockMemoryStoreListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /v1/memory_stores/{memory_store_id}</c>, but is otherwise the
    /// same as <see cref="IBedrockMemoryStoreService.Delete(BedrockMemoryStoreDeleteParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsDeletedMemoryStore>> Delete(
        BedrockMemoryStoreDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(BedrockMemoryStoreDeleteParams, CancellationToken)"/>
    Task<HttpResponse<BetaManagedAgentsDeletedMemoryStore>> Delete(
        string memoryStoreID,
        BedrockMemoryStoreDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/memory_stores/{memory_store_id}/archive</c>, but is otherwise the
    /// same as <see cref="IBedrockMemoryStoreService.Archive(BedrockMemoryStoreArchiveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsBedrockMemoryStore>> Archive(
        BedrockMemoryStoreArchiveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Archive(BedrockMemoryStoreArchiveParams, CancellationToken)"/>
    Task<HttpResponse<BetaManagedAgentsBedrockMemoryStore>> Archive(
        string memoryStoreID,
        BedrockMemoryStoreArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
