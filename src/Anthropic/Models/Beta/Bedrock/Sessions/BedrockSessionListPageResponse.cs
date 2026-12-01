using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// Paginated list of sessions.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BedrockSessionListPageResponse,
        BedrockSessionListPageResponseFromRaw
    >)
)]
public sealed record class BedrockSessionListPageResponse : JsonModel
{
    /// <summary>
    /// List of sessions.
    /// </summary>
    public required IReadOnlyList<BetaManagedAgentsBedrockSessionListItem> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaManagedAgentsBedrockSessionListItem>
            >("data");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsBedrockSessionListItem>>(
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

    /// <summary>
    /// Opaque cursor for the previous page. Null or omitted on the first page. Pass
    /// as the `page` parameter to navigate backward.
    /// </summary>
    public string? PrevPage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("prev_page");
        }
        init { this._rawData.Set("prev_page", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Data)
        {
            item.Validate();
        }
        _ = this.NextPage;
        _ = this.PrevPage;
    }

    public BedrockSessionListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BedrockSessionListPageResponse(
        BedrockSessionListPageResponse bedrockSessionListPageResponse
    )
        : base(bedrockSessionListPageResponse) { }
#pragma warning restore CS8618

    public BedrockSessionListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BedrockSessionListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BedrockSessionListPageResponseFromRaw.FromRawUnchecked"/>
    public static BedrockSessionListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BedrockSessionListPageResponse(
        IReadOnlyList<BetaManagedAgentsBedrockSessionListItem> data
    )
        : this()
    {
        this.Data = data;
    }
}

class BedrockSessionListPageResponseFromRaw : IFromRawJson<BedrockSessionListPageResponse>
{
    /// <inheritdoc/>
    public BedrockSessionListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BedrockSessionListPageResponse.FromRawUnchecked(rawData);
}
