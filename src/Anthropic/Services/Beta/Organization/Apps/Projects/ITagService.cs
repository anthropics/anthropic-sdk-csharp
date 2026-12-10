using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models;
using Anthropic.Models.Beta.Organization;
using Anthropic.Models.Beta.Organization.Apps.Projects.Tags;
using Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

namespace Anthropic.Services.Beta.Organization.Apps.Projects;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface ITagService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    ITagServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ITagService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Retrieve a project's tags.
    ///
    /// <para>Not every project can have tags. See [Which projects can have
    /// tags](/docs/en/manage-claude/project-tags#which-projects-can-have-tags).</para>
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
    Task<BetaProjectTags> Retrieve(
        TagRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(TagRetrieveParams, CancellationToken)"/>
    Task<BetaProjectTags> Retrieve(
        string claudeProjectID,
        TagRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Set or remove a project's tags, merging the changes into the tags it has. Values
    /// for keys you don't name are kept.
    ///
    /// <para>Not every project can have tags. See [Which projects can have
    /// tags](/docs/en/manage-claude/project-tags#which-projects-can-have-tags).</para>
    ///
    /// <para>A tag set with an upgraded project's classic ID stays on the classic
    /// project and doesn't reach the upgraded project.</para>
    ///
    /// <para>On the project that the request names, all of the changes apply, or none
    /// do. A project can have values for at most 16 tag keys, archived keys included.
    /// The limit applies to the result, so one request can remove a tag and add
    /// another.</para>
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
    /// <exception cref="AnthropicBetaTagValueArchivedException"/>
    /// <exception cref="AnthropicBetaTagValueNotOnListException"/>
    /// <exception cref="AnthropicBetaTooManyUnlistedTagValuesException"/>
    /// <exception cref="AnthropicBetaUnknownTagKeyException"/>
    /// <exception cref="AnthropicSandboxEgressRestrictedException"/>
    Task<BetaProjectTags> Update(
        TagUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(TagUpdateParams, CancellationToken)"/>
    Task<BetaProjectTags> Update(
        string claudeProjectID,
        TagUpdateParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="ITagService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface ITagServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ITagServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/apps/projects/{claude_project_id}/tags</c>, but is otherwise the
    /// same as <see cref="ITagService.Retrieve(TagRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaProjectTags>> Retrieve(
        TagRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(TagRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<BetaProjectTags>> Retrieve(
        string claudeProjectID,
        TagRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v1/organizations/apps/projects/{claude_project_id}/tags</c>, but is otherwise the
    /// same as <see cref="ITagService.Update(TagUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaProjectTags>> Update(
        TagUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(TagUpdateParams, CancellationToken)"/>
    Task<HttpResponse<BetaProjectTags>> Update(
        string claudeProjectID,
        TagUpdateParams parameters,
        CancellationToken cancellationToken = default
    );
}
