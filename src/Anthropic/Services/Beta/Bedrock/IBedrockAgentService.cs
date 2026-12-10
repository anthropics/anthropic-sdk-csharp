using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Services.Beta.Bedrock.Agents;

namespace Anthropic.Services.Beta.Bedrock;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IBedrockAgentService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IBedrockAgentServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBedrockAgentService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    IBedrockVersionService Versions { get; }

    /// <summary>
    /// Create Agent
    /// </summary>
    Task<BetaManagedAgentsBedrockAgent> Create(
        BedrockAgentCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get Agent
    /// </summary>
    Task<BetaManagedAgentsBedrockAgent> Retrieve(
        BedrockAgentRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(BedrockAgentRetrieveParams, CancellationToken)"/>
    Task<BetaManagedAgentsBedrockAgent> Retrieve(
        string agentID,
        BedrockAgentRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update Agent
    /// </summary>
    Task<BetaManagedAgentsBedrockAgent> Update(
        BedrockAgentUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(BedrockAgentUpdateParams, CancellationToken)"/>
    Task<BetaManagedAgentsBedrockAgent> Update(
        string agentID,
        BedrockAgentUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List Agents
    /// </summary>
    Task<BedrockAgentListPage> List(
        BedrockAgentListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Archive Agent
    /// </summary>
    Task<BetaManagedAgentsBedrockAgent> Archive(
        BedrockAgentArchiveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Archive(BedrockAgentArchiveParams, CancellationToken)"/>
    Task<BetaManagedAgentsBedrockAgent> Archive(
        string agentID,
        BedrockAgentArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IBedrockAgentService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IBedrockAgentServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBedrockAgentServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    IBedrockVersionServiceWithRawResponse Versions { get; }

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/agents</c>, but is otherwise the
    /// same as <see cref="IBedrockAgentService.Create(BedrockAgentCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsBedrockAgent>> Create(
        BedrockAgentCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/agents/{agent_id}</c>, but is otherwise the
    /// same as <see cref="IBedrockAgentService.Retrieve(BedrockAgentRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsBedrockAgent>> Retrieve(
        BedrockAgentRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(BedrockAgentRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<BetaManagedAgentsBedrockAgent>> Retrieve(
        string agentID,
        BedrockAgentRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/agents/{agent_id}</c>, but is otherwise the
    /// same as <see cref="IBedrockAgentService.Update(BedrockAgentUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsBedrockAgent>> Update(
        BedrockAgentUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(BedrockAgentUpdateParams, CancellationToken)"/>
    Task<HttpResponse<BetaManagedAgentsBedrockAgent>> Update(
        string agentID,
        BedrockAgentUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/agents</c>, but is otherwise the
    /// same as <see cref="IBedrockAgentService.List(BedrockAgentListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BedrockAgentListPage>> List(
        BedrockAgentListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/agents/{agent_id}/archive</c>, but is otherwise the
    /// same as <see cref="IBedrockAgentService.Archive(BedrockAgentArchiveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaManagedAgentsBedrockAgent>> Archive(
        BedrockAgentArchiveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Archive(BedrockAgentArchiveParams, CancellationToken)"/>
    Task<HttpResponse<BetaManagedAgentsBedrockAgent>> Archive(
        string agentID,
        BedrockAgentArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
