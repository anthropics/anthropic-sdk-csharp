using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.TelemetryDestinations;

/// <summary>
/// The destination answered the test span with a 2xx status.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TelemetryDestinationTestSuccess,
        TelemetryDestinationTestSuccessFromRaw
    >)
)]
public sealed record class TelemetryDestinationTestSuccess : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("success")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public TelemetryDestinationTestSuccess()
    {
        this.Type = JsonSerializer.SerializeToElement("success");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TelemetryDestinationTestSuccess(
        TelemetryDestinationTestSuccess telemetryDestinationTestSuccess
    )
        : base(telemetryDestinationTestSuccess) { }
#pragma warning restore CS8618

    public TelemetryDestinationTestSuccess(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("success");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TelemetryDestinationTestSuccess(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TelemetryDestinationTestSuccessFromRaw.FromRawUnchecked"/>
    public static TelemetryDestinationTestSuccess FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TelemetryDestinationTestSuccessFromRaw : IFromRawJson<TelemetryDestinationTestSuccess>
{
    /// <inheritdoc/>
    public TelemetryDestinationTestSuccess FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TelemetryDestinationTestSuccess.FromRawUnchecked(rawData);
}
