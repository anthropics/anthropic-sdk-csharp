using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.TelemetryDestinations;

/// <summary>
/// The API doesn't deliver anything to the telemetry destination.
///
/// <para>Spans produced while it is disabled aren't delivered later.</para>
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TelemetryDestinationStateDisabled,
        TelemetryDestinationStateDisabledFromRaw
    >)
)]
public sealed record class TelemetryDestinationStateDisabled : JsonModel
{
    /// <summary>
    /// Whether a caller or the API disabled the destination and, when the API did,
    /// why. Read-only.
    /// </summary>
    public required TelemetryDestinationDisabledReason Reason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TelemetryDestinationDisabledReason>("reason");
        }
        init { this._rawData.Set("reason", value); }
    }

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
        this.Reason.Validate();
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("disabled")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public TelemetryDestinationStateDisabled()
    {
        this.Type = JsonSerializer.SerializeToElement("disabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TelemetryDestinationStateDisabled(
        TelemetryDestinationStateDisabled telemetryDestinationStateDisabled
    )
        : base(telemetryDestinationStateDisabled) { }
#pragma warning restore CS8618

    public TelemetryDestinationStateDisabled(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("disabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TelemetryDestinationStateDisabled(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TelemetryDestinationStateDisabledFromRaw.FromRawUnchecked"/>
    public static TelemetryDestinationStateDisabled FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TelemetryDestinationStateDisabled(TelemetryDestinationDisabledReason reason)
        : this()
    {
        this.Reason = reason;
    }
}

class TelemetryDestinationStateDisabledFromRaw : IFromRawJson<TelemetryDestinationStateDisabled>
{
    /// <inheritdoc/>
    public TelemetryDestinationStateDisabled FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TelemetryDestinationStateDisabled.FromRawUnchecked(rawData);
}
