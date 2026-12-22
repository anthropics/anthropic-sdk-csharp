using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// `resumption.token` is malformed or was not issued by Anthropic. Send the token
/// from the paused response, unchanged.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaResumptionTokenInvalidErrorDetails,
        BetaResumptionTokenInvalidErrorDetailsFromRaw
    >)
)]
public sealed record class BetaResumptionTokenInvalidErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("resumption_token_invalid")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaResumptionTokenInvalidErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("resumption_token_invalid");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaResumptionTokenInvalidErrorDetails(
        BetaResumptionTokenInvalidErrorDetails betaResumptionTokenInvalidErrorDetails
    )
        : base(betaResumptionTokenInvalidErrorDetails) { }
#pragma warning restore CS8618

    public BetaResumptionTokenInvalidErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("resumption_token_invalid");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaResumptionTokenInvalidErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaResumptionTokenInvalidErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaResumptionTokenInvalidErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaResumptionTokenInvalidErrorDetailsFromRaw
    : IFromRawJson<BetaResumptionTokenInvalidErrorDetails>
{
    /// <inheritdoc/>
    public BetaResumptionTokenInvalidErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaResumptionTokenInvalidErrorDetails.FromRawUnchecked(rawData);
}
