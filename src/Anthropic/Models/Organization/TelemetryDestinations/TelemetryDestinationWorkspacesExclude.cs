using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.TelemetryDestinations;

/// <summary>
/// The destination covers every workspace of the organization except the workspaces
/// on its list. A workspace created later is covered until it is added to the list.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TelemetryDestinationWorkspacesExclude,
        TelemetryDestinationWorkspacesExcludeFromRaw
    >)
)]
public sealed record class TelemetryDestinationWorkspacesExclude : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("exclude")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public TelemetryDestinationWorkspacesExclude()
    {
        this.Type = JsonSerializer.SerializeToElement("exclude");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TelemetryDestinationWorkspacesExclude(
        TelemetryDestinationWorkspacesExclude telemetryDestinationWorkspacesExclude
    )
        : base(telemetryDestinationWorkspacesExclude) { }
#pragma warning restore CS8618

    public TelemetryDestinationWorkspacesExclude(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("exclude");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TelemetryDestinationWorkspacesExclude(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TelemetryDestinationWorkspacesExcludeFromRaw.FromRawUnchecked"/>
    public static TelemetryDestinationWorkspacesExclude FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TelemetryDestinationWorkspacesExcludeFromRaw
    : IFromRawJson<TelemetryDestinationWorkspacesExclude>
{
    /// <inheritdoc/>
    public TelemetryDestinationWorkspacesExclude FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TelemetryDestinationWorkspacesExclude.FromRawUnchecked(rawData);
}
