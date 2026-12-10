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
/// A tool confirmation event that approves or denies a pending tool execution.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockUserToolConfirmationEvent,
        BetaManagedAgentsBedrockUserToolConfirmationEventFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockUserToolConfirmationEvent : JsonModel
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
    /// The confirmation result: 'allow' or 'deny'.
    /// </summary>
    public required ApiEnum<string, Result> Result
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Result>>("result");
        }
        init { this._rawData.Set("result", value); }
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
    /// The id of the `agent.tool_use`, `agent.mcp_tool_use` or `agent.custom_tool_use`
    /// event this confirmation answers. That event has `evaluated_permission` `ask`.
    /// A `session.status_idle` event's `stop_reason.event_ids` field can also list
    /// the id, but that event can come much later, or never.
    /// </summary>
    public required string ToolUseID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("tool_use_id");
        }
        init { this._rawData.Set("tool_use_id", value); }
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
    /// Message providing context for a 'deny' decision.
    /// </summary>
    public string? DenyMessage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("deny_message");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("deny_message");
                return;
            }

            this._rawData.Set("deny_message", value);
        }
    }

    /// <summary>
    /// Timestamp when the confirmation was processed. Omitted while the event is queued.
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
    /// Set by the server to the subagent thread this confirmation was routed to.
    /// Omitted when it was routed to the primary thread.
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
        this.Result.Validate();
        this.SentBy?.Validate();
        _ = this.ToolUseID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("user.tool_confirmation")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.DenyMessage;
        _ = this.ProcessedAt;
        _ = this.SessionThreadID;
    }

    public BetaManagedAgentsBedrockUserToolConfirmationEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("user.tool_confirmation");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockUserToolConfirmationEvent(
        BetaManagedAgentsBedrockUserToolConfirmationEvent betaManagedAgentsBedrockUserToolConfirmationEvent
    )
        : base(betaManagedAgentsBedrockUserToolConfirmationEvent) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockUserToolConfirmationEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("user.tool_confirmation");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockUserToolConfirmationEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockUserToolConfirmationEventFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockUserToolConfirmationEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockUserToolConfirmationEventFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockUserToolConfirmationEvent>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockUserToolConfirmationEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockUserToolConfirmationEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The confirmation result: 'allow' or 'deny'.
/// </summary>
[JsonConverter(typeof(ResultConverter))]
public enum Result
{
    Allow = 745158065,
    Deny = 1766852004,
}

sealed class ResultConverter : JsonConverter<Result>
{
    public override Result Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "allow" => Result.Allow,
            "deny" => Result.Deny,
            _ => (Result)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Result value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Result.Allow => "allow",
                Result.Deny => "deny",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
