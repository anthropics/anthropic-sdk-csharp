using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

/// <summary>
/// One tag key the organization defined in claude.ai.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaProjectTagKey, BetaProjectTagKeyFromRaw>))]
public sealed record class BetaProjectTagKey : JsonModel
{
    /// <summary>
    /// ID of the tag key (prefixed `tkey_`).
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// Whether a project can be given a value that is not on the key's list. If
    /// `true`, it can be given any valid value except the key's archived listed values.
    /// If `false`, it can be given only the key's active listed values.
    /// </summary>
    public required bool AllowAnyValue
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("allow_any_value");
        }
        init { this._rawData.Set("allow_any_value", value); }
    }

    /// <summary>
    /// Whether the tag key is also allowed on chats and sessions. Always `false`
    /// while the key is archived.
    /// </summary>
    public required bool AllowOnChatsAndSessions
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("allow_on_chats_and_sessions");
        }
        init { this._rawData.Set("allow_on_chats_and_sessions", value); }
    }

    /// <summary>
    /// RFC 3339 datetime at which the tag key was archived, or `null` while it is active.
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
    /// RFC 3339 datetime at which the tag key was created.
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
    /// The key's name, as it appears in a project's `tags`.
    /// </summary>
    public required string Key
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("key");
        }
        init { this._rawData.Set("key", value); }
    }

    /// <summary>
    /// Object type. Always `project_tag_key`.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.AllowAnyValue;
        _ = this.AllowOnChatsAndSessions;
        _ = this.ArchivedAt;
        _ = this.CreatedAt;
        _ = this.Key;
        if (
            !JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("project_tag_key"))
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaProjectTagKey()
    {
        this.Type = JsonSerializer.SerializeToElement("project_tag_key");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaProjectTagKey(BetaProjectTagKey betaProjectTagKey)
        : base(betaProjectTagKey) { }
#pragma warning restore CS8618

    public BetaProjectTagKey(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("project_tag_key");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaProjectTagKey(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaProjectTagKeyFromRaw.FromRawUnchecked"/>
    public static BetaProjectTagKey FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaProjectTagKeyFromRaw : IFromRawJson<BetaProjectTagKey>
{
    /// <inheritdoc/>
    public BetaProjectTagKey FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BetaProjectTagKey.FromRawUnchecked(rawData);
}
