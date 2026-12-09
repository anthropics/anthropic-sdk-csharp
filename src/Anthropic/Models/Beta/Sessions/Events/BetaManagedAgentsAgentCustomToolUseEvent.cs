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
/// Event emitted when the agent calls a custom tool. When `evaluated_permission`
/// is present, act on it as soon as this event arrives, without waiting for `session.status_idle`:
/// on `allow`, run the tool and send `user.custom_tool_result`; on `ask`, send `user.tool_confirmation`;
/// on `deny`, do not run the tool. The session stays `running` while it has other
/// work to do, so an idle event for this call can come much later, or never. When
/// `evaluated_permission` is absent, no decision is shown and the server may have
/// refused the call: run it only once a `session.status_idle` lists its id in `stop_reason.event_ids`,
/// even if that takes a long time or never happens. In either case, the server can
/// close a call before the client answers it, for example at an interrupt: a result
/// for this event's id that the client did not send then appears on the thread that
/// made the call. The call is then over: do not start the tool, stop it if it is
/// running, and send nothing more for this id.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsAgentCustomToolUseEvent,
        BetaManagedAgentsAgentCustomToolUseEventFromRaw
    >)
)]
public sealed record class BetaManagedAgentsAgentCustomToolUseEvent : JsonModel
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
    /// Input parameters for the tool call.
    /// </summary>
    public required IReadOnlyDictionary<string, JsonElement> Input
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<FrozenDictionary<string, JsonElement>>("input");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, JsonElement>>(
                "input",
                FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Name of the custom tool being called.
    /// </summary>
    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// Timestamp when this tool use was processed.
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
    /// The server's permission decision for this call. allow: the call waits for
    /// the client to run the tool and send `user.custom_tool_result`. ask: the call
    /// waits for a `user.tool_confirmation` naming this event's id; if the client
    /// allows the call, it then runs the tool and sends `user.custom_tool_result`
    /// for the same id, and no new `agent.custom_tool_use` event comes for it. deny:
    /// the call is not for the client to run; the server closes it with an error
    /// result itself, and any result the client sends for this id has no effect.
    /// Can be absent, for example on events recorded before custom tools carried
    /// a permission policy. An absent value is not a decision, and the server may
    /// have refused the call: run such a call only once a `session.status_idle` lists
    /// its id in `stop_reason.event_ids`. If `evaluated_permission` is present,
    /// do not wait for an idle event.
    /// </summary>
    public ApiEnum<string, BetaManagedAgentsAgentEvaluatedPermission>? EvaluatedPermission
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, BetaManagedAgentsAgentEvaluatedPermission>
            >("evaluated_permission");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("evaluated_permission");
                return;
            }

            this._rawData.Set("evaluated_permission", value);
        }
    }

    /// <summary>
    /// Which resolved permission_policy produced evaluated_permission: always_allow,
    /// always_ask, or auto (with the server's per-invocation judgement). Absent when
    /// evaluated_permission is absent, and when the server refused the call before
    /// any policy applied (for example, the tool was removed from the session); such
    /// a refusal has evaluated_permission deny.
    /// </summary>
    public BetaManagedAgentsAgentToolEvaluation? Evaluation
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsAgentToolEvaluation>(
                "evaluation"
            );
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("evaluation");
                return;
            }

            this._rawData.Set("evaluation", value);
        }
    }

    /// <summary>
    /// When set, this event was cross-posted from a subagent's thread to surface
    /// its custom tool use on the primary thread's stream. Empty on the thread's
    /// own events. Informational only: the server routes the matching `user.custom_tool_result`
    /// by `custom_tool_use_id`, so clients do not send it back.
    /// </summary>
    public string? SessionThreadID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("session_thread_id");
        }
        init { this._rawData.Set("session_thread_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Input;
        _ = this.Name;
        _ = this.ProcessedAt;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("agent.custom_tool_use")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        this.EvaluatedPermission?.Validate();
        this.Evaluation?.Validate();
        _ = this.SessionThreadID;
    }

    public BetaManagedAgentsAgentCustomToolUseEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("agent.custom_tool_use");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsAgentCustomToolUseEvent(
        BetaManagedAgentsAgentCustomToolUseEvent betaManagedAgentsAgentCustomToolUseEvent
    )
        : base(betaManagedAgentsAgentCustomToolUseEvent) { }
#pragma warning restore CS8618

    public BetaManagedAgentsAgentCustomToolUseEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("agent.custom_tool_use");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsAgentCustomToolUseEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsAgentCustomToolUseEventFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsAgentCustomToolUseEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsAgentCustomToolUseEventFromRaw
    : IFromRawJson<BetaManagedAgentsAgentCustomToolUseEvent>
{
    /// <inheritdoc/>
    public BetaManagedAgentsAgentCustomToolUseEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsAgentCustomToolUseEvent.FromRawUnchecked(rawData);
}
