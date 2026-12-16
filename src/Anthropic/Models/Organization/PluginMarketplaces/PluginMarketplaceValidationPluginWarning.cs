using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Organization.PluginMarketplaces;

[JsonConverter(
    typeof(JsonModelConverter<
        PluginMarketplaceValidationPluginWarning,
        PluginMarketplaceValidationPluginWarningFromRaw
    >)
)]
public sealed record class PluginMarketplaceValidationPluginWarning : JsonModel
{
    /// <summary>
    /// A stable identifier for the kind of warning. `message` says what to do, if
    /// anything. More codes may be added.
    /// </summary>
    public required string ErrorCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("error_code");
        }
        init { this._rawData.Set("error_code", value); }
    }

    /// <summary>
    /// What the warning is about, such as what would be left out and why.
    /// </summary>
    public required string Message
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("message");
        }
        init { this._rawData.Set("message", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ErrorCode;
        _ = this.Message;
    }

    public PluginMarketplaceValidationPluginWarning() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PluginMarketplaceValidationPluginWarning(
        PluginMarketplaceValidationPluginWarning pluginMarketplaceValidationPluginWarning
    )
        : base(pluginMarketplaceValidationPluginWarning) { }
#pragma warning restore CS8618

    public PluginMarketplaceValidationPluginWarning(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PluginMarketplaceValidationPluginWarning(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PluginMarketplaceValidationPluginWarningFromRaw.FromRawUnchecked"/>
    public static PluginMarketplaceValidationPluginWarning FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PluginMarketplaceValidationPluginWarningFromRaw
    : IFromRawJson<PluginMarketplaceValidationPluginWarning>
{
    /// <inheritdoc/>
    public PluginMarketplaceValidationPluginWarning FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PluginMarketplaceValidationPluginWarning.FromRawUnchecked(rawData);
}
