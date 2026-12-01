using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Sessions;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// Union type for all event types in a session on Amazon Bedrock.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsBedrockSessionEventConverter))]
public record class BetaManagedAgentsBedrockSessionEvent : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public string ID
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent x => x.ID,
                BetaManagedAgentsBedrockUserInterruptEvent x => x.ID,
                BetaManagedAgentsBedrockUserToolConfirmationEvent x => x.ID,
                BetaManagedAgentsBedrockUserCustomToolResultEvent x => x.ID,
                BetaManagedAgentsBedrockUserDefineOutcomeEvent x => x.ID,
                BetaManagedAgentsUserToolResultEvent x => x.ID,
                BetaManagedAgentsBedrockSystemMessageEvent x => x.ID,
                BetaManagedAgentsAgentCustomToolUseEvent x => x.ID,
                BetaManagedAgentsAgentMessageEvent x => x.ID,
                BetaManagedAgentsAgentThinkingEvent x => x.ID,
                BetaManagedAgentsAgentMcpToolUseEvent x => x.ID,
                BetaManagedAgentsBedrockAgentMcpToolResultEvent x => x.ID,
                BetaManagedAgentsAgentToolUseEvent x => x.ID,
                BetaManagedAgentsBedrockAgentToolResultEvent x => x.ID,
                BetaManagedAgentsAgentThreadMessageReceivedEvent x => x.ID,
                BetaManagedAgentsAgentThreadMessageSentEvent x => x.ID,
                BetaManagedAgentsAgentThreadContextCompactedEvent x => x.ID,
                BetaManagedAgentsBedrockSessionErrorEvent x => x.ID,
                BetaManagedAgentsSessionStatusRescheduledEvent x => x.ID,
                BetaManagedAgentsSessionStatusRunningEvent x => x.ID,
                BetaManagedAgentsSessionStatusIdleEvent x => x.ID,
                BetaManagedAgentsSessionStatusTerminatedEvent x => x.ID,
                BetaManagedAgentsSessionThreadCreatedEvent x => x.ID,
                BetaManagedAgentsSessionThreadStatusRunningEvent x => x.ID,
                BetaManagedAgentsSessionThreadStatusIdleEvent x => x.ID,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent x => x.ID,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent x => x.ID,
                BetaManagedAgentsBedrockSessionUpdatedEvent x => x.ID,
                BetaManagedAgentsSessionDeletedEvent x => x.ID,
                BetaManagedAgentsSessionUsageEvent x => x.ID,
                BetaManagedAgentsBedrockAgentMcpElicitationEvent x => x.ID,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent x => x.ID,
                BetaManagedAgentsSpanModelRequestStartEvent x => x.ID,
                BetaManagedAgentsSpanModelRequestEndEvent x => x.ID,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent x => x.ID,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent x => x.ID,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent x => x.ID,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<string>(this.Json, "id"),
            };
        }
    }

    public BetaManagedAgentsCallerIdentity? SentBy
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent x => x.SentBy,
                BetaManagedAgentsBedrockUserInterruptEvent x => x.SentBy,
                BetaManagedAgentsBedrockUserToolConfirmationEvent x => x.SentBy,
                BetaManagedAgentsBedrockUserCustomToolResultEvent x => x.SentBy,
                BetaManagedAgentsBedrockUserDefineOutcomeEvent x => x.SentBy,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsBedrockSystemMessageEvent x => x.SentBy,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsBedrockAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsBedrockSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsBedrockSessionUpdatedEvent x => x.SentBy,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpElicitationEvent _ => null,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent x => x.SentBy,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                _ =>
                    WrappedJsonSerializer.GetNullableClassProperty<BetaManagedAgentsCallerIdentity>(
                        this.Json,
                        "sent_by"
                    ),
            };
        }
    }

    public ApiEnum<string, BetaManagedAgentsBedrockSessionEventTypeValue> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.UserMessage,
                BetaManagedAgentsBedrockUserInterruptEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.UserInterrupt,
                BetaManagedAgentsBedrockUserToolConfirmationEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.UserToolConfirmation,
                BetaManagedAgentsBedrockUserCustomToolResultEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.UserCustomToolResult,
                BetaManagedAgentsBedrockUserDefineOutcomeEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.UserDefineOutcome,
                BetaManagedAgentsUserToolResultEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.UserToolResult,
                BetaManagedAgentsBedrockSystemMessageEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.SystemMessage,
                BetaManagedAgentsAgentCustomToolUseEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.AgentCustomToolUse,
                BetaManagedAgentsAgentMessageEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.AgentMessage,
                BetaManagedAgentsAgentThinkingEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.AgentThinking,
                BetaManagedAgentsAgentMcpToolUseEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.AgentMcpToolUse,
                BetaManagedAgentsBedrockAgentMcpToolResultEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.AgentMcpToolResult,
                BetaManagedAgentsAgentToolUseEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.AgentToolUse,
                BetaManagedAgentsBedrockAgentToolResultEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.AgentToolResult,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.AgentThreadMessageReceived,
                BetaManagedAgentsAgentThreadMessageSentEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.AgentThreadMessageSent,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.AgentThreadContextCompacted,
                BetaManagedAgentsBedrockSessionErrorEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.SessionError,
                BetaManagedAgentsSessionStatusRescheduledEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusRescheduled,
                BetaManagedAgentsSessionStatusRunningEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusRunning,
                BetaManagedAgentsSessionStatusIdleEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusIdle,
                BetaManagedAgentsSessionStatusTerminatedEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusTerminated,
                BetaManagedAgentsSessionThreadCreatedEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadCreated,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusRunning,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusIdle,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusTerminated,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusRescheduled,
                BetaManagedAgentsBedrockSessionUpdatedEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.SessionUpdated,
                BetaManagedAgentsSessionDeletedEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.SessionDeleted,
                BetaManagedAgentsSessionUsageEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.SessionUsage,
                BetaManagedAgentsBedrockAgentMcpElicitationEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.AgentMcpElicitation,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.UserMcpElicitationResponse,
                BetaManagedAgentsSpanModelRequestStartEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.SpanModelRequestStart,
                BetaManagedAgentsSpanModelRequestEndEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.SpanModelRequestEnd,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.SpanOutcomeEvaluationStart,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.SpanOutcomeEvaluationOngoing,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ =>
                    BetaManagedAgentsBedrockSessionEventTypeValue.SpanOutcomeEvaluationEnd,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsBedrockSessionEventTypeValue>
                >(this.Json, "type"),
            };
        }
    }

    public DateTimeOffset? ProcessedAt
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent x => x.ProcessedAt,
                BetaManagedAgentsBedrockUserInterruptEvent x => x.ProcessedAt,
                BetaManagedAgentsBedrockUserToolConfirmationEvent x => x.ProcessedAt,
                BetaManagedAgentsBedrockUserCustomToolResultEvent x => x.ProcessedAt,
                BetaManagedAgentsBedrockUserDefineOutcomeEvent x => x.ProcessedAt,
                BetaManagedAgentsUserToolResultEvent x => x.ProcessedAt,
                BetaManagedAgentsBedrockSystemMessageEvent x => x.ProcessedAt,
                BetaManagedAgentsAgentCustomToolUseEvent x => x.ProcessedAt,
                BetaManagedAgentsAgentMessageEvent x => x.ProcessedAt,
                BetaManagedAgentsAgentThinkingEvent x => x.ProcessedAt,
                BetaManagedAgentsAgentMcpToolUseEvent x => x.ProcessedAt,
                BetaManagedAgentsBedrockAgentMcpToolResultEvent x => x.ProcessedAt,
                BetaManagedAgentsAgentToolUseEvent x => x.ProcessedAt,
                BetaManagedAgentsBedrockAgentToolResultEvent x => x.ProcessedAt,
                BetaManagedAgentsAgentThreadMessageReceivedEvent x => x.ProcessedAt,
                BetaManagedAgentsAgentThreadMessageSentEvent x => x.ProcessedAt,
                BetaManagedAgentsAgentThreadContextCompactedEvent x => x.ProcessedAt,
                BetaManagedAgentsBedrockSessionErrorEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionStatusRescheduledEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionStatusRunningEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionStatusIdleEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionStatusTerminatedEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionThreadCreatedEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionThreadStatusRunningEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionThreadStatusIdleEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent x => x.ProcessedAt,
                BetaManagedAgentsBedrockSessionUpdatedEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionDeletedEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionUsageEvent x => x.ProcessedAt,
                BetaManagedAgentsBedrockAgentMcpElicitationEvent x => x.ProcessedAt,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent x => x.ProcessedAt,
                BetaManagedAgentsSpanModelRequestStartEvent x => x.ProcessedAt,
                BetaManagedAgentsSpanModelRequestEndEvent x => x.ProcessedAt,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent x => x.ProcessedAt,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent x => x.ProcessedAt,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent x => x.ProcessedAt,
                _ => WrappedJsonSerializer.GetNullableStructProperty<DateTimeOffset>(
                    this.Json,
                    "processed_at"
                ),
            };
        }
    }

    public string? SessionThreadID
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent _ => null,
                BetaManagedAgentsBedrockUserInterruptEvent x => x.SessionThreadID,
                BetaManagedAgentsBedrockUserToolConfirmationEvent x => x.SessionThreadID,
                BetaManagedAgentsBedrockUserCustomToolResultEvent x => x.SessionThreadID,
                BetaManagedAgentsBedrockUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsUserToolResultEvent x => x.SessionThreadID,
                BetaManagedAgentsBedrockSystemMessageEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent x => x.SessionThreadID,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent x => x.SessionThreadID,
                BetaManagedAgentsBedrockAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent x => x.SessionThreadID,
                BetaManagedAgentsBedrockAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsBedrockSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent x => x.SessionThreadID,
                BetaManagedAgentsSessionThreadStatusRunningEvent x => x.SessionThreadID,
                BetaManagedAgentsSessionThreadStatusIdleEvent x => x.SessionThreadID,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent x => x.SessionThreadID,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent x => x.SessionThreadID,
                BetaManagedAgentsBedrockSessionUpdatedEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpElicitationEvent x => x.SessionThreadID,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent x => x.SessionThreadID,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "session_thread_id"
                ),
            };
        }
    }

    public string? ToolUseID
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent _ => null,
                BetaManagedAgentsBedrockUserInterruptEvent _ => null,
                BetaManagedAgentsBedrockUserToolConfirmationEvent x => x.ToolUseID,
                BetaManagedAgentsBedrockUserCustomToolResultEvent _ => null,
                BetaManagedAgentsBedrockUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsUserToolResultEvent x => x.ToolUseID,
                BetaManagedAgentsBedrockSystemMessageEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsBedrockAgentToolResultEvent x => x.ToolUseID,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsBedrockSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsBedrockSessionUpdatedEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpElicitationEvent _ => null,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "tool_use_id"
                ),
            };
        }
    }

    public bool? IsError
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent _ => null,
                BetaManagedAgentsBedrockUserInterruptEvent _ => null,
                BetaManagedAgentsBedrockUserToolConfirmationEvent _ => null,
                BetaManagedAgentsBedrockUserCustomToolResultEvent x => x.IsError,
                BetaManagedAgentsBedrockUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsUserToolResultEvent x => x.IsError,
                BetaManagedAgentsBedrockSystemMessageEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpToolResultEvent x => x.IsError,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsBedrockAgentToolResultEvent x => x.IsError,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsBedrockSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsBedrockSessionUpdatedEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpElicitationEvent _ => null,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent x => x.IsError,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<bool>(this.Json, "is_error"),
            };
        }
    }

    public string? OutcomeID
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent _ => null,
                BetaManagedAgentsBedrockUserInterruptEvent _ => null,
                BetaManagedAgentsBedrockUserToolConfirmationEvent _ => null,
                BetaManagedAgentsBedrockUserCustomToolResultEvent _ => null,
                BetaManagedAgentsBedrockUserDefineOutcomeEvent x => x.OutcomeID,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsBedrockSystemMessageEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsBedrockAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsBedrockSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsBedrockSessionUpdatedEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpElicitationEvent _ => null,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent x => x.OutcomeID,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent x => x.OutcomeID,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent x => x.OutcomeID,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "outcome_id"
                ),
            };
        }
    }

    public string? Name
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent _ => null,
                BetaManagedAgentsBedrockUserInterruptEvent _ => null,
                BetaManagedAgentsBedrockUserToolConfirmationEvent _ => null,
                BetaManagedAgentsBedrockUserCustomToolResultEvent _ => null,
                BetaManagedAgentsBedrockUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsBedrockSystemMessageEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent x => x.Name,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent x => x.Name,
                BetaManagedAgentsBedrockAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent x => x.Name,
                BetaManagedAgentsBedrockAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsBedrockSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsBedrockSessionUpdatedEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpElicitationEvent _ => null,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "name"),
            };
        }
    }

    public string? McpServerName
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent _ => null,
                BetaManagedAgentsBedrockUserInterruptEvent _ => null,
                BetaManagedAgentsBedrockUserToolConfirmationEvent _ => null,
                BetaManagedAgentsBedrockUserCustomToolResultEvent _ => null,
                BetaManagedAgentsBedrockUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsBedrockSystemMessageEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent x => x.McpServerName,
                BetaManagedAgentsBedrockAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsBedrockAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsBedrockSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsBedrockSessionUpdatedEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpElicitationEvent x => x.McpServerName,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "mcp_server_name"
                ),
            };
        }
    }

    public ApiEnum<string, BetaManagedAgentsAgentEvaluatedPermission>? EvaluatedPermission
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent _ => null,
                BetaManagedAgentsBedrockUserInterruptEvent _ => null,
                BetaManagedAgentsBedrockUserToolConfirmationEvent _ => null,
                BetaManagedAgentsBedrockUserCustomToolResultEvent _ => null,
                BetaManagedAgentsBedrockUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsBedrockSystemMessageEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent x => x.EvaluatedPermission,
                BetaManagedAgentsBedrockAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent x => x.EvaluatedPermission,
                BetaManagedAgentsBedrockAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsBedrockSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsBedrockSessionUpdatedEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpElicitationEvent _ => null,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<
                    ApiEnum<string, BetaManagedAgentsAgentEvaluatedPermission>
                >(this.Json, "evaluated_permission"),
            };
        }
    }

    public BetaManagedAgentsAgentToolEvaluation? Evaluation
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent _ => null,
                BetaManagedAgentsBedrockUserInterruptEvent _ => null,
                BetaManagedAgentsBedrockUserToolConfirmationEvent _ => null,
                BetaManagedAgentsBedrockUserCustomToolResultEvent _ => null,
                BetaManagedAgentsBedrockUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsBedrockSystemMessageEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent x => x.Evaluation,
                BetaManagedAgentsBedrockAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent x => x.Evaluation,
                BetaManagedAgentsBedrockAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsBedrockSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsBedrockSessionUpdatedEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpElicitationEvent _ => null,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                _ =>
                    WrappedJsonSerializer.GetNullableClassProperty<BetaManagedAgentsAgentToolEvaluation>(
                        this.Json,
                        "evaluation"
                    ),
            };
        }
    }

    public string? McpToolUseID
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent _ => null,
                BetaManagedAgentsBedrockUserInterruptEvent _ => null,
                BetaManagedAgentsBedrockUserToolConfirmationEvent _ => null,
                BetaManagedAgentsBedrockUserCustomToolResultEvent _ => null,
                BetaManagedAgentsBedrockUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsBedrockSystemMessageEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpToolResultEvent x => x.McpToolUseID,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsBedrockAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsBedrockSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsBedrockSessionUpdatedEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpElicitationEvent x => x.McpToolUseID,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "mcp_tool_use_id"
                ),
            };
        }
    }

    public BetaManagedAgentsSessionRefusalStopDetails? StopDetails
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent _ => null,
                BetaManagedAgentsBedrockUserInterruptEvent _ => null,
                BetaManagedAgentsBedrockUserToolConfirmationEvent _ => null,
                BetaManagedAgentsBedrockUserCustomToolResultEvent _ => null,
                BetaManagedAgentsBedrockUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsBedrockSystemMessageEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsBedrockAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsBedrockSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent x => x.StopDetails,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent x => x.StopDetails,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsBedrockSessionUpdatedEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpElicitationEvent _ => null,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                _ =>
                    WrappedJsonSerializer.GetNullableClassProperty<BetaManagedAgentsSessionRefusalStopDetails>(
                        this.Json,
                        "stop_details"
                    ),
            };
        }
    }

    public string? AgentName
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent _ => null,
                BetaManagedAgentsBedrockUserInterruptEvent _ => null,
                BetaManagedAgentsBedrockUserToolConfirmationEvent _ => null,
                BetaManagedAgentsBedrockUserCustomToolResultEvent _ => null,
                BetaManagedAgentsBedrockUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsBedrockSystemMessageEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsBedrockAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsBedrockSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent x => x.AgentName,
                BetaManagedAgentsSessionThreadStatusRunningEvent x => x.AgentName,
                BetaManagedAgentsSessionThreadStatusIdleEvent x => x.AgentName,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent x => x.AgentName,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent x => x.AgentName,
                BetaManagedAgentsBedrockSessionUpdatedEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpElicitationEvent _ => null,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "agent_name"
                ),
            };
        }
    }

    public BetaManagedAgentsBudgetLimit? Budget
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent _ => null,
                BetaManagedAgentsBedrockUserInterruptEvent _ => null,
                BetaManagedAgentsBedrockUserToolConfirmationEvent _ => null,
                BetaManagedAgentsBedrockUserCustomToolResultEvent _ => null,
                BetaManagedAgentsBedrockUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsBedrockSystemMessageEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsBedrockAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsBedrockSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsBedrockSessionUpdatedEvent x => x.Budget,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionUsageEvent x => x.Budget,
                BetaManagedAgentsBedrockAgentMcpElicitationEvent _ => null,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<BetaManagedAgentsBudgetLimit>(
                    this.Json,
                    "budget"
                ),
            };
        }
    }

    public int? Iteration
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent _ => null,
                BetaManagedAgentsBedrockUserInterruptEvent _ => null,
                BetaManagedAgentsBedrockUserToolConfirmationEvent _ => null,
                BetaManagedAgentsBedrockUserCustomToolResultEvent _ => null,
                BetaManagedAgentsBedrockUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsBedrockSystemMessageEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsBedrockAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsBedrockSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsBedrockSessionUpdatedEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsBedrockAgentMcpElicitationEvent _ => null,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent x => x.Iteration,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent x => x.Iteration,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent x => x.Iteration,
                _ => WrappedJsonSerializer.GetNullableStructProperty<int>(this.Json, "iteration"),
            };
        }
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockUserMessageEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockUserInterruptEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockUserToolConfirmationEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockUserCustomToolResultEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockUserDefineOutcomeEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsUserToolResultEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockSystemMessageEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsAgentCustomToolUseEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsAgentMessageEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsAgentThinkingEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsAgentMcpToolUseEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockAgentMcpToolResultEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsAgentToolUseEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockAgentToolResultEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsAgentThreadMessageReceivedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsAgentThreadMessageSentEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsAgentThreadContextCompactedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockSessionErrorEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionStatusRescheduledEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionStatusRunningEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionStatusIdleEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionStatusTerminatedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionThreadCreatedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionThreadStatusRunningEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionThreadStatusIdleEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionThreadStatusTerminatedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionThreadStatusRescheduledEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockSessionUpdatedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionDeletedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionUsageEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockAgentMcpElicitationEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockUserMcpElicitationResponseEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSpanModelRequestStartEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSpanModelRequestEndEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSpanOutcomeEvaluationStartEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSpanOutcomeEvaluationEndEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionEvent(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockUserMessageEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserMessage(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockUserMessageEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserMessage(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockUserMessageEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockUserMessageEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockUserInterruptEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserInterrupt(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockUserInterruptEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserInterrupt(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockUserInterruptEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockUserInterruptEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockUserToolConfirmationEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserToolConfirmation(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockUserToolConfirmationEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserToolConfirmation(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockUserToolConfirmationEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockUserToolConfirmationEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockUserCustomToolResultEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserCustomToolResult(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockUserCustomToolResultEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserCustomToolResult(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockUserCustomToolResultEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockUserCustomToolResultEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockUserDefineOutcomeEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserDefineOutcome(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockUserDefineOutcomeEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserDefineOutcome(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockUserDefineOutcomeEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockUserDefineOutcomeEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserToolResultEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserToolResult(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserToolResultEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserToolResult(
        [NotNullWhen(true)] out BetaManagedAgentsUserToolResultEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsUserToolResultEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockSystemMessageEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSystemMessage(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockSystemMessageEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSystemMessage(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockSystemMessageEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockSystemMessageEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsAgentCustomToolUseEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAgentCustomToolUse(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentCustomToolUseEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentCustomToolUse(
        [NotNullWhen(true)] out BetaManagedAgentsAgentCustomToolUseEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsAgentCustomToolUseEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsAgentMessageEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAgentMessage(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentMessageEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentMessage(
        [NotNullWhen(true)] out BetaManagedAgentsAgentMessageEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsAgentMessageEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsAgentThinkingEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAgentThinking(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentThinkingEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentThinking(
        [NotNullWhen(true)] out BetaManagedAgentsAgentThinkingEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsAgentThinkingEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsAgentMcpToolUseEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAgentMcpToolUse(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentMcpToolUseEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentMcpToolUse(
        [NotNullWhen(true)] out BetaManagedAgentsAgentMcpToolUseEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsAgentMcpToolUseEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockAgentMcpToolResultEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAgentMcpToolResult(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockAgentMcpToolResultEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentMcpToolResult(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockAgentMcpToolResultEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockAgentMcpToolResultEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsAgentToolUseEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAgentToolUse(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentToolUseEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentToolUse(
        [NotNullWhen(true)] out BetaManagedAgentsAgentToolUseEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsAgentToolUseEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockAgentToolResultEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAgentToolResult(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockAgentToolResultEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentToolResult(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockAgentToolResultEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockAgentToolResultEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsAgentThreadMessageReceivedEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAgentThreadMessageReceived(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentThreadMessageReceivedEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentThreadMessageReceived(
        [NotNullWhen(true)] out BetaManagedAgentsAgentThreadMessageReceivedEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsAgentThreadMessageReceivedEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsAgentThreadMessageSentEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAgentThreadMessageSent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentThreadMessageSentEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentThreadMessageSent(
        [NotNullWhen(true)] out BetaManagedAgentsAgentThreadMessageSentEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsAgentThreadMessageSentEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsAgentThreadContextCompactedEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAgentThreadContextCompacted(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentThreadContextCompactedEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentThreadContextCompacted(
        [NotNullWhen(true)] out BetaManagedAgentsAgentThreadContextCompactedEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsAgentThreadContextCompactedEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockSessionErrorEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickError(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockSessionErrorEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickError(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockSessionErrorEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockSessionErrorEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSessionStatusRescheduledEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSessionStatusRescheduled(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionStatusRescheduledEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionStatusRescheduled(
        [NotNullWhen(true)] out BetaManagedAgentsSessionStatusRescheduledEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsSessionStatusRescheduledEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSessionStatusRunningEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSessionStatusRunning(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionStatusRunningEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionStatusRunning(
        [NotNullWhen(true)] out BetaManagedAgentsSessionStatusRunningEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsSessionStatusRunningEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSessionStatusIdleEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSessionStatusIdle(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionStatusIdleEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionStatusIdle(
        [NotNullWhen(true)] out BetaManagedAgentsSessionStatusIdleEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsSessionStatusIdleEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSessionStatusTerminatedEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSessionStatusTerminated(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionStatusTerminatedEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionStatusTerminated(
        [NotNullWhen(true)] out BetaManagedAgentsSessionStatusTerminatedEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsSessionStatusTerminatedEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSessionThreadCreatedEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSessionThreadCreated(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionThreadCreatedEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionThreadCreated(
        [NotNullWhen(true)] out BetaManagedAgentsSessionThreadCreatedEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsSessionThreadCreatedEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSessionThreadStatusRunningEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSessionThreadStatusRunning(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionThreadStatusRunningEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionThreadStatusRunning(
        [NotNullWhen(true)] out BetaManagedAgentsSessionThreadStatusRunningEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsSessionThreadStatusRunningEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSessionThreadStatusIdleEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSessionThreadStatusIdle(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionThreadStatusIdleEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionThreadStatusIdle(
        [NotNullWhen(true)] out BetaManagedAgentsSessionThreadStatusIdleEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsSessionThreadStatusIdleEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSessionThreadStatusTerminatedEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSessionThreadStatusTerminated(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionThreadStatusTerminatedEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionThreadStatusTerminated(
        [NotNullWhen(true)] out BetaManagedAgentsSessionThreadStatusTerminatedEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsSessionThreadStatusTerminatedEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSessionThreadStatusRescheduledEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSessionThreadStatusRescheduled(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionThreadStatusRescheduledEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionThreadStatusRescheduled(
        [NotNullWhen(true)] out BetaManagedAgentsSessionThreadStatusRescheduledEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsSessionThreadStatusRescheduledEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockSessionUpdatedEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUpdated(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockSessionUpdatedEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUpdated(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockSessionUpdatedEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockSessionUpdatedEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSessionDeletedEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSessionDeleted(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionDeletedEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionDeleted(
        [NotNullWhen(true)] out BetaManagedAgentsSessionDeletedEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsSessionDeletedEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSessionUsageEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSessionUsage(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionUsageEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionUsage(
        [NotNullWhen(true)] out BetaManagedAgentsSessionUsageEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsSessionUsageEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockAgentMcpElicitationEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAgentMcpElicitation(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockAgentMcpElicitationEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentMcpElicitation(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockAgentMcpElicitationEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockAgentMcpElicitationEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockUserMcpElicitationResponseEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserMcpElicitationResponse(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockUserMcpElicitationResponseEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserMcpElicitationResponse(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockUserMcpElicitationResponseEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockUserMcpElicitationResponseEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSpanModelRequestStartEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSpanModelRequestStart(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSpanModelRequestStartEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSpanModelRequestStart(
        [NotNullWhen(true)] out BetaManagedAgentsSpanModelRequestStartEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsSpanModelRequestStartEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSpanModelRequestEndEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSpanModelRequestEnd(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSpanModelRequestEndEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSpanModelRequestEnd(
        [NotNullWhen(true)] out BetaManagedAgentsSpanModelRequestEndEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsSpanModelRequestEndEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSpanOutcomeEvaluationStartEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSpanOutcomeEvaluationStart(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSpanOutcomeEvaluationStartEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSpanOutcomeEvaluationStart(
        [NotNullWhen(true)] out BetaManagedAgentsSpanOutcomeEvaluationStartEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsSpanOutcomeEvaluationStartEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSpanOutcomeEvaluationOngoing(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSpanOutcomeEvaluationOngoing(
        [NotNullWhen(true)] out BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSpanOutcomeEvaluationEndEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSpanOutcomeEvaluationEnd(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSpanOutcomeEvaluationEndEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSpanOutcomeEvaluationEnd(
        [NotNullWhen(true)] out BetaManagedAgentsSpanOutcomeEvaluationEndEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsSpanOutcomeEvaluationEndEvent;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (BetaManagedAgentsBedrockUserMessageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockUserInterruptEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockUserToolConfirmationEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockUserCustomToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockUserDefineOutcomeEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockSystemMessageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentCustomToolUseEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentMessageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentThinkingEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentMcpToolUseEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockAgentMcpToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentToolUseEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockAgentToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentThreadMessageReceivedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentThreadMessageSentEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentThreadContextCompactedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockSessionErrorEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionStatusRescheduledEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionStatusRunningEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionStatusIdleEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionStatusTerminatedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionThreadCreatedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionThreadStatusRunningEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionThreadStatusIdleEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionThreadStatusTerminatedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionThreadStatusRescheduledEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockSessionUpdatedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionDeletedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionUsageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockAgentMcpElicitationEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockUserMcpElicitationResponseEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSpanModelRequestStartEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSpanModelRequestEndEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSpanOutcomeEvaluationStartEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSpanOutcomeEvaluationEndEvent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsBedrockUserMessageEvent> userMessage,
        Action<BetaManagedAgentsBedrockUserInterruptEvent> userInterrupt,
        Action<BetaManagedAgentsBedrockUserToolConfirmationEvent> userToolConfirmation,
        Action<BetaManagedAgentsBedrockUserCustomToolResultEvent> userCustomToolResult,
        Action<BetaManagedAgentsBedrockUserDefineOutcomeEvent> userDefineOutcome,
        Action<BetaManagedAgentsUserToolResultEvent> userToolResult,
        Action<BetaManagedAgentsBedrockSystemMessageEvent> systemMessage,
        Action<BetaManagedAgentsAgentCustomToolUseEvent> agentCustomToolUse,
        Action<BetaManagedAgentsAgentMessageEvent> agentMessage,
        Action<BetaManagedAgentsAgentThinkingEvent> agentThinking,
        Action<BetaManagedAgentsAgentMcpToolUseEvent> agentMcpToolUse,
        Action<BetaManagedAgentsBedrockAgentMcpToolResultEvent> agentMcpToolResult,
        Action<BetaManagedAgentsAgentToolUseEvent> agentToolUse,
        Action<BetaManagedAgentsBedrockAgentToolResultEvent> agentToolResult,
        Action<BetaManagedAgentsAgentThreadMessageReceivedEvent> agentThreadMessageReceived,
        Action<BetaManagedAgentsAgentThreadMessageSentEvent> agentThreadMessageSent,
        Action<BetaManagedAgentsAgentThreadContextCompactedEvent> agentThreadContextCompacted,
        Action<BetaManagedAgentsBedrockSessionErrorEvent> error,
        Action<BetaManagedAgentsSessionStatusRescheduledEvent> sessionStatusRescheduled,
        Action<BetaManagedAgentsSessionStatusRunningEvent> sessionStatusRunning,
        Action<BetaManagedAgentsSessionStatusIdleEvent> sessionStatusIdle,
        Action<BetaManagedAgentsSessionStatusTerminatedEvent> sessionStatusTerminated,
        Action<BetaManagedAgentsSessionThreadCreatedEvent> sessionThreadCreated,
        Action<BetaManagedAgentsSessionThreadStatusRunningEvent> sessionThreadStatusRunning,
        Action<BetaManagedAgentsSessionThreadStatusIdleEvent> sessionThreadStatusIdle,
        Action<BetaManagedAgentsSessionThreadStatusTerminatedEvent> sessionThreadStatusTerminated,
        Action<BetaManagedAgentsSessionThreadStatusRescheduledEvent> sessionThreadStatusRescheduled,
        Action<BetaManagedAgentsBedrockSessionUpdatedEvent> updated,
        Action<BetaManagedAgentsSessionDeletedEvent> sessionDeleted,
        Action<BetaManagedAgentsSessionUsageEvent> sessionUsage,
        Action<BetaManagedAgentsBedrockAgentMcpElicitationEvent> agentMcpElicitation,
        Action<BetaManagedAgentsBedrockUserMcpElicitationResponseEvent> userMcpElicitationResponse,
        Action<BetaManagedAgentsSpanModelRequestStartEvent> spanModelRequestStart,
        Action<BetaManagedAgentsSpanModelRequestEndEvent> spanModelRequestEnd,
        Action<BetaManagedAgentsSpanOutcomeEvaluationStartEvent> spanOutcomeEvaluationStart,
        Action<BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent> spanOutcomeEvaluationOngoing,
        Action<BetaManagedAgentsSpanOutcomeEvaluationEndEvent> spanOutcomeEvaluationEnd
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsBedrockUserMessageEvent value:
                userMessage(value);
                break;
            case BetaManagedAgentsBedrockUserInterruptEvent value:
                userInterrupt(value);
                break;
            case BetaManagedAgentsBedrockUserToolConfirmationEvent value:
                userToolConfirmation(value);
                break;
            case BetaManagedAgentsBedrockUserCustomToolResultEvent value:
                userCustomToolResult(value);
                break;
            case BetaManagedAgentsBedrockUserDefineOutcomeEvent value:
                userDefineOutcome(value);
                break;
            case BetaManagedAgentsUserToolResultEvent value:
                userToolResult(value);
                break;
            case BetaManagedAgentsBedrockSystemMessageEvent value:
                systemMessage(value);
                break;
            case BetaManagedAgentsAgentCustomToolUseEvent value:
                agentCustomToolUse(value);
                break;
            case BetaManagedAgentsAgentMessageEvent value:
                agentMessage(value);
                break;
            case BetaManagedAgentsAgentThinkingEvent value:
                agentThinking(value);
                break;
            case BetaManagedAgentsAgentMcpToolUseEvent value:
                agentMcpToolUse(value);
                break;
            case BetaManagedAgentsBedrockAgentMcpToolResultEvent value:
                agentMcpToolResult(value);
                break;
            case BetaManagedAgentsAgentToolUseEvent value:
                agentToolUse(value);
                break;
            case BetaManagedAgentsBedrockAgentToolResultEvent value:
                agentToolResult(value);
                break;
            case BetaManagedAgentsAgentThreadMessageReceivedEvent value:
                agentThreadMessageReceived(value);
                break;
            case BetaManagedAgentsAgentThreadMessageSentEvent value:
                agentThreadMessageSent(value);
                break;
            case BetaManagedAgentsAgentThreadContextCompactedEvent value:
                agentThreadContextCompacted(value);
                break;
            case BetaManagedAgentsBedrockSessionErrorEvent value:
                error(value);
                break;
            case BetaManagedAgentsSessionStatusRescheduledEvent value:
                sessionStatusRescheduled(value);
                break;
            case BetaManagedAgentsSessionStatusRunningEvent value:
                sessionStatusRunning(value);
                break;
            case BetaManagedAgentsSessionStatusIdleEvent value:
                sessionStatusIdle(value);
                break;
            case BetaManagedAgentsSessionStatusTerminatedEvent value:
                sessionStatusTerminated(value);
                break;
            case BetaManagedAgentsSessionThreadCreatedEvent value:
                sessionThreadCreated(value);
                break;
            case BetaManagedAgentsSessionThreadStatusRunningEvent value:
                sessionThreadStatusRunning(value);
                break;
            case BetaManagedAgentsSessionThreadStatusIdleEvent value:
                sessionThreadStatusIdle(value);
                break;
            case BetaManagedAgentsSessionThreadStatusTerminatedEvent value:
                sessionThreadStatusTerminated(value);
                break;
            case BetaManagedAgentsSessionThreadStatusRescheduledEvent value:
                sessionThreadStatusRescheduled(value);
                break;
            case BetaManagedAgentsBedrockSessionUpdatedEvent value:
                updated(value);
                break;
            case BetaManagedAgentsSessionDeletedEvent value:
                sessionDeleted(value);
                break;
            case BetaManagedAgentsSessionUsageEvent value:
                sessionUsage(value);
                break;
            case BetaManagedAgentsBedrockAgentMcpElicitationEvent value:
                agentMcpElicitation(value);
                break;
            case BetaManagedAgentsBedrockUserMcpElicitationResponseEvent value:
                userMcpElicitationResponse(value);
                break;
            case BetaManagedAgentsSpanModelRequestStartEvent value:
                spanModelRequestStart(value);
                break;
            case BetaManagedAgentsSpanModelRequestEndEvent value:
                spanModelRequestEnd(value);
                break;
            case BetaManagedAgentsSpanOutcomeEvaluationStartEvent value:
                spanOutcomeEvaluationStart(value);
                break;
            case BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent value:
                spanOutcomeEvaluationOngoing(value);
                break;
            case BetaManagedAgentsSpanOutcomeEvaluationEndEvent value:
                spanOutcomeEvaluationEnd(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsBedrockSessionEvent"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (BetaManagedAgentsBedrockUserMessageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockUserInterruptEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockUserToolConfirmationEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockUserCustomToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockUserDefineOutcomeEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockSystemMessageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentCustomToolUseEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentMessageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentThinkingEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentMcpToolUseEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockAgentMcpToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentToolUseEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockAgentToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentThreadMessageReceivedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentThreadMessageSentEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentThreadContextCompactedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockSessionErrorEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionStatusRescheduledEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionStatusRunningEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionStatusIdleEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionStatusTerminatedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionThreadCreatedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionThreadStatusRunningEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionThreadStatusIdleEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionThreadStatusTerminatedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionThreadStatusRescheduledEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockSessionUpdatedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionDeletedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionUsageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockAgentMcpElicitationEvent value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockUserMcpElicitationResponseEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSpanModelRequestStartEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSpanModelRequestEndEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSpanOutcomeEvaluationStartEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSpanOutcomeEvaluationEndEvent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsBedrockUserMessageEvent, T> userMessage,
        Func<BetaManagedAgentsBedrockUserInterruptEvent, T> userInterrupt,
        Func<BetaManagedAgentsBedrockUserToolConfirmationEvent, T> userToolConfirmation,
        Func<BetaManagedAgentsBedrockUserCustomToolResultEvent, T> userCustomToolResult,
        Func<BetaManagedAgentsBedrockUserDefineOutcomeEvent, T> userDefineOutcome,
        Func<BetaManagedAgentsUserToolResultEvent, T> userToolResult,
        Func<BetaManagedAgentsBedrockSystemMessageEvent, T> systemMessage,
        Func<BetaManagedAgentsAgentCustomToolUseEvent, T> agentCustomToolUse,
        Func<BetaManagedAgentsAgentMessageEvent, T> agentMessage,
        Func<BetaManagedAgentsAgentThinkingEvent, T> agentThinking,
        Func<BetaManagedAgentsAgentMcpToolUseEvent, T> agentMcpToolUse,
        Func<BetaManagedAgentsBedrockAgentMcpToolResultEvent, T> agentMcpToolResult,
        Func<BetaManagedAgentsAgentToolUseEvent, T> agentToolUse,
        Func<BetaManagedAgentsBedrockAgentToolResultEvent, T> agentToolResult,
        Func<BetaManagedAgentsAgentThreadMessageReceivedEvent, T> agentThreadMessageReceived,
        Func<BetaManagedAgentsAgentThreadMessageSentEvent, T> agentThreadMessageSent,
        Func<BetaManagedAgentsAgentThreadContextCompactedEvent, T> agentThreadContextCompacted,
        Func<BetaManagedAgentsBedrockSessionErrorEvent, T> error,
        Func<BetaManagedAgentsSessionStatusRescheduledEvent, T> sessionStatusRescheduled,
        Func<BetaManagedAgentsSessionStatusRunningEvent, T> sessionStatusRunning,
        Func<BetaManagedAgentsSessionStatusIdleEvent, T> sessionStatusIdle,
        Func<BetaManagedAgentsSessionStatusTerminatedEvent, T> sessionStatusTerminated,
        Func<BetaManagedAgentsSessionThreadCreatedEvent, T> sessionThreadCreated,
        Func<BetaManagedAgentsSessionThreadStatusRunningEvent, T> sessionThreadStatusRunning,
        Func<BetaManagedAgentsSessionThreadStatusIdleEvent, T> sessionThreadStatusIdle,
        Func<BetaManagedAgentsSessionThreadStatusTerminatedEvent, T> sessionThreadStatusTerminated,
        Func<
            BetaManagedAgentsSessionThreadStatusRescheduledEvent,
            T
        > sessionThreadStatusRescheduled,
        Func<BetaManagedAgentsBedrockSessionUpdatedEvent, T> updated,
        Func<BetaManagedAgentsSessionDeletedEvent, T> sessionDeleted,
        Func<BetaManagedAgentsSessionUsageEvent, T> sessionUsage,
        Func<BetaManagedAgentsBedrockAgentMcpElicitationEvent, T> agentMcpElicitation,
        Func<BetaManagedAgentsBedrockUserMcpElicitationResponseEvent, T> userMcpElicitationResponse,
        Func<BetaManagedAgentsSpanModelRequestStartEvent, T> spanModelRequestStart,
        Func<BetaManagedAgentsSpanModelRequestEndEvent, T> spanModelRequestEnd,
        Func<BetaManagedAgentsSpanOutcomeEvaluationStartEvent, T> spanOutcomeEvaluationStart,
        Func<BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent, T> spanOutcomeEvaluationOngoing,
        Func<BetaManagedAgentsSpanOutcomeEvaluationEndEvent, T> spanOutcomeEvaluationEnd
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsBedrockUserMessageEvent value => userMessage(value),
            BetaManagedAgentsBedrockUserInterruptEvent value => userInterrupt(value),
            BetaManagedAgentsBedrockUserToolConfirmationEvent value => userToolConfirmation(value),
            BetaManagedAgentsBedrockUserCustomToolResultEvent value => userCustomToolResult(value),
            BetaManagedAgentsBedrockUserDefineOutcomeEvent value => userDefineOutcome(value),
            BetaManagedAgentsUserToolResultEvent value => userToolResult(value),
            BetaManagedAgentsBedrockSystemMessageEvent value => systemMessage(value),
            BetaManagedAgentsAgentCustomToolUseEvent value => agentCustomToolUse(value),
            BetaManagedAgentsAgentMessageEvent value => agentMessage(value),
            BetaManagedAgentsAgentThinkingEvent value => agentThinking(value),
            BetaManagedAgentsAgentMcpToolUseEvent value => agentMcpToolUse(value),
            BetaManagedAgentsBedrockAgentMcpToolResultEvent value => agentMcpToolResult(value),
            BetaManagedAgentsAgentToolUseEvent value => agentToolUse(value),
            BetaManagedAgentsBedrockAgentToolResultEvent value => agentToolResult(value),
            BetaManagedAgentsAgentThreadMessageReceivedEvent value => agentThreadMessageReceived(
                value
            ),
            BetaManagedAgentsAgentThreadMessageSentEvent value => agentThreadMessageSent(value),
            BetaManagedAgentsAgentThreadContextCompactedEvent value => agentThreadContextCompacted(
                value
            ),
            BetaManagedAgentsBedrockSessionErrorEvent value => error(value),
            BetaManagedAgentsSessionStatusRescheduledEvent value => sessionStatusRescheduled(value),
            BetaManagedAgentsSessionStatusRunningEvent value => sessionStatusRunning(value),
            BetaManagedAgentsSessionStatusIdleEvent value => sessionStatusIdle(value),
            BetaManagedAgentsSessionStatusTerminatedEvent value => sessionStatusTerminated(value),
            BetaManagedAgentsSessionThreadCreatedEvent value => sessionThreadCreated(value),
            BetaManagedAgentsSessionThreadStatusRunningEvent value => sessionThreadStatusRunning(
                value
            ),
            BetaManagedAgentsSessionThreadStatusIdleEvent value => sessionThreadStatusIdle(value),
            BetaManagedAgentsSessionThreadStatusTerminatedEvent value =>
                sessionThreadStatusTerminated(value),
            BetaManagedAgentsSessionThreadStatusRescheduledEvent value =>
                sessionThreadStatusRescheduled(value),
            BetaManagedAgentsBedrockSessionUpdatedEvent value => updated(value),
            BetaManagedAgentsSessionDeletedEvent value => sessionDeleted(value),
            BetaManagedAgentsSessionUsageEvent value => sessionUsage(value),
            BetaManagedAgentsBedrockAgentMcpElicitationEvent value => agentMcpElicitation(value),
            BetaManagedAgentsBedrockUserMcpElicitationResponseEvent value =>
                userMcpElicitationResponse(value),
            BetaManagedAgentsSpanModelRequestStartEvent value => spanModelRequestStart(value),
            BetaManagedAgentsSpanModelRequestEndEvent value => spanModelRequestEnd(value),
            BetaManagedAgentsSpanOutcomeEvaluationStartEvent value => spanOutcomeEvaluationStart(
                value
            ),
            BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent value =>
                spanOutcomeEvaluationOngoing(value),
            BetaManagedAgentsSpanOutcomeEvaluationEndEvent value => spanOutcomeEvaluationEnd(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsBedrockSessionEvent"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockUserMessageEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockUserInterruptEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockUserToolConfirmationEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockUserCustomToolResultEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockUserDefineOutcomeEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsUserToolResultEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockSystemMessageEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsAgentCustomToolUseEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsAgentMessageEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsAgentThinkingEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsAgentMcpToolUseEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockAgentMcpToolResultEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsAgentToolUseEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockAgentToolResultEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsAgentThreadMessageReceivedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsAgentThreadMessageSentEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsAgentThreadContextCompactedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockSessionErrorEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionStatusRescheduledEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionStatusRunningEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionStatusIdleEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionStatusTerminatedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionThreadCreatedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionThreadStatusRunningEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionThreadStatusIdleEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionThreadStatusTerminatedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionThreadStatusRescheduledEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockSessionUpdatedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionDeletedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSessionUsageEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockAgentMcpElicitationEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsBedrockUserMcpElicitationResponseEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSpanModelRequestStartEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSpanModelRequestEndEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSpanOutcomeEvaluationStartEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionEvent(
        BetaManagedAgentsSpanOutcomeEvaluationEndEvent value
    ) => new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsBedrockSessionEvent"
            );
        }
        this.Switch(
            (userMessage) => userMessage.Validate(),
            (userInterrupt) => userInterrupt.Validate(),
            (userToolConfirmation) => userToolConfirmation.Validate(),
            (userCustomToolResult) => userCustomToolResult.Validate(),
            (userDefineOutcome) => userDefineOutcome.Validate(),
            (userToolResult) => userToolResult.Validate(),
            (systemMessage) => systemMessage.Validate(),
            (agentCustomToolUse) => agentCustomToolUse.Validate(),
            (agentMessage) => agentMessage.Validate(),
            (agentThinking) => agentThinking.Validate(),
            (agentMcpToolUse) => agentMcpToolUse.Validate(),
            (agentMcpToolResult) => agentMcpToolResult.Validate(),
            (agentToolUse) => agentToolUse.Validate(),
            (agentToolResult) => agentToolResult.Validate(),
            (agentThreadMessageReceived) => agentThreadMessageReceived.Validate(),
            (agentThreadMessageSent) => agentThreadMessageSent.Validate(),
            (agentThreadContextCompacted) => agentThreadContextCompacted.Validate(),
            (error) => error.Validate(),
            (sessionStatusRescheduled) => sessionStatusRescheduled.Validate(),
            (sessionStatusRunning) => sessionStatusRunning.Validate(),
            (sessionStatusIdle) => sessionStatusIdle.Validate(),
            (sessionStatusTerminated) => sessionStatusTerminated.Validate(),
            (sessionThreadCreated) => sessionThreadCreated.Validate(),
            (sessionThreadStatusRunning) => sessionThreadStatusRunning.Validate(),
            (sessionThreadStatusIdle) => sessionThreadStatusIdle.Validate(),
            (sessionThreadStatusTerminated) => sessionThreadStatusTerminated.Validate(),
            (sessionThreadStatusRescheduled) => sessionThreadStatusRescheduled.Validate(),
            (updated) => updated.Validate(),
            (sessionDeleted) => sessionDeleted.Validate(),
            (sessionUsage) => sessionUsage.Validate(),
            (agentMcpElicitation) => agentMcpElicitation.Validate(),
            (userMcpElicitationResponse) => userMcpElicitationResponse.Validate(),
            (spanModelRequestStart) => spanModelRequestStart.Validate(),
            (spanModelRequestEnd) => spanModelRequestEnd.Validate(),
            (spanOutcomeEvaluationStart) => spanOutcomeEvaluationStart.Validate(),
            (spanOutcomeEvaluationOngoing) => spanOutcomeEvaluationOngoing.Validate(),
            (spanOutcomeEvaluationEnd) => spanOutcomeEvaluationEnd.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsBedrockSessionEvent? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    internal override bool OwnsJson() => this._element.OwnsJson(this.Value);

    internal void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options) =>
        this._element.WriteTo(this.Value, writer, options);

    int VariantIndex()
    {
        return this.Value switch
        {
            BetaManagedAgentsBedrockUserMessageEvent _ => 0,
            BetaManagedAgentsBedrockUserInterruptEvent _ => 1,
            BetaManagedAgentsBedrockUserToolConfirmationEvent _ => 2,
            BetaManagedAgentsBedrockUserCustomToolResultEvent _ => 3,
            BetaManagedAgentsBedrockUserDefineOutcomeEvent _ => 4,
            BetaManagedAgentsUserToolResultEvent _ => 5,
            BetaManagedAgentsBedrockSystemMessageEvent _ => 6,
            BetaManagedAgentsAgentCustomToolUseEvent _ => 7,
            BetaManagedAgentsAgentMessageEvent _ => 8,
            BetaManagedAgentsAgentThinkingEvent _ => 9,
            BetaManagedAgentsAgentMcpToolUseEvent _ => 10,
            BetaManagedAgentsBedrockAgentMcpToolResultEvent _ => 11,
            BetaManagedAgentsAgentToolUseEvent _ => 12,
            BetaManagedAgentsBedrockAgentToolResultEvent _ => 13,
            BetaManagedAgentsAgentThreadMessageReceivedEvent _ => 14,
            BetaManagedAgentsAgentThreadMessageSentEvent _ => 15,
            BetaManagedAgentsAgentThreadContextCompactedEvent _ => 16,
            BetaManagedAgentsBedrockSessionErrorEvent _ => 17,
            BetaManagedAgentsSessionStatusRescheduledEvent _ => 18,
            BetaManagedAgentsSessionStatusRunningEvent _ => 19,
            BetaManagedAgentsSessionStatusIdleEvent _ => 20,
            BetaManagedAgentsSessionStatusTerminatedEvent _ => 21,
            BetaManagedAgentsSessionThreadCreatedEvent _ => 22,
            BetaManagedAgentsSessionThreadStatusRunningEvent _ => 23,
            BetaManagedAgentsSessionThreadStatusIdleEvent _ => 24,
            BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => 25,
            BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => 26,
            BetaManagedAgentsBedrockSessionUpdatedEvent _ => 27,
            BetaManagedAgentsSessionDeletedEvent _ => 28,
            BetaManagedAgentsSessionUsageEvent _ => 29,
            BetaManagedAgentsBedrockAgentMcpElicitationEvent _ => 30,
            BetaManagedAgentsBedrockUserMcpElicitationResponseEvent _ => 31,
            BetaManagedAgentsSpanModelRequestStartEvent _ => 32,
            BetaManagedAgentsSpanModelRequestEndEvent _ => 33,
            BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => 34,
            BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => 35,
            BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => 36,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsBedrockSessionEventConverter
    : JsonConverter<BetaManagedAgentsBedrockSessionEvent>
{
    public override BetaManagedAgentsBedrockSessionEvent? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        string? type;
        try
        {
            type = element.GetProperty("type").GetString();
        }
        catch
        {
            type = null;
        }

        switch (type)
        {
            case "user.message":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserMessageEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "user.interrupt":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserInterruptEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "user.tool_confirmation":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserToolConfirmationEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "user.custom_tool_result":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserCustomToolResultEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "user.define_outcome":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserDefineOutcomeEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "user.tool_result":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsUserToolResultEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "system.message":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockSystemMessageEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "agent.custom_tool_use":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsAgentCustomToolUseEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "agent.message":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsAgentMessageEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "agent.thinking":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsAgentThinkingEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "agent.mcp_tool_use":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsAgentMcpToolUseEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "agent.mcp_tool_result":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgentMcpToolResultEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "agent.tool_use":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsAgentToolUseEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "agent.tool_result":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgentToolResultEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "agent.thread_message_received":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsAgentThreadMessageReceivedEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "agent.thread_message_sent":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsAgentThreadMessageSentEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "agent.thread_context_compacted":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsAgentThreadContextCompactedEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "session.error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionErrorEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "session.status_rescheduled":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSessionStatusRescheduledEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "session.status_running":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSessionStatusRunningEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "session.status_idle":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSessionStatusIdleEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "session.status_terminated":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSessionStatusTerminatedEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "session.thread_created":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSessionThreadCreatedEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "session.thread_status_running":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSessionThreadStatusRunningEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "session.thread_status_idle":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSessionThreadStatusIdleEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "session.thread_status_terminated":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSessionThreadStatusTerminatedEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "session.thread_status_rescheduled":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSessionThreadStatusRescheduledEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "session.updated":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionUpdatedEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "session.deleted":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSessionDeletedEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "session.usage":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSessionUsageEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "agent.mcp_elicitation":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgentMcpElicitationEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "user.mcp_elicitation_response":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserMcpElicitationResponseEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "span.model_request_start":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSpanModelRequestStartEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "span.model_request_end":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSpanModelRequestEndEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "span.outcome_evaluation_start":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSpanOutcomeEvaluationStartEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "span.outcome_evaluation_ongoing":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "span.outcome_evaluation_end":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSpanOutcomeEvaluationEndEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            default:
            {
                return new BetaManagedAgentsBedrockSessionEvent(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockSessionEvent value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsBedrockSessionEventTypeValueConverter))]
public enum BetaManagedAgentsBedrockSessionEventTypeValue
{
    UserMessage = 1141805294,
    UserInterrupt = 1549801020,
    UserToolConfirmation = 1860202315,
    UserCustomToolResult = 649671870,
    UserDefineOutcome = 292363930,
    UserToolResult = 2066679433,
    SystemMessage = 668319283,
    AgentCustomToolUse = 2109902850,
    AgentMessage = 1316618648,
    AgentThinking = 1864550341,
    AgentMcpToolUse = 2117364737,
    AgentMcpToolResult = 1085461425,
    AgentToolUse = 338034116,
    AgentToolResult = 241267149,
    AgentThreadMessageReceived = 1326995350,
    AgentThreadMessageSent = 1490315933,
    AgentThreadContextCompacted = 1637490055,
    SessionError = 915392937,
    SessionStatusRescheduled = 916496568,
    SessionStatusRunning = 628108249,
    SessionStatusIdle = 1726157771,
    SessionStatusTerminated = 1810919773,
    SessionThreadCreated = 1170057047,
    SessionThreadStatusRunning = 490351154,
    SessionThreadStatusIdle = 456142501,
    SessionThreadStatusTerminated = 1908028861,
    SessionThreadStatusRescheduled = 1855693284,
    SessionUpdated = 1590819447,
    SessionDeleted = 1615115741,
    SessionUsage = 1631885665,
    AgentMcpElicitation = 1794756265,
    UserMcpElicitationResponse = 1485303173,
    SpanModelRequestStart = 1533406719,
    SpanModelRequestEnd = 1072079851,
    SpanOutcomeEvaluationStart = 2051242780,
    SpanOutcomeEvaluationOngoing = 792946511,
    SpanOutcomeEvaluationEnd = 288397751,
}

sealed class BetaManagedAgentsBedrockSessionEventTypeValueConverter
    : JsonConverter<BetaManagedAgentsBedrockSessionEventTypeValue>
{
    public override BetaManagedAgentsBedrockSessionEventTypeValue Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user.message" => BetaManagedAgentsBedrockSessionEventTypeValue.UserMessage,
            "user.interrupt" => BetaManagedAgentsBedrockSessionEventTypeValue.UserInterrupt,
            "user.tool_confirmation" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.UserToolConfirmation,
            "user.custom_tool_result" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.UserCustomToolResult,
            "user.define_outcome" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.UserDefineOutcome,
            "user.tool_result" => BetaManagedAgentsBedrockSessionEventTypeValue.UserToolResult,
            "system.message" => BetaManagedAgentsBedrockSessionEventTypeValue.SystemMessage,
            "agent.custom_tool_use" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.AgentCustomToolUse,
            "agent.message" => BetaManagedAgentsBedrockSessionEventTypeValue.AgentMessage,
            "agent.thinking" => BetaManagedAgentsBedrockSessionEventTypeValue.AgentThinking,
            "agent.mcp_tool_use" => BetaManagedAgentsBedrockSessionEventTypeValue.AgentMcpToolUse,
            "agent.mcp_tool_result" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.AgentMcpToolResult,
            "agent.tool_use" => BetaManagedAgentsBedrockSessionEventTypeValue.AgentToolUse,
            "agent.tool_result" => BetaManagedAgentsBedrockSessionEventTypeValue.AgentToolResult,
            "agent.thread_message_received" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.AgentThreadMessageReceived,
            "agent.thread_message_sent" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.AgentThreadMessageSent,
            "agent.thread_context_compacted" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.AgentThreadContextCompacted,
            "session.error" => BetaManagedAgentsBedrockSessionEventTypeValue.SessionError,
            "session.status_rescheduled" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusRescheduled,
            "session.status_running" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusRunning,
            "session.status_idle" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusIdle,
            "session.status_terminated" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusTerminated,
            "session.thread_created" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadCreated,
            "session.thread_status_running" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusRunning,
            "session.thread_status_idle" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusIdle,
            "session.thread_status_terminated" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusTerminated,
            "session.thread_status_rescheduled" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusRescheduled,
            "session.updated" => BetaManagedAgentsBedrockSessionEventTypeValue.SessionUpdated,
            "session.deleted" => BetaManagedAgentsBedrockSessionEventTypeValue.SessionDeleted,
            "session.usage" => BetaManagedAgentsBedrockSessionEventTypeValue.SessionUsage,
            "agent.mcp_elicitation" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.AgentMcpElicitation,
            "user.mcp_elicitation_response" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.UserMcpElicitationResponse,
            "span.model_request_start" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.SpanModelRequestStart,
            "span.model_request_end" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.SpanModelRequestEnd,
            "span.outcome_evaluation_start" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.SpanOutcomeEvaluationStart,
            "span.outcome_evaluation_ongoing" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.SpanOutcomeEvaluationOngoing,
            "span.outcome_evaluation_end" =>
                BetaManagedAgentsBedrockSessionEventTypeValue.SpanOutcomeEvaluationEnd,
            _ => (BetaManagedAgentsBedrockSessionEventTypeValue)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockSessionEventTypeValue value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockSessionEventTypeValue.UserMessage => "user.message",
                BetaManagedAgentsBedrockSessionEventTypeValue.UserInterrupt => "user.interrupt",
                BetaManagedAgentsBedrockSessionEventTypeValue.UserToolConfirmation =>
                    "user.tool_confirmation",
                BetaManagedAgentsBedrockSessionEventTypeValue.UserCustomToolResult =>
                    "user.custom_tool_result",
                BetaManagedAgentsBedrockSessionEventTypeValue.UserDefineOutcome =>
                    "user.define_outcome",
                BetaManagedAgentsBedrockSessionEventTypeValue.UserToolResult => "user.tool_result",
                BetaManagedAgentsBedrockSessionEventTypeValue.SystemMessage => "system.message",
                BetaManagedAgentsBedrockSessionEventTypeValue.AgentCustomToolUse =>
                    "agent.custom_tool_use",
                BetaManagedAgentsBedrockSessionEventTypeValue.AgentMessage => "agent.message",
                BetaManagedAgentsBedrockSessionEventTypeValue.AgentThinking => "agent.thinking",
                BetaManagedAgentsBedrockSessionEventTypeValue.AgentMcpToolUse =>
                    "agent.mcp_tool_use",
                BetaManagedAgentsBedrockSessionEventTypeValue.AgentMcpToolResult =>
                    "agent.mcp_tool_result",
                BetaManagedAgentsBedrockSessionEventTypeValue.AgentToolUse => "agent.tool_use",
                BetaManagedAgentsBedrockSessionEventTypeValue.AgentToolResult =>
                    "agent.tool_result",
                BetaManagedAgentsBedrockSessionEventTypeValue.AgentThreadMessageReceived =>
                    "agent.thread_message_received",
                BetaManagedAgentsBedrockSessionEventTypeValue.AgentThreadMessageSent =>
                    "agent.thread_message_sent",
                BetaManagedAgentsBedrockSessionEventTypeValue.AgentThreadContextCompacted =>
                    "agent.thread_context_compacted",
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionError => "session.error",
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusRescheduled =>
                    "session.status_rescheduled",
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusRunning =>
                    "session.status_running",
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusIdle =>
                    "session.status_idle",
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusTerminated =>
                    "session.status_terminated",
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadCreated =>
                    "session.thread_created",
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusRunning =>
                    "session.thread_status_running",
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusIdle =>
                    "session.thread_status_idle",
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusTerminated =>
                    "session.thread_status_terminated",
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusRescheduled =>
                    "session.thread_status_rescheduled",
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionUpdated => "session.updated",
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionDeleted => "session.deleted",
                BetaManagedAgentsBedrockSessionEventTypeValue.SessionUsage => "session.usage",
                BetaManagedAgentsBedrockSessionEventTypeValue.AgentMcpElicitation =>
                    "agent.mcp_elicitation",
                BetaManagedAgentsBedrockSessionEventTypeValue.UserMcpElicitationResponse =>
                    "user.mcp_elicitation_response",
                BetaManagedAgentsBedrockSessionEventTypeValue.SpanModelRequestStart =>
                    "span.model_request_start",
                BetaManagedAgentsBedrockSessionEventTypeValue.SpanModelRequestEnd =>
                    "span.model_request_end",
                BetaManagedAgentsBedrockSessionEventTypeValue.SpanOutcomeEvaluationStart =>
                    "span.outcome_evaluation_start",
                BetaManagedAgentsBedrockSessionEventTypeValue.SpanOutcomeEvaluationOngoing =>
                    "span.outcome_evaluation_ongoing",
                BetaManagedAgentsBedrockSessionEventTypeValue.SpanOutcomeEvaluationEnd =>
                    "span.outcome_evaluation_end",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
