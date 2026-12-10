using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.SpendLimits.IncreaseRequests;

/// <summary>
/// The request was approved automatically under the organization's auto-approval
/// setting. The member's per-user limit for the request's `period` was raised by
/// a fixed amount for the rest of that period. While the raise is in place, that
/// limit's `auto_raise` field says when it expires.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaSpendLimitIncreaseRequestAutoApprovalResolution,
        BetaSpendLimitIncreaseRequestAutoApprovalResolutionFromRaw
    >)
)]
public sealed record class BetaSpendLimitIncreaseRequestAutoApprovalResolution : JsonModel
{
    /// <summary>
    /// The per-user limit the approval set, as a non-negative integer decimal string
    /// in the minor unit of `currency`.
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
    /// ISO 4217 code of the currency of `amount` and `increase_amount`.
    /// </summary>
    public required string Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

    /// <summary>
    /// What the approval added to the limit that stopped the member, as a non-negative
    /// integer decimal string in the minor unit of `currency`.
    /// </summary>
    public required string IncreaseAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("increase_amount");
        }
        init { this._rawData.Set("increase_amount", value); }
    }

    /// <summary>
    /// Always `auto_approval` for this variant.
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
        _ = this.Currency;
        _ = this.IncreaseAmount;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("auto_approval")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaSpendLimitIncreaseRequestAutoApprovalResolution()
    {
        this.Type = JsonSerializer.SerializeToElement("auto_approval");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaSpendLimitIncreaseRequestAutoApprovalResolution(
        BetaSpendLimitIncreaseRequestAutoApprovalResolution betaSpendLimitIncreaseRequestAutoApprovalResolution
    )
        : base(betaSpendLimitIncreaseRequestAutoApprovalResolution) { }
#pragma warning restore CS8618

    public BetaSpendLimitIncreaseRequestAutoApprovalResolution(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("auto_approval");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaSpendLimitIncreaseRequestAutoApprovalResolution(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaSpendLimitIncreaseRequestAutoApprovalResolutionFromRaw.FromRawUnchecked"/>
    public static BetaSpendLimitIncreaseRequestAutoApprovalResolution FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaSpendLimitIncreaseRequestAutoApprovalResolutionFromRaw
    : IFromRawJson<BetaSpendLimitIncreaseRequestAutoApprovalResolution>
{
    /// <inheritdoc/>
    public BetaSpendLimitIncreaseRequestAutoApprovalResolution FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaSpendLimitIncreaseRequestAutoApprovalResolution.FromRawUnchecked(rawData);
}
