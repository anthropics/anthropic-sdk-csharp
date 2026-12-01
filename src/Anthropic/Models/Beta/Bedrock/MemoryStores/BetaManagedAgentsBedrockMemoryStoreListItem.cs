using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.MemoryStores;

/// <summary>
/// A `memory_store` on Amazon Bedrock, as the list of memory stores returns it. This
/// item has only these fields. To read the other fields, such as `description`, `metadata`
/// and `backend`, retrieve the store by its `id`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockMemoryStoreListItem,
        BetaManagedAgentsBedrockMemoryStoreListItemFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockMemoryStoreListItem : JsonModel
{
    /// <summary>
    /// The unique ID of the memory store (`memstore_...`). Use it to attach the store
    /// to a session.
    /// </summary>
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
    /// When the memory store was archived. Null if it hasn't been.
    /// </summary>
    public required DateTimeOffset? ArchivedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("archived_at");
        }
        init { this._rawData.Set("archived_at", value); }
    }

    /// <summary>
    /// When the memory store was created.
    /// </summary>
    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// True when the caller that made this list request created the memory store.
    /// Otherwise false.
    /// </summary>
    public required bool CreatedByMe
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("created_by_me");
        }
        init { this._rawData.Set("created_by_me", value); }
    }

    /// <summary>
    /// Human-readable name for the store.
    /// </summary>
    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// ARN of the memory store itself, not of an IAM role. It never changes. Null
    /// for a store that was created without one.
    /// </summary>
    public required string? ResourceArn
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("resource_arn");
        }
        init { this._rawData.Set("resource_arn", value); }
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
    /// When the memory store was last changed. Archiving the store sets it too, the
    /// first time only.
    /// </summary>
    public required DateTimeOffset UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.ArchivedAt;
        _ = this.CreatedAt;
        _ = this.CreatedByMe;
        _ = this.Name;
        _ = this.ResourceArn;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("memory_store")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.UpdatedAt;
    }

    public BetaManagedAgentsBedrockMemoryStoreListItem()
    {
        this.Type = JsonSerializer.SerializeToElement("memory_store");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockMemoryStoreListItem(
        BetaManagedAgentsBedrockMemoryStoreListItem betaManagedAgentsBedrockMemoryStoreListItem
    )
        : base(betaManagedAgentsBedrockMemoryStoreListItem) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockMemoryStoreListItem(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("memory_store");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockMemoryStoreListItem(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockMemoryStoreListItemFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockMemoryStoreListItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockMemoryStoreListItemFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockMemoryStoreListItem>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockMemoryStoreListItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockMemoryStoreListItem.FromRawUnchecked(rawData);
}
