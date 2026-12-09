using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Services.Beta.Organization.Apps.ProjectTagKeys;

namespace Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys.Values;

/// <summary>
/// List the values on a tag key's list, ordered by their lower-case form.
///
/// <para>If the key's `allow_any_value` is `true`, the request returns a `400` with
/// error code `tag_key_not_list`, even if the key still has a list from before it
/// was switched to allow any value.</para>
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
public record class ValueListParams : ParamsBase
{
    public string? ProjectTagKeyID { get; init; }

    /// <summary>
    /// Whether to include archived values. Defaults to `false`.
    /// </summary>
    public bool? IncludeArchived
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<bool>("include_archived");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("include_archived");
                return;
            }

            this._rawQueryData.Set("include_archived", value);
        }
    }

    /// <summary>
    /// Number of items to return per page.
    ///
    /// <para>Defaults to `20`. Ranges from `1` to `100`.</para>
    /// </summary>
    public long? Limit
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<long>("limit");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("limit");
                return;
            }

            this._rawQueryData.Set("limit", value);
        }
    }

    /// <summary>
    /// Cursor from the previous response's `next_page`. Send it with the same `include_archived`
    /// and `prefix` as that request. Otherwise, the request returns `400`.
    /// </summary>
    public string? Page
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("page");
        }
        init { this._rawQueryData.Set("page", value); }
    }

    /// <summary>
    /// Only return values that begin with this text, ignoring letter case. Must
    /// be 1 to 256 characters.
    /// </summary>
    public string? Prefix
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("prefix");
        }
        init { this._rawQueryData.Set("prefix", value); }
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

    public ValueListParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ValueListParams(ValueListParams valueListParams)
        : base(valueListParams)
    {
        this.ProjectTagKeyID = valueListParams.ProjectTagKeyID;
    }
#pragma warning restore CS8618

    public ValueListParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ValueListParams(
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
    public static ValueListParams FromRawUnchecked(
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

    public virtual bool Equals(ValueListParams? other)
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
                    "/v1/organizations/apps/project_tag_keys/{0}/values",
                    ParamsBase.EncodePathSegment(this.ProjectTagKeyID, nameof(this.ProjectTagKeyID))
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route =>
        "/v1/organizations/apps/project_tag_keys/{project_tag_key_id}/values";

    internal override IReadOnlyList<string> QueryParams =>
        ["include_archived", "limit", "page", "prefix"];

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        ValueService.AddDefaultHeaders(request);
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
