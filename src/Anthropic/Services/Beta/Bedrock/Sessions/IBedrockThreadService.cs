using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Sessions.Threads;
using Threads = Anthropic.Services.Beta.Bedrock.Sessions.Threads;

namespace Anthropic.Services.Beta.Bedrock.Sessions;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IBedrockThreadService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IBedrockThreadServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBedrockThreadService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    Threads::IBedrockEventService Events { get; }

    /// <summary>
    /// Get Session Thread
    /// </summary>
    Task<BetaManagedAgentsBedrockSessionThread> Retrieve(
        BedrockThreadRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(BedrockThreadRetrieveParams, CancellationToken)"/>
    Task<BetaManagedAgentsBedrockSessionThread> Retrieve(
        string threadID,
        BedrockThreadRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List Session Threads
    /// </summary>
    Task<BedrockThreadListPage> List(
        BedrockThreadListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(BedrockThreadListParams, CancellationToken)"/>
    Task<BedrockThreadListPage> List(
        string sessionID,
        BedrockThreadListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Archive Session Thread
    /// </summary>
    Task<BetaManagedAgentsBedrockSessionThread> Archive(
        BedrockThreadArchiveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Archive(BedrockThreadArchiveParams, CancellationToken)"/>
    Task<BetaManagedAgentsBedrockSessionThread> Archive(
        string threadID,
        BedrockThreadArchiveParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IBedrockThreadService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IBedrockThreadServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBedrockThreadServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    Threads::IBedrockEventServiceWithRawResponse Events { get; }

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/sessions/{session_id}/threads/{thread_id}</c>, but is otherwise the
    /// same as <see cref="IBedrockThreadService.Retrieve(BedrockThreadRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsBedrockSessionThread>> Retrieve(
        BedrockThreadRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(BedrockThreadRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<BetaManagedAgentsBedrockSessionThread>> Retrieve(
        string threadID,
        BedrockThreadRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/sessions/{session_id}/threads</c>, but is otherwise the
    /// same as <see cref="IBedrockThreadService.List(BedrockThreadListParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BedrockThreadListPage>> List(
        BedrockThreadListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(BedrockThreadListParams, CancellationToken)"/>
    Task<HttpResponse<BedrockThreadListPage>> List(
        string sessionID,
        BedrockThreadListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/sessions/{session_id}/threads/{thread_id}/archive</c>, but is otherwise the
    /// same as <see cref="IBedrockThreadService.Archive(BedrockThreadArchiveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsBedrockSessionThread>> Archive(
        BedrockThreadArchiveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Archive(BedrockThreadArchiveParams, CancellationToken)"/>
    Task<HttpResponse<BetaManagedAgentsBedrockSessionThread>> Archive(
        string threadID,
        BedrockThreadArchiveParams parameters,
        CancellationToken cancellationToken = default
    );
}
