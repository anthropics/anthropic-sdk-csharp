using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// Events that were successfully sent to the session.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsSendBedrockSessionEvents,
        BetaManagedAgentsSendBedrockSessionEventsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsSendBedrockSessionEvents : JsonModel
{
    /// <summary>
    /// Sent events
    /// </summary>
    public required IReadOnlyList<BetaManagedAgentsBedrockInputEvent> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaManagedAgentsBedrockInputEvent>
            >("data");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsBedrockInputEvent>>(
                "data",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Data)
        {
            item.Validate();
        }
    }

    public BetaManagedAgentsSendBedrockSessionEvents() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsSendBedrockSessionEvents(
        BetaManagedAgentsSendBedrockSessionEvents betaManagedAgentsSendBedrockSessionEvents
    )
        : base(betaManagedAgentsSendBedrockSessionEvents) { }
#pragma warning restore CS8618

    public BetaManagedAgentsSendBedrockSessionEvents(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsSendBedrockSessionEvents(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsSendBedrockSessionEventsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsSendBedrockSessionEvents FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaManagedAgentsSendBedrockSessionEvents(
        IReadOnlyList<BetaManagedAgentsBedrockInputEvent> data
    )
        : this()
    {
        this.Data = data;
    }
}

class BetaManagedAgentsSendBedrockSessionEventsFromRaw
    : IFromRawJson<BetaManagedAgentsSendBedrockSessionEvents>
{
    /// <inheritdoc/>
    public BetaManagedAgentsSendBedrockSessionEvents FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsSendBedrockSessionEvents.FromRawUnchecked(rawData);
}
