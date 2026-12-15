using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Webhooks;

[JsonConverter(
    typeof(JsonModelConverter<
        BetaWebhookUserProfileProgramStatusUpdatedEventData,
        BetaWebhookUserProfileProgramStatusUpdatedEventDataFromRaw
    >)
)]
public sealed record class BetaWebhookUserProfileProgramStatusUpdatedEventData : JsonModel
{
    /// <summary>
    /// ID of the resource named by the prefix of `type`.
    /// </summary>
    [Obsolete(
        "Use the field named for the event's resource instead, such as `session_id` on a session event."
    )]
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    public required string OrganizationID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("organization_id");
        }
        init { this._rawData.Set("organization_id", value); }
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

    /// <summary>
    /// ID of the user profile that triggered the event.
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
        _ = this.OrganizationID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("user_profile.program_status_updated")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.UserProfileID;
    }

    [Obsolete("Required properties are deprecated: id")]
    public BetaWebhookUserProfileProgramStatusUpdatedEventData()
    {
        this.Type = JsonSerializer.SerializeToElement("user_profile.program_status_updated");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    [Obsolete("Required properties are deprecated: id")]
    public BetaWebhookUserProfileProgramStatusUpdatedEventData(
        BetaWebhookUserProfileProgramStatusUpdatedEventData betaWebhookUserProfileProgramStatusUpdatedEventData
    )
        : base(betaWebhookUserProfileProgramStatusUpdatedEventData) { }
#pragma warning restore CS8618

    [Obsolete("Required properties are deprecated: id")]
    public BetaWebhookUserProfileProgramStatusUpdatedEventData(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("user_profile.program_status_updated");
    }

#pragma warning disable CS8618
    [Obsolete("Required properties are deprecated: id")]
    [SetsRequiredMembers]
    BetaWebhookUserProfileProgramStatusUpdatedEventData(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaWebhookUserProfileProgramStatusUpdatedEventDataFromRaw.FromRawUnchecked"/>
    public static BetaWebhookUserProfileProgramStatusUpdatedEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaWebhookUserProfileProgramStatusUpdatedEventDataFromRaw
    : IFromRawJson<BetaWebhookUserProfileProgramStatusUpdatedEventData>
{
    /// <inheritdoc/>
    public BetaWebhookUserProfileProgramStatusUpdatedEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaWebhookUserProfileProgramStatusUpdatedEventData.FromRawUnchecked(rawData);
}
