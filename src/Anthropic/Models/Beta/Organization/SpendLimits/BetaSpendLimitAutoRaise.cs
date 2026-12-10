using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Organization.SpendLimits;

/// <summary>
/// An automatic raise on a per-user limit, set when a member's spend-limit increase
/// request was approved automatically. Anthropic reverts the limit some time after
/// `expires_at`, unless it is set to a different amount first.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaSpendLimitAutoRaise, BetaSpendLimitAutoRaiseFromRaw>))]
public sealed record class BetaSpendLimitAutoRaise : JsonModel
{
    /// <summary>
    /// RFC 3339 datetime at which the raise expires: the start of the limit's next
    /// period. The limit keeps the raised amount until Anthropic reverts it some
    /// time later, so this can be in the past.
    /// </summary>
    public required DateTimeOffset ExpiresAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("expires_at");
        }
        init { this._rawData.Set("expires_at", value); }
    }

    /// <summary>
    /// What the revert does: restore the member's earlier per-user amount, or remove
    /// this limit so an inherited one applies again.
    /// </summary>
    public required BetaSpendLimitAutoRaiseRevertsTo RevertsTo
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaSpendLimitAutoRaiseRevertsTo>("reverts_to");
        }
        init { this._rawData.Set("reverts_to", value); }
    }

    /// <summary>
    /// Tagged ID (`slir_...`) of the spend-limit increase request whose automatic
    /// approval set this limit.
    /// </summary>
    public required string SpendLimitIncreaseRequestID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("spend_limit_increase_request_id");
        }
        init { this._rawData.Set("spend_limit_increase_request_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ExpiresAt;
        this.RevertsTo.Validate();
        _ = this.SpendLimitIncreaseRequestID;
    }

    public BetaSpendLimitAutoRaise() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaSpendLimitAutoRaise(BetaSpendLimitAutoRaise betaSpendLimitAutoRaise)
        : base(betaSpendLimitAutoRaise) { }
#pragma warning restore CS8618

    public BetaSpendLimitAutoRaise(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaSpendLimitAutoRaise(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaSpendLimitAutoRaiseFromRaw.FromRawUnchecked"/>
    public static BetaSpendLimitAutoRaise FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaSpendLimitAutoRaiseFromRaw : IFromRawJson<BetaSpendLimitAutoRaise>
{
    /// <inheritdoc/>
    public BetaSpendLimitAutoRaise FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaSpendLimitAutoRaise.FromRawUnchecked(rawData);
}
