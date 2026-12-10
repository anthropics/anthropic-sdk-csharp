using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys.Values;

/// <summary>
/// One of a tag key's listed values.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaProjectTagValue, BetaProjectTagValueFromRaw>))]
public sealed record class BetaProjectTagValue : JsonModel
{
    /// <summary>
    /// RFC 3339 datetime at which the value was archived, or `null` while it is active.
    /// </summary>
    public required DateTimeOffset? ArchivedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("archived_at");
        }
        init { this._rawData.Set("archived_at", value); }
    }

    /// <summary>
    /// RFC 3339 datetime at which the tag key first had this value, whether it was
    /// added to the list or set on a project.
    /// </summary>
    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// ID of the tag key the value belongs to (prefixed `tkey_`).
    /// </summary>
    public required string ProjectTagKeyID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("project_tag_key_id");
        }
        init { this._rawData.Set("project_tag_key_id", value); }
    }

    /// <summary>
    /// Object type. Always `project_tag_value`.
    /// </summary>
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The value's text. Unique within its tag key and matched exactly, including
    /// letter case.
    /// </summary>
    public required string Value
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("value");
        }
        init { this._rawData.Set("value", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ArchivedAt;
        _ = this.CreatedAt;
        _ = this.ProjectTagKeyID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("project_tag_value")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Value;
    }

    public BetaProjectTagValue()
    {
        this.Type = JsonSerializer.SerializeToElement("project_tag_value");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaProjectTagValue(BetaProjectTagValue betaProjectTagValue)
        : base(betaProjectTagValue) { }
#pragma warning restore CS8618

    public BetaProjectTagValue(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("project_tag_value");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaProjectTagValue(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaProjectTagValueFromRaw.FromRawUnchecked"/>
    public static BetaProjectTagValue FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaProjectTagValueFromRaw : IFromRawJson<BetaProjectTagValue>
{
    /// <inheritdoc/>
    public BetaProjectTagValue FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BetaProjectTagValue.FromRawUnchecked(rawData);
}
