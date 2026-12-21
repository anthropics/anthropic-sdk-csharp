using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// The request could not continue from `resumption.token`. To start a new turn,
/// remove the token and the blocks you appended, or on a Thread, create a new Thread.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaResumptionTokenUnusableErrorDetails,
        BetaResumptionTokenUnusableErrorDetailsFromRaw
    >)
)]
public sealed record class BetaResumptionTokenUnusableErrorDetails : JsonModel
{
    public JsonElement ErrorCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("error_code");
        }
        init { this._rawData.Set("error_code", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.ErrorCode,
                JsonSerializer.SerializeToElement("resumption_token_unusable")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaResumptionTokenUnusableErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("resumption_token_unusable");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaResumptionTokenUnusableErrorDetails(
        BetaResumptionTokenUnusableErrorDetails betaResumptionTokenUnusableErrorDetails
    )
        : base(betaResumptionTokenUnusableErrorDetails) { }
#pragma warning restore CS8618

    public BetaResumptionTokenUnusableErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("resumption_token_unusable");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaResumptionTokenUnusableErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaResumptionTokenUnusableErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaResumptionTokenUnusableErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaResumptionTokenUnusableErrorDetailsFromRaw
    : IFromRawJson<BetaResumptionTokenUnusableErrorDetails>
{
    /// <inheritdoc/>
    public BetaResumptionTokenUnusableErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaResumptionTokenUnusableErrorDetails.FromRawUnchecked(rawData);
}
