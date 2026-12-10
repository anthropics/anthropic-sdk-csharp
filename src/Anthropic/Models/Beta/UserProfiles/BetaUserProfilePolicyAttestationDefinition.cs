using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.UserProfiles;

/// <summary>
/// The platform itself applied the definition in the attestation key's policy. Only
/// platforms that Anthropic has approved to apply the definition themselves may use
/// this type. Others use `list`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaUserProfilePolicyAttestationDefinition,
        BetaUserProfilePolicyAttestationDefinitionFromRaw
    >)
)]
public sealed record class BetaUserProfilePolicyAttestationDefinition : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("policy")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaUserProfilePolicyAttestationDefinition()
    {
        this.Type = JsonSerializer.SerializeToElement("policy");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaUserProfilePolicyAttestationDefinition(
        BetaUserProfilePolicyAttestationDefinition betaUserProfilePolicyAttestationDefinition
    )
        : base(betaUserProfilePolicyAttestationDefinition) { }
#pragma warning restore CS8618

    public BetaUserProfilePolicyAttestationDefinition(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("policy");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaUserProfilePolicyAttestationDefinition(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaUserProfilePolicyAttestationDefinitionFromRaw.FromRawUnchecked"/>
    public static BetaUserProfilePolicyAttestationDefinition FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaUserProfilePolicyAttestationDefinitionFromRaw
    : IFromRawJson<BetaUserProfilePolicyAttestationDefinition>
{
    /// <inheritdoc/>
    public BetaUserProfilePolicyAttestationDefinition FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaUserProfilePolicyAttestationDefinition.FromRawUnchecked(rawData);
}
