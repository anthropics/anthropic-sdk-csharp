using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.SpendLimits.IncreaseRequests;

/// <summary>
/// The request was resolved in some way other than automatic approval: an approve
/// or deny call to this API, an admin's action in claude.ai, or an action by Anthropic.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SpendLimitIncreaseRequestDecisionResolution,
        SpendLimitIncreaseRequestDecisionResolutionFromRaw
    >)
)]
public sealed record class SpendLimitIncreaseRequestDecisionResolution : JsonModel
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

    public SpendLimitIncreaseRequestDecisionResolution()
    {
        this.Type = JsonSerializer.SerializeToElement("decision");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SpendLimitIncreaseRequestDecisionResolution(
        SpendLimitIncreaseRequestDecisionResolution spendLimitIncreaseRequestDecisionResolution
    )
        : base(spendLimitIncreaseRequestDecisionResolution) { }
#pragma warning restore CS8618

    public SpendLimitIncreaseRequestDecisionResolution(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("decision");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SpendLimitIncreaseRequestDecisionResolution(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SpendLimitIncreaseRequestDecisionResolutionFromRaw.FromRawUnchecked"/>
    public static SpendLimitIncreaseRequestDecisionResolution FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SpendLimitIncreaseRequestDecisionResolutionFromRaw
    : IFromRawJson<SpendLimitIncreaseRequestDecisionResolution>
{
    /// <inheritdoc/>
    public SpendLimitIncreaseRequestDecisionResolution FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SpendLimitIncreaseRequestDecisionResolution.FromRawUnchecked(rawData);
}
