using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Plugins;

[JsonConverter(typeof(JsonModelConverter<PluginTargetRbacGroup, PluginTargetRbacGroupFromRaw>))]
public sealed record class PluginTargetRbacGroup : JsonModel
{
    /// <summary>
    /// The RBAC Group's ID.
    /// </summary>
    public required string RbacGroupID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("rbac_group_id");
        }
        init { this._rawData.Set("rbac_group_id", value); }
    }

    /// <summary>
    /// An RBAC Group.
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
        _ = this.RbacGroupID;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("rbac_group")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public PluginTargetRbacGroup()
    {
        this.Type = JsonSerializer.SerializeToElement("rbac_group");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PluginTargetRbacGroup(PluginTargetRbacGroup pluginTargetRbacGroup)
        : base(pluginTargetRbacGroup) { }
#pragma warning restore CS8618

    public PluginTargetRbacGroup(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("rbac_group");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PluginTargetRbacGroup(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PluginTargetRbacGroupFromRaw.FromRawUnchecked"/>
    public static PluginTargetRbacGroup FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public PluginTargetRbacGroup(string rbacGroupID)
        : this()
    {
        this.RbacGroupID = rbacGroupID;
    }
}

class PluginTargetRbacGroupFromRaw : IFromRawJson<PluginTargetRbacGroup>
{
    /// <inheritdoc/>
    public PluginTargetRbacGroup FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PluginTargetRbacGroup.FromRawUnchecked(rawData);
}
