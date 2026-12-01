using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// A memory store attached to a `session`, as the list of sessions on Amazon Bedrock
/// returns it: the type tag and the two IDs only. Retrieve the session to read the
/// resource's other fields.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockSessionListItemMemoryStoreResource,
        BetaManagedAgentsBedrockSessionListItemMemoryStoreResourceFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockSessionListItemMemoryStoreResource : JsonModel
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
        _ = this.MemoryStoreID;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("memory_store")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsBedrockSessionListItemMemoryStoreResource()
    {
        this.Type = JsonSerializer.SerializeToElement("memory_store");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockSessionListItemMemoryStoreResource(
        BetaManagedAgentsBedrockSessionListItemMemoryStoreResource betaManagedAgentsBedrockSessionListItemMemoryStoreResource
    )
        : base(betaManagedAgentsBedrockSessionListItemMemoryStoreResource) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockSessionListItemMemoryStoreResource(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("memory_store");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockSessionListItemMemoryStoreResource(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockSessionListItemMemoryStoreResourceFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockSessionListItemMemoryStoreResource FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockSessionListItemMemoryStoreResourceFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockSessionListItemMemoryStoreResource>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockSessionListItemMemoryStoreResource FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockSessionListItemMemoryStoreResource.FromRawUnchecked(rawData);
}
