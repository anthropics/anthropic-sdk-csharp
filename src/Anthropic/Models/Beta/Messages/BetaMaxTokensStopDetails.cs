using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// The response reached `max_tokens`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaMaxTokensStopDetails, BetaMaxTokensStopDetailsFromRaw>)
)]
public sealed record class BetaMaxTokensStopDetails : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("max_tokens")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaMaxTokensStopDetails()
    {
        this.Type = JsonSerializer.SerializeToElement("max_tokens");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaMaxTokensStopDetails(BetaMaxTokensStopDetails betaMaxTokensStopDetails)
        : base(betaMaxTokensStopDetails) { }
#pragma warning restore CS8618

    public BetaMaxTokensStopDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("max_tokens");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaMaxTokensStopDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaMaxTokensStopDetailsFromRaw.FromRawUnchecked"/>
    public static BetaMaxTokensStopDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaMaxTokensStopDetails(BetaStopDetailsResumption resumption)
        : this()
    {
        this.Resumption = resumption;
    }
}

class BetaMaxTokensStopDetailsFromRaw : IFromRawJson<BetaMaxTokensStopDetails>
{
    /// <inheritdoc/>
    public BetaMaxTokensStopDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaMaxTokensStopDetails.FromRawUnchecked(rawData);
}
