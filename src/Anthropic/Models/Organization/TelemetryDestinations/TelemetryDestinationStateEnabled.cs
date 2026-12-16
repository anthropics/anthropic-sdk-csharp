using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.TelemetryDestinations;

/// <summary>
/// The telemetry destination receives the spans of the workspaces that it covers.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TelemetryDestinationStateEnabled,
        TelemetryDestinationStateEnabledFromRaw
    >)
)]
public sealed record class TelemetryDestinationStateEnabled : JsonModel
{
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("enabled")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public TelemetryDestinationStateEnabled()
    {
        this.Type = JsonSerializer.SerializeToElement("enabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TelemetryDestinationStateEnabled(
        TelemetryDestinationStateEnabled telemetryDestinationStateEnabled
    )
        : base(telemetryDestinationStateEnabled) { }
#pragma warning restore CS8618

    public TelemetryDestinationStateEnabled(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("enabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TelemetryDestinationStateEnabled(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TelemetryDestinationStateEnabledFromRaw.FromRawUnchecked"/>
    public static TelemetryDestinationStateEnabled FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TelemetryDestinationStateEnabledFromRaw : IFromRawJson<TelemetryDestinationStateEnabled>
{
    /// <inheritdoc/>
    public TelemetryDestinationStateEnabled FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TelemetryDestinationStateEnabled.FromRawUnchecked(rawData);
}
