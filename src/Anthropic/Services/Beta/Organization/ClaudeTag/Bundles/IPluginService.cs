using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.ClaudeTag;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Plugins;

namespace Anthropic.Services.Beta.Organization.ClaudeTag.Bundles;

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

    /// <summary>
    /// Get the identifiers of the Plugins a Bundle holds.
    /// </summary>
    /// <exception cref="AnthropicBetaApiKeyScopeMissingException"/>
    /// <exception cref="AnthropicBetaClaudeTagWritesNotEnabledException"/>
    /// <exception cref="AnthropicBetaComplianceConfigurationRestrictedException"/>
    /// <exception cref="AnthropicBetaOrganizationLevelScopedApiKeyRequiredException"/>
    Task<BetaClaudeTagBundlePlugins> Retrieve(
        PluginRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(PluginRetrieveParams, CancellationToken)"/>
    Task<BetaClaudeTagBundlePlugins> Retrieve(
        string bundleID,
        PluginRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Replace the Plugins a Bundle holds. `plugin_ids` replaces the whole list, null
    /// or an empty list clears it, and leaving it out changes nothing. Each Plugin the
    /// update adds must be available to the organization; one the Bundle already holds
    /// can always be kept. The later of two updates wins. Some Bundles are managed in
    /// claude.ai, and an update of one returns 400.
    /// </summary>
    /// <exception cref="AnthropicBetaBundleAttachmentNotSupportedException"/>
    /// <exception cref="AnthropicBetaBundleOnCallException"/>
    /// <exception cref="AnthropicBetaCmekNotRuledOutException"/>
    /// <exception cref="AnthropicBetaCmekOperationUnsupportedException"/>
    /// <exception cref="AnthropicBetaPluginLimitExceededException"/>
    /// <exception cref="AnthropicBetaPluginNotAvailableException"/>
    /// <exception cref="AnthropicBetaApiKeyScopeMissingException"/>
    /// <exception cref="AnthropicBetaClaudeTagWritesNotEnabledException"/>
    /// <exception cref="AnthropicBetaComplianceConfigurationRestrictedException"/>
    /// <exception cref="AnthropicBetaOrganizationLevelScopedApiKeyRequiredException"/>
    /// <exception cref="AnthropicBetaRemoteSessionsNotEnabledException"/>
    /// <exception cref="AnthropicBetaSlackChannelSetUpSettingsConflictException"/>
    Task<BetaClaudeTagBundlePlugins> Update(
        PluginUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(PluginUpdateParams, CancellationToken)"/>
    Task<BetaClaudeTagBundlePlugins> Update(
        string bundleID,
        PluginUpdateParams? parameters = null,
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

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/claude_tag/bundles/{bundle_id}/plugins</c>, but is otherwise the
    /// same as <see cref="IPluginService.Retrieve(PluginRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaClaudeTagBundlePlugins>> Retrieve(
        PluginRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(PluginRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<BetaClaudeTagBundlePlugins>> Retrieve(
        string bundleID,
        PluginRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/organizations/claude_tag/bundles/{bundle_id}/plugins</c>, but is otherwise the
    /// same as <see cref="IPluginService.Update(PluginUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaClaudeTagBundlePlugins>> Update(
        PluginUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(PluginUpdateParams, CancellationToken)"/>
    Task<HttpResponse<BetaClaudeTagBundlePlugins>> Update(
        string bundleID,
        PluginUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
