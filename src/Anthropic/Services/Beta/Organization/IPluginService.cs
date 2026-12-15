using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models;
using Anthropic.Models.Organization.Plugins;
using Anthropic.Services.Beta.Organization.Plugins;
using Plugins = Anthropic.Models.Beta.Organization.Plugins;

namespace Anthropic.Services.Beta.Organization;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IPluginService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IPluginServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IPluginService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    IVersionService Versions { get; }

    IInstallationSettingService InstallationSettings { get; }

    IShareService Shares { get; }

    /// <summary>
    /// Create an organization-owned Plugin and its first version by uploading the
    /// version's files.
    ///
    /// <para>The upload is `multipart/form-data`: the version's files (`files`, each
    /// part sent as `files[]`), with an optional `marketplace_id` and `release_notes`.
    /// The manifest's `name` becomes the Plugin's `name`, and `display_name`,
    /// `description` and `manifest_version` come from the manifest too.</para>
    ///
    /// <para>`name` may contain lowercase letters (from any alphabet), digits, and
    /// hyphens, up to 64 characters. Uppercase letters, spaces, underscores, and other
    /// punctuation are rejected.</para>
    ///
    /// <para>The `name` must be unique within the marketplace: a name already taken
    /// returns a 409 with `error_code` `plugin_name_taken` and, when a Plugin holds it,
    /// that Plugin's ID in `details.plugin_id`. A Plugin going into the organization's
    /// library marketplace is also refused with a 409 when one of its skills has the
    /// name of an organization skill that this API does not list: `error_code`
    /// `skill_name_taken`, with that name in `details.skill_name`; rename the skill, or
    /// remove the organization skill in claude.ai. A 503 with `error_code`
    /// `registration_pending` means the Plugin and its version were stored (their IDs
    /// are in `details`) but are not yet usable in claude.ai: do not retry the create
    /// (the retry would return `plugin_name_taken`); create a version on the stored
    /// Plugin instead, which completes it.</para>
    ///
    /// <para>For a worked example, see [Create a
    /// plugin](/docs/en/manage-claude/plugins-api#create-a-plugin) in the Plugins API
    /// guide.</para>
    ///
    /// <para>**Accepted credentials:** an Admin API key with the `write:plugins` scope.</para>
    ///
    /// <para>**Rate limit:** 60 requests per minute per organization, shared by all
    /// Plugins API requests that create, change, or delete something.</para>
    ///
    /// <para>The `anthropic-beta: ce-plugins-2026-09-01` header is accepted but not
    /// required. A request without it must send `anthropic-version`. The Plugins API is
    /// available to Claude Enterprise organizations only. It is not available to Claude
    /// Platform (Claude Console) organizations, or to organizations with HIPAA
    /// readiness enabled.</para>
    /// </summary>
    /// <exception cref="AnthropicCmekKeyDisabledException"/>
    /// <exception cref="AnthropicCmekKeyNetworkBlockedException"/>
    /// <exception cref="AnthropicUnsupportedCharsetException"/>
    /// <exception cref="AnthropicSandboxEgressRestrictedException"/>
    /// <exception cref="AnthropicPluginNameTakenException"/>
    /// <exception cref="AnthropicSkillNameTakenException"/>
    /// <exception cref="AnthropicRegistrationPendingException"/>
    Task<Plugins::BetaPlugin> Create(
        Plugins::PluginCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieve a Plugin by ID.
    ///
    /// <para>**Accepted credentials:** an Admin API key with the `read:plugins` or
    /// `read:org_audit` scope, or a Compliance Access Key with the
    /// `read:compliance_org_data` scope. That scope is accepted only while the
    /// Compliance API is enabled.</para>
    ///
    /// <para>**Rate limit:** 300 requests per minute for the organization the key was
    /// created in (the parent organization, if the key has no organization of its own),
    /// shared by all Plugins API `GET` and validation requests.</para>
    ///
    /// <para>The `anthropic-beta: ce-plugins-2026-09-01` header is accepted but not
    /// required. A request without it must send `anthropic-version`. The Plugins API is
    /// available to Claude Enterprise organizations only. It is not available to Claude
    /// Platform (Claude Console) organizations, or to organizations with HIPAA
    /// readiness enabled.</para>
    /// </summary>
    Task<Plugins::BetaPlugin> Retrieve(
        Plugins::PluginRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(Plugins::PluginRetrieveParams, CancellationToken)"/>
    Task<Plugins::BetaPlugin> Retrieve(
        string pluginID,
        Plugins::PluginRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Change which stored version of an organization-owned Plugin is served to
    /// members, for example to roll back to an earlier one. This pins the served
    /// version: later uploads through this API are stored but no longer change what is
    /// served, and pinning cannot currently be undone, here or in claude.ai.
    ///
    /// <para>A version from claude.ai might still change what is served: see [Versions
    /// and the served
    /// version](/docs/en/manage-claude/plugins-api#versions-and-the-served-version) in
    /// the Plugins API guide.</para>
    ///
    /// <para>Pass the version as `served_version_id`: an earlier one to roll back, a
    /// later one to start serving a version that was stored without being served, or
    /// the one already served to pin it without changing what is served. No new version
    /// is created.</para>
    ///
    /// <para>When the organization has content scanning enabled, a version whose
    /// `content_scan.status` is `processing` is refused with a 409 (`error_code`
    /// `scan_pending`; retry once the scan finishes). A version whose
    /// `content_scan.status` is `errored`, or whose `content_scan.assessment` is `fail`
    /// or `unknown`, is refused with a 400 (`error_code` `scan_failed`); a `warn` is
    /// accepted. If the scan outcome cannot be read at that moment, the request fails
    /// with a retryable 503 instead. When the Plugin is in the organization's library
    /// marketplace, a version other than the one served is also refused with a 409 when
    /// it would add a skill with the name of an organization skill that this API does
    /// not list: `error_code` `skill_name_taken`, with that name in
    /// `details.skill_name`. A member-owned Plugin cannot be updated here (403).</para>
    ///
    /// <para>This endpoint does not write installation settings; they are written at
    /// `/v1/organizations/plugins/{plugin_id}/installation_settings/{target}`.</para>
    ///
    /// <para>**Accepted credentials:** an Admin API key with the `write:plugins` scope.</para>
    ///
    /// <para>**Rate limit:** 60 requests per minute per organization, shared by all
    /// Plugins API requests that create, change, or delete something.</para>
    ///
    /// <para>The `anthropic-beta: ce-plugins-2026-09-01` header is accepted but not
    /// required. A request without it must send `anthropic-version`. The Plugins API is
    /// available to Claude Enterprise organizations only. It is not available to Claude
    /// Platform (Claude Console) organizations, or to organizations with HIPAA
    /// readiness enabled.</para>
    /// </summary>
    /// <exception cref="AnthropicCmekKeyDisabledException"/>
    /// <exception cref="AnthropicCmekKeyNetworkBlockedException"/>
    /// <exception cref="AnthropicScanFailedException"/>
    /// <exception cref="AnthropicSandboxEgressRestrictedException"/>
    /// <exception cref="AnthropicScanPendingException"/>
    /// <exception cref="AnthropicSkillNameTakenException"/>
    Task<Plugins::BetaPlugin> Update(
        Plugins::PluginUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(Plugins::PluginUpdateParams, CancellationToken)"/>
    Task<Plugins::BetaPlugin> Update(
        string pluginID,
        Plugins::PluginUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List the Plugins created under the organization, newest first: those in the
    /// organization's own plugin marketplaces and those in members' personal plugin
    /// marketplaces.
    ///
    /// <para>Plugins in members' personal marketplaces are listed with the same detail
    /// as the organization's own, and their files can be downloaded through the version
    /// archive endpoint. Those downloads can be recorded on the Compliance API activity
    /// feed; the version archive endpoint says when.</para>
    ///
    /// <para>**Accepted credentials:** an Admin API key with the `read:plugins` or
    /// `read:org_audit` scope, or a Compliance Access Key with the
    /// `read:compliance_org_data` scope. That scope is accepted only while the
    /// Compliance API is enabled.</para>
    ///
    /// <para>**Rate limit:** 300 requests per minute for the organization the key was
    /// created in (the parent organization, if the key has no organization of its own),
    /// shared by all Plugins API `GET` and validation requests.</para>
    ///
    /// <para>The `anthropic-beta: ce-plugins-2026-09-01` header is accepted but not
    /// required. A request without it must send `anthropic-version`. The Plugins API is
    /// available to Claude Enterprise organizations only. It is not available to Claude
    /// Platform (Claude Console) organizations, or to organizations with HIPAA
    /// readiness enabled.</para>
    /// </summary>
    Task<Plugins::PluginListPage> List(
        Plugins::PluginListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Permanently delete a Plugin and every version it holds, exactly as when an
    /// administrator deletes it in claude.ai. The Plugin may belong to the organization
    /// or to a member, including a member who has since left the organization. Do not
    /// delete a Plugin only because your pipeline did not create it: a member or an
    /// administrator might have added it in claude.ai.
    ///
    /// <para>An organization-owned Plugin's installation settings go with it; a
    /// member-owned Plugin's shares are withdrawn and its owner no longer has it.</para>
    ///
    /// <para>To take an organization-owned Plugin out of use reversibly, set its
    /// organization-wide installation setting to `not_available` instead (and remove or
    /// change any group settings, which override it for their members). Only a Plugin
    /// in a `manual` marketplace can be deleted here; one synchronized from a
    /// repository is removed by removing it from the repository (400).</para>
    ///
    /// <para>**Accepted credentials:** an Admin API key with the `write:plugins` scope.</para>
    ///
    /// <para>**Rate limit:** 60 requests per minute per organization, shared by all
    /// Plugins API requests that create, change, or delete something.</para>
    ///
    /// <para>The `anthropic-beta: ce-plugins-2026-09-01` header is accepted but not
    /// required. A request without it must send `anthropic-version`. The Plugins API is
    /// available to Claude Enterprise organizations only. It is not available to Claude
    /// Platform (Claude Console) organizations, or to organizations with HIPAA
    /// readiness enabled.</para>
    /// </summary>
    /// <exception cref="AnthropicCmekKeyDisabledException"/>
    /// <exception cref="AnthropicSandboxEgressRestrictedException"/>
    Task<Plugins::BetaDeletedPlugin> Delete(
        Plugins::PluginDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(Plugins::PluginDeleteParams, CancellationToken)"/>
    Task<Plugins::BetaDeletedPlugin> Delete(
        string pluginID,
        Plugins::PluginDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IPluginService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IPluginServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IPluginServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    IVersionServiceWithRawResponse Versions { get; }

    IInstallationSettingServiceWithRawResponse InstallationSettings { get; }

    IShareServiceWithRawResponse Shares { get; }

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/organizations/plugins</c>, but is otherwise the
    /// same as <see cref="IPluginService.Create(Plugins::PluginCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Plugins::BetaPlugin>> Create(
        Plugins::PluginCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/plugins/{plugin_id}</c>, but is otherwise the
    /// same as <see cref="IPluginService.Retrieve(Plugins::PluginRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Plugins::BetaPlugin>> Retrieve(
        Plugins::PluginRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(Plugins::PluginRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<Plugins::BetaPlugin>> Retrieve(
        string pluginID,
        Plugins::PluginRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/organizations/plugins/{plugin_id}</c>, but is otherwise the
    /// same as <see cref="IPluginService.Update(Plugins::PluginUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Plugins::BetaPlugin>> Update(
        Plugins::PluginUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(Plugins::PluginUpdateParams, CancellationToken)"/>
    Task<HttpResponse<Plugins::BetaPlugin>> Update(
        string pluginID,
        Plugins::PluginUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/plugins</c>, but is otherwise the
    /// same as <see cref="IPluginService.List(Plugins::PluginListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Plugins::PluginListPage>> List(
        Plugins::PluginListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /v1/organizations/plugins/{plugin_id}</c>, but is otherwise the
    /// same as <see cref="IPluginService.Delete(Plugins::PluginDeleteParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Plugins::BetaDeletedPlugin>> Delete(
        Plugins::PluginDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(Plugins::PluginDeleteParams, CancellationToken)"/>
    Task<HttpResponse<Plugins::BetaDeletedPlugin>> Delete(
        string pluginID,
        Plugins::PluginDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
