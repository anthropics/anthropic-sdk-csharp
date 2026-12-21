using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.ClaudeTag;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles;
using Bundles = Anthropic.Services.Beta.Organization.ClaudeTag.Bundles;

namespace Anthropic.Services.Beta.Organization.ClaudeTag;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IBundleService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IBundleServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBundleService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    Bundles::IPluginService Plugins { get; }

    Bundles::IRepositoryService Repositories { get; }

    Bundles::ICredentialService Credentials { get; }

    Bundles::IDomainService Domains { get; }

    Bundles::ITargetService Targets { get; }

    /// <summary>
    /// Create a Bundle. The new Bundle grants nothing and is not attached to anything.
    /// Two Bundles can have the same `display_name`, so sending the request again
    /// creates a second Bundle. After a timeout or a 5xx error, wait briefly, then list
    /// the Bundles before you send the request again. The request returns 400 if the
    /// organization already has 400 or more Bundles.
    /// </summary>
    /// <exception cref="AnthropicBetaBundleLimitExceededException"/>
    /// <exception cref="AnthropicBetaCmekNotRuledOutException"/>
    /// <exception cref="AnthropicBetaCmekOperationUnsupportedException"/>
    /// <exception cref="AnthropicBetaApiKeyScopeMissingException"/>
    /// <exception cref="AnthropicBetaClaudeTagWritesNotEnabledException"/>
    /// <exception cref="AnthropicBetaComplianceConfigurationRestrictedException"/>
    /// <exception cref="AnthropicBetaOrganizationLevelScopedApiKeyRequiredException"/>
    /// <exception cref="AnthropicBetaRemoteSessionsNotEnabledException"/>
    Task<BetaClaudeTagBundle> Create(
        BundleCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get one Bundle. What the Bundle grants is not returned. Get Bundle Plugins, Get
    /// Bundle Repositories, List Bundle Credentials, and List Bundle Domains return its
    /// Plugins, repositories, credentials (without any secret), and domains.
    /// </summary>
    /// <exception cref="AnthropicBetaApiKeyScopeMissingException"/>
    /// <exception cref="AnthropicBetaClaudeTagWritesNotEnabledException"/>
    /// <exception cref="AnthropicBetaComplianceConfigurationRestrictedException"/>
    /// <exception cref="AnthropicBetaOrganizationLevelScopedApiKeyRequiredException"/>
    Task<BetaClaudeTagBundle> Retrieve(
        BundleRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(BundleRetrieveParams, CancellationToken)"/>
    Task<BetaClaudeTagBundle> Retrieve(
        string bundleID,
        BundleRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Change a Bundle's name, description, or instructions. The update is partial: a
    /// field left out is unchanged. To clear `description` or `instructions`, send null
    /// or an empty string. The later of two updates wins. Sessions that start after the
    /// change use the new instructions; sessions already running keep the ones they
    /// started with. Some Bundles are managed in claude.ai, and an update of one
    /// returns 400.
    /// </summary>
    /// <exception cref="AnthropicBetaBundleAttachmentNotSupportedException"/>
    /// <exception cref="AnthropicBetaBundleOnCallException"/>
    /// <exception cref="AnthropicBetaCmekNotRuledOutException"/>
    /// <exception cref="AnthropicBetaCmekOperationUnsupportedException"/>
    /// <exception cref="AnthropicBetaApiKeyScopeMissingException"/>
    /// <exception cref="AnthropicBetaClaudeTagWritesNotEnabledException"/>
    /// <exception cref="AnthropicBetaComplianceConfigurationRestrictedException"/>
    /// <exception cref="AnthropicBetaOrganizationLevelScopedApiKeyRequiredException"/>
    /// <exception cref="AnthropicBetaRemoteSessionsNotEnabledException"/>
    /// <exception cref="AnthropicBetaSlackChannelSetUpSettingsConflictException"/>
    Task<BetaClaudeTagBundle> Update(
        BundleUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(BundleUpdateParams, CancellationToken)"/>
    Task<BetaClaudeTagBundle> Update(
        string bundleID,
        BundleUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List the organization's Bundles, newest first by `created_at`. A Bundle that
    /// Claude Tag manages for itself is not listed.
    /// </summary>
    /// <exception cref="AnthropicBetaApiKeyScopeMissingException"/>
    /// <exception cref="AnthropicBetaClaudeTagWritesNotEnabledException"/>
    /// <exception cref="AnthropicBetaComplianceConfigurationRestrictedException"/>
    /// <exception cref="AnthropicBetaOrganizationLevelScopedApiKeyRequiredException"/>
    Task<BundleListPage> List(
        BundleListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IBundleService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IBundleServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBundleServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    Bundles::IPluginServiceWithRawResponse Plugins { get; }

    Bundles::IRepositoryServiceWithRawResponse Repositories { get; }

    Bundles::ICredentialServiceWithRawResponse Credentials { get; }

    Bundles::IDomainServiceWithRawResponse Domains { get; }

    Bundles::ITargetServiceWithRawResponse Targets { get; }

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/organizations/claude_tag/bundles</c>, but is otherwise the
    /// same as <see cref="IBundleService.Create(BundleCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaClaudeTagBundle>> Create(
        BundleCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/claude_tag/bundles/{bundle_id}</c>, but is otherwise the
    /// same as <see cref="IBundleService.Retrieve(BundleRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaClaudeTagBundle>> Retrieve(
        BundleRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(BundleRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<BetaClaudeTagBundle>> Retrieve(
        string bundleID,
        BundleRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/organizations/claude_tag/bundles/{bundle_id}</c>, but is otherwise the
    /// same as <see cref="IBundleService.Update(BundleUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaClaudeTagBundle>> Update(
        BundleUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(BundleUpdateParams, CancellationToken)"/>
    Task<HttpResponse<BetaClaudeTagBundle>> Update(
        string bundleID,
        BundleUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/claude_tag/bundles</c>, but is otherwise the
    /// same as <see cref="IBundleService.List(BundleListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BundleListPage>> List(
        BundleListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
