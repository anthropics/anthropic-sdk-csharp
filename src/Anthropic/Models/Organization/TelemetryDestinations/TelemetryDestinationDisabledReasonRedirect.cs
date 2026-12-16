using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.TelemetryDestinations;

/// <summary>
/// The API disabled the destination because the endpoint answered a delivery with
/// a 3xx status. Redirects are never followed, and one such answer disables the destination
/// at once.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TelemetryDestinationDisabledReasonRedirect,
        TelemetryDestinationDisabledReasonRedirectFromRaw
    >)
)]
public sealed record class TelemetryDestinationDisabledReasonRedirect : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("redirect")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public TelemetryDestinationDisabledReasonRedirect()
    {
        this.Type = JsonSerializer.SerializeToElement("redirect");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TelemetryDestinationDisabledReasonRedirect(
        TelemetryDestinationDisabledReasonRedirect telemetryDestinationDisabledReasonRedirect
    )
        : base(telemetryDestinationDisabledReasonRedirect) { }
#pragma warning restore CS8618

    public TelemetryDestinationDisabledReasonRedirect(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("redirect");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TelemetryDestinationDisabledReasonRedirect(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TelemetryDestinationDisabledReasonRedirectFromRaw.FromRawUnchecked"/>
    public static TelemetryDestinationDisabledReasonRedirect FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TelemetryDestinationDisabledReasonRedirectFromRaw
    : IFromRawJson<TelemetryDestinationDisabledReasonRedirect>
{
    /// <inheritdoc/>
    public TelemetryDestinationDisabledReasonRedirect FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TelemetryDestinationDisabledReasonRedirect.FromRawUnchecked(rawData);
}
