using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.ClaudeTag;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Repositories;

namespace Anthropic.Services.Beta.Organization.ClaudeTag.Bundles;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IRepositoryService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IRepositoryServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IRepositoryService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Get the GitHub repositories a Bundle grants Claude write access or read-only
    /// access to, by their current names. Access to a personal account's repositories
    /// and access that Claude's GitHub App cannot use now are not returned.
    /// </summary>
    /// <exception cref="AnthropicBetaApiKeyScopeMissingException"/>
    /// <exception cref="AnthropicBetaClaudeTagWritesNotEnabledException"/>
    /// <exception cref="AnthropicBetaComplianceConfigurationRestrictedException"/>
    /// <exception cref="AnthropicBetaOrganizationLevelScopedApiKeyRequiredException"/>
    Task<BetaClaudeTagBundleRepositories> Retrieve(
        RepositoryRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(RepositoryRetrieveParams, CancellationToken)"/>
    Task<BetaClaudeTagBundleRepositories> Retrieve(
        string bundleID,
        RepositoryRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Replace the GitHub repositories a Bundle grants Claude write access or read-only
    /// access to. A list left out is unchanged, and null or an empty list clears it. To
    /// move a repository from one list to the other, send both lists. An entry the list
    /// does not hold must be available to the organization. Access that a read does not
    /// return is left as it is, except that adding `owner/*` removes access to a
    /// repository that Claude's GitHub App no longer reaches in that GitHub
    /// organization. The later of two updates wins. Some Bundles are managed in
    /// claude.ai, and an update of one returns 400.
    /// </summary>
    /// <exception cref="AnthropicBetaBundleAttachmentNotSupportedException"/>
    /// <exception cref="AnthropicBetaBundleOnCallException"/>
    /// <exception cref="AnthropicBetaCmekNotRuledOutException"/>
    /// <exception cref="AnthropicBetaCmekOperationUnsupportedException"/>
    /// <exception cref="AnthropicBetaRepositoryLimitExceededException"/>
    /// <exception cref="AnthropicBetaRepositoryNotAvailableException"/>
    /// <exception cref="AnthropicBetaRepositoryReadOnlyException"/>
    /// <exception cref="AnthropicBetaRepositoryRenamedException"/>
    /// <exception cref="AnthropicBetaRepositoryWritableException"/>
    /// <exception cref="AnthropicBetaApiKeyScopeMissingException"/>
    /// <exception cref="AnthropicBetaClaudeTagWritesNotEnabledException"/>
    /// <exception cref="AnthropicBetaComplianceConfigurationRestrictedException"/>
    /// <exception cref="AnthropicBetaOrganizationLevelScopedApiKeyRequiredException"/>
    /// <exception cref="AnthropicBetaRemoteSessionsNotEnabledException"/>
    /// <exception cref="AnthropicBetaSlackChannelSetUpSettingsConflictException"/>
    Task<BetaClaudeTagBundleRepositories> Update(
        RepositoryUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(RepositoryUpdateParams, CancellationToken)"/>
    Task<BetaClaudeTagBundleRepositories> Update(
        string bundleID,
        RepositoryUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IRepositoryService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IRepositoryServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IRepositoryServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/claude_tag/bundles/{bundle_id}/repositories</c>, but is otherwise the
    /// same as <see cref="IRepositoryService.Retrieve(RepositoryRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaClaudeTagBundleRepositories>> Retrieve(
        RepositoryRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(RepositoryRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<BetaClaudeTagBundleRepositories>> Retrieve(
        string bundleID,
        RepositoryRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/organizations/claude_tag/bundles/{bundle_id}/repositories</c>, but is otherwise the
    /// same as <see cref="IRepositoryService.Update(RepositoryUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaClaudeTagBundleRepositories>> Update(
        RepositoryUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(RepositoryUpdateParams, CancellationToken)"/>
    Task<HttpResponse<BetaClaudeTagBundleRepositories>> Update(
        string bundleID,
        RepositoryUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
