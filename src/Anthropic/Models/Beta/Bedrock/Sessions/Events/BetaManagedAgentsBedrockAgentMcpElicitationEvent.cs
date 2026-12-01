using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// An MCP server needs a person to act before it can finish a tool call, for example
/// to sign in or give consent at a link. MCP calls this an elicitation. The person
/// is the one who signed in through an identity provider and created the session:
/// the `person_actor` in the session's `created_by`. The service sends this event
/// only on a session that a person created and whose agent names a gateway that takes
/// the person's token. On any other session, for example one whose `created_by`
/// is a `role_actor`, a tool call whose MCP server asks ends with an error result.
///
/// <para>Show the request to the person, then send a `user.mcp_elicitation_response`
/// event. Until then, or until a `user.interrupt` reaches the thread, the call waits.
/// Such an interrupt ends the tool call with an error result, and the service applies
/// no answer after it. The wait has no default answer and no time limit, but you
/// can answer only while the session accepts events: a terminated or archived session
/// accepts none. If the person needs a new link, send `accept`. A new link comes
/// only if the MCP server asks again.</para>
///
/// <para>Act on this event when it arrives. Do not wait for `session.status_idle`,
/// which comes only when every thread is idle. The `session.thread_status_idle`
/// event of the waiting thread has `stop_reason.type` `requires_action`, and its
/// `stop_reason.event_ids` holds this event's id.</para>
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockAgentMcpElicitationEvent,
        BetaManagedAgentsBedrockAgentMcpElicitationEventFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockAgentMcpElicitationEvent : JsonModel
{
    /// <summary>
    /// Identifier for this event. A child thread's event has two copies, one in each
    /// stream, with the same id. A `user.mcp_elicitation_response` names it in `mcp_elicitation_id`.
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
    /// Name of the MCP server that asks. It is the same name as on the `agent.mcp_tool_use`
    /// event of the waiting call, and it names an entry of `mcp_servers` on the
    /// agent whose thread made the call.
    /// </summary>
    public required string McpServerName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("mcp_server_name");
        }
        init { this._rawData.Set("mcp_server_name", value); }
    }

    /// <summary>
    /// The id of the `agent.mcp_tool_use` event of the waiting call. That event
    /// has the tool's name. If a child thread made the call, that event may be in
    /// the child thread's stream and not in the primary thread's stream. On the primary
    /// thread's copy of this event, `session_thread_id` names that thread.
    /// </summary>
    public required string McpToolUseID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("mcp_tool_use_id");
        }
        init { this._rawData.Set("mcp_tool_use_id", value); }
    }

    /// <summary>
    /// Timestamp when this event was processed.
    /// </summary>
    public required DateTimeOffset ProcessedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("processed_at");
        }
        init { this._rawData.Set("processed_at", value); }
    }

    /// <summary>
    /// What the MCP server asks the person to do.
    /// </summary>
    public required BetaManagedAgentsBedrockMcpElicitationRequest Request
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsBedrockMcpElicitationRequest>(
                "request"
            );
        }
        init { this._rawData.Set("request", value); }
    }

    /// <summary>
    /// The id of the child thread that made the call. It has a value only on the
    /// copy of this event in the primary thread's stream. Null on the child thread's
    /// own stream, and when the primary thread made the call. Both copies have the
    /// same `id`, so answer once.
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
        _ = this.McpServerName;
        _ = this.McpToolUseID;
        _ = this.ProcessedAt;
        this.Request.Validate();
        _ = this.SessionThreadID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("agent.mcp_elicitation")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsBedrockAgentMcpElicitationEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("agent.mcp_elicitation");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockAgentMcpElicitationEvent(
        BetaManagedAgentsBedrockAgentMcpElicitationEvent betaManagedAgentsBedrockAgentMcpElicitationEvent
    )
        : base(betaManagedAgentsBedrockAgentMcpElicitationEvent) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockAgentMcpElicitationEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("agent.mcp_elicitation");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockAgentMcpElicitationEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockAgentMcpElicitationEventFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockAgentMcpElicitationEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockAgentMcpElicitationEventFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockAgentMcpElicitationEvent>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockAgentMcpElicitationEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockAgentMcpElicitationEvent.FromRawUnchecked(rawData);
}
