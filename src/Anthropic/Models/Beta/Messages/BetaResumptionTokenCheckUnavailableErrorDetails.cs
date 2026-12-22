using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// The server cannot check `resumption.token`, for a temporary reason. The token
/// stays usable. Send the same request again.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaResumptionTokenCheckUnavailableErrorDetails,
        BetaResumptionTokenCheckUnavailableErrorDetailsFromRaw
    >)
)]
public sealed record class BetaResumptionTokenCheckUnavailableErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("resumption_token_check_unavailable")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaResumptionTokenCheckUnavailableErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("resumption_token_check_unavailable");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaResumptionTokenCheckUnavailableErrorDetails(
        BetaResumptionTokenCheckUnavailableErrorDetails betaResumptionTokenCheckUnavailableErrorDetails
    )
        : base(betaResumptionTokenCheckUnavailableErrorDetails) { }
#pragma warning restore CS8618

    public BetaResumptionTokenCheckUnavailableErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("resumption_token_check_unavailable");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaResumptionTokenCheckUnavailableErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaResumptionTokenCheckUnavailableErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaResumptionTokenCheckUnavailableErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaResumptionTokenCheckUnavailableErrorDetailsFromRaw
    : IFromRawJson<BetaResumptionTokenCheckUnavailableErrorDetails>
{
    /// <inheritdoc/>
    public BetaResumptionTokenCheckUnavailableErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaResumptionTokenCheckUnavailableErrorDetails.FromRawUnchecked(rawData);
}
