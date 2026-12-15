using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Connectors.RbacRoles;

namespace Anthropic.Services.Beta.Organization.Connectors;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IRbacRoleService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IRbacRoleServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IRbacRoleService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// List what each of the organization's RBAC Roles grants for one Connector.
    ///
    /// <para>There is one entry per RBAC Role the organization has, whether or not the
    /// role grants the connector, in the order the List RBAC Roles endpoint returns the
    /// roles. RBAC Roles limit only members whose organization role is `managed`. Such
    /// a member may use the connector when any RBAC Role they hold grants it, and the
    /// Connector's `enabled` switch and `tool_policies` still apply. An organization
    /// with no RBAC Roles gets an empty list. Read a role's `display_name` with the Get
    /// RBAC Role endpoint, which needs its own scopes.</para>
    ///
    /// <para>An entry's `permission` is `unknown` when this endpoint did not determine
    /// that role's access, because the role holds more permissions than this endpoint
    /// reads or was no longer found when its permissions were read. Do not read
    /// `unknown` as `blocked`. Read the page again, and if the value persists, list
    /// that role's permissions with the List RBAC Role Permissions endpoint, which
    /// needs one of its own scopes, such as `read:org_audit`.</para>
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
    Task<RbacRoleListPage> List(
        RbacRoleListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(RbacRoleListParams, CancellationToken)"/>
    Task<RbacRoleListPage> List(
        string connectorID,
        RbacRoleListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IRbacRoleService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IRbacRoleServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IRbacRoleServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/connectors/{connector_id}/rbac_roles</c>, but is otherwise the
    /// same as <see cref="IRbacRoleService.List(RbacRoleListParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<RbacRoleListPage>> List(
        RbacRoleListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(RbacRoleListParams, CancellationToken)"/>
    Task<HttpResponse<RbacRoleListPage>> List(
        string connectorID,
        RbacRoleListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
