using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Models.Beta.Bedrock.MemoryStores;

/// <summary>
/// A `memory_store` on Amazon Bedrock: a named container for agent memories. Attach
/// a store to a session via `resources[]`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockMemoryStore,
        BetaManagedAgentsBedrockMemoryStoreFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockMemoryStore : JsonModel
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
    /// Where the store's memories are kept. It never changes.
    /// </summary>
    public required BetaManagedAgentsMemoryStoreBackend Backend
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsMemoryStoreBackend>("backend");
        }
        init { this._rawData.Set("backend", value); }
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
    /// The caller that created the memory store. Null when no creator was recorded.
    /// </summary>
    public required BetaManagedAgentsCallerIdentity? CreatedBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsCallerIdentity>("created_by");
        }
        init { this._rawData.Set("created_by", value); }
    }

    /// <summary>
    /// Free-text description of what the store contains. Empty string when unset.
    /// </summary>
    public required string Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// Key-value pairs for your own use.
    /// </summary>
    public required IReadOnlyDictionary<string, string> Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<FrozenDictionary<string, string>>("metadata");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, string>>(
                "metadata",
                FrozenDictionary.ToFrozenDictionary(value)
            );
        }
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
        this.Backend.Validate();
        _ = this.CreatedAt;
        this.CreatedBy?.Validate();
        _ = this.Description;
        _ = this.Metadata;
        _ = this.Name;
        _ = this.ResourceArn;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("memory_store")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.UpdatedAt;
    }

    public BetaManagedAgentsBedrockMemoryStore()
    {
        this.Type = JsonSerializer.SerializeToElement("memory_store");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockMemoryStore(
        BetaManagedAgentsBedrockMemoryStore betaManagedAgentsBedrockMemoryStore
    )
        : base(betaManagedAgentsBedrockMemoryStore) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockMemoryStore(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("memory_store");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockMemoryStore(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockMemoryStoreFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockMemoryStore FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockMemoryStoreFromRaw : IFromRawJson<BetaManagedAgentsBedrockMemoryStore>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockMemoryStore FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockMemoryStore.FromRawUnchecked(rawData);
}
