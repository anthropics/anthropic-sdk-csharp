using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Sessions;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// A mid-conversation system message event. Carries system-role content that is
/// appended to the session as a `role: "system"` turn.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockSystemMessageEvent,
        BetaManagedAgentsBedrockSystemMessageEventFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockSystemMessageEvent : JsonModel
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
    /// System content blocks. Text-only.
    /// </summary>
    public required IReadOnlyList<BetaManagedAgentsSystemContentBlock> Content
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaManagedAgentsSystemContentBlock>
            >("content");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsSystemContentBlock>>(
                "content",
                ImmutableArray.ToImmutableArray(value)
            );
        }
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
    /// Timestamp when this system message was processed. Omitted while the event
    /// is queued.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        foreach (var item in this.Content)
        {
            item.Validate();
        }
        this.SentBy?.Validate();
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("system.message")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.ProcessedAt;
    }

    public BetaManagedAgentsBedrockSystemMessageEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("system.message");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockSystemMessageEvent(
        BetaManagedAgentsBedrockSystemMessageEvent betaManagedAgentsBedrockSystemMessageEvent
    )
        : base(betaManagedAgentsBedrockSystemMessageEvent) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockSystemMessageEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("system.message");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockSystemMessageEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockSystemMessageEventFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockSystemMessageEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockSystemMessageEventFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockSystemMessageEvent>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockSystemMessageEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockSystemMessageEvent.FromRawUnchecked(rawData);
}
