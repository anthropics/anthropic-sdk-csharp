using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Bedrock.MemoryStores.MemoryVersions;

/// <summary>
/// A page of `memory_version` results, newest first.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BedrockMemoryVersionListPageResponse,
        BedrockMemoryVersionListPageResponseFromRaw
    >)
)]
public sealed record class BedrockMemoryVersionListPageResponse : JsonModel
{
    /// <summary>
    /// Memory versions on this page, newest first.
    /// </summary>
    public required IReadOnlyList<BetaManagedAgentsBedrockMemoryVersion> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaManagedAgentsBedrockMemoryVersion>
            >("data");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsBedrockMemoryVersion>>(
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

    public BedrockMemoryVersionListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BedrockMemoryVersionListPageResponse(
        BedrockMemoryVersionListPageResponse bedrockMemoryVersionListPageResponse
    )
        : base(bedrockMemoryVersionListPageResponse) { }
#pragma warning restore CS8618

    public BedrockMemoryVersionListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BedrockMemoryVersionListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BedrockMemoryVersionListPageResponseFromRaw.FromRawUnchecked"/>
    public static BedrockMemoryVersionListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BedrockMemoryVersionListPageResponseFromRaw
    : IFromRawJson<BedrockMemoryVersionListPageResponse>
{
    /// <inheritdoc/>
    public BedrockMemoryVersionListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BedrockMemoryVersionListPageResponse.FromRawUnchecked(rawData);
}
