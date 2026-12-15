using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Plugins;

[JsonConverter(
    typeof(JsonModelConverter<PluginTargetOrganization, PluginTargetOrganizationFromRaw>)
)]
public sealed record class PluginTargetOrganization : JsonModel
{
    /// <summary>
    /// Every member of the organization.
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

    public PluginTargetOrganization()
    {
        this.Type = JsonSerializer.SerializeToElement("organization");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PluginTargetOrganization(PluginTargetOrganization pluginTargetOrganization)
        : base(pluginTargetOrganization) { }
#pragma warning restore CS8618

    public PluginTargetOrganization(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("organization");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PluginTargetOrganization(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PluginTargetOrganizationFromRaw.FromRawUnchecked"/>
    public static PluginTargetOrganization FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PluginTargetOrganizationFromRaw : IFromRawJson<PluginTargetOrganization>
{
    /// <inheritdoc/>
    public PluginTargetOrganization FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PluginTargetOrganization.FromRawUnchecked(rawData);
}
