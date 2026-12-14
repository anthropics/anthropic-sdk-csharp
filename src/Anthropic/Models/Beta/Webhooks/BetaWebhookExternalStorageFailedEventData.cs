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
        BetaWebhookExternalStorageFailedEventData,
        BetaWebhookExternalStorageFailedEventDataFromRaw
    >)
)]
public sealed record class BetaWebhookExternalStorageFailedEventData : JsonModel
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

    /// <summary>
    /// ID (`estrg_...`) of the External Storage whose bucket failed Anthropic's
    /// check or passes it again.
    /// </summary>
    public required string ExternalStorageID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("external_storage_id");
        }
        init { this._rawData.Set("external_storage_id", value); }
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.ExternalStorageID;
        _ = this.OrganizationID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("external_storage.failed")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    [Obsolete("Required properties are deprecated: id")]
    public BetaWebhookExternalStorageFailedEventData()
    {
        this.Type = JsonSerializer.SerializeToElement("external_storage.failed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    [Obsolete("Required properties are deprecated: id")]
    public BetaWebhookExternalStorageFailedEventData(
        BetaWebhookExternalStorageFailedEventData betaWebhookExternalStorageFailedEventData
    )
        : base(betaWebhookExternalStorageFailedEventData) { }
#pragma warning restore CS8618

    [Obsolete("Required properties are deprecated: id")]
    public BetaWebhookExternalStorageFailedEventData(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("external_storage.failed");
    }

#pragma warning disable CS8618
    [Obsolete("Required properties are deprecated: id")]
    [SetsRequiredMembers]
    BetaWebhookExternalStorageFailedEventData(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaWebhookExternalStorageFailedEventDataFromRaw.FromRawUnchecked"/>
    public static BetaWebhookExternalStorageFailedEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaWebhookExternalStorageFailedEventDataFromRaw
    : IFromRawJson<BetaWebhookExternalStorageFailedEventData>
{
    /// <inheritdoc/>
    public BetaWebhookExternalStorageFailedEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaWebhookExternalStorageFailedEventData.FromRawUnchecked(rawData);
}
