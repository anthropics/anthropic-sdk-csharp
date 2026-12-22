using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.ClaudeTag;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

namespace Anthropic.Services.Beta.Organization.ClaudeTag.Bundles;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IDomainService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IDomainServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IDomainService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Allow or block requests in the sessions that can use a Bundle. In an
    /// Anthropic-hosted environment, this does not apply to Claude's fetch tool or to
    /// API requests and Git operations on GitHub. A Bundle attached closer to the
    /// channel can override a block. Allowing a named host covers only `GET`, `HEAD`,
    /// and `OPTIONS` by default and stops other methods that only the environment
    /// allowed. The request can be sent again after a timeout or a 5xx: it returns 409
    /// if the Bundle Domain was stored.
    /// </summary>
    /// <exception cref="AnthropicBetaBundleAttachmentNotSupportedException"/>
    /// <exception cref="AnthropicBetaBundleOnCallException"/>
    /// <exception cref="AnthropicBetaCmekNotRuledOutException"/>
    /// <exception cref="AnthropicBetaCmekOperationUnsupportedException"/>
    /// <exception cref="AnthropicBetaCredentialHostRestrictedException"/>
    /// <exception cref="AnthropicBetaDomainLimitExceededException"/>
    /// <exception cref="AnthropicBetaApiKeyScopeMissingException"/>
    /// <exception cref="AnthropicBetaClaudeTagWritesNotEnabledException"/>
    /// <exception cref="AnthropicBetaComplianceConfigurationRestrictedException"/>
    /// <exception cref="AnthropicBetaOrganizationLevelScopedApiKeyRequiredException"/>
    /// <exception cref="AnthropicBetaRemoteSessionsNotEnabledException"/>
    /// <exception cref="AnthropicBetaDomainAlreadyExistsException"/>
    Task<BetaClaudeTagBundleDomain> Create(
        DomainCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Create(DomainCreateParams, CancellationToken)"/>
    Task<BetaClaudeTagBundleDomain> Create(
        string bundleID,
        DomainCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get one Bundle Domain.
    /// </summary>
    /// <exception cref="AnthropicBetaApiKeyScopeMissingException"/>
    /// <exception cref="AnthropicBetaClaudeTagWritesNotEnabledException"/>
    /// <exception cref="AnthropicBetaComplianceConfigurationRestrictedException"/>
    /// <exception cref="AnthropicBetaOrganizationLevelScopedApiKeyRequiredException"/>
    Task<BetaClaudeTagBundleDomain> Retrieve(
        DomainRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(DomainRetrieveParams, CancellationToken)"/>
    Task<BetaClaudeTagBundleDomain> Retrieve(
        string domainID,
        DomainRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Change a Bundle Domain. It keeps its identifier. A field left out is unchanged,
    /// also inside `match`. A change of `action` must also send `ports`, `methods`, and
    /// `path_patterns`.
    /// </summary>
    /// <exception cref="AnthropicBetaBundleAttachmentNotSupportedException"/>
    /// <exception cref="AnthropicBetaBundleOnCallException"/>
    /// <exception cref="AnthropicBetaCmekNotRuledOutException"/>
    /// <exception cref="AnthropicBetaCmekOperationUnsupportedException"/>
    /// <exception cref="AnthropicBetaCredentialHostRestrictedException"/>
    /// <exception cref="AnthropicBetaDomainLimitExceededException"/>
    /// <exception cref="AnthropicBetaDomainReadOnlyException"/>
    /// <exception cref="AnthropicBetaApiKeyScopeMissingException"/>
    /// <exception cref="AnthropicBetaClaudeTagWritesNotEnabledException"/>
    /// <exception cref="AnthropicBetaComplianceConfigurationRestrictedException"/>
    /// <exception cref="AnthropicBetaOrganizationLevelScopedApiKeyRequiredException"/>
    /// <exception cref="AnthropicBetaRemoteSessionsNotEnabledException"/>
    /// <exception cref="AnthropicBetaDomainAlreadyExistsException"/>
    /// <exception cref="AnthropicBetaSlackChannelSetUpSettingsConflictException"/>
    Task<BetaClaudeTagBundleDomain> Update(
        DomainUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(DomainUpdateParams, CancellationToken)"/>
    Task<BetaClaudeTagBundleDomain> Update(
        string domainID,
        DomainUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List the hosts that a Bundle allows or blocks, newest first by `created_at`.
    /// </summary>
    /// <exception cref="AnthropicBetaApiKeyScopeMissingException"/>
    /// <exception cref="AnthropicBetaClaudeTagWritesNotEnabledException"/>
    /// <exception cref="AnthropicBetaComplianceConfigurationRestrictedException"/>
    /// <exception cref="AnthropicBetaOrganizationLevelScopedApiKeyRequiredException"/>
    Task<DomainListPage> List(
        DomainListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(DomainListParams, CancellationToken)"/>
    Task<DomainListPage> List(
        string bundleID,
        DomainListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete a Bundle Domain. Requests that it allowed or blocked are then decided by
    /// what else covers them.
    /// </summary>
    /// <exception cref="AnthropicBetaBundleAttachmentNotSupportedException"/>
    /// <exception cref="AnthropicBetaBundleOnCallException"/>
    /// <exception cref="AnthropicBetaDomainReadOnlyException"/>
    /// <exception cref="AnthropicBetaApiKeyScopeMissingException"/>
    /// <exception cref="AnthropicBetaClaudeTagWritesNotEnabledException"/>
    /// <exception cref="AnthropicBetaComplianceConfigurationRestrictedException"/>
    /// <exception cref="AnthropicBetaOrganizationLevelScopedApiKeyRequiredException"/>
    /// <exception cref="AnthropicBetaSlackChannelSetUpSettingsConflictException"/>
    Task<BetaClaudeTagDeletedBundleDomain> Delete(
        DomainDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(DomainDeleteParams, CancellationToken)"/>
    Task<BetaClaudeTagDeletedBundleDomain> Delete(
        string domainID,
        DomainDeleteParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IDomainService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IDomainServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IDomainServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/organizations/claude_tag/bundles/{bundle_id}/domains</c>, but is otherwise the
    /// same as <see cref="IDomainService.Create(DomainCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaClaudeTagBundleDomain>> Create(
        DomainCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Create(DomainCreateParams, CancellationToken)"/>
    Task<HttpResponse<BetaClaudeTagBundleDomain>> Create(
        string bundleID,
        DomainCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/claude_tag/bundles/{bundle_id}/domains/{domain_id}</c>, but is otherwise the
    /// same as <see cref="IDomainService.Retrieve(DomainRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaClaudeTagBundleDomain>> Retrieve(
        DomainRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(DomainRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<BetaClaudeTagBundleDomain>> Retrieve(
        string domainID,
        DomainRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/organizations/claude_tag/bundles/{bundle_id}/domains/{domain_id}</c>, but is otherwise the
    /// same as <see cref="IDomainService.Update(DomainUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaClaudeTagBundleDomain>> Update(
        DomainUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(DomainUpdateParams, CancellationToken)"/>
    Task<HttpResponse<BetaClaudeTagBundleDomain>> Update(
        string domainID,
        DomainUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/claude_tag/bundles/{bundle_id}/domains</c>, but is otherwise the
    /// same as <see cref="IDomainService.List(DomainListParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<DomainListPage>> List(
        DomainListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(DomainListParams, CancellationToken)"/>
    Task<HttpResponse<DomainListPage>> List(
        string bundleID,
        DomainListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /v1/organizations/claude_tag/bundles/{bundle_id}/domains/{domain_id}</c>, but is otherwise the
    /// same as <see cref="IDomainService.Delete(DomainDeleteParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaClaudeTagDeletedBundleDomain>> Delete(
        DomainDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(DomainDeleteParams, CancellationToken)"/>
    Task<HttpResponse<BetaClaudeTagDeletedBundleDomain>> Delete(
        string domainID,
        DomainDeleteParams parameters,
        CancellationToken cancellationToken = default
    );
}
