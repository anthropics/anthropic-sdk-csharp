using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Models.Beta.MemoryStores.Memories;

namespace Anthropic.Models.Beta.Bedrock.MemoryStores.Memories;

/// <summary>
/// A page of results from [List Memories](https://platform.claude.com/docs/en/api/beta/memory_stores/memories/list).
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BedrockMemoryListPageResponse, BedrockMemoryListPageResponseFromRaw>)
)]
public sealed record class BedrockMemoryListPageResponse : JsonModel
{
    /// <summary>
    /// One page of results. Each item is either a `memory` object or, when `depth`
    /// was set, a `memory_prefix` rollup marker. Items are returned in a stable,
    /// server-defined order.
    /// </summary>
    public IReadOnlyList<BetaManagedAgentsMemoryListItem>? Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<BetaManagedAgentsMemoryListItem>>(
                "data"
            );
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("data");
                return;
            }

            this._rawData.Set<ImmutableArray<BetaManagedAgentsMemoryListItem>?>(
                "data",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The value to pass as `page` to get the next page, or `null` if there are
    /// no more results.
    /// </summary>
    public string? NextPage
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
        foreach (var item in this.Data ?? [])
        {
            item.Validate();
        }
        _ = this.NextPage;
    }

    public BedrockMemoryListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BedrockMemoryListPageResponse(
        BedrockMemoryListPageResponse bedrockMemoryListPageResponse
    )
        : base(bedrockMemoryListPageResponse) { }
#pragma warning restore CS8618

    public BedrockMemoryListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BedrockMemoryListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BedrockMemoryListPageResponseFromRaw.FromRawUnchecked"/>
    public static BedrockMemoryListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BedrockMemoryListPageResponseFromRaw : IFromRawJson<BedrockMemoryListPageResponse>
{
    /// <inheritdoc/>
    public BedrockMemoryListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BedrockMemoryListPageResponse.FromRawUnchecked(rawData);
}
