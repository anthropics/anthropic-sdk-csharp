using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ConnectorRequests;
using Anthropic.Models.Beta.Organization.ConnectorRequests.Requesters;

namespace Anthropic.Services.Beta.Organization.ConnectorRequests;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IRequesterService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IRequesterServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IRequesterService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// List the members who asked for one directory connector, one entry per request,
    /// newest first.
    ///
    /// <para>A member who asked again after a decision has one entry per request, and
    /// only current members' requests are listed. The entries that one decision
    /// answered share its `resolution_id`, so filter by `resolution_ids[]` to list the
    /// members one decision answered. Returns `404` when no current member of the
    /// organization has asked for the connector.</para>
    ///
    /// <para>**Accepted credentials:** an Admin API key with the `read:connectors` or
    /// `read:org_audit` scope, or a Compliance Access Key with the
    /// `read:compliance_org_data` scope. That scope is accepted only while the
    /// Compliance API is enabled.</para>
    ///
    /// <para>Every request must include the beta header `anthropic-beta:
    /// ce-connectors-2026-09-16`. A request without it returns `404`, exactly as if the
    /// endpoint did not exist. The Connectors API is in beta and is available to Claude
    /// Enterprise organizations only. It is not available to Claude Platform (Claude
    /// Console) organizations, or to organizations with HIPAA readiness enabled.</para>
    /// </summary>
    /// <exception cref="AnthropicBetaTooManyConnectorRequestsException"/>
    Task<RequesterListPage> List(
        RequesterListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(RequesterListParams, CancellationToken)"/>
    Task<RequesterListPage> List(
        string directoryConnectorID,
        RequesterListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IRequesterService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IRequesterServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IRequesterServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/connector_requests/{directory_connector_id}/requesters</c>, but is otherwise the
    /// same as <see cref="IRequesterService.List(RequesterListParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<RequesterListPage>> List(
        RequesterListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(RequesterListParams, CancellationToken)"/>
    Task<HttpResponse<RequesterListPage>> List(
        string directoryConnectorID,
        RequesterListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
