using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.MemoryStores.MemoryVersions;

namespace Anthropic.Services.Beta.Bedrock.MemoryStores;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IBedrockMemoryVersionService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IBedrockMemoryVersionServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBedrockMemoryVersionService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Retrieve a Memory Version
    /// </summary>
    Task<BetaManagedAgentsBedrockMemoryVersion> Retrieve(
        BedrockMemoryVersionRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(BedrockMemoryVersionRetrieveParams, CancellationToken)"/>
    Task<BetaManagedAgentsBedrockMemoryVersion> Retrieve(
        string memoryVersionID,
        BedrockMemoryVersionRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List Memory Versions
    /// </summary>
    Task<BedrockMemoryVersionListPage> List(
        BedrockMemoryVersionListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(BedrockMemoryVersionListParams, CancellationToken)"/>
    Task<BedrockMemoryVersionListPage> List(
        string memoryStoreID,
        BedrockMemoryVersionListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Redact a Memory Version
    /// </summary>
    Task<BetaManagedAgentsBedrockMemoryVersion> Redact(
        BedrockMemoryVersionRedactParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Redact(BedrockMemoryVersionRedactParams, CancellationToken)"/>
    Task<BetaManagedAgentsBedrockMemoryVersion> Redact(
        string memoryVersionID,
        BedrockMemoryVersionRedactParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IBedrockMemoryVersionService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IBedrockMemoryVersionServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBedrockMemoryVersionServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/memory_stores/{memory_store_id}/memory_versions/{memory_version_id}</c>, but is otherwise the
    /// same as <see cref="IBedrockMemoryVersionService.Retrieve(BedrockMemoryVersionRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsBedrockMemoryVersion>> Retrieve(
        BedrockMemoryVersionRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(BedrockMemoryVersionRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<BetaManagedAgentsBedrockMemoryVersion>> Retrieve(
        string memoryVersionID,
        BedrockMemoryVersionRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/memory_stores/{memory_store_id}/memory_versions</c>, but is otherwise the
    /// same as <see cref="IBedrockMemoryVersionService.List(BedrockMemoryVersionListParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BedrockMemoryVersionListPage>> List(
        BedrockMemoryVersionListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(BedrockMemoryVersionListParams, CancellationToken)"/>
    Task<HttpResponse<BedrockMemoryVersionListPage>> List(
        string memoryStoreID,
        BedrockMemoryVersionListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/memory_stores/{memory_store_id}/memory_versions/{memory_version_id}/redact</c>, but is otherwise the
    /// same as <see cref="IBedrockMemoryVersionService.Redact(BedrockMemoryVersionRedactParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsBedrockMemoryVersion>> Redact(
        BedrockMemoryVersionRedactParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Redact(BedrockMemoryVersionRedactParams, CancellationToken)"/>
    Task<HttpResponse<BetaManagedAgentsBedrockMemoryVersion>> Redact(
        string memoryVersionID,
        BedrockMemoryVersionRedactParams parameters,
        CancellationToken cancellationToken = default
    );
}
