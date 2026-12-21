using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.ClaudeTag;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

namespace Anthropic.Services.Beta.Organization.ClaudeTag.Bundles;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface ICredentialService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    ICredentialServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ICredentialService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Add a credential to a Bundle. Sessions that use the Bundle can then reach the
    /// credential's hosts and paths with any HTTP method. Claude Tag adds the
    /// credential to those requests. In an Anthropic-hosted environment, this does not
    /// apply to Claude's fetch tool or to API requests and Git operations on GitHub.
    /// The secret is not tried against the service, and no response returns it. The
    /// request can be sent again after a timeout or a 5xx: it returns 409 if the
    /// credential was stored.
    /// </summary>
    /// <exception cref="AnthropicBetaBundleAttachmentNotSupportedException"/>
    /// <exception cref="AnthropicBetaBundleOnCallException"/>
    /// <exception cref="AnthropicBetaCmekNotRuledOutException"/>
    /// <exception cref="AnthropicBetaCmekOperationUnsupportedException"/>
    /// <exception cref="AnthropicBetaCredentialAuthRequiredException"/>
    /// <exception cref="AnthropicBetaCredentialHostNotAllowedException"/>
    /// <exception cref="AnthropicBetaCredentialHostRestrictedException"/>
    /// <exception cref="AnthropicBetaCredentialLimitExceededException"/>
    /// <exception cref="AnthropicBetaApiKeyScopeMissingException"/>
    /// <exception cref="AnthropicBetaClaudeTagWritesNotEnabledException"/>
    /// <exception cref="AnthropicBetaComplianceConfigurationRestrictedException"/>
    /// <exception cref="AnthropicBetaOrganizationLevelScopedApiKeyRequiredException"/>
    /// <exception cref="AnthropicBetaRemoteSessionsNotEnabledException"/>
    /// <exception cref="AnthropicBetaCredentialAlreadyExistsException"/>
    /// <exception cref="AnthropicBetaCredentialHostInUseException"/>
    Task<BetaClaudeTagBundleCredential> Create(
        CredentialCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Create(CredentialCreateParams, CancellationToken)"/>
    Task<BetaClaudeTagBundleCredential> Create(
        string bundleID,
        CredentialCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get one credential of a Bundle. No secret is returned.
    /// </summary>
    /// <exception cref="AnthropicBetaApiKeyScopeMissingException"/>
    /// <exception cref="AnthropicBetaClaudeTagWritesNotEnabledException"/>
    /// <exception cref="AnthropicBetaComplianceConfigurationRestrictedException"/>
    /// <exception cref="AnthropicBetaOrganizationLevelScopedApiKeyRequiredException"/>
    Task<BetaClaudeTagBundleCredential> Retrieve(
        CredentialRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(CredentialRetrieveParams, CancellationToken)"/>
    Task<BetaClaudeTagBundleCredential> Retrieve(
        string credentialID,
        CredentialRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Change a credential of a Bundle. It keeps its identifier. If any field is
    /// refused, no field is stored. A field left out is unchanged. You must include the
    /// secret if the update lets the credential match requests that it did not match
    /// before or changes a setting in `auth`. A credential whose `read_only` is true is
    /// changed in claude.ai.
    /// </summary>
    /// <exception cref="AnthropicBetaBundleAttachmentNotSupportedException"/>
    /// <exception cref="AnthropicBetaBundleOnCallException"/>
    /// <exception cref="AnthropicBetaCmekNotRuledOutException"/>
    /// <exception cref="AnthropicBetaCmekOperationUnsupportedException"/>
    /// <exception cref="AnthropicBetaCredentialAuthRequiredException"/>
    /// <exception cref="AnthropicBetaCredentialHostNotAllowedException"/>
    /// <exception cref="AnthropicBetaCredentialHostRestrictedException"/>
    /// <exception cref="AnthropicBetaCredentialLimitExceededException"/>
    /// <exception cref="AnthropicBetaCredentialReadOnlyException"/>
    /// <exception cref="AnthropicBetaApiKeyScopeMissingException"/>
    /// <exception cref="AnthropicBetaClaudeTagWritesNotEnabledException"/>
    /// <exception cref="AnthropicBetaComplianceConfigurationRestrictedException"/>
    /// <exception cref="AnthropicBetaOrganizationLevelScopedApiKeyRequiredException"/>
    /// <exception cref="AnthropicBetaRemoteSessionsNotEnabledException"/>
    /// <exception cref="AnthropicBetaCredentialAlreadyExistsException"/>
    /// <exception cref="AnthropicBetaCredentialHostInUseException"/>
    /// <exception cref="AnthropicBetaSlackChannelSetUpSettingsConflictException"/>
    Task<BetaClaudeTagBundleCredential> Update(
        CredentialUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(CredentialUpdateParams, CancellationToken)"/>
    Task<BetaClaudeTagBundleCredential> Update(
        string credentialID,
        CredentialUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List the credentials a Bundle holds, newest first by `created_at`. No secret is
    /// returned.
    /// </summary>
    /// <exception cref="AnthropicBetaApiKeyScopeMissingException"/>
    /// <exception cref="AnthropicBetaClaudeTagWritesNotEnabledException"/>
    /// <exception cref="AnthropicBetaComplianceConfigurationRestrictedException"/>
    /// <exception cref="AnthropicBetaOrganizationLevelScopedApiKeyRequiredException"/>
    Task<CredentialListPage> List(
        CredentialListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(CredentialListParams, CancellationToken)"/>
    Task<CredentialListPage> List(
        string bundleID,
        CredentialListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete a credential and the access to hosts that it gave. Claude Tag stops
    /// sending it within about a minute. This does not revoke the secret at the
    /// service. You cannot undo a deletion.
    /// </summary>
    /// <exception cref="AnthropicBetaBundleAttachmentNotSupportedException"/>
    /// <exception cref="AnthropicBetaBundleOnCallException"/>
    /// <exception cref="AnthropicBetaCredentialReadOnlyException"/>
    /// <exception cref="AnthropicBetaApiKeyScopeMissingException"/>
    /// <exception cref="AnthropicBetaClaudeTagCredentialsNotEnabledException"/>
    /// <exception cref="AnthropicBetaClaudeTagWritesNotEnabledException"/>
    /// <exception cref="AnthropicBetaComplianceConfigurationRestrictedException"/>
    /// <exception cref="AnthropicBetaOrganizationLevelScopedApiKeyRequiredException"/>
    /// <exception cref="AnthropicBetaSlackChannelSetUpSettingsConflictException"/>
    Task<BetaClaudeTagDeletedBundleCredential> Delete(
        CredentialDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(CredentialDeleteParams, CancellationToken)"/>
    Task<BetaClaudeTagDeletedBundleCredential> Delete(
        string credentialID,
        CredentialDeleteParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="ICredentialService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface ICredentialServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ICredentialServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/organizations/claude_tag/bundles/{bundle_id}/credentials</c>, but is otherwise the
    /// same as <see cref="ICredentialService.Create(CredentialCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaClaudeTagBundleCredential>> Create(
        CredentialCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Create(CredentialCreateParams, CancellationToken)"/>
    Task<HttpResponse<BetaClaudeTagBundleCredential>> Create(
        string bundleID,
        CredentialCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/claude_tag/bundles/{bundle_id}/credentials/{credential_id}</c>, but is otherwise the
    /// same as <see cref="ICredentialService.Retrieve(CredentialRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaClaudeTagBundleCredential>> Retrieve(
        CredentialRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(CredentialRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<BetaClaudeTagBundleCredential>> Retrieve(
        string credentialID,
        CredentialRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/organizations/claude_tag/bundles/{bundle_id}/credentials/{credential_id}</c>, but is otherwise the
    /// same as <see cref="ICredentialService.Update(CredentialUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaClaudeTagBundleCredential>> Update(
        CredentialUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(CredentialUpdateParams, CancellationToken)"/>
    Task<HttpResponse<BetaClaudeTagBundleCredential>> Update(
        string credentialID,
        CredentialUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/claude_tag/bundles/{bundle_id}/credentials</c>, but is otherwise the
    /// same as <see cref="ICredentialService.List(CredentialListParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CredentialListPage>> List(
        CredentialListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(CredentialListParams, CancellationToken)"/>
    Task<HttpResponse<CredentialListPage>> List(
        string bundleID,
        CredentialListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /v1/organizations/claude_tag/bundles/{bundle_id}/credentials/{credential_id}</c>, but is otherwise the
    /// same as <see cref="ICredentialService.Delete(CredentialDeleteParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaClaudeTagDeletedBundleCredential>> Delete(
        CredentialDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(CredentialDeleteParams, CancellationToken)"/>
    Task<HttpResponse<BetaClaudeTagDeletedBundleCredential>> Delete(
        string credentialID,
        CredentialDeleteParams parameters,
        CancellationToken cancellationToken = default
    );
}
