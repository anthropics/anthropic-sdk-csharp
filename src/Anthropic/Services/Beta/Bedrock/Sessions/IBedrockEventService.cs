using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;

namespace Anthropic.Services.Beta.Bedrock.Sessions;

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
    /// Lists the session's events. The result of a built-in tool call can be a
    /// `user.tool_result` event or an `agent.tool_result` event, so handle both.
    /// </summary>
    Task<BedrockEventListPage> List(
        BedrockEventListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(BedrockEventListParams, CancellationToken)"/>
    Task<BedrockEventListPage> List(
        string sessionID,
        BedrockEventListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends events to the session. Unless it holds only `user.interrupt` events, the
    /// request tries to start the session's sandbox if none is running. In a session
    /// that has an `s3_mount` or `s3_object` resource, the request does not wait for
    /// the sandbox: if the sandbox does not start, the request still succeeds. In such
    /// a session, `session.error` events report a failed mount or copy, or a
    /// `working_directory` that cannot be created, and can report other causes.
    /// Messages the session accepted are kept if the sandbox does not start, so do not
    /// send them again. In a session with no S3 resource and no S3 skills folder, the
    /// request can wait for the sandbox and fail if it does not start.
    /// </summary>
    Task<BetaManagedAgentsSendBedrockSessionEvents> Send(
        BedrockEventSendParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Send(BedrockEventSendParams, CancellationToken)"/>
    Task<BetaManagedAgentsSendBedrockSessionEvents> Send(
        string sessionID,
        BedrockEventSendParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Streams the session's events. The result of a built-in tool call can be a
    /// `user.tool_result` event or an `agent.tool_result` event, so handle both.
    /// </summary>
    IAsyncEnumerable<BetaManagedAgentsStreamBedrockSessionEvents> StreamStreaming(
        BedrockEventStreamParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="StreamStreaming(BedrockEventStreamParams, CancellationToken)"/>
    IAsyncEnumerable<BetaManagedAgentsStreamBedrockSessionEvents> StreamStreaming(
        string sessionID,
        BedrockEventStreamParams? parameters = null,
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
    /// Returns a raw HTTP response for <c>get /v1/sessions/{session_id}/events</c>, but is otherwise the
    /// same as <see cref="IBedrockEventService.List(BedrockEventListParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BedrockEventListPage>> List(
        BedrockEventListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(BedrockEventListParams, CancellationToken)"/>
    Task<HttpResponse<BedrockEventListPage>> List(
        string sessionID,
        BedrockEventListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/sessions/{session_id}/events</c>, but is otherwise the
    /// same as <see cref="IBedrockEventService.Send(BedrockEventSendParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsSendBedrockSessionEvents>> Send(
        BedrockEventSendParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Send(BedrockEventSendParams, CancellationToken)"/>
    Task<HttpResponse<BetaManagedAgentsSendBedrockSessionEvents>> Send(
        string sessionID,
        BedrockEventSendParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/sessions/{session_id}/events/stream</c>, but is otherwise the
    /// same as <see cref="IBedrockEventService.StreamStreaming(BedrockEventStreamParams, CancellationToken)"/>.
    /// </summary>
    Task<StreamingHttpResponse<BetaManagedAgentsStreamBedrockSessionEvents>> StreamStreaming(
        BedrockEventStreamParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="StreamStreaming(BedrockEventStreamParams, CancellationToken)"/>
    Task<StreamingHttpResponse<BetaManagedAgentsStreamBedrockSessionEvents>> StreamStreaming(
        string sessionID,
        BedrockEventStreamParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
