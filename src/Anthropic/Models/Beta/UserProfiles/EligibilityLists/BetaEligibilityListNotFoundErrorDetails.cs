using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.UserProfiles.EligibilityLists;

/// <summary>
/// No version of an eligibility list that the organization can read has this ID.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaEligibilityListNotFoundErrorDetails,
        BetaEligibilityListNotFoundErrorDetailsFromRaw
    >)
)]
public sealed record class BetaEligibilityListNotFoundErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("eligibility_list_not_found")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaEligibilityListNotFoundErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("eligibility_list_not_found");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaEligibilityListNotFoundErrorDetails(
        BetaEligibilityListNotFoundErrorDetails betaEligibilityListNotFoundErrorDetails
    )
        : base(betaEligibilityListNotFoundErrorDetails) { }
#pragma warning restore CS8618

    public BetaEligibilityListNotFoundErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("eligibility_list_not_found");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaEligibilityListNotFoundErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaEligibilityListNotFoundErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaEligibilityListNotFoundErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaEligibilityListNotFoundErrorDetailsFromRaw
    : IFromRawJson<BetaEligibilityListNotFoundErrorDetails>
{
    /// <inheritdoc/>
    public BetaEligibilityListNotFoundErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaEligibilityListNotFoundErrorDetails.FromRawUnchecked(rawData);
}
