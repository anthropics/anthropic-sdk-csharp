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
/// Set or remove a project's tags, merging the changes into the tags it has. Values
/// for keys you don't name are kept.
///
/// <para>Not every project can have tags. See [Which projects can have tags](/docs/en/manage-claude/project-tags#which-projects-can-have-tags).</para>
///
/// <para>A tag set with an upgraded project's classic ID stays on the classic project
/// and doesn't reach the upgraded project.</para>
///
/// <para>On the project that the request names, all of the changes apply, or none
/// do. A project can have values for at most 16 tag keys, archived keys included.
/// The limit applies to the result, so one request can remove a tag and add another.</para>
///
/// <para>**Accepted credentials:** an organization-level Admin API key with the `write:project_tags` scope.</para>
///
/// <para>Every request must include the beta header `anthropic-beta: ce-project-tags-2026-10-09`.
/// The SDKs and the `ant` CLI send it for you. A request without it, or from an
/// organization that doesn't have access to project tags, returns `404`. The Admin
/// API for project tags is in beta for eligible Claude Enterprise organizations.
/// See [Before you begin](/docs/en/manage-claude/project-tags#before-you-begin).</para>
///
/// <para>A write that returns `503` may have applied. Retrying it is safe.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class TagUpdateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? ClaudeProjectID { get; init; }

    /// <summary>
    /// Changes to merge into the project's tags, at most 64 tag keys. Each name
    /// must match a tag key's `key` exactly, including letter case. A string of 1
    /// to 256 characters sets or replaces the tag key's value, and `null` removes
    /// it. Tag keys that you don't name keep their values, and `{}` changes nothing.
    /// </summary>
    public required IReadOnlyDictionary<string, string?> Tags
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<FrozenDictionary<string, string?>>("tags");
        }
        init
        {
            this._rawBodyData.Set<FrozenDictionary<string, string?>>(
                "tags",
                FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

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

    public TagUpdateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TagUpdateParams(TagUpdateParams tagUpdateParams)
        : base(tagUpdateParams)
    {
        this.ClaudeProjectID = tagUpdateParams.ClaudeProjectID;

        this._rawBodyData = new(tagUpdateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public TagUpdateParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TagUpdateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string claudeProjectID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.ClaudeProjectID = claudeProjectID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static TagUpdateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string claudeProjectID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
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
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(TagUpdateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (
                this.ClaudeProjectID?.Equals(other.ClaudeProjectID) ?? other.ClaudeProjectID == null
            )
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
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

    internal override HttpContent? BodyContent()
    {
        return ParamsBase.JsonBodyContent(this.RawBodyData);
    }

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
