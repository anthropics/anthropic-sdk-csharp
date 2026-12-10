using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Threads;

/// <summary>
/// Paginated list of threads within a `session`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BedrockThreadListPageResponse, BedrockThreadListPageResponseFromRaw>)
)]
public sealed record class BedrockThreadListPageResponse : JsonModel
{
    /// <summary>
    /// Threads in the session, primary first then children in spawn order.
    /// </summary>
    public required IReadOnlyList<BetaManagedAgentsBedrockSessionThread> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaManagedAgentsBedrockSessionThread>
            >("data");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsBedrockSessionThread>>(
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

    public BedrockThreadListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BedrockThreadListPageResponse(
        BedrockThreadListPageResponse bedrockThreadListPageResponse
    )
        : base(bedrockThreadListPageResponse) { }
#pragma warning restore CS8618

    public BedrockThreadListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BedrockThreadListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BedrockThreadListPageResponseFromRaw.FromRawUnchecked"/>
    public static BedrockThreadListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BedrockThreadListPageResponse(IReadOnlyList<BetaManagedAgentsBedrockSessionThread> data)
        : this()
    {
        this.Data = data;
    }
}

class BedrockThreadListPageResponseFromRaw : IFromRawJson<BedrockThreadListPageResponse>
{
    /// <inheritdoc/>
    public BedrockThreadListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BedrockThreadListPageResponse.FromRawUnchecked(rawData);
}
