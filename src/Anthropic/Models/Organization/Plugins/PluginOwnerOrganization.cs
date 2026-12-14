using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Plugins;

[JsonConverter(typeof(JsonModelConverter<PluginOwnerOrganization, PluginOwnerOrganizationFromRaw>))]
public sealed record class PluginOwnerOrganization : JsonModel
{
    /// <summary>
    /// The Plugin lives in a plugin marketplace the organization owns.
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("organization")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public PluginOwnerOrganization()
    {
        this.Type = JsonSerializer.SerializeToElement("organization");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PluginOwnerOrganization(PluginOwnerOrganization pluginOwnerOrganization)
        : base(pluginOwnerOrganization) { }
#pragma warning restore CS8618

    public PluginOwnerOrganization(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("organization");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PluginOwnerOrganization(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PluginOwnerOrganizationFromRaw.FromRawUnchecked"/>
    public static PluginOwnerOrganization FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PluginOwnerOrganizationFromRaw : IFromRawJson<PluginOwnerOrganization>
{
    /// <inheritdoc/>
    public PluginOwnerOrganization FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PluginOwnerOrganization.FromRawUnchecked(rawData);
}
