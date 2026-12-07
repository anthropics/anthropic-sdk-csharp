using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.UserProfiles.EligibilityLists;

/// <summary>
/// The version's file has been retired. List the versions again and download the newest.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaEligibilityListFileRetiredErrorDetails,
        BetaEligibilityListFileRetiredErrorDetailsFromRaw
    >)
)]
public sealed record class BetaEligibilityListFileRetiredErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("eligibility_list_file_retired")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaEligibilityListFileRetiredErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("eligibility_list_file_retired");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaEligibilityListFileRetiredErrorDetails(
        BetaEligibilityListFileRetiredErrorDetails betaEligibilityListFileRetiredErrorDetails
    )
        : base(betaEligibilityListFileRetiredErrorDetails) { }
#pragma warning restore CS8618

    public BetaEligibilityListFileRetiredErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("eligibility_list_file_retired");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaEligibilityListFileRetiredErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaEligibilityListFileRetiredErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaEligibilityListFileRetiredErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaEligibilityListFileRetiredErrorDetailsFromRaw
    : IFromRawJson<BetaEligibilityListFileRetiredErrorDetails>
{
    /// <inheritdoc/>
    public BetaEligibilityListFileRetiredErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaEligibilityListFileRetiredErrorDetails.FromRawUnchecked(rawData);
}
