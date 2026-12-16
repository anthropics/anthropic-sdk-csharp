using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.TelemetryDestinations;

/// <summary>
/// Cover every workspace of the organization. Doesn't take `workspace_ids`.
///
/// <para>An update that sets `all` empties the destination's workspace list.</para>
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TelemetryDestinationWorkspacesAllParams,
        TelemetryDestinationWorkspacesAllParamsFromRaw
    >)
)]
public sealed record class TelemetryDestinationWorkspacesAllParams : JsonModel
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

    public TelemetryDestinationWorkspacesAllParams()
    {
        this.Type = JsonSerializer.SerializeToElement("all");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TelemetryDestinationWorkspacesAllParams(
        TelemetryDestinationWorkspacesAllParams telemetryDestinationWorkspacesAllParams
    )
        : base(telemetryDestinationWorkspacesAllParams) { }
#pragma warning restore CS8618

    public TelemetryDestinationWorkspacesAllParams(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("all");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TelemetryDestinationWorkspacesAllParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TelemetryDestinationWorkspacesAllParamsFromRaw.FromRawUnchecked"/>
    public static TelemetryDestinationWorkspacesAllParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TelemetryDestinationWorkspacesAllParamsFromRaw
    : IFromRawJson<TelemetryDestinationWorkspacesAllParams>
{
    /// <inheritdoc/>
    public TelemetryDestinationWorkspacesAllParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TelemetryDestinationWorkspacesAllParams.FromRawUnchecked(rawData);
}
