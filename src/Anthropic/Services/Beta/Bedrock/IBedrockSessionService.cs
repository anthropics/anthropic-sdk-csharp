using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Sessions;
using Anthropic.Models.Beta.Sessions;
using Anthropic.Services.Beta.Bedrock.Sessions;

namespace Anthropic.Services.Beta.Bedrock;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IBedrockSessionService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IBedrockSessionServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBedrockSessionService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    IBedrockEventService Events { get; }

    IBedrockThreadService Threads { get; }

    /// <summary>
    /// Creates a session. In a session that has an `s3_mount` or `s3_object` resource,
    /// a request with `initial_events` tries to start the sandbox and does not wait for
    /// it: if the sandbox does not start, the session is still created. In such a
    /// session, `session.error` events report a failed mount or copy, or a
    /// `working_directory` that cannot be created, and can report other causes.
    /// Messages the session accepted in `initial_events` are kept if the sandbox does
    /// not start, so do not send them again. In a session with no S3 resource and no S3
    /// skills folder, a request with `initial_events` can wait for the sandbox and fail
    /// if it does not start.
    /// </summary>
    Task<BetaManagedAgentsBedrockSession> Create(
        BedrockSessionCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get Session
    /// </summary>
    Task<BetaManagedAgentsBedrockSession> Retrieve(
        BedrockSessionRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(BedrockSessionRetrieveParams, CancellationToken)"/>
    Task<BetaManagedAgentsBedrockSession> Retrieve(
        string sessionID,
        BedrockSessionRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update Session
    /// </summary>
    Task<BetaManagedAgentsBedrockSession> Update(
        BedrockSessionUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(BedrockSessionUpdateParams, CancellationToken)"/>
    Task<BetaManagedAgentsBedrockSession> Update(
        string sessionID,
        BedrockSessionUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List Sessions
    /// </summary>
    Task<BedrockSessionListPage> List(
        BedrockSessionListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete Session
    /// </summary>
    Task<BetaManagedAgentsDeletedSession> Delete(
        BedrockSessionDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(BedrockSessionDeleteParams, CancellationToken)"/>
    Task<BetaManagedAgentsDeletedSession> Delete(
        string sessionID,
        BedrockSessionDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Archive Session
    /// </summary>
    Task<BetaManagedAgentsBedrockSession> Archive(
        BedrockSessionArchiveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Archive(BedrockSessionArchiveParams, CancellationToken)"/>
    Task<BetaManagedAgentsBedrockSession> Archive(
        string sessionID,
        BedrockSessionArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IBedrockSessionService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IBedrockSessionServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBedrockSessionServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    IBedrockEventServiceWithRawResponse Events { get; }

    IBedrockThreadServiceWithRawResponse Threads { get; }

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/sessions</c>, but is otherwise the
    /// same as <see cref="IBedrockSessionService.Create(BedrockSessionCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsBedrockSession>> Create(
        BedrockSessionCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/sessions/{session_id}</c>, but is otherwise the
    /// same as <see cref="IBedrockSessionService.Retrieve(BedrockSessionRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsBedrockSession>> Retrieve(
        BedrockSessionRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(BedrockSessionRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<BetaManagedAgentsBedrockSession>> Retrieve(
        string sessionID,
        BedrockSessionRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/sessions/{session_id}</c>, but is otherwise the
    /// same as <see cref="IBedrockSessionService.Update(BedrockSessionUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsBedrockSession>> Update(
        BedrockSessionUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(BedrockSessionUpdateParams, CancellationToken)"/>
    Task<HttpResponse<BetaManagedAgentsBedrockSession>> Update(
        string sessionID,
        BedrockSessionUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/sessions</c>, but is otherwise the
    /// same as <see cref="IBedrockSessionService.List(BedrockSessionListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BedrockSessionListPage>> List(
        BedrockSessionListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /v1/sessions/{session_id}</c>, but is otherwise the
    /// same as <see cref="IBedrockSessionService.Delete(BedrockSessionDeleteParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsDeletedSession>> Delete(
        BedrockSessionDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(BedrockSessionDeleteParams, CancellationToken)"/>
    Task<HttpResponse<BetaManagedAgentsDeletedSession>> Delete(
        string sessionID,
        BedrockSessionDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/sessions/{session_id}/archive</c>, but is otherwise the
    /// same as <see cref="IBedrockSessionService.Archive(BedrockSessionArchiveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsBedrockSession>> Archive(
        BedrockSessionArchiveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Archive(BedrockSessionArchiveParams, CancellationToken)"/>
    Task<HttpResponse<BetaManagedAgentsBedrockSession>> Archive(
        string sessionID,
        BedrockSessionArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
