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
/// Add a value to a tag key's list. A value that's already on the list is returned
/// unchanged. If it's archived, it stays archived, so check `archived_at` in the response.
///
/// <para>If the key's `allow_any_value` is `true`, the request returns a `400` with
/// error code `tag_key_not_list`. If the key is archived, it returns a `400` with
/// error code `tag_key_archived`.</para>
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
public record class ValueCreateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? ProjectTagKeyID { get; init; }

    /// <summary>
    /// The value to add, 1 to 256 characters. A value that's already on the list,
    /// compared exactly and case-sensitively, is returned unchanged. If it's archived,
    /// it stays archived, so check `archived_at` in the response.
    /// </summary>
    public required string Value
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("value");
        }
        init { this._rawBodyData.Set("value", value); }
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

    public ValueCreateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ValueCreateParams(ValueCreateParams valueCreateParams)
        : base(valueCreateParams)
    {
        this.ProjectTagKeyID = valueCreateParams.ProjectTagKeyID;

        this._rawBodyData = new(valueCreateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public ValueCreateParams(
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
    ValueCreateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string projectTagKeyID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.ProjectTagKeyID = projectTagKeyID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static ValueCreateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string projectTagKeyID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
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
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(ValueCreateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (
                this.ProjectTagKeyID?.Equals(other.ProjectTagKeyID) ?? other.ProjectTagKeyID == null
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

    internal override HttpContent? BodyContent()
    {
        return ParamsBase.JsonBodyContent(this.RawBodyData);
    }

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
