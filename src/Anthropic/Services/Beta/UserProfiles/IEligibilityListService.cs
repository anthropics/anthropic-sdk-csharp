using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization;
using Anthropic.Models.Beta.UserProfiles.EligibilityLists;

namespace Anthropic.Services.Beta.UserProfiles;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IEligibilityListService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IEligibilityListServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IEligibilityListService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Read one version of an eligibility list. Only platforms that Anthropic has
    /// approved for this can call it.
    /// </summary>
    /// <exception cref="AnthropicBetaEligibilityListNotFoundException"/>
    /// <exception cref="AnthropicBetaAuthorizationCheckUnavailableException"/>
    Task<BetaEligibilityList> Retrieve(
        EligibilityListRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(EligibilityListRetrieveParams, CancellationToken)"/>
    Task<BetaEligibilityList> Retrieve(
        string eligibilityListID,
        EligibilityListRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List the versions of the eligibility list that `policy` names, newest first. To
    /// learn whether the newest version has changed from the one you hold, send
    /// `limit=1` and compare the `id`. Only platforms that Anthropic has approved for
    /// this can call it.
    /// </summary>
    /// <exception cref="AnthropicBetaAuthorizationCheckUnavailableException"/>
    Task<EligibilityListListPage> List(
        EligibilityListListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Download the file of one version of an eligibility list. Compare the copy's
    /// length and SHA-256 with the version's `file.size_bytes` and `file.sha256`, and
    /// download again if either differs. Only platforms that Anthropic has approved for
    /// this can call it.
    ///
    /// <para>It's the caller's responsibility to dispose the returned response.</para>
    /// </summary>
    /// <exception cref="AnthropicBetaEligibilityListFileRetiredException"/>
    /// <exception cref="AnthropicBetaEligibilityListNotFoundException"/>
    /// <exception cref="AnthropicBetaAuthorizationCheckUnavailableException"/>
    Task<HttpResponse> Download(
        EligibilityListDownloadParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Download(EligibilityListDownloadParams, CancellationToken)"/>
    Task<HttpResponse> Download(
        string eligibilityListID,
        EligibilityListDownloadParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IEligibilityListService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IEligibilityListServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IEligibilityListServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/user_profiles/eligibility_lists/{eligibility_list_id}</c>, but is otherwise the
    /// same as <see cref="IEligibilityListService.Retrieve(EligibilityListRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaEligibilityList>> Retrieve(
        EligibilityListRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(EligibilityListRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<BetaEligibilityList>> Retrieve(
        string eligibilityListID,
        EligibilityListRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/user_profiles/eligibility_lists</c>, but is otherwise the
    /// same as <see cref="IEligibilityListService.List(EligibilityListListParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<EligibilityListListPage>> List(
        EligibilityListListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/user_profiles/eligibility_lists/{eligibility_list_id}/content</c>, but is otherwise the
    /// same as <see cref="IEligibilityListService.Download(EligibilityListDownloadParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> Download(
        EligibilityListDownloadParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Download(EligibilityListDownloadParams, CancellationToken)"/>
    Task<HttpResponse> Download(
        string eligibilityListID,
        EligibilityListDownloadParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
