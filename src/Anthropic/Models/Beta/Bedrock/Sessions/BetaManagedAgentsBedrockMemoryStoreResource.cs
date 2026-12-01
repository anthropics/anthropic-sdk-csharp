using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// A memory store attached to an agent session on Amazon Bedrock. `name` and `description`
/// are copied from the memory store when the session is created.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockMemoryStoreResource,
        BetaManagedAgentsBedrockMemoryStoreResourceFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockMemoryStoreResource : JsonModel
{
    /// <summary>
    /// Unique identifier of the resource.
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
    /// Access mode for the store. `read_write` if the request didn't set it.
    /// </summary>
    public required ApiEnum<string, Access> Access
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Access>>("access");
        }
        init { this._rawData.Set("access", value); }
    }

    /// <summary>
    /// When the resource was created.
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
    /// Description of the memory store when the session was created. Empty string
    /// when the store has none.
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
    /// Per-attachment guidance for the agent on how to use this store. Null if unset.
    /// </summary>
    public required string? Instructions
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("instructions");
        }
        init { this._rawData.Set("instructions", value); }
    }

    /// <summary>
    /// ID of the attached memory store (`memstore_...`).
    /// </summary>
    public required string MemoryStoreID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("memory_store_id");
        }
        init { this._rawData.Set("memory_store_id", value); }
    }

    /// <summary>
    /// Display name of the memory store when the session was created.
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
    /// When the resource was last updated.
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
        this.Access.Validate();
        _ = this.CreatedAt;
        _ = this.Description;
        _ = this.Instructions;
        _ = this.MemoryStoreID;
        _ = this.Name;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("memory_store")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.UpdatedAt;
    }

    public BetaManagedAgentsBedrockMemoryStoreResource()
    {
        this.Type = JsonSerializer.SerializeToElement("memory_store");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockMemoryStoreResource(
        BetaManagedAgentsBedrockMemoryStoreResource betaManagedAgentsBedrockMemoryStoreResource
    )
        : base(betaManagedAgentsBedrockMemoryStoreResource) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockMemoryStoreResource(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("memory_store");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockMemoryStoreResource(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockMemoryStoreResourceFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockMemoryStoreResource FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockMemoryStoreResourceFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockMemoryStoreResource>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockMemoryStoreResource FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockMemoryStoreResource.FromRawUnchecked(rawData);
}

/// <summary>
/// Access mode for the store. `read_write` if the request didn't set it.
/// </summary>
[JsonConverter(typeof(AccessConverter))]
public enum Access
{
    ReadWrite = 1111148852,
    ReadOnly = 1290307723,
}

sealed class AccessConverter : JsonConverter<Access>
{
    public override Access Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "read_write" => Access.ReadWrite,
            "read_only" => Access.ReadOnly,
            _ => (Access)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Access value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Access.ReadWrite => "read_write",
                Access.ReadOnly => "read_only",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
