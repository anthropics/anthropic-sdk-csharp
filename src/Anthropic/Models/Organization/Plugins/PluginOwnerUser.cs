using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Plugins;

[JsonConverter(typeof(JsonModelConverter<PluginOwnerUser, PluginOwnerUserFromRaw>))]
public sealed record class PluginOwnerUser : JsonModel
{
    /// <summary>
    /// The Plugin lives in one member's personal plugin marketplace.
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
    /// The member's User ID.
    /// </summary>
    public required string UserID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("user_id");
        }
        init { this._rawData.Set("user_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("user")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.UserID;
    }

    public PluginOwnerUser()
    {
        this.Type = JsonSerializer.SerializeToElement("user");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PluginOwnerUser(PluginOwnerUser pluginOwnerUser)
        : base(pluginOwnerUser) { }
#pragma warning restore CS8618

    public PluginOwnerUser(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("user");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PluginOwnerUser(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PluginOwnerUserFromRaw.FromRawUnchecked"/>
    public static PluginOwnerUser FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public PluginOwnerUser(string userID)
        : this()
    {
        this.UserID = userID;
    }
}

class PluginOwnerUserFromRaw : IFromRawJson<PluginOwnerUser>
{
    /// <inheritdoc/>
    public PluginOwnerUser FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        PluginOwnerUser.FromRawUnchecked(rawData);
}
