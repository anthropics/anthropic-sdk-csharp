using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// With `resumption` enabled, only a token can continue this response. Send the
/// token from the paused response. If it has no token, start a new turn or disable `resumption`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaResumptionTokenRequiredErrorDetails,
        BetaResumptionTokenRequiredErrorDetailsFromRaw
    >)
)]
public sealed record class BetaResumptionTokenRequiredErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("resumption_token_required")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaResumptionTokenRequiredErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("resumption_token_required");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaResumptionTokenRequiredErrorDetails(
        BetaResumptionTokenRequiredErrorDetails betaResumptionTokenRequiredErrorDetails
    )
        : base(betaResumptionTokenRequiredErrorDetails) { }
#pragma warning restore CS8618

    public BetaResumptionTokenRequiredErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("resumption_token_required");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaResumptionTokenRequiredErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaResumptionTokenRequiredErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaResumptionTokenRequiredErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaResumptionTokenRequiredErrorDetailsFromRaw
    : IFromRawJson<BetaResumptionTokenRequiredErrorDetails>
{
    /// <inheritdoc/>
    public BetaResumptionTokenRequiredErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaResumptionTokenRequiredErrorDetails.FromRawUnchecked(rawData);
}
