using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models;
using Anthropic.Models.Beta.Organization.ConnectorRequestBlocks;

namespace Anthropic.Services.Beta.Organization;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IConnectorRequestBlockService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IConnectorRequestBlockServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IConnectorRequestBlockService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Retrieve the organization's Connector Request Block for one directory connector.
    ///
    /// <para>Returns `404` when the connector is not blocked.</para>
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
    Task<BetaConnectorRequestBlock> Retrieve(
        ConnectorRequestBlockRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(ConnectorRequestBlockRetrieveParams, CancellationToken)"/>
    Task<BetaConnectorRequestBlock> Retrieve(
        string directoryConnectorID,
        ConnectorRequestBlockRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List the organization's Connector Request Blocks, the most recently set first.
    ///
    /// <para>A Connector Request Block stops the organization's members from asking for
    /// one directory connector in claude.ai. It is identified by
    /// `directory_connector.id` and has no ID of its own. A block is set with the Set
    /// Connector Request Block endpoint, by denying a Connector Request with `block`,
    /// or by an owner who declines the connector with a block in claude.ai, and it does
    /// not expire. It is removed with the Delete Connector Request Block endpoint, by
    /// approving the connector's Connector Request, or when an owner enables the
    /// connector in claude.ai. A block can exist for a connector that nobody asked for,
    /// and is independent of a Connector Request's `status`.</para>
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
    Task<ConnectorRequestBlockListPage> List(
        ConnectorRequestBlockListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Remove the organization's Connector Request Block for one directory connector,
    /// so that members can ask for the connector again.
    ///
    /// <para>Nothing else changes: members waiting on the connector keep waiting, and
    /// the connector is not enabled. Returns `404` when the connector is not blocked,
    /// including when its block was already removed.</para>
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
    /// <exception cref="AnthropicSandboxEgressRestrictedException"/>
    Task<BetaDeletedConnectorRequestBlock> Delete(
        ConnectorRequestBlockDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(ConnectorRequestBlockDeleteParams, CancellationToken)"/>
    Task<BetaDeletedConnectorRequestBlock> Delete(
        string directoryConnectorID,
        ConnectorRequestBlockDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Block one directory connector for the organization, whether or not any member
    /// asked for it.
    ///
    /// <para>Members can no longer ask for the connector, and every member waiting on
    /// it is denied, as the Deny Connector Request endpoint does. The block is set
    /// whatever the Connector Request's `status`. A block that is already present is
    /// left as it is and returned. Only a connector that the connector directory lists
    /// and shows to the organization can be blocked with this endpoint, and any other
    /// returns `404`. To block one that it no longer shows, deny its Connector Request
    /// with `block`. A block on a connector that the organization has enabled takes
    /// effect once the connector is removed.</para>
    ///
    /// <para>Setting a block is done in steps that each take effect on their own. A
    /// `503` means the call may have stopped part of the way: members it denied stay
    /// denied, no block was recorded, and repeating the call finishes it. A `503` with
    /// error code `block_not_recorded` means that every waiting member was denied but
    /// the block was not recorded. Repeat the call to finish. If the directory has
    /// stopped showing the connector meanwhile, the repeat returns `404`, and denying
    /// its Connector Request with `block` sets the block instead.</para>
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
    /// <exception cref="AnthropicSandboxEgressRestrictedException"/>
    /// <exception cref="AnthropicBetaBlockNotRecordedException"/>
    Task<BetaConnectorRequestBlock> Set(
        ConnectorRequestBlockSetParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Set(ConnectorRequestBlockSetParams, CancellationToken)"/>
    Task<BetaConnectorRequestBlock> Set(
        string directoryConnectorID,
        ConnectorRequestBlockSetParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IConnectorRequestBlockService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IConnectorRequestBlockServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IConnectorRequestBlockServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/connector_request_blocks/{directory_connector_id}</c>, but is otherwise the
    /// same as <see cref="IConnectorRequestBlockService.Retrieve(ConnectorRequestBlockRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaConnectorRequestBlock>> Retrieve(
        ConnectorRequestBlockRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(ConnectorRequestBlockRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<BetaConnectorRequestBlock>> Retrieve(
        string directoryConnectorID,
        ConnectorRequestBlockRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/connector_request_blocks</c>, but is otherwise the
    /// same as <see cref="IConnectorRequestBlockService.List(ConnectorRequestBlockListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<ConnectorRequestBlockListPage>> List(
        ConnectorRequestBlockListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /v1/organizations/connector_request_blocks/{directory_connector_id}</c>, but is otherwise the
    /// same as <see cref="IConnectorRequestBlockService.Delete(ConnectorRequestBlockDeleteParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaDeletedConnectorRequestBlock>> Delete(
        ConnectorRequestBlockDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(ConnectorRequestBlockDeleteParams, CancellationToken)"/>
    Task<HttpResponse<BetaDeletedConnectorRequestBlock>> Delete(
        string directoryConnectorID,
        ConnectorRequestBlockDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/organizations/connector_request_blocks/{directory_connector_id}</c>, but is otherwise the
    /// same as <see cref="IConnectorRequestBlockService.Set(ConnectorRequestBlockSetParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaConnectorRequestBlock>> Set(
        ConnectorRequestBlockSetParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Set(ConnectorRequestBlockSetParams, CancellationToken)"/>
    Task<HttpResponse<BetaConnectorRequestBlock>> Set(
        string directoryConnectorID,
        ConnectorRequestBlockSetParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
