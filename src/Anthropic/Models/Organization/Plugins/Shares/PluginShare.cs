using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Plugins.Shares;

/// <summary>
/// One share the owner of a member-owned Plugin has given. Shares are read-only in
/// this API and have no ID of their own. The Plugin's `owner` is the member who
/// gave the share.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<PluginShare, PluginShareFromRaw>))]
public sealed record class PluginShare : JsonModel
{
    /// <summary>
    /// When the share was given; a share whose role is later changed in claude.ai
    /// is re-granted and carries the time of that change.
    /// </summary>
    public required DateTimeOffset GrantedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("granted_at");
        }
        init { this._rawData.Set("granted_at", value); }
    }

    /// <summary>
    /// The Plugin's ID.
    /// </summary>
    public required string PluginID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("plugin_id");
        }
        init { this._rawData.Set("plugin_id", value); }
    }

    /// <summary>
    /// Who the Plugin is shared with: `organization` (every member), `rbac_group`
    /// (one RBAC Group), or `organization_member` (one member).
    /// </summary>
    public required PluginShareTarget Target
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<PluginShareTarget>("target");
        }
        init { this._rawData.Set("target", value); }
    }

    /// <summary>
    /// Always `plugin_share`.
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
        _ = this.GrantedAt;
        _ = this.PluginID;
        this.Target.Validate();
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("plugin_share")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public PluginShare()
    {
        this.Type = JsonSerializer.SerializeToElement("plugin_share");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PluginShare(PluginShare pluginShare)
        : base(pluginShare) { }
#pragma warning restore CS8618

    public PluginShare(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("plugin_share");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PluginShare(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PluginShareFromRaw.FromRawUnchecked"/>
    public static PluginShare FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PluginShareFromRaw : IFromRawJson<PluginShare>
{
    /// <inheritdoc/>
    public PluginShare FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        PluginShare.FromRawUnchecked(rawData);
}
