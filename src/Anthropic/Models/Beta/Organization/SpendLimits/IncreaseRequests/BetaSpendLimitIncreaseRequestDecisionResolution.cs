using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.SpendLimits.IncreaseRequests;

/// <summary>
/// The request was resolved in some way other than automatic approval: an approve
/// or deny call to this API, an admin's action in claude.ai, or an action by Anthropic.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaSpendLimitIncreaseRequestDecisionResolution,
        BetaSpendLimitIncreaseRequestDecisionResolutionFromRaw
    >)
)]
public sealed record class BetaSpendLimitIncreaseRequestDecisionResolution : JsonModel
{
    /// <summary>
    /// Always `decision` for this variant.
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("decision")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaSpendLimitIncreaseRequestDecisionResolution()
    {
        this.Type = JsonSerializer.SerializeToElement("decision");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaSpendLimitIncreaseRequestDecisionResolution(
        BetaSpendLimitIncreaseRequestDecisionResolution betaSpendLimitIncreaseRequestDecisionResolution
    )
        : base(betaSpendLimitIncreaseRequestDecisionResolution) { }
#pragma warning restore CS8618

    public BetaSpendLimitIncreaseRequestDecisionResolution(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("decision");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaSpendLimitIncreaseRequestDecisionResolution(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaSpendLimitIncreaseRequestDecisionResolutionFromRaw.FromRawUnchecked"/>
    public static BetaSpendLimitIncreaseRequestDecisionResolution FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaSpendLimitIncreaseRequestDecisionResolutionFromRaw
    : IFromRawJson<BetaSpendLimitIncreaseRequestDecisionResolution>
{
    /// <inheritdoc/>
    public BetaSpendLimitIncreaseRequestDecisionResolution FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaSpendLimitIncreaseRequestDecisionResolution.FromRawUnchecked(rawData);
}
