using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Events = Anthropic.Models.Beta.Bedrock.Sessions.Events;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Threads.Events;

/// <summary>
/// Paginated list of events for a single thread within a `session`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BedrockEventListPageResponse, BedrockEventListPageResponseFromRaw>)
)]
public sealed record class BedrockEventListPageResponse : JsonModel
{
    /// <summary>
    /// Events for the thread, ordered by `processed_at`.
    /// </summary>
    public required IReadOnlyList<Events::BetaManagedAgentsBedrockSessionEvent> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<Events::BetaManagedAgentsBedrockSessionEvent>
            >("data");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Events::BetaManagedAgentsBedrockSessionEvent>>(
                "data",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Opaque cursor for the next page. Omitted when there are no more results.
    /// </summary>
    public string? NextPage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("next_page");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("next_page");
                return;
            }

            this._rawData.Set("next_page", value);
        }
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

    public BedrockEventListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BedrockEventListPageResponse(BedrockEventListPageResponse bedrockEventListPageResponse)
        : base(bedrockEventListPageResponse) { }
#pragma warning restore CS8618

    public BedrockEventListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BedrockEventListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BedrockEventListPageResponseFromRaw.FromRawUnchecked"/>
    public static BedrockEventListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BedrockEventListPageResponse(
        IReadOnlyList<Events::BetaManagedAgentsBedrockSessionEvent> data
    )
        : this()
    {
        this.Data = data;
    }
}

class BedrockEventListPageResponseFromRaw : IFromRawJson<BedrockEventListPageResponse>
{
    /// <inheritdoc/>
    public BedrockEventListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BedrockEventListPageResponse.FromRawUnchecked(rawData);
}
