using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Compliance.Review.Cases;

/// <summary>
/// At least one listed message ended in a refusal.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaComplianceReviewRefusalAction,
        BetaComplianceReviewRefusalActionFromRaw
    >)
)]
public sealed record class BetaComplianceReviewRefusalAction : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("refusal")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaComplianceReviewRefusalAction()
    {
        this.Type = JsonSerializer.SerializeToElement("refusal");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaComplianceReviewRefusalAction(
        BetaComplianceReviewRefusalAction betaComplianceReviewRefusalAction
    )
        : base(betaComplianceReviewRefusalAction) { }
#pragma warning restore CS8618

    public BetaComplianceReviewRefusalAction(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("refusal");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaComplianceReviewRefusalAction(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaComplianceReviewRefusalActionFromRaw.FromRawUnchecked"/>
    public static BetaComplianceReviewRefusalAction FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaComplianceReviewRefusalActionFromRaw : IFromRawJson<BetaComplianceReviewRefusalAction>
{
    /// <inheritdoc/>
    public BetaComplianceReviewRefusalAction FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaComplianceReviewRefusalAction.FromRawUnchecked(rawData);
}
