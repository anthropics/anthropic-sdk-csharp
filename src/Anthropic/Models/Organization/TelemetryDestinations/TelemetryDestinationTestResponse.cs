using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.TelemetryDestinations;

/// <summary>
/// The result of one test span sent to a destination.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TelemetryDestinationTestResponse,
        TelemetryDestinationTestResponseFromRaw
    >)
)]
public sealed record class TelemetryDestinationTestResponse : JsonModel
{
    /// <summary>
    /// How the test went: `success` when the destination answered with a 2xx status,
    /// else `failure` with the reason.
    /// </summary>
    public required TelemetryDestinationTestResult Result
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TelemetryDestinationTestResult>("result");
        }
        init { this._rawData.Set("result", value); }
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
        this.Result.Validate();
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("telemetry_destination_test")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public TelemetryDestinationTestResponse()
    {
        this.Type = JsonSerializer.SerializeToElement("telemetry_destination_test");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TelemetryDestinationTestResponse(
        TelemetryDestinationTestResponse telemetryDestinationTestResponse
    )
        : base(telemetryDestinationTestResponse) { }
#pragma warning restore CS8618

    public TelemetryDestinationTestResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("telemetry_destination_test");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TelemetryDestinationTestResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TelemetryDestinationTestResponseFromRaw.FromRawUnchecked"/>
    public static TelemetryDestinationTestResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TelemetryDestinationTestResponse(TelemetryDestinationTestResult result)
        : this()
    {
        this.Result = result;
    }
}

class TelemetryDestinationTestResponseFromRaw : IFromRawJson<TelemetryDestinationTestResponse>
{
    /// <inheritdoc/>
    public TelemetryDestinationTestResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TelemetryDestinationTestResponse.FromRawUnchecked(rawData);
}
