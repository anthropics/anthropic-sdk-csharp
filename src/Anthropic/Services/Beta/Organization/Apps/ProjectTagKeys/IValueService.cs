using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models;
using Anthropic.Models.Beta.Organization;
using Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;
using Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys.Values;

namespace Anthropic.Services.Beta.Organization.Apps.ProjectTagKeys;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IValueService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IValueServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IValueService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Add a value to a tag key's list. A value that's already on the list is returned
    /// unchanged. If it's archived, it stays archived, so check `archived_at` in the
    /// response.
    ///
    /// <para>If the key's `allow_any_value` is `true`, the request returns a `400` with
    /// error code `tag_key_not_list`. If the key is archived, it returns a `400` with
    /// error code `tag_key_archived`.</para>
    ///
    /// <para>**Accepted credentials:** an organization-level Admin API key with the
    /// `write:project_tags` scope.</para>
    ///
    /// <para>Every request must include the beta header `anthropic-beta:
    /// ce-project-tags-2026-10-09`. The SDKs and the `ant` CLI send it for you. A
    /// request without it, or from an organization that doesn't have access to project
    /// tags, returns `404`. The Admin API for project tags is in beta for eligible
    /// Claude Enterprise organizations. See [Before you
    /// begin](/docs/en/manage-claude/project-tags#before-you-begin).</para>
    ///
    /// <para>A write that returns `503` may have applied. Retrying it is safe.</para>
    /// </summary>
    /// <exception cref="AnthropicBetaInvalidTagValueException"/>
    /// <exception cref="AnthropicBetaTagKeyArchivedException"/>
    /// <exception cref="AnthropicBetaTagKeyNotListException"/>
    /// <exception cref="AnthropicBetaTooManyListedTagValuesException"/>
    /// <exception cref="AnthropicSandboxEgressRestrictedException"/>
    Task<BetaProjectTagValue> Create(
        ValueCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Create(ValueCreateParams, CancellationToken)"/>
    Task<BetaProjectTagValue> Create(
        string projectTagKeyID,
        ValueCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List the values on a tag key's list, ordered by their lower-case form.
    ///
    /// <para>If the key's `allow_any_value` is `true`, the request returns a `400` with
    /// error code `tag_key_not_list`, even if the key still has a list from before it
    /// was switched to allow any value.</para>
    ///
    /// <para>**Accepted credentials:** an organization-level Admin API key with the
    /// `read:project_tags` scope.</para>
    ///
    /// <para>Every request must include the beta header `anthropic-beta:
    /// ce-project-tags-2026-10-09`. The SDKs and the `ant` CLI send it for you. A
    /// request without it, or from an organization that doesn't have access to project
    /// tags, returns `404`. The Admin API for project tags is in beta for eligible
    /// Claude Enterprise organizations. See [Before you
    /// begin](/docs/en/manage-claude/project-tags#before-you-begin).</para>
    /// </summary>
    /// <exception cref="AnthropicBetaTagKeyNotListException"/>
    /// <exception cref="AnthropicSandboxEgressRestrictedException"/>
    Task<ValueListPage> List(
        ValueListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(ValueListParams, CancellationToken)"/>
    Task<ValueListPage> List(
        string projectTagKeyID,
        ValueListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IValueService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IValueServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IValueServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/organizations/apps/project_tag_keys/{project_tag_key_id}/values</c>, but is otherwise the
    /// same as <see cref="IValueService.Create(ValueCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaProjectTagValue>> Create(
        ValueCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Create(ValueCreateParams, CancellationToken)"/>
    Task<HttpResponse<BetaProjectTagValue>> Create(
        string projectTagKeyID,
        ValueCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/apps/project_tag_keys/{project_tag_key_id}/values</c>, but is otherwise the
    /// same as <see cref="IValueService.List(ValueListParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<ValueListPage>> List(
        ValueListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(ValueListParams, CancellationToken)"/>
    Task<HttpResponse<ValueListPage>> List(
        string projectTagKeyID,
        ValueListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
