using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.TelemetryDestinations;

/// <summary>
/// Confirmation that a destination was deleted.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<DeletedTelemetryDestination, DeletedTelemetryDestinationFromRaw>)
)]
public sealed record class DeletedTelemetryDestination : JsonModel
{
    /// <summary>
    /// ID of the deleted destination (`tdst_...`).
    /// </summary>
    public required string TelemetryDestinationID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("telemetry_destination_id");
        }
        init { this._rawData.Set("telemetry_destination_id", value); }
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
        _ = this.TelemetryDestinationID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("telemetry_destination_deleted")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public DeletedTelemetryDestination()
    {
        this.Type = JsonSerializer.SerializeToElement("telemetry_destination_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DeletedTelemetryDestination(DeletedTelemetryDestination deletedTelemetryDestination)
        : base(deletedTelemetryDestination) { }
#pragma warning restore CS8618

    public DeletedTelemetryDestination(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("telemetry_destination_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DeletedTelemetryDestination(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DeletedTelemetryDestinationFromRaw.FromRawUnchecked"/>
    public static DeletedTelemetryDestination FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public DeletedTelemetryDestination(string telemetryDestinationID)
        : this()
    {
        this.TelemetryDestinationID = telemetryDestinationID;
    }
}

class DeletedTelemetryDestinationFromRaw : IFromRawJson<DeletedTelemetryDestination>
{
    /// <inheritdoc/>
    public DeletedTelemetryDestination FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => DeletedTelemetryDestination.FromRawUnchecked(rawData);
}
