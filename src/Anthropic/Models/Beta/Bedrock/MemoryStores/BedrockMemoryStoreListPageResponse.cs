using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Bedrock.MemoryStores;

/// <summary>
/// A page of `memory_store` results, newest first.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BedrockMemoryStoreListPageResponse,
        BedrockMemoryStoreListPageResponseFromRaw
    >)
)]
public sealed record class BedrockMemoryStoreListPageResponse : JsonModel
{
    /// <summary>
    /// Memory stores on this page, newest first.
    /// </summary>
    public required IReadOnlyList<BetaManagedAgentsBedrockMemoryStoreListItem> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaManagedAgentsBedrockMemoryStoreListItem>
            >("data");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsBedrockMemoryStoreListItem>>(
                "data",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Opaque cursor for the next page, or `null` if there are no more results.
    /// </summary>
    public required string? NextPage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("next_page");
        }
        init { this._rawData.Set("next_page", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Data)
        {
            item.Validate();
        }
        _ = this.NextPage;
    }

    public BedrockMemoryStoreListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BedrockMemoryStoreListPageResponse(
        BedrockMemoryStoreListPageResponse bedrockMemoryStoreListPageResponse
    )
        : base(bedrockMemoryStoreListPageResponse) { }
#pragma warning restore CS8618

    public BedrockMemoryStoreListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BedrockMemoryStoreListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BedrockMemoryStoreListPageResponseFromRaw.FromRawUnchecked"/>
    public static BedrockMemoryStoreListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BedrockMemoryStoreListPageResponseFromRaw : IFromRawJson<BedrockMemoryStoreListPageResponse>
{
    /// <inheritdoc/>
    public BedrockMemoryStoreListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BedrockMemoryStoreListPageResponse.FromRawUnchecked(rawData);
}
