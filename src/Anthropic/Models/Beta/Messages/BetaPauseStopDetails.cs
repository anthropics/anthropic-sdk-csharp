using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// The server paused the turn. The caller continues it by sending the request again
/// with the response's content at the end of `messages` in an `assistant` message.
/// That request also sends the token, or disables `resumption`.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaPauseStopDetails, BetaPauseStopDetailsFromRaw>))]
public sealed record class BetaPauseStopDetails : JsonModel
{
    /// <summary>
    /// Whether this stop has a token.
    /// </summary>
    public required BetaStopDetailsResumption Resumption
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaStopDetailsResumption>("resumption");
        }
        init { this._rawData.Set("resumption", value); }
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
        this.Resumption.Validate();
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("pause_turn")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaPauseStopDetails()
    {
        this.Type = JsonSerializer.SerializeToElement("pause_turn");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaPauseStopDetails(BetaPauseStopDetails betaPauseStopDetails)
        : base(betaPauseStopDetails) { }
#pragma warning restore CS8618

    public BetaPauseStopDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("pause_turn");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaPauseStopDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaPauseStopDetailsFromRaw.FromRawUnchecked"/>
    public static BetaPauseStopDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaPauseStopDetails(BetaStopDetailsResumption resumption)
        : this()
    {
        this.Resumption = resumption;
    }
}

class BetaPauseStopDetailsFromRaw : IFromRawJson<BetaPauseStopDetails>
{
    /// <inheritdoc/>
    public BetaPauseStopDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaPauseStopDetails.FromRawUnchecked(rawData);
}
