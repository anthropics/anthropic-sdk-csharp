using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Workspaces;

/// <summary>
/// An earlier delete of a user profile removed it from the Workspace, and a user
/// profile can't be attached to that Workspace again. Create a new Workspace for
/// the user profile.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        UserProfileClearedErrorDetails,
        UserProfileClearedErrorDetailsFromRaw
    >)
)]
public sealed record class UserProfileClearedErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("user_profile_cleared")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public UserProfileClearedErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("user_profile_cleared");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UserProfileClearedErrorDetails(
        UserProfileClearedErrorDetails userProfileClearedErrorDetails
    )
        : base(userProfileClearedErrorDetails) { }
#pragma warning restore CS8618

    public UserProfileClearedErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("user_profile_cleared");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UserProfileClearedErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UserProfileClearedErrorDetailsFromRaw.FromRawUnchecked"/>
    public static UserProfileClearedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UserProfileClearedErrorDetailsFromRaw : IFromRawJson<UserProfileClearedErrorDetails>
{
    /// <inheritdoc/>
    public UserProfileClearedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => UserProfileClearedErrorDetails.FromRawUnchecked(rawData);
}
