using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Organization.PluginMarketplaces;

[JsonConverter(
    typeof(JsonModelConverter<
        PluginMarketplaceValidationPluginWarnings,
        PluginMarketplaceValidationPluginWarningsFromRaw
    >)
)]
public sealed record class PluginMarketplaceValidationPluginWarnings : JsonModel
{
    /// <summary>
    /// The plugin's name, as its entry in marketplace.json declares it.
    /// </summary>
    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// The plugin's warnings.
    /// </summary>
    public required IReadOnlyList<PluginMarketplaceValidationPluginWarning> Warnings
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<PluginMarketplaceValidationPluginWarning>
            >("warnings");
        }
        init
        {
            this._rawData.Set<ImmutableArray<PluginMarketplaceValidationPluginWarning>>(
                "warnings",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Name;
        foreach (var item in this.Warnings)
        {
            item.Validate();
        }
    }

    public PluginMarketplaceValidationPluginWarnings() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PluginMarketplaceValidationPluginWarnings(
        PluginMarketplaceValidationPluginWarnings pluginMarketplaceValidationPluginWarnings
    )
        : base(pluginMarketplaceValidationPluginWarnings) { }
#pragma warning restore CS8618

    public PluginMarketplaceValidationPluginWarnings(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PluginMarketplaceValidationPluginWarnings(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PluginMarketplaceValidationPluginWarningsFromRaw.FromRawUnchecked"/>
    public static PluginMarketplaceValidationPluginWarnings FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PluginMarketplaceValidationPluginWarningsFromRaw
    : IFromRawJson<PluginMarketplaceValidationPluginWarnings>
{
    /// <inheritdoc/>
    public PluginMarketplaceValidationPluginWarnings FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PluginMarketplaceValidationPluginWarnings.FromRawUnchecked(rawData);
}
