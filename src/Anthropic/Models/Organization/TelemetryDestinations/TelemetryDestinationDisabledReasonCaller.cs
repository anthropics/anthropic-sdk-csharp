using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.TelemetryDestinations;

/// <summary>
/// A caller disabled the destination with an update that set `state` to `disabled`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TelemetryDestinationDisabledReasonCaller,
        TelemetryDestinationDisabledReasonCallerFromRaw
    >)
)]
public sealed record class TelemetryDestinationDisabledReasonCaller : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("caller")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public TelemetryDestinationDisabledReasonCaller()
    {
        this.Type = JsonSerializer.SerializeToElement("caller");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TelemetryDestinationDisabledReasonCaller(
        TelemetryDestinationDisabledReasonCaller telemetryDestinationDisabledReasonCaller
    )
        : base(telemetryDestinationDisabledReasonCaller) { }
#pragma warning restore CS8618

    public TelemetryDestinationDisabledReasonCaller(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("caller");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TelemetryDestinationDisabledReasonCaller(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TelemetryDestinationDisabledReasonCallerFromRaw.FromRawUnchecked"/>
    public static TelemetryDestinationDisabledReasonCaller FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TelemetryDestinationDisabledReasonCallerFromRaw
    : IFromRawJson<TelemetryDestinationDisabledReasonCaller>
{
    /// <inheritdoc/>
    public TelemetryDestinationDisabledReasonCaller FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TelemetryDestinationDisabledReasonCaller.FromRawUnchecked(rawData);
}
