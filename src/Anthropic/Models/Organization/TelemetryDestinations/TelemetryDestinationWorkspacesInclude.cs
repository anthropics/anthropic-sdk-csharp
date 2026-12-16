using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.TelemetryDestinations;

/// <summary>
/// The destination covers the workspaces on its list, and no others.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TelemetryDestinationWorkspacesInclude,
        TelemetryDestinationWorkspacesIncludeFromRaw
    >)
)]
public sealed record class TelemetryDestinationWorkspacesInclude : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("include")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public TelemetryDestinationWorkspacesInclude()
    {
        this.Type = JsonSerializer.SerializeToElement("include");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TelemetryDestinationWorkspacesInclude(
        TelemetryDestinationWorkspacesInclude telemetryDestinationWorkspacesInclude
    )
        : base(telemetryDestinationWorkspacesInclude) { }
#pragma warning restore CS8618

    public TelemetryDestinationWorkspacesInclude(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("include");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TelemetryDestinationWorkspacesInclude(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TelemetryDestinationWorkspacesIncludeFromRaw.FromRawUnchecked"/>
    public static TelemetryDestinationWorkspacesInclude FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TelemetryDestinationWorkspacesIncludeFromRaw
    : IFromRawJson<TelemetryDestinationWorkspacesInclude>
{
    /// <inheritdoc/>
    public TelemetryDestinationWorkspacesInclude FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TelemetryDestinationWorkspacesInclude.FromRawUnchecked(rawData);
}
