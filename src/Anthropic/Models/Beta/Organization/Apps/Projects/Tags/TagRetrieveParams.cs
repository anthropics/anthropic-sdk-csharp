using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Services.Beta.Organization.Apps.Projects;

namespace Anthropic.Models.Beta.Organization.Apps.Projects.Tags;

/// <summary>
/// Retrieve a project's tags.
///
/// <para>Not every project can have tags. See [Which projects can have tags](/docs/en/manage-claude/project-tags#which-projects-can-have-tags).</para>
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
public record class TagRetrieveParams : ParamsBase
{
    public string? ClaudeProjectID { get; init; }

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

    public TagRetrieveParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TagRetrieveParams(TagRetrieveParams tagRetrieveParams)
        : base(tagRetrieveParams)
    {
        this.ClaudeProjectID = tagRetrieveParams.ClaudeProjectID;
    }
#pragma warning restore CS8618

    public TagRetrieveParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TagRetrieveParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        string claudeProjectID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.ClaudeProjectID = claudeProjectID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static TagRetrieveParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        string claudeProjectID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            claudeProjectID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["ClaudeProjectID"] = JsonSerializer.SerializeToElement(this.ClaudeProjectID),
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

    public virtual bool Equals(TagRetrieveParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (
                this.ClaudeProjectID?.Equals(other.ClaudeProjectID) ?? other.ClaudeProjectID == null
            )
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/v1/organizations/apps/projects/{0}/tags",
                    ParamsBase.EncodePathSegment(this.ClaudeProjectID, nameof(this.ClaudeProjectID))
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route => "/v1/organizations/apps/projects/{claude_project_id}/tags";

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        TagService.AddDefaultHeaders(request);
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
