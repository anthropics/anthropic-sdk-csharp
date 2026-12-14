using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models;
using Anthropic.Models.Beta.Organization.ApiKeys;
using Anthropic.Models.Organization;
using ApiKeys = Anthropic.Models.Organization.ApiKeys;

namespace Anthropic.Services.Beta.Organization;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IApiKeyService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IApiKeyServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IApiKeyService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Get API Key
    /// </summary>
    Task<BetaApiKey> Retrieve(
        ApiKeyRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(ApiKeyRetrieveParams, CancellationToken)"/>
    Task<BetaApiKey> Retrieve(
        string apiKeyID,
        ApiKeyRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update API Key
    /// </summary>
    /// <exception cref="ApiKeys::AnthropicOrgApiKeyLimitExceededException"/>
    /// <exception cref="ApiKeys::AnthropicWorkspaceApiKeyLimitExceededException"/>
    /// <exception cref="AnthropicApiKeyRequesterUnconfirmedException"/>
    /// <exception cref="AnthropicSandboxEgressRestrictedException"/>
    Task<BetaApiKey> Update(
        ApiKeyUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(ApiKeyUpdateParams, CancellationToken)"/>
    Task<BetaApiKey> Update(
        string apiKeyID,
        ApiKeyUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List API Keys
    /// </summary>
    Task<ApiKeyListPage> List(
        ApiKeyListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Only an Admin API key can be deleted. Archive any other API key instead.
    ///
    /// <para>Requires an API key that acts as a user or service account.</para>
    /// </summary>
    /// <exception cref="AnthropicSandboxEgressRestrictedException"/>
    Task<BetaDeletedApiKey> Delete(
        ApiKeyDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(ApiKeyDeleteParams, CancellationToken)"/>
    Task<BetaDeletedApiKey> Delete(
        string apiKeyID,
        ApiKeyDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IApiKeyService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IApiKeyServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IApiKeyServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/api_keys/{api_key_id}</c>, but is otherwise the
    /// same as <see cref="IApiKeyService.Retrieve(ApiKeyRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaApiKey>> Retrieve(
        ApiKeyRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(ApiKeyRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<BetaApiKey>> Retrieve(
        string apiKeyID,
        ApiKeyRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/organizations/api_keys/{api_key_id}</c>, but is otherwise the
    /// same as <see cref="IApiKeyService.Update(ApiKeyUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaApiKey>> Update(
        ApiKeyUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(ApiKeyUpdateParams, CancellationToken)"/>
    Task<HttpResponse<BetaApiKey>> Update(
        string apiKeyID,
        ApiKeyUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/api_keys</c>, but is otherwise the
    /// same as <see cref="IApiKeyService.List(ApiKeyListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<ApiKeyListPage>> List(
        ApiKeyListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /v1/organizations/api_keys/{api_key_id}</c>, but is otherwise the
    /// same as <see cref="IApiKeyService.Delete(ApiKeyDeleteParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaDeletedApiKey>> Delete(
        ApiKeyDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(ApiKeyDeleteParams, CancellationToken)"/>
    Task<HttpResponse<BetaDeletedApiKey>> Delete(
        string apiKeyID,
        ApiKeyDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
