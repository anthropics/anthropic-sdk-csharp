using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.UserProfiles;

[JsonConverter(typeof(JsonModelConverter<BetaDeletedUserProfile, BetaDeletedUserProfileFromRaw>))]
public sealed record class BetaDeletedUserProfile : JsonModel
{
    /// <summary>
    /// Identifier of the deleted user profile, prefixed `uprof_`.
    /// </summary>
    [Obsolete("Use `user_profile_id` instead; `id` always has the same value.")]
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// Object type. Always `user_profile_deleted`.
    /// </summary>
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Identifier of the deleted user profile, prefixed `uprof_`.
    /// </summary>
    public required string UserProfileID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("user_profile_id");
        }
        init { this._rawData.Set("user_profile_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("user_profile_deleted")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.UserProfileID;
    }

    [Obsolete("Required properties are deprecated: id")]
    public BetaDeletedUserProfile()
    {
        this.Type = JsonSerializer.SerializeToElement("user_profile_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    [Obsolete("Required properties are deprecated: id")]
    public BetaDeletedUserProfile(BetaDeletedUserProfile betaDeletedUserProfile)
        : base(betaDeletedUserProfile) { }
#pragma warning restore CS8618

    [Obsolete("Required properties are deprecated: id")]
    public BetaDeletedUserProfile(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("user_profile_deleted");
    }

#pragma warning disable CS8618
    [Obsolete("Required properties are deprecated: id")]
    [SetsRequiredMembers]
    BetaDeletedUserProfile(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaDeletedUserProfileFromRaw.FromRawUnchecked"/>
    public static BetaDeletedUserProfile FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaDeletedUserProfileFromRaw : IFromRawJson<BetaDeletedUserProfile>
{
    /// <inheritdoc/>
    public BetaDeletedUserProfile FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaDeletedUserProfile.FromRawUnchecked(rawData);
}
