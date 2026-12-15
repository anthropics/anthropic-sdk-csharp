using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.SpendLimits;

/// <summary>
/// The member had a per-user limit before the raise. The revert restores this amount.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaSpendLimitAutoRaiseRevertsToAmount,
        BetaSpendLimitAutoRaiseRevertsToAmountFromRaw
    >)
)]
public sealed record class BetaSpendLimitAutoRaiseRevertsToAmount : JsonModel
{
    /// <summary>
    /// The per-user limit the member had before the raise, as a non-negative integer
    /// decimal string in the minor unit of the limit's `currency`.
    /// </summary>
    public required string Amount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("amount");
        }
        init { this._rawData.Set("amount", value); }
    }

    /// <summary>
    /// Always `amount` for this variant.
    /// </summary>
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
        _ = this.Amount;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("amount")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaSpendLimitAutoRaiseRevertsToAmount()
    {
        this.Type = JsonSerializer.SerializeToElement("amount");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaSpendLimitAutoRaiseRevertsToAmount(
        BetaSpendLimitAutoRaiseRevertsToAmount betaSpendLimitAutoRaiseRevertsToAmount
    )
        : base(betaSpendLimitAutoRaiseRevertsToAmount) { }
#pragma warning restore CS8618

    public BetaSpendLimitAutoRaiseRevertsToAmount(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("amount");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaSpendLimitAutoRaiseRevertsToAmount(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaSpendLimitAutoRaiseRevertsToAmountFromRaw.FromRawUnchecked"/>
    public static BetaSpendLimitAutoRaiseRevertsToAmount FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaSpendLimitAutoRaiseRevertsToAmount(string amount)
        : this()
    {
        this.Amount = amount;
    }
}

class BetaSpendLimitAutoRaiseRevertsToAmountFromRaw
    : IFromRawJson<BetaSpendLimitAutoRaiseRevertsToAmount>
{
    /// <inheritdoc/>
    public BetaSpendLimitAutoRaiseRevertsToAmount FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaSpendLimitAutoRaiseRevertsToAmount.FromRawUnchecked(rawData);
}
