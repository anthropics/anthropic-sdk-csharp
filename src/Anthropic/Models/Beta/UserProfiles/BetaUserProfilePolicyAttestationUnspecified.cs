using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.UserProfiles;

/// <summary>
/// The attestation was recorded without saying how it was established.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaUserProfilePolicyAttestationUnspecified,
        BetaUserProfilePolicyAttestationUnspecifiedFromRaw
    >)
)]
public sealed record class BetaUserProfilePolicyAttestationUnspecified : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("unspecified")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaUserProfilePolicyAttestationUnspecified()
    {
        this.Type = JsonSerializer.SerializeToElement("unspecified");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaUserProfilePolicyAttestationUnspecified(
        BetaUserProfilePolicyAttestationUnspecified betaUserProfilePolicyAttestationUnspecified
    )
        : base(betaUserProfilePolicyAttestationUnspecified) { }
#pragma warning restore CS8618

    public BetaUserProfilePolicyAttestationUnspecified(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("unspecified");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaUserProfilePolicyAttestationUnspecified(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaUserProfilePolicyAttestationUnspecifiedFromRaw.FromRawUnchecked"/>
    public static BetaUserProfilePolicyAttestationUnspecified FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaUserProfilePolicyAttestationUnspecifiedFromRaw
    : IFromRawJson<BetaUserProfilePolicyAttestationUnspecified>
{
    /// <inheritdoc/>
    public BetaUserProfilePolicyAttestationUnspecified FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaUserProfilePolicyAttestationUnspecified.FromRawUnchecked(rawData);
}
