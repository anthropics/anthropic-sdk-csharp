using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Services.Beta.Organization.Apps;

namespace Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

/// <summary>
/// Retrieve a tag key, archived or not.
///
/// <para>**Accepted credentials:** an organization-level Admin API key with the `read:project_tags` scope.</para>
///
/// <para>Every request must include the beta header `anthropic-beta: ce-project-tags-2026-10-09`.
/// The SDKs and the `ant` CLI send it for you. A request without it, or from an
/// organization that doesn't have access to project tags, returns `404`. The Admin
/// API for project tags is in beta for eligible Claude Enterprise organizations.
/// See [Before you begin](/docs/en/manage-claude/project-tags#before-you-begin).</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class ProjectTagKeyRetrieveParams : ParamsBase
{
    public string? ProjectTagKeyID { get; init; }

    /// <summary>
    /// This endpoint is in beta: requests must send `ce-project-tags-2026-10-09`
    /// in this header.
    /// </summary>
    public IReadOnlyList<ApiEnum<string, AnthropicBeta>>? Betas
    {
        get
        {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableStruct<
                ImmutableArray<ApiEnum<string, AnthropicBeta>>
            >("anthropic-beta");
        }
        init
        {
            if (value == null)
            {
                this._rawHeaderData.Remove("anthropic-beta");
                return;
            }

            this._rawHeaderData.Set<ImmutableArray<ApiEnum<string, AnthropicBeta>>?>(
                "anthropic-beta",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public ProjectTagKeyRetrieveParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ProjectTagKeyRetrieveParams(ProjectTagKeyRetrieveParams projectTagKeyRetrieveParams)
        : base(projectTagKeyRetrieveParams)
    {
        this.ProjectTagKeyID = projectTagKeyRetrieveParams.ProjectTagKeyID;
    }
#pragma warning restore CS8618

    public ProjectTagKeyRetrieveParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ProjectTagKeyRetrieveParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        string projectTagKeyID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.ProjectTagKeyID = projectTagKeyID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static ProjectTagKeyRetrieveParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        string projectTagKeyID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            projectTagKeyID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["ProjectTagKeyID"] = JsonSerializer.SerializeToElement(this.ProjectTagKeyID),
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(ProjectTagKeyRetrieveParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (
                this.ProjectTagKeyID?.Equals(other.ProjectTagKeyID) ?? other.ProjectTagKeyID == null
            )
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/v1/organizations/apps/project_tag_keys/{0}",
                    ParamsBase.EncodePathSegment(this.ProjectTagKeyID, nameof(this.ProjectTagKeyID))
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route =>
        "/v1/organizations/apps/project_tag_keys/{project_tag_key_id}";

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        ProjectTagKeyService.AddDefaultHeaders(request);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}
