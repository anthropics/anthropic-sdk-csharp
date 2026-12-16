using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models;
using Anthropic.Models.Beta.Organization;
using Anthropic.Models.Beta.Organization.ConnectorRequestBlocks;
using Anthropic.Models.Beta.Organization.ConnectorRequests;
using Anthropic.Models.Beta.Organization.Connectors;
using Anthropic.Services.Beta.Organization.ConnectorRequests;

namespace Anthropic.Services.Beta.Organization;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IConnectorRequestService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IConnectorRequestServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IConnectorRequestService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    IRequesterService Requesters { get; }

    /// <summary>
    /// Retrieve the organization's Connector Request for one directory connector.
    ///
    /// <para>Returns `404` when no current member of the organization has asked for the
    /// connector.</para>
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
    Task<BetaConnectorRequest> Retrieve(
        ConnectorRequestRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(ConnectorRequestRetrieveParams, CancellationToken)"/>
    Task<BetaConnectorRequest> Retrieve(
        string directoryConnectorID,
        ConnectorRequestRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List the organization's Connector Requests, the most recently requested first.
    ///
    /// <para>A Connector Request gathers the requests that the organization's members
    /// make, in claude.ai's connector directory, for one connector. There is one per
    /// directory connector that a current member has asked for, identified by
    /// `directory_connector.id`, with no ID of its own. Its `status` is `pending` while
    /// any member is waiting for a decision, and otherwise reports the most recent
    /// decision, made through this API or by an owner in claude.ai. When a member asks
    /// again after a decision, the same Connector Request returns to `pending`. Only
    /// current members' requests count: when a member leaves, their requests stop
    /// counting, and a Connector Request with no requester left is no longer returned.</para>
    ///
    /// <para>Filters combine, and apply again on every page, so a Connector Request
    /// decided while you page through `status[]=pending` drops out of later pages, and
    /// one asked for again while you page can appear twice or be skipped. A recent
    /// decision or block change, made through this API or in claude.ai, may not show in
    /// reads right away.</para>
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
    Task<ConnectorRequestListPage> List(
        ConnectorRequestListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Approve the organization's Connector Request for one directory connector: enable
    /// the connector for the organization and approve every member waiting on it.
    ///
    /// <para>The connector is enabled exactly as when an owner enables it in claude.ai
    /// with no options: under the listing's name and URL, without managed sign-in, and
    /// with no RBAC Role assignment, so members whose role grants all connectors can
    /// use it at once. Every waiting member is approved, with this key as `resolved_by`
    /// and one new `resolution_id`, any Connector Request Block on the connector is
    /// removed, and the returned Connector Request's `connector_id` is the enabled
    /// Connector's ID. If the organization already has a Connector for the listing,
    /// nothing is created and the members are approved against it.</para>
    ///
    /// <para>The call is accepted while the Connector Request is `pending` or
    /// `approved`. While it is `approved` and the organization still has the Connector,
    /// the call enables nothing and only removes any block. While it is `denied`, the
    /// call returns a `400` with error code `connector_request_denied`, because
    /// enabling a connector with nobody waiting would leave the status `denied`. Enable
    /// the connector in claude.ai's settings instead, or remove any Connector Request
    /// Block and approve after a member asks again.</para>
    ///
    /// <para>Some connectors cannot be enabled through this API while the organization
    /// has no Connector for the listing, and return a `400`: one that needs input at
    /// enable time that only claude.ai's settings can take (`connector_requires_setup`,
    /// whose `details.setup` says which input), one the organization enabled earlier
    /// and has since removed (`connector_previously_removed`), any connector while the
    /// organization must accept legal terms each time it enables one
    /// (`legal_attestation_required`), and one that cannot be enabled in claude.ai
    /// either (`connector_unavailable`). In the first three cases an owner can enable
    /// the connector in claude.ai, which approves this request; in the last, deny the
    /// request so that the members waiting on it are answered. Approvals that enable a
    /// connector are also rate limited for each organization, beyond the Admin API's
    /// request limits, and a `429` means nothing changed.</para>
    ///
    /// <para>Approving is done in steps that each take effect on their own. A `503`
    /// means the call may have stopped part of the way: a Connector it enabled stays
    /// enabled, members it approved stay approved, and repeating the call finishes it.
    /// A `503` with error code `block_not_removed` means that everything but removing
    /// the block was done. Repeat the call, or delete the Connector Request Block, to
    /// finish.</para>
    ///
    /// <para>**Accepted credentials:** an Admin API key with the
    /// `write:connector_requests` scope.</para>
    ///
    /// <para>Every request must include the beta header `anthropic-beta:
    /// ce-connectors-2026-09-16`. A request without it returns `404`, exactly as if the
    /// endpoint did not exist. The Connectors API is in beta and is available to Claude
    /// Enterprise organizations only. It is not available to Claude Platform (Claude
    /// Console) organizations, or to organizations with HIPAA readiness enabled.</para>
    /// </summary>
    /// <exception cref="AnthropicCmekKeyDisabledException"/>
    /// <exception cref="AnthropicBetaConnectorPreviouslyRemovedException"/>
    /// <exception cref="AnthropicBetaConnectorRequestDeniedException"/>
    /// <exception cref="AnthropicBetaConnectorRequiresSetupException"/>
    /// <exception cref="AnthropicBetaConnectorUnavailableException"/>
    /// <exception cref="AnthropicBetaLegalAttestationRequiredException"/>
    /// <exception cref="AnthropicBetaTooManyConnectorRequestsException"/>
    /// <exception cref="AnthropicSandboxEgressRestrictedException"/>
    /// <exception cref="AnthropicBetaBlockNotRemovedException"/>
    Task<BetaConnectorRequest> Approve(
        ConnectorRequestApproveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Approve(ConnectorRequestApproveParams, CancellationToken)"/>
    Task<BetaConnectorRequest> Approve(
        string directoryConnectorID,
        ConnectorRequestApproveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Deny the organization's Connector Request for one directory connector: every
    /// member waiting on it is denied, and with `block` the connector is also blocked,
    /// so that members can no longer ask for it.
    ///
    /// <para>The denial uses this key as `resolved_by` and one new `resolution_id`.
    /// Members are not emailed, and claude.ai shows them the outcome. The call is also
    /// accepted as a retry while the Connector Request is `denied`, and then sets the
    /// block if `block` is true and no block is set yet. While the Connector Request is
    /// `approved`, the call returns a `400` with error code
    /// `connector_request_approved`. Set a Connector Request Block instead if members
    /// should not be able to ask for the connector again.</para>
    ///
    /// <para>Denying is done in steps that each take effect on their own. A `503` means
    /// the call may have stopped part of the way: members it denied stay denied, and
    /// repeating the call finishes it. A `503` with error code `block_not_recorded`
    /// means that the members were denied but the block was not recorded. Repeat the
    /// call to finish.</para>
    ///
    /// <para>**Accepted credentials:** an Admin API key with the
    /// `write:connector_requests` scope.</para>
    ///
    /// <para>Every request must include the beta header `anthropic-beta:
    /// ce-connectors-2026-09-16`. A request without it returns `404`, exactly as if the
    /// endpoint did not exist. The Connectors API is in beta and is available to Claude
    /// Enterprise organizations only. It is not available to Claude Platform (Claude
    /// Console) organizations, or to organizations with HIPAA readiness enabled.</para>
    /// </summary>
    /// <exception cref="AnthropicBetaConnectorRequestApprovedException"/>
    /// <exception cref="AnthropicBetaTooManyConnectorRequestsException"/>
    /// <exception cref="AnthropicSandboxEgressRestrictedException"/>
    /// <exception cref="AnthropicBetaBlockNotRecordedException"/>
    Task<BetaConnectorRequest> Deny(
        ConnectorRequestDenyParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Deny(ConnectorRequestDenyParams, CancellationToken)"/>
    Task<BetaConnectorRequest> Deny(
        string directoryConnectorID,
        ConnectorRequestDenyParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IConnectorRequestService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IConnectorRequestServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IConnectorRequestServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    );

    IRequesterServiceWithRawResponse Requesters { get; }

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/connector_requests/{directory_connector_id}</c>, but is otherwise the
    /// same as <see cref="IConnectorRequestService.Retrieve(ConnectorRequestRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaConnectorRequest>> Retrieve(
        ConnectorRequestRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(ConnectorRequestRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<BetaConnectorRequest>> Retrieve(
        string directoryConnectorID,
        ConnectorRequestRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/connector_requests</c>, but is otherwise the
    /// same as <see cref="IConnectorRequestService.List(ConnectorRequestListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<ConnectorRequestListPage>> List(
        ConnectorRequestListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/organizations/connector_requests/{directory_connector_id}/approve</c>, but is otherwise the
    /// same as <see cref="IConnectorRequestService.Approve(ConnectorRequestApproveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaConnectorRequest>> Approve(
        ConnectorRequestApproveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Approve(ConnectorRequestApproveParams, CancellationToken)"/>
    Task<HttpResponse<BetaConnectorRequest>> Approve(
        string directoryConnectorID,
        ConnectorRequestApproveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/organizations/connector_requests/{directory_connector_id}/deny</c>, but is otherwise the
    /// same as <see cref="IConnectorRequestService.Deny(ConnectorRequestDenyParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaConnectorRequest>> Deny(
        ConnectorRequestDenyParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Deny(ConnectorRequestDenyParams, CancellationToken)"/>
    Task<HttpResponse<BetaConnectorRequest>> Deny(
        string directoryConnectorID,
        ConnectorRequestDenyParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
