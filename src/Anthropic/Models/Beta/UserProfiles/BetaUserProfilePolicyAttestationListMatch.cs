using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.UserProfiles;

/// <summary>
/// The platform found the end customer in a version of the attestation key's eligibility list.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaUserProfilePolicyAttestationListMatch,
        BetaUserProfilePolicyAttestationListMatchFromRaw
    >)
)]
public sealed record class BetaUserProfilePolicyAttestationListMatch : JsonModel
{
    /// <summary>
    /// ID of the version of the attestation key's eligibility list in which the platform
    /// found the end customer, prefixed `elst_`.
    /// </summary>
    public required string EligibilityListID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("eligibility_list_id");
        }
        init { this._rawData.Set("eligibility_list_id", value); }
    }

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
        _ = this.EligibilityListID;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("list")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaUserProfilePolicyAttestationListMatch()
    {
        this.Type = JsonSerializer.SerializeToElement("list");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaUserProfilePolicyAttestationListMatch(
        BetaUserProfilePolicyAttestationListMatch betaUserProfilePolicyAttestationListMatch
    )
        : base(betaUserProfilePolicyAttestationListMatch) { }
#pragma warning restore CS8618

    public BetaUserProfilePolicyAttestationListMatch(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("list");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaUserProfilePolicyAttestationListMatch(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaUserProfilePolicyAttestationListMatchFromRaw.FromRawUnchecked"/>
    public static BetaUserProfilePolicyAttestationListMatch FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaUserProfilePolicyAttestationListMatch(string eligibilityListID)
        : this()
    {
        this.EligibilityListID = eligibilityListID;
    }
}

class BetaUserProfilePolicyAttestationListMatchFromRaw
    : IFromRawJson<BetaUserProfilePolicyAttestationListMatch>
{
    /// <inheritdoc/>
    public BetaUserProfilePolicyAttestationListMatch FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaUserProfilePolicyAttestationListMatch.FromRawUnchecked(rawData);
}
