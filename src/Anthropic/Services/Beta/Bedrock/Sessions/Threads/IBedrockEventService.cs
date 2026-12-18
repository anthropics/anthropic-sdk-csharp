using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Sessions.Threads;
using Anthropic.Models.Beta.Bedrock.Sessions.Threads.Events;

namespace Anthropic.Services.Beta.Bedrock.Sessions.Threads;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IBedrockEventService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IBedrockEventServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBedrockEventService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Lists the thread's events. The result of a built-in tool call can be a
    /// `user.tool_result` event or an `agent.tool_result` event, so handle both.
    /// </summary>
    Task<BedrockEventListPage> List(
        BedrockEventListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(BedrockEventListParams, CancellationToken)"/>
    Task<BedrockEventListPage> List(
        string threadID,
        BedrockEventListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Streams the thread's events. The result of a built-in tool call can be a
    /// `user.tool_result` event or an `agent.tool_result` event, so handle both.
    /// </summary>
    IAsyncEnumerable<BetaManagedAgentsStreamBedrockSessionThreadEvents> StreamStreaming(
        BedrockEventStreamParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="StreamStreaming(BedrockEventStreamParams, CancellationToken)"/>
    IAsyncEnumerable<BetaManagedAgentsStreamBedrockSessionThreadEvents> StreamStreaming(
        string threadID,
        BedrockEventStreamParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IBedrockEventService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IBedrockEventServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBedrockEventServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/sessions/{session_id}/threads/{thread_id}/events</c>, but is otherwise the
    /// same as <see cref="IBedrockEventService.List(BedrockEventListParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BedrockEventListPage>> List(
        BedrockEventListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(BedrockEventListParams, CancellationToken)"/>
    Task<HttpResponse<BedrockEventListPage>> List(
        string threadID,
        BedrockEventListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/sessions/{session_id}/threads/{thread_id}/stream</c>, but is otherwise the
    /// same as <see cref="IBedrockEventService.StreamStreaming(BedrockEventStreamParams, CancellationToken)"/>.
    /// </summary>
    Task<StreamingHttpResponse<BetaManagedAgentsStreamBedrockSessionThreadEvents>> StreamStreaming(
        BedrockEventStreamParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="StreamStreaming(BedrockEventStreamParams, CancellationToken)"/>
    Task<StreamingHttpResponse<BetaManagedAgentsStreamBedrockSessionThreadEvents>> StreamStreaming(
        string threadID,
        BedrockEventStreamParams parameters,
        CancellationToken cancellationToken = default
    );
}
