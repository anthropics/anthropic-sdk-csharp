using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.IPAllowlist;

namespace Anthropic.Services.Beta.Organization;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IIPAllowlistService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IIPAllowlistServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IIPAllowlistService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Retrieve the organization's IP allowlist and whether it is enforced.
    ///
    /// <para>**Accepted credentials:** in a Claude Enterprise organization, an
    /// organization-level Admin API key with the `read:ip_allowlist`,
    /// `write:ip_allowlist` or `read:org_audit` scope. In a Claude Console
    /// organization, an Admin API key, an OAuth access token with the `org:admin`
    /// scope, or a personal key or service account key that isn't scoped to a workspace
    /// and whose linked account has the admin role.</para>
    ///
    /// <para>While the list is enforced and holds a range, a request from an address
    /// outside it returns `403`.</para>
    ///
    /// <para>Every request must include the beta header `anthropic-beta:
    /// admin-ip-allowlist-2026-10-22`. A request without it, or from an organization
    /// not enabled for this beta, returns `404`. The IP Allowlist API is in beta and is
    /// available to Claude Enterprise and Claude Console organizations. It is not
    /// available to organizations managed through a cloud provider.</para>
    /// </summary>
    /// <exception cref="AnthropicOrganizationTypeNotSupportedException"/>
    /// <exception cref="AnthropicBetaIPNotInAllowedRangeException"/>
    /// <exception cref="AnthropicSandboxEgressRestrictedException"/>
    Task<BetaIPAllowlist> Retrieve(
        IPAllowlistRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Replace the organization's IP allowlist with a new list, in one atomic write.
    /// Ranges the request leaves out are removed. This does not turn enforcement on or
    /// off.
    ///
    /// <para>Send the `ip_ranges_version` from the read the change is based on. If the
    /// list has changed since then and the request would change it, the request returns
    /// `409` with the error code `ip_allowlist_version_mismatch`: read the list again,
    /// reapply your change to it, and send the new version.</para>
    ///
    /// <para>While the list is enforced, it cannot be empty and must include the
    /// address the request comes from. Only that address is checked, so a replace can
    /// shut out your other systems. A change normally applies within about 15 minutes
    /// and can take longer. Until then, a removed range can still be accepted and an
    /// added one refused, so wait before you move traffic to a new range.</para>
    ///
    /// <para>A request cannot grow the list past 1,000 ranges, and a new range can be
    /// no broader than `/8` in IPv4 or `/32` in IPv6. One request can add and remove up
    /// to 450 ranges in total, so make a larger change over several requests.</para>
    ///
    /// <para>An SDK can retry a request by itself, so an error can follow an attempt
    /// that applied. Wait a few seconds and read the list before you retry.</para>
    ///
    /// <para>**Accepted credentials:** in a Claude Enterprise organization, an
    /// organization-level Admin API key with the `write:ip_allowlist` scope. In a
    /// Claude Console organization, an Admin API key, an OAuth access token with the
    /// `org:admin` scope, or a personal key or service account key that isn't scoped to
    /// a workspace and whose linked account has the admin role.</para>
    ///
    /// <para>While the list is enforced and holds a range, a request from an address
    /// outside it returns `403`.</para>
    ///
    /// <para>Every request must include the beta header `anthropic-beta:
    /// admin-ip-allowlist-2026-10-22`. A request without it, or from an organization
    /// not enabled for this beta, returns `404`. The IP Allowlist API is in beta and is
    /// available to Claude Enterprise and Claude Console organizations. It is not
    /// available to organizations managed through a cloud provider.</para>
    /// </summary>
    /// <exception cref="AnthropicBetaIPAllowlistCannotRemoveLastRangeException"/>
    /// <exception cref="AnthropicBetaIPAllowlistDuplicateRangeException"/>
    /// <exception cref="AnthropicBetaIPAllowlistRangeTooBroadException"/>
    /// <exception cref="AnthropicBetaIPAllowlistTooManyChangesException"/>
    /// <exception cref="AnthropicBetaIPAllowlistTooManyRangesException"/>
    /// <exception cref="AnthropicBetaIPAllowlistWouldLockOutException"/>
    /// <exception cref="AnthropicOrganizationTypeNotSupportedException"/>
    /// <exception cref="AnthropicBetaIPAllowlistChangesDisabledException"/>
    /// <exception cref="AnthropicBetaIPNotInAllowedRangeException"/>
    /// <exception cref="AnthropicSandboxEgressRestrictedException"/>
    /// <exception cref="AnthropicBetaIPAllowlistBusyException"/>
    /// <exception cref="AnthropicBetaIPAllowlistVersionMismatchException"/>
    Task<BetaIPAllowlist> Update(
        IPAllowlistUpdateParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IIPAllowlistService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IIPAllowlistServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IIPAllowlistServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/ip_allowlist</c>, but is otherwise the
    /// same as <see cref="IIPAllowlistService.Retrieve(IPAllowlistRetrieveParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaIPAllowlist>> Retrieve(
        IPAllowlistRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/organizations/ip_allowlist</c>, but is otherwise the
    /// same as <see cref="IIPAllowlistService.Update(IPAllowlistUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaIPAllowlist>> Update(
        IPAllowlistUpdateParams parameters,
        CancellationToken cancellationToken = default
    );
}
