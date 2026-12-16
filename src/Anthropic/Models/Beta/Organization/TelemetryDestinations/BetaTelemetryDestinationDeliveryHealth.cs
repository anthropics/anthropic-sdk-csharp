using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Organization.TelemetryDestinations;

/// <summary>
/// The most recent delivery results that the API records for a telemetry destination.
///
/// <para>Changes to the destination's configuration or state don't reset these fields.
/// Changes to these fields don't change `updated_at`. The values can lag behind the
/// latest deliveries.</para>
///
/// <para>See the [OpenTelemetry export guide](https://platform.claude.com/docs/en/manage-claude/opentelemetry/api#delivery-and-health)
/// to learn how the API delivers spans and when it disables a destination.</para>
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaTelemetryDestinationDeliveryHealth,
        BetaTelemetryDestinationDeliveryHealthFromRaw
    >)
)]
public sealed record class BetaTelemetryDestinationDeliveryHealth : JsonModel
{
    /// <summary>
    /// The most recent results of the deliveries of spans to this destination.
    /// </summary>
    public required BetaTelemetryDestinationSignalDeliveryHealth Traces
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaTelemetryDestinationSignalDeliveryHealth>(
                "traces"
            );
        }
        init { this._rawData.Set("traces", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Traces.Validate();
    }

    public BetaTelemetryDestinationDeliveryHealth() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaTelemetryDestinationDeliveryHealth(
        BetaTelemetryDestinationDeliveryHealth betaTelemetryDestinationDeliveryHealth
    )
        : base(betaTelemetryDestinationDeliveryHealth) { }
#pragma warning restore CS8618

    public BetaTelemetryDestinationDeliveryHealth(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaTelemetryDestinationDeliveryHealth(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaTelemetryDestinationDeliveryHealthFromRaw.FromRawUnchecked"/>
    public static BetaTelemetryDestinationDeliveryHealth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaTelemetryDestinationDeliveryHealth(
        BetaTelemetryDestinationSignalDeliveryHealth traces
    )
        : this()
    {
        this.Traces = traces;
    }
}

class BetaTelemetryDestinationDeliveryHealthFromRaw
    : IFromRawJson<BetaTelemetryDestinationDeliveryHealth>
{
    /// <inheritdoc/>
    public BetaTelemetryDestinationDeliveryHealth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaTelemetryDestinationDeliveryHealth.FromRawUnchecked(rawData);
}
