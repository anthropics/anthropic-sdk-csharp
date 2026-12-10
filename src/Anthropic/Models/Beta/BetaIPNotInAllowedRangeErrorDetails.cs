using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// The organization's IP allowlist is enforced, and the request came from an address
/// outside it or from an unknown address.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaIPNotInAllowedRangeErrorDetails,
        BetaIPNotInAllowedRangeErrorDetailsFromRaw
    >)
)]
public sealed record class BetaIPNotInAllowedRangeErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("ip_not_in_allowed_range")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaIPNotInAllowedRangeErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("ip_not_in_allowed_range");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaIPNotInAllowedRangeErrorDetails(
        BetaIPNotInAllowedRangeErrorDetails betaIPNotInAllowedRangeErrorDetails
    )
        : base(betaIPNotInAllowedRangeErrorDetails) { }
#pragma warning restore CS8618

    public BetaIPNotInAllowedRangeErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("ip_not_in_allowed_range");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaIPNotInAllowedRangeErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaIPNotInAllowedRangeErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaIPNotInAllowedRangeErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaIPNotInAllowedRangeErrorDetailsFromRaw : IFromRawJson<BetaIPNotInAllowedRangeErrorDetails>
{
    /// <inheritdoc/>
    public BetaIPNotInAllowedRangeErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaIPNotInAllowedRangeErrorDetails.FromRawUnchecked(rawData);
}
