using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.SpendLimits;

/// <summary>
/// The member had no per-user limit for this period before the raise. The revert
/// removes this limit, and any inherited limit applies again.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaSpendLimitAutoRaiseRevertsToInherited,
        BetaSpendLimitAutoRaiseRevertsToInheritedFromRaw
    >)
)]
public sealed record class BetaSpendLimitAutoRaiseRevertsToInherited : JsonModel
{
    /// <summary>
    /// Always `inherited` for this variant.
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("inherited")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaSpendLimitAutoRaiseRevertsToInherited()
    {
        this.Type = JsonSerializer.SerializeToElement("inherited");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaSpendLimitAutoRaiseRevertsToInherited(
        BetaSpendLimitAutoRaiseRevertsToInherited betaSpendLimitAutoRaiseRevertsToInherited
    )
        : base(betaSpendLimitAutoRaiseRevertsToInherited) { }
#pragma warning restore CS8618

    public BetaSpendLimitAutoRaiseRevertsToInherited(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("inherited");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaSpendLimitAutoRaiseRevertsToInherited(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaSpendLimitAutoRaiseRevertsToInheritedFromRaw.FromRawUnchecked"/>
    public static BetaSpendLimitAutoRaiseRevertsToInherited FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaSpendLimitAutoRaiseRevertsToInheritedFromRaw
    : IFromRawJson<BetaSpendLimitAutoRaiseRevertsToInherited>
{
    /// <inheritdoc/>
    public BetaSpendLimitAutoRaiseRevertsToInherited FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaSpendLimitAutoRaiseRevertsToInherited.FromRawUnchecked(rawData);
}
