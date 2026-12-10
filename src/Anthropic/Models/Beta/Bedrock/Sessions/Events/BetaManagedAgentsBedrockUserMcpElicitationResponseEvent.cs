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
/// An answer to an `agent.mcp_elicitation`, as the service returns it. The event
/// list holds only the answer that the service applied. The response to your send-events
/// request holds this event for every answer, even for an answer that the service
/// did not apply.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockUserMcpElicitationResponseEvent,
        BetaManagedAgentsBedrockUserMcpElicitationResponseEventFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockUserMcpElicitationResponseEvent : JsonModel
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
    /// The id of the `agent.mcp_elicitation` event that this answers.
    /// </summary>
    public required string McpElicitationID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("mcp_elicitation_id");
        }
        init { this._rawData.Set("mcp_elicitation_id", value); }
    }

    /// <summary>
    /// Timestamp when the service applied the answer. Null until then, so it is always
    /// null in the response to your send-events request.
    /// </summary>
    public required DateTimeOffset? ProcessedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("processed_at");
        }
        init { this._rawData.Set("processed_at", value); }
    }

    /// <summary>
    /// The answer. More types can be added: if you read a type that you do not recognize,
    /// treat the elicitation as answered.
    /// </summary>
    public required BetaManagedAgentsBedrockMcpElicitationResponse Response
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsBedrockMcpElicitationResponse>(
                "response"
            );
        }
        init { this._rawData.Set("response", value); }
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

    /// <summary>
    /// The id of the child thread that waited. Null if the primary thread made the
    /// call. It can also be null in the response to your send-events request, for
    /// an answer that the service did not apply. This event is in the primary thread's stream.
    /// </summary>
    public required string? SessionThreadID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("session_thread_id");
        }
        init { this._rawData.Set("session_thread_id", value); }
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.McpElicitationID;
        _ = this.ProcessedAt;
        this.Response.Validate();
        this.SentBy?.Validate();
        _ = this.SessionThreadID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("user.mcp_elicitation_response")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsBedrockUserMcpElicitationResponseEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("user.mcp_elicitation_response");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockUserMcpElicitationResponseEvent(
        BetaManagedAgentsBedrockUserMcpElicitationResponseEvent betaManagedAgentsBedrockUserMcpElicitationResponseEvent
    )
        : base(betaManagedAgentsBedrockUserMcpElicitationResponseEvent) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockUserMcpElicitationResponseEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("user.mcp_elicitation_response");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockUserMcpElicitationResponseEvent(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockUserMcpElicitationResponseEventFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockUserMcpElicitationResponseEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockUserMcpElicitationResponseEventFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockUserMcpElicitationResponseEvent>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockUserMcpElicitationResponseEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockUserMcpElicitationResponseEvent.FromRawUnchecked(rawData);
}
