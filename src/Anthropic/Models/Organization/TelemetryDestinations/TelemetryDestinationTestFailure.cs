using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.TelemetryDestinations;

/// <summary>
/// The test span was not delivered.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TelemetryDestinationTestFailure,
        TelemetryDestinationTestFailureFromRaw
    >)
)]
public sealed record class TelemetryDestinationTestFailure : JsonModel
{
    /// <summary>
    /// A message that describes why the test span was not delivered, including the
    /// HTTP status code when the destination returned one. Examples: `HTTP error
    /// (status 403)`, `timeout`, `TLS failure`. It has the same form as the destination's
    /// `delivery_health.last_error` and never contains the destination's response
    /// body, any header value, a network address, or TLS details.
    /// </summary>
    public required string Error
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("error");
        }
        init { this._rawData.Set("error", value); }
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
        _ = this.Error;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("failure")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public TelemetryDestinationTestFailure()
    {
        this.Type = JsonSerializer.SerializeToElement("failure");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TelemetryDestinationTestFailure(
        TelemetryDestinationTestFailure telemetryDestinationTestFailure
    )
        : base(telemetryDestinationTestFailure) { }
#pragma warning restore CS8618

    public TelemetryDestinationTestFailure(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("failure");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TelemetryDestinationTestFailure(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TelemetryDestinationTestFailureFromRaw.FromRawUnchecked"/>
    public static TelemetryDestinationTestFailure FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TelemetryDestinationTestFailure(string error)
        : this()
    {
        this.Error = error;
    }
}

class TelemetryDestinationTestFailureFromRaw : IFromRawJson<TelemetryDestinationTestFailure>
{
    /// <inheritdoc/>
    public TelemetryDestinationTestFailure FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TelemetryDestinationTestFailure.FromRawUnchecked(rawData);
}
