using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.TelemetryDestinations;

/// <summary>
/// Stop deliveries to the telemetry destination.
///
/// <para>Spans produced while it is disabled aren't delivered later. A destination
/// that is already disabled keeps its `reason`.</para>
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TelemetryDestinationStateDisabledParams,
        TelemetryDestinationStateDisabledParamsFromRaw
    >)
)]
public sealed record class TelemetryDestinationStateDisabledParams : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("disabled")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public TelemetryDestinationStateDisabledParams()
    {
        this.Type = JsonSerializer.SerializeToElement("disabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TelemetryDestinationStateDisabledParams(
        TelemetryDestinationStateDisabledParams telemetryDestinationStateDisabledParams
    )
        : base(telemetryDestinationStateDisabledParams) { }
#pragma warning restore CS8618

    public TelemetryDestinationStateDisabledParams(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("disabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TelemetryDestinationStateDisabledParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TelemetryDestinationStateDisabledParamsFromRaw.FromRawUnchecked"/>
    public static TelemetryDestinationStateDisabledParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TelemetryDestinationStateDisabledParamsFromRaw
    : IFromRawJson<TelemetryDestinationStateDisabledParams>
{
    /// <inheritdoc/>
    public TelemetryDestinationStateDisabledParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TelemetryDestinationStateDisabledParams.FromRawUnchecked(rawData);
}
