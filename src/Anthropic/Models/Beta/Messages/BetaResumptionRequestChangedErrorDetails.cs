using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// The request differs from the paused request in a field that it must keep, or the
/// blocks you appended are not the complete blocks returned before the pause. The
/// message names the first field that differs. Send the same value, or the complete blocks.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaResumptionRequestChangedErrorDetails,
        BetaResumptionRequestChangedErrorDetailsFromRaw
    >)
)]
public sealed record class BetaResumptionRequestChangedErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("resumption_request_changed")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaResumptionRequestChangedErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("resumption_request_changed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaResumptionRequestChangedErrorDetails(
        BetaResumptionRequestChangedErrorDetails betaResumptionRequestChangedErrorDetails
    )
        : base(betaResumptionRequestChangedErrorDetails) { }
#pragma warning restore CS8618

    public BetaResumptionRequestChangedErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("resumption_request_changed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaResumptionRequestChangedErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaResumptionRequestChangedErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaResumptionRequestChangedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaResumptionRequestChangedErrorDetailsFromRaw
    : IFromRawJson<BetaResumptionRequestChangedErrorDetails>
{
    /// <inheritdoc/>
    public BetaResumptionRequestChangedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaResumptionRequestChangedErrorDetails.FromRawUnchecked(rawData);
}
