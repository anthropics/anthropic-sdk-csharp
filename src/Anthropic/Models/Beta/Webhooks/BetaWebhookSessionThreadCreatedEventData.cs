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
        BetaWebhookSessionThreadCreatedEventData,
        BetaWebhookSessionThreadCreatedEventDataFromRaw
    >)
)]
public sealed record class BetaWebhookSessionThreadCreatedEventData : JsonModel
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

    /// <summary>
    /// ID of the session that triggered the event.
    /// </summary>
    public required string SessionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("session_id");
        }
        init { this._rawData.Set("session_id", value); }
    }

    /// <summary>
    /// ID of the session thread this event refers to.
    /// </summary>
    public required string SessionThreadID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("session_thread_id");
        }
        init { this._rawData.Set("session_thread_id", value); }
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

    public required string WorkspaceID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("workspace_id");
        }
        init { this._rawData.Set("workspace_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.OrganizationID;
        _ = this.SessionID;
        _ = this.SessionThreadID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("session.thread_created")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.WorkspaceID;
    }

    [Obsolete("Required properties are deprecated: id")]
    public BetaWebhookSessionThreadCreatedEventData()
    {
        this.Type = JsonSerializer.SerializeToElement("session.thread_created");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    [Obsolete("Required properties are deprecated: id")]
    public BetaWebhookSessionThreadCreatedEventData(
        BetaWebhookSessionThreadCreatedEventData betaWebhookSessionThreadCreatedEventData
    )
        : base(betaWebhookSessionThreadCreatedEventData) { }
#pragma warning restore CS8618

    [Obsolete("Required properties are deprecated: id")]
    public BetaWebhookSessionThreadCreatedEventData(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("session.thread_created");
    }

#pragma warning disable CS8618
    [Obsolete("Required properties are deprecated: id")]
    [SetsRequiredMembers]
    BetaWebhookSessionThreadCreatedEventData(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaWebhookSessionThreadCreatedEventDataFromRaw.FromRawUnchecked"/>
    public static BetaWebhookSessionThreadCreatedEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaWebhookSessionThreadCreatedEventDataFromRaw
    : IFromRawJson<BetaWebhookSessionThreadCreatedEventData>
{
    /// <inheritdoc/>
    public BetaWebhookSessionThreadCreatedEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaWebhookSessionThreadCreatedEventData.FromRawUnchecked(rawData);
}
