using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// Paginated list of agents.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BedrockAgentListPageResponse, BedrockAgentListPageResponseFromRaw>)
)]
public sealed record class BedrockAgentListPageResponse : JsonModel
{
    /// <summary>
    /// List of agents.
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

    public BedrockAgentListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BedrockAgentListPageResponse(BedrockAgentListPageResponse bedrockAgentListPageResponse)
        : base(bedrockAgentListPageResponse) { }
#pragma warning restore CS8618

    public BedrockAgentListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BedrockAgentListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BedrockAgentListPageResponseFromRaw.FromRawUnchecked"/>
    public static BedrockAgentListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BedrockAgentListPageResponse(IReadOnlyList<BetaManagedAgentsBedrockAgentListItem> data)
        : this()
    {
        this.Data = data;
    }
}

class BedrockAgentListPageResponseFromRaw : IFromRawJson<BedrockAgentListPageResponse>
{
    /// <inheritdoc/>
    public BedrockAgentListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BedrockAgentListPageResponse.FromRawUnchecked(rawData);
}
