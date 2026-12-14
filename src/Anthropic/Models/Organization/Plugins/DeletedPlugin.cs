using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Plugins;

[JsonConverter(typeof(JsonModelConverter<DeletedPlugin, DeletedPluginFromRaw>))]
public sealed record class DeletedPlugin : JsonModel
{
    /// <summary>
    /// The deleted Plugin's ID.
    /// </summary>
    [Obsolete("Use `plugin_id` instead; `id` always has the same value.")]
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
    /// The deleted Plugin's ID.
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
    /// Always `plugin_deleted`.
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
        _ = this.PluginID;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("plugin_deleted")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    [Obsolete("Required properties are deprecated: id")]
    public DeletedPlugin()
    {
        this.Type = JsonSerializer.SerializeToElement("plugin_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    [Obsolete("Required properties are deprecated: id")]
    public DeletedPlugin(DeletedPlugin deletedPlugin)
        : base(deletedPlugin) { }
#pragma warning restore CS8618

    [Obsolete("Required properties are deprecated: id")]
    public DeletedPlugin(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("plugin_deleted");
    }

#pragma warning disable CS8618
    [Obsolete("Required properties are deprecated: id")]
    [SetsRequiredMembers]
    DeletedPlugin(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DeletedPluginFromRaw.FromRawUnchecked"/>
    public static DeletedPlugin FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DeletedPluginFromRaw : IFromRawJson<DeletedPlugin>
{
    /// <inheritdoc/>
    public DeletedPlugin FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        DeletedPlugin.FromRawUnchecked(rawData);
}
