using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions.Events;

/// <summary>
/// An event that approves or denies the agent's pending request to read a skill
/// from an MCP server.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsUserMcpSkillConfirmationEvent,
        BetaManagedAgentsUserMcpSkillConfirmationEventFromRaw
    >)
)]
public sealed record class BetaManagedAgentsUserMcpSkillConfirmationEvent : JsonModel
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
    /// Whether the read was allowed or denied.
    /// </summary>
    public required BetaManagedAgentsMcpSkillDecision Decision
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsMcpSkillDecision>("decision");
        }
        init { this._rawData.Set("decision", value); }
    }

    /// <summary>
    /// The id of the `agent.mcp_skill_read` event this confirmation answers. That
    /// event has `evaluated_permission` `ask`.
    /// </summary>
    public required string McpSkillReadID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("mcp_skill_read_id");
        }
        init { this._rawData.Set("mcp_skill_read_id", value); }
    }

    /// <summary>
    /// Timestamp when the confirmation was processed. Null while it is queued.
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
    /// The subagent thread this confirmation was routed to. Null when it was routed
    /// to the primary thread.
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
        this.Decision.Validate();
        _ = this.McpSkillReadID;
        _ = this.ProcessedAt;
        _ = this.SessionThreadID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("user.mcp_skill_confirmation")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsUserMcpSkillConfirmationEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("user.mcp_skill_confirmation");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsUserMcpSkillConfirmationEvent(
        BetaManagedAgentsUserMcpSkillConfirmationEvent betaManagedAgentsUserMcpSkillConfirmationEvent
    )
        : base(betaManagedAgentsUserMcpSkillConfirmationEvent) { }
#pragma warning restore CS8618

    public BetaManagedAgentsUserMcpSkillConfirmationEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("user.mcp_skill_confirmation");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsUserMcpSkillConfirmationEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsUserMcpSkillConfirmationEventFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsUserMcpSkillConfirmationEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsUserMcpSkillConfirmationEventFromRaw
    : IFromRawJson<BetaManagedAgentsUserMcpSkillConfirmationEvent>
{
    /// <inheritdoc/>
    public BetaManagedAgentsUserMcpSkillConfirmationEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsUserMcpSkillConfirmationEvent.FromRawUnchecked(rawData);
}
