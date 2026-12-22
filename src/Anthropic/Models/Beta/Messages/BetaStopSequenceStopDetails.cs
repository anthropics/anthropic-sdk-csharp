using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// The model wrote a stop sequence.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaStopSequenceStopDetails, BetaStopSequenceStopDetailsFromRaw>)
)]
public sealed record class BetaStopSequenceStopDetails : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("stop_sequence")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaStopSequenceStopDetails()
    {
        this.Type = JsonSerializer.SerializeToElement("stop_sequence");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaStopSequenceStopDetails(BetaStopSequenceStopDetails betaStopSequenceStopDetails)
        : base(betaStopSequenceStopDetails) { }
#pragma warning restore CS8618

    public BetaStopSequenceStopDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("stop_sequence");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaStopSequenceStopDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaStopSequenceStopDetailsFromRaw.FromRawUnchecked"/>
    public static BetaStopSequenceStopDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaStopSequenceStopDetailsFromRaw : IFromRawJson<BetaStopSequenceStopDetails>
{
    /// <inheritdoc/>
    public BetaStopSequenceStopDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaStopSequenceStopDetails.FromRawUnchecked(rawData);
}
