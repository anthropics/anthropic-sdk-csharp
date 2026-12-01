using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.MemoryStores;

/// <summary>
/// The service manages the memories. You supply no S3 bucket, and nothing is mounted
/// in the sandbox.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsManagedMemoryStoreBackend,
        BetaManagedAgentsManagedMemoryStoreBackendFromRaw
    >)
)]
public sealed record class BetaManagedAgentsManagedMemoryStoreBackend : JsonModel
{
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("managed")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsManagedMemoryStoreBackend()
    {
        this.Type = JsonSerializer.SerializeToElement("managed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsManagedMemoryStoreBackend(
        BetaManagedAgentsManagedMemoryStoreBackend betaManagedAgentsManagedMemoryStoreBackend
    )
        : base(betaManagedAgentsManagedMemoryStoreBackend) { }
#pragma warning restore CS8618

    public BetaManagedAgentsManagedMemoryStoreBackend(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("managed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsManagedMemoryStoreBackend(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsManagedMemoryStoreBackendFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsManagedMemoryStoreBackend FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsManagedMemoryStoreBackendFromRaw
    : IFromRawJson<BetaManagedAgentsManagedMemoryStoreBackend>
{
    /// <inheritdoc/>
    public BetaManagedAgentsManagedMemoryStoreBackend FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsManagedMemoryStoreBackend.FromRawUnchecked(rawData);
}
