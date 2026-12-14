using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Invites;

[JsonConverter(typeof(JsonModelConverter<InviteDeleteResponse, InviteDeleteResponseFromRaw>))]
public sealed record class InviteDeleteResponse : JsonModel
{
    /// <summary>
    /// ID of the Invite.
    /// </summary>
    [Obsolete("Use `invite_id` instead; `id` always has the same value.")]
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
    /// ID of the Invite.
    /// </summary>
    public required string InviteID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("invite_id");
        }
        init { this._rawData.Set("invite_id", value); }
    }

    /// <summary>
    /// Deleted object type.
    ///
    /// <para>For Invites, this is always `"invite_deleted"`.</para>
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.InviteID;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("invite_deleted")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    [Obsolete("Required properties are deprecated: id")]
    public InviteDeleteResponse()
    {
        this.Type = JsonSerializer.SerializeToElement("invite_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    [Obsolete("Required properties are deprecated: id")]
    public InviteDeleteResponse(InviteDeleteResponse inviteDeleteResponse)
        : base(inviteDeleteResponse) { }
#pragma warning restore CS8618

    [Obsolete("Required properties are deprecated: id")]
    public InviteDeleteResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("invite_deleted");
    }

#pragma warning disable CS8618
    [Obsolete("Required properties are deprecated: id")]
    [SetsRequiredMembers]
    InviteDeleteResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InviteDeleteResponseFromRaw.FromRawUnchecked"/>
    public static InviteDeleteResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InviteDeleteResponseFromRaw : IFromRawJson<InviteDeleteResponse>
{
    /// <inheritdoc/>
    public InviteDeleteResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InviteDeleteResponse.FromRawUnchecked(rawData);
}
