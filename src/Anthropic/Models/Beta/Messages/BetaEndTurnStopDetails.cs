using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// The model reached a natural stopping point.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaEndTurnStopDetails, BetaEndTurnStopDetailsFromRaw>))]
public sealed record class BetaEndTurnStopDetails : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("end_turn")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaEndTurnStopDetails()
    {
        this.Type = JsonSerializer.SerializeToElement("end_turn");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaEndTurnStopDetails(BetaEndTurnStopDetails betaEndTurnStopDetails)
        : base(betaEndTurnStopDetails) { }
#pragma warning restore CS8618

    public BetaEndTurnStopDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("end_turn");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaEndTurnStopDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaEndTurnStopDetailsFromRaw.FromRawUnchecked"/>
    public static BetaEndTurnStopDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaEndTurnStopDetailsFromRaw : IFromRawJson<BetaEndTurnStopDetails>
{
    /// <inheritdoc/>
    public BetaEndTurnStopDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaEndTurnStopDetails.FromRawUnchecked(rawData);
}
