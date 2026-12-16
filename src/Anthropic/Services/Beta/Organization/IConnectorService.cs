using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Connectors;
using Connectors = Anthropic.Services.Beta.Organization.Connectors;

namespace Anthropic.Services.Beta.Organization;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IConnectorService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IConnectorServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IConnectorService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    Connectors::IRbacRoleService RbacRoles { get; }

    /// <summary>
    /// Retrieve one of the organization's Connectors by ID.
    ///
    /// <para>A connector the organization has removed returns `404`.</para>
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
    Task<BetaConnector> Retrieve(
        ConnectorRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(ConnectorRetrieveParams, CancellationToken)"/>
    Task<BetaConnector> Retrieve(
        string connectorID,
        ConnectorRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List the organization's Connectors, the most recently added first.
    ///
    /// <para>A Connector is a remote MCP server the organization has added for its
    /// members: from the connector directory in claude.ai, as a custom connector by
    /// URL, by approving a Connector Request, or added by Anthropic (see `created_by`).
    /// A removed connector is not listed. `enabled` is the owner's on/off switch, and
    /// `tool_policies` are the most the owner lets members allow for each tool, with
    /// `*` as the connector-wide default. What each RBAC Role grants for a connector is
    /// on the List Connector RBAC Roles endpoint.</para>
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
    /// <exception cref="AnthropicBetaTooManyConnectorsException"/>
    Task<ConnectorListPage> List(
        ConnectorListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IConnectorService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IConnectorServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IConnectorServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    Connectors::IRbacRoleServiceWithRawResponse RbacRoles { get; }

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/connectors/{connector_id}</c>, but is otherwise the
    /// same as <see cref="IConnectorService.Retrieve(ConnectorRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaConnector>> Retrieve(
        ConnectorRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(ConnectorRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<BetaConnector>> Retrieve(
        string connectorID,
        ConnectorRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/connectors</c>, but is otherwise the
    /// same as <see cref="IConnectorService.List(ConnectorListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<ConnectorListPage>> List(
        ConnectorListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
