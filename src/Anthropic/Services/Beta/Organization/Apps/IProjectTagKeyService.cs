using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models;
using Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;
using Anthropic.Services.Beta.Organization.Apps.ProjectTagKeys;

namespace Anthropic.Services.Beta.Organization.Apps;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IProjectTagKeyService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IProjectTagKeyServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IProjectTagKeyService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    IValueService Values { get; }

    /// <summary>
    /// Retrieve a tag key, archived or not.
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
    /// <exception cref="AnthropicSandboxEgressRestrictedException"/>
    Task<BetaProjectTagKey> Retrieve(
        ProjectTagKeyRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(ProjectTagKeyRetrieveParams, CancellationToken)"/>
    Task<BetaProjectTagKey> Retrieve(
        string projectTagKeyID,
        ProjectTagKeyRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List the organization's tag keys, newest first.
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
    /// <exception cref="AnthropicSandboxEgressRestrictedException"/>
    Task<ProjectTagKeyListPage> List(
        ProjectTagKeyListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IProjectTagKeyService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IProjectTagKeyServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IProjectTagKeyServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    IValueServiceWithRawResponse Values { get; }

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/apps/project_tag_keys/{project_tag_key_id}</c>, but is otherwise the
    /// same as <see cref="IProjectTagKeyService.Retrieve(ProjectTagKeyRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaProjectTagKey>> Retrieve(
        ProjectTagKeyRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(ProjectTagKeyRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<BetaProjectTagKey>> Retrieve(
        string projectTagKeyID,
        ProjectTagKeyRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/apps/project_tag_keys</c>, but is otherwise the
    /// same as <see cref="IProjectTagKeyService.List(ProjectTagKeyListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<ProjectTagKeyListPage>> List(
        ProjectTagKeyListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
