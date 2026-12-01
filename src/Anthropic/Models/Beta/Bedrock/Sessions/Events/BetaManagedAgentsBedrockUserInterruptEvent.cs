using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// An interrupt event that pauses agent execution and returns control to the user.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockUserInterruptEvent,
        BetaManagedAgentsBedrockUserInterruptEventFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockUserInterruptEvent : JsonModel
{
    /// <summary>
    /// Unique identifier for this event.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// The caller that sent this event. Null when no sender was recorded.
    /// </summary>
    public required BetaManagedAgentsCallerIdentity? SentBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsCallerIdentity>("sent_by");
        }
        init { this._rawData.Set("sent_by", value); }
    }

    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Timestamp when the interrupt was processed. Omitted while the event is queued.
    /// </summary>
    public DateTimeOffset? ProcessedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("processed_at");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("processed_at");
                return;
            }

            this._rawData.Set("processed_at", value);
        }
    }

    /// <summary>
    /// If absent, interrupts every non-archived thread in a multiagent session (or
    /// the primary alone in a single-agent session). If present, interrupts only
    /// the named thread.
    /// </summary>
    public string? SessionThreadID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("session_thread_id");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("session_thread_id");
                return;
            }

            this._rawData.Set("session_thread_id", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.SentBy?.Validate();
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("user.interrupt")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.ProcessedAt;
        _ = this.SessionThreadID;
    }

    public BetaManagedAgentsBedrockUserInterruptEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("user.interrupt");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockUserInterruptEvent(
        BetaManagedAgentsBedrockUserInterruptEvent betaManagedAgentsBedrockUserInterruptEvent
    )
        : base(betaManagedAgentsBedrockUserInterruptEvent) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockUserInterruptEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("user.interrupt");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockUserInterruptEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockUserInterruptEventFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockUserInterruptEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockUserInterruptEventFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockUserInterruptEvent>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockUserInterruptEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockUserInterruptEvent.FromRawUnchecked(rawData);
}
