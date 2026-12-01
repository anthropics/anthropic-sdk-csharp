using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Bedrock.Agents.Versions;

/// <summary>
/// Paginated list of agent versions.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BedrockVersionListPageResponse,
        BedrockVersionListPageResponseFromRaw
    >)
)]
public sealed record class BedrockVersionListPageResponse : JsonModel
{
    /// <summary>
    /// Agent versions.
    /// </summary>
    public required IReadOnlyList<BetaManagedAgentsBedrockAgentListItem> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaManagedAgentsBedrockAgentListItem>
            >("data");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsBedrockAgentListItem>>(
                "data",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Opaque cursor for the next page. Null or omitted when there are no more results.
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
        foreach (var item in this.Data)
        {
            item.Validate();
        }
        _ = this.NextPage;
    }

    public BedrockVersionListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BedrockVersionListPageResponse(
        BedrockVersionListPageResponse bedrockVersionListPageResponse
    )
        : base(bedrockVersionListPageResponse) { }
#pragma warning restore CS8618

    public BedrockVersionListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BedrockVersionListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BedrockVersionListPageResponseFromRaw.FromRawUnchecked"/>
    public static BedrockVersionListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BedrockVersionListPageResponse(IReadOnlyList<BetaManagedAgentsBedrockAgentListItem> data)
        : this()
    {
        this.Data = data;
    }
}

class BedrockVersionListPageResponseFromRaw : IFromRawJson<BedrockVersionListPageResponse>
{
    /// <inheritdoc/>
    public BedrockVersionListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BedrockVersionListPageResponse.FromRawUnchecked(rawData);
}
