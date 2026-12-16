using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.TelemetryDestinations;

/// <summary>
/// The destination covers every workspace of the organization, including the default
/// workspace, archived workspaces, and workspaces created later. It doesn't have
/// a list.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TelemetryDestinationWorkspacesAll,
        TelemetryDestinationWorkspacesAllFromRaw
    >)
)]
public sealed record class TelemetryDestinationWorkspacesAll : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("all")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public TelemetryDestinationWorkspacesAll()
    {
        this.Type = JsonSerializer.SerializeToElement("all");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TelemetryDestinationWorkspacesAll(
        TelemetryDestinationWorkspacesAll telemetryDestinationWorkspacesAll
    )
        : base(telemetryDestinationWorkspacesAll) { }
#pragma warning restore CS8618

    public TelemetryDestinationWorkspacesAll(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("all");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TelemetryDestinationWorkspacesAll(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TelemetryDestinationWorkspacesAllFromRaw.FromRawUnchecked"/>
    public static TelemetryDestinationWorkspacesAll FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TelemetryDestinationWorkspacesAllFromRaw : IFromRawJson<TelemetryDestinationWorkspacesAll>
{
    /// <inheritdoc/>
    public TelemetryDestinationWorkspacesAll FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TelemetryDestinationWorkspacesAll.FromRawUnchecked(rawData);
}
