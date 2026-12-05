using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;
using Anthropic.Models.Beta.Sessions;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Threads;

/// <summary>
/// Server-sent event in a single thread's stream.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsStreamBedrockSessionThreadEventsConverter))]
public record class BetaManagedAgentsStreamBedrockSessionThreadEvents : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public string? ID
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
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "id"),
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
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
                _ =>
                    WrappedJsonSerializer.GetNullableClassProperty<BetaManagedAgentsCallerIdentity>(
                        this.Json,
                        "sent_by"
                    ),
            };
        }
    }

    public ApiEnum<string, BetaManagedAgentsStreamBedrockSessionThreadEventsType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockUserMessageEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserMessage,
                BetaManagedAgentsBedrockUserInterruptEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserInterrupt,
                BetaManagedAgentsBedrockUserToolConfirmationEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserToolConfirmation,
                BetaManagedAgentsBedrockUserCustomToolResultEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserCustomToolResult,
                BetaManagedAgentsBedrockUserDefineOutcomeEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserDefineOutcome,
                BetaManagedAgentsUserToolResultEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserToolResult,
                BetaManagedAgentsBedrockSystemMessageEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.SystemMessage,
                BetaManagedAgentsAgentCustomToolUseEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentCustomToolUse,
                BetaManagedAgentsAgentMessageEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMessage,
                BetaManagedAgentsAgentThinkingEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThinking,
                BetaManagedAgentsAgentMcpToolUseEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMcpToolUse,
                BetaManagedAgentsBedrockAgentMcpToolResultEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMcpToolResult,
                BetaManagedAgentsAgentToolUseEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentToolUse,
                BetaManagedAgentsBedrockAgentToolResultEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentToolResult,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThreadMessageReceived,
                BetaManagedAgentsAgentThreadMessageSentEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThreadMessageSent,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThreadContextCompacted,
                BetaManagedAgentsBedrockSessionErrorEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionError,
                BetaManagedAgentsSessionStatusRescheduledEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusRescheduled,
                BetaManagedAgentsSessionStatusRunningEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusRunning,
                BetaManagedAgentsSessionStatusIdleEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusIdle,
                BetaManagedAgentsSessionStatusTerminatedEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusTerminated,
                BetaManagedAgentsSessionThreadCreatedEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadCreated,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusRunning,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusIdle,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusTerminated,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusRescheduled,
                BetaManagedAgentsBedrockSessionUpdatedEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionUpdated,
                BetaManagedAgentsSessionDeletedEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionDeleted,
                BetaManagedAgentsSessionUsageEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionUsage,
                BetaManagedAgentsBedrockAgentMcpElicitationEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMcpElicitation,
                BetaManagedAgentsBedrockUserMcpElicitationResponseEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserMcpElicitationResponse,
                BetaManagedAgentsSpanModelRequestStartEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanModelRequestStart,
                BetaManagedAgentsSpanModelRequestEndEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanModelRequestEnd,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanOutcomeEvaluationStart,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanOutcomeEvaluationOngoing,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanOutcomeEvaluationEnd,
                BetaManagedAgentsStartEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.EventStart,
                BetaManagedAgentsDeltaEvent _ =>
                    BetaManagedAgentsStreamBedrockSessionThreadEventsType.EventDelta,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsStreamBedrockSessionThreadEventsType>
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
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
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
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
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
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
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
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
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
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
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
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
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
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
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
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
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
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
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
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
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
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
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
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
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
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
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
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<int>(this.Json, "iteration"),
            };
        }
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockUserMessageEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockUserInterruptEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockUserToolConfirmationEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockUserCustomToolResultEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockUserDefineOutcomeEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsUserToolResultEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockSystemMessageEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsAgentCustomToolUseEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsAgentMessageEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsAgentThinkingEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsAgentMcpToolUseEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockAgentMcpToolResultEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsAgentToolUseEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockAgentToolResultEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsAgentThreadMessageReceivedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsAgentThreadMessageSentEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsAgentThreadContextCompactedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockSessionErrorEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionStatusRescheduledEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionStatusRunningEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionStatusIdleEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionStatusTerminatedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionThreadCreatedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionThreadStatusRunningEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionThreadStatusIdleEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionThreadStatusTerminatedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionThreadStatusRescheduledEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockSessionUpdatedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionDeletedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionUsageEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockAgentMcpElicitationEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockUserMcpElicitationResponseEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSpanModelRequestStartEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSpanModelRequestEndEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSpanOutcomeEvaluationStartEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSpanOutcomeEvaluationEndEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsStartEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsDeltaEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamBedrockSessionThreadEvents(JsonElement element)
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
    /// if (instance.TryPickBedrockUserMessageEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockUserMessageEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBedrockUserMessageEvent(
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
    /// if (instance.TryPickBedrockUserInterruptEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockUserInterruptEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBedrockUserInterruptEvent(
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
    /// if (instance.TryPickBedrockUserToolConfirmationEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockUserToolConfirmationEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBedrockUserToolConfirmationEvent(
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
    /// if (instance.TryPickBedrockUserCustomToolResultEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockUserCustomToolResultEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBedrockUserCustomToolResultEvent(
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
    /// if (instance.TryPickBedrockUserDefineOutcomeEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockUserDefineOutcomeEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBedrockUserDefineOutcomeEvent(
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
    /// if (instance.TryPickUserToolResultEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserToolResultEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserToolResultEvent(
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
    /// if (instance.TryPickBedrockSystemMessageEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockSystemMessageEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBedrockSystemMessageEvent(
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
    /// if (instance.TryPickAgentCustomToolUseEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentCustomToolUseEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentCustomToolUseEvent(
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
    /// if (instance.TryPickAgentMessageEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentMessageEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentMessageEvent(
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
    /// if (instance.TryPickAgentThinkingEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentThinkingEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentThinkingEvent(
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
    /// if (instance.TryPickAgentMcpToolUseEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentMcpToolUseEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentMcpToolUseEvent(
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
    /// if (instance.TryPickBedrockAgentMcpToolResultEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockAgentMcpToolResultEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBedrockAgentMcpToolResultEvent(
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
    /// if (instance.TryPickAgentToolUseEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentToolUseEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentToolUseEvent(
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
    /// if (instance.TryPickBedrockAgentToolResultEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockAgentToolResultEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBedrockAgentToolResultEvent(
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
    /// if (instance.TryPickAgentThreadMessageReceivedEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentThreadMessageReceivedEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentThreadMessageReceivedEvent(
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
    /// if (instance.TryPickAgentThreadMessageSentEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentThreadMessageSentEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentThreadMessageSentEvent(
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
    /// if (instance.TryPickAgentThreadContextCompactedEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentThreadContextCompactedEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentThreadContextCompactedEvent(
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
    /// if (instance.TryPickBedrockSessionErrorEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockSessionErrorEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBedrockSessionErrorEvent(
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
    /// if (instance.TryPickSessionStatusRescheduledEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionStatusRescheduledEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionStatusRescheduledEvent(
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
    /// if (instance.TryPickSessionStatusRunningEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionStatusRunningEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionStatusRunningEvent(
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
    /// if (instance.TryPickSessionStatusIdleEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionStatusIdleEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionStatusIdleEvent(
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
    /// if (instance.TryPickSessionStatusTerminatedEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionStatusTerminatedEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionStatusTerminatedEvent(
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
    /// if (instance.TryPickSessionThreadCreatedEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionThreadCreatedEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionThreadCreatedEvent(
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
    /// if (instance.TryPickSessionThreadStatusRunningEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionThreadStatusRunningEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionThreadStatusRunningEvent(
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
    /// if (instance.TryPickSessionThreadStatusIdleEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionThreadStatusIdleEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionThreadStatusIdleEvent(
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
    /// if (instance.TryPickSessionThreadStatusTerminatedEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionThreadStatusTerminatedEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionThreadStatusTerminatedEvent(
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
    /// if (instance.TryPickSessionThreadStatusRescheduledEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionThreadStatusRescheduledEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionThreadStatusRescheduledEvent(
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
    /// if (instance.TryPickBedrockSessionUpdatedEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockSessionUpdatedEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBedrockSessionUpdatedEvent(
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
    /// if (instance.TryPickSessionDeletedEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionDeletedEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionDeletedEvent(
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
    /// if (instance.TryPickSessionUsageEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionUsageEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionUsageEvent(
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
    /// if (instance.TryPickBedrockAgentMcpElicitationEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockAgentMcpElicitationEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBedrockAgentMcpElicitationEvent(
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
    /// if (instance.TryPickBedrockUserMcpElicitationResponseEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockUserMcpElicitationResponseEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBedrockUserMcpElicitationResponseEvent(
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
    /// if (instance.TryPickSpanModelRequestStartEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSpanModelRequestStartEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSpanModelRequestStartEvent(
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
    /// if (instance.TryPickSpanModelRequestEndEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSpanModelRequestEndEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSpanModelRequestEndEvent(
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
    /// if (instance.TryPickSpanOutcomeEvaluationStartEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSpanOutcomeEvaluationStartEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSpanOutcomeEvaluationStartEvent(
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
    /// if (instance.TryPickSpanOutcomeEvaluationOngoingEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSpanOutcomeEvaluationOngoingEvent(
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
    /// if (instance.TryPickSpanOutcomeEvaluationEndEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSpanOutcomeEvaluationEndEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSpanOutcomeEvaluationEndEvent(
        [NotNullWhen(true)] out BetaManagedAgentsSpanOutcomeEvaluationEndEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsSpanOutcomeEvaluationEndEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsStartEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickStartEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsStartEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickStartEvent([NotNullWhen(true)] out BetaManagedAgentsStartEvent? value)
    {
        value = this.Value as BetaManagedAgentsStartEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsDeltaEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDeltaEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsDeltaEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDeltaEvent([NotNullWhen(true)] out BetaManagedAgentsDeltaEvent? value)
    {
        value = this.Value as BetaManagedAgentsDeltaEvent;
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
    ///     (BetaManagedAgentsSpanOutcomeEvaluationEndEvent value) =&gt; {...},
    ///     (BetaManagedAgentsStartEvent value) =&gt; {...},
    ///     (BetaManagedAgentsDeltaEvent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsBedrockUserMessageEvent> bedrockUserMessageEvent,
        Action<BetaManagedAgentsBedrockUserInterruptEvent> bedrockUserInterruptEvent,
        Action<BetaManagedAgentsBedrockUserToolConfirmationEvent> bedrockUserToolConfirmationEvent,
        Action<BetaManagedAgentsBedrockUserCustomToolResultEvent> bedrockUserCustomToolResultEvent,
        Action<BetaManagedAgentsBedrockUserDefineOutcomeEvent> bedrockUserDefineOutcomeEvent,
        Action<BetaManagedAgentsUserToolResultEvent> userToolResultEvent,
        Action<BetaManagedAgentsBedrockSystemMessageEvent> bedrockSystemMessageEvent,
        Action<BetaManagedAgentsAgentCustomToolUseEvent> agentCustomToolUseEvent,
        Action<BetaManagedAgentsAgentMessageEvent> agentMessageEvent,
        Action<BetaManagedAgentsAgentThinkingEvent> agentThinkingEvent,
        Action<BetaManagedAgentsAgentMcpToolUseEvent> agentMcpToolUseEvent,
        Action<BetaManagedAgentsBedrockAgentMcpToolResultEvent> bedrockAgentMcpToolResultEvent,
        Action<BetaManagedAgentsAgentToolUseEvent> agentToolUseEvent,
        Action<BetaManagedAgentsBedrockAgentToolResultEvent> bedrockAgentToolResultEvent,
        Action<BetaManagedAgentsAgentThreadMessageReceivedEvent> agentThreadMessageReceivedEvent,
        Action<BetaManagedAgentsAgentThreadMessageSentEvent> agentThreadMessageSentEvent,
        Action<BetaManagedAgentsAgentThreadContextCompactedEvent> agentThreadContextCompactedEvent,
        Action<BetaManagedAgentsBedrockSessionErrorEvent> bedrockSessionErrorEvent,
        Action<BetaManagedAgentsSessionStatusRescheduledEvent> sessionStatusRescheduledEvent,
        Action<BetaManagedAgentsSessionStatusRunningEvent> sessionStatusRunningEvent,
        Action<BetaManagedAgentsSessionStatusIdleEvent> sessionStatusIdleEvent,
        Action<BetaManagedAgentsSessionStatusTerminatedEvent> sessionStatusTerminatedEvent,
        Action<BetaManagedAgentsSessionThreadCreatedEvent> sessionThreadCreatedEvent,
        Action<BetaManagedAgentsSessionThreadStatusRunningEvent> sessionThreadStatusRunningEvent,
        Action<BetaManagedAgentsSessionThreadStatusIdleEvent> sessionThreadStatusIdleEvent,
        Action<BetaManagedAgentsSessionThreadStatusTerminatedEvent> sessionThreadStatusTerminatedEvent,
        Action<BetaManagedAgentsSessionThreadStatusRescheduledEvent> sessionThreadStatusRescheduledEvent,
        Action<BetaManagedAgentsBedrockSessionUpdatedEvent> bedrockSessionUpdatedEvent,
        Action<BetaManagedAgentsSessionDeletedEvent> sessionDeletedEvent,
        Action<BetaManagedAgentsSessionUsageEvent> sessionUsageEvent,
        Action<BetaManagedAgentsBedrockAgentMcpElicitationEvent> bedrockAgentMcpElicitationEvent,
        Action<BetaManagedAgentsBedrockUserMcpElicitationResponseEvent> bedrockUserMcpElicitationResponseEvent,
        Action<BetaManagedAgentsSpanModelRequestStartEvent> spanModelRequestStartEvent,
        Action<BetaManagedAgentsSpanModelRequestEndEvent> spanModelRequestEndEvent,
        Action<BetaManagedAgentsSpanOutcomeEvaluationStartEvent> spanOutcomeEvaluationStartEvent,
        Action<BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent> spanOutcomeEvaluationOngoingEvent,
        Action<BetaManagedAgentsSpanOutcomeEvaluationEndEvent> spanOutcomeEvaluationEndEvent,
        Action<BetaManagedAgentsStartEvent> startEvent,
        Action<BetaManagedAgentsDeltaEvent> deltaEvent
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsBedrockUserMessageEvent value:
                bedrockUserMessageEvent(value);
                break;
            case BetaManagedAgentsBedrockUserInterruptEvent value:
                bedrockUserInterruptEvent(value);
                break;
            case BetaManagedAgentsBedrockUserToolConfirmationEvent value:
                bedrockUserToolConfirmationEvent(value);
                break;
            case BetaManagedAgentsBedrockUserCustomToolResultEvent value:
                bedrockUserCustomToolResultEvent(value);
                break;
            case BetaManagedAgentsBedrockUserDefineOutcomeEvent value:
                bedrockUserDefineOutcomeEvent(value);
                break;
            case BetaManagedAgentsUserToolResultEvent value:
                userToolResultEvent(value);
                break;
            case BetaManagedAgentsBedrockSystemMessageEvent value:
                bedrockSystemMessageEvent(value);
                break;
            case BetaManagedAgentsAgentCustomToolUseEvent value:
                agentCustomToolUseEvent(value);
                break;
            case BetaManagedAgentsAgentMessageEvent value:
                agentMessageEvent(value);
                break;
            case BetaManagedAgentsAgentThinkingEvent value:
                agentThinkingEvent(value);
                break;
            case BetaManagedAgentsAgentMcpToolUseEvent value:
                agentMcpToolUseEvent(value);
                break;
            case BetaManagedAgentsBedrockAgentMcpToolResultEvent value:
                bedrockAgentMcpToolResultEvent(value);
                break;
            case BetaManagedAgentsAgentToolUseEvent value:
                agentToolUseEvent(value);
                break;
            case BetaManagedAgentsBedrockAgentToolResultEvent value:
                bedrockAgentToolResultEvent(value);
                break;
            case BetaManagedAgentsAgentThreadMessageReceivedEvent value:
                agentThreadMessageReceivedEvent(value);
                break;
            case BetaManagedAgentsAgentThreadMessageSentEvent value:
                agentThreadMessageSentEvent(value);
                break;
            case BetaManagedAgentsAgentThreadContextCompactedEvent value:
                agentThreadContextCompactedEvent(value);
                break;
            case BetaManagedAgentsBedrockSessionErrorEvent value:
                bedrockSessionErrorEvent(value);
                break;
            case BetaManagedAgentsSessionStatusRescheduledEvent value:
                sessionStatusRescheduledEvent(value);
                break;
            case BetaManagedAgentsSessionStatusRunningEvent value:
                sessionStatusRunningEvent(value);
                break;
            case BetaManagedAgentsSessionStatusIdleEvent value:
                sessionStatusIdleEvent(value);
                break;
            case BetaManagedAgentsSessionStatusTerminatedEvent value:
                sessionStatusTerminatedEvent(value);
                break;
            case BetaManagedAgentsSessionThreadCreatedEvent value:
                sessionThreadCreatedEvent(value);
                break;
            case BetaManagedAgentsSessionThreadStatusRunningEvent value:
                sessionThreadStatusRunningEvent(value);
                break;
            case BetaManagedAgentsSessionThreadStatusIdleEvent value:
                sessionThreadStatusIdleEvent(value);
                break;
            case BetaManagedAgentsSessionThreadStatusTerminatedEvent value:
                sessionThreadStatusTerminatedEvent(value);
                break;
            case BetaManagedAgentsSessionThreadStatusRescheduledEvent value:
                sessionThreadStatusRescheduledEvent(value);
                break;
            case BetaManagedAgentsBedrockSessionUpdatedEvent value:
                bedrockSessionUpdatedEvent(value);
                break;
            case BetaManagedAgentsSessionDeletedEvent value:
                sessionDeletedEvent(value);
                break;
            case BetaManagedAgentsSessionUsageEvent value:
                sessionUsageEvent(value);
                break;
            case BetaManagedAgentsBedrockAgentMcpElicitationEvent value:
                bedrockAgentMcpElicitationEvent(value);
                break;
            case BetaManagedAgentsBedrockUserMcpElicitationResponseEvent value:
                bedrockUserMcpElicitationResponseEvent(value);
                break;
            case BetaManagedAgentsSpanModelRequestStartEvent value:
                spanModelRequestStartEvent(value);
                break;
            case BetaManagedAgentsSpanModelRequestEndEvent value:
                spanModelRequestEndEvent(value);
                break;
            case BetaManagedAgentsSpanOutcomeEvaluationStartEvent value:
                spanOutcomeEvaluationStartEvent(value);
                break;
            case BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent value:
                spanOutcomeEvaluationOngoingEvent(value);
                break;
            case BetaManagedAgentsSpanOutcomeEvaluationEndEvent value:
                spanOutcomeEvaluationEndEvent(value);
                break;
            case BetaManagedAgentsStartEvent value:
                startEvent(value);
                break;
            case BetaManagedAgentsDeltaEvent value:
                deltaEvent(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsStreamBedrockSessionThreadEvents"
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
    ///     (BetaManagedAgentsSpanOutcomeEvaluationEndEvent value) =&gt; {...},
    ///     (BetaManagedAgentsStartEvent value) =&gt; {...},
    ///     (BetaManagedAgentsDeltaEvent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsBedrockUserMessageEvent, T> bedrockUserMessageEvent,
        Func<BetaManagedAgentsBedrockUserInterruptEvent, T> bedrockUserInterruptEvent,
        Func<BetaManagedAgentsBedrockUserToolConfirmationEvent, T> bedrockUserToolConfirmationEvent,
        Func<BetaManagedAgentsBedrockUserCustomToolResultEvent, T> bedrockUserCustomToolResultEvent,
        Func<BetaManagedAgentsBedrockUserDefineOutcomeEvent, T> bedrockUserDefineOutcomeEvent,
        Func<BetaManagedAgentsUserToolResultEvent, T> userToolResultEvent,
        Func<BetaManagedAgentsBedrockSystemMessageEvent, T> bedrockSystemMessageEvent,
        Func<BetaManagedAgentsAgentCustomToolUseEvent, T> agentCustomToolUseEvent,
        Func<BetaManagedAgentsAgentMessageEvent, T> agentMessageEvent,
        Func<BetaManagedAgentsAgentThinkingEvent, T> agentThinkingEvent,
        Func<BetaManagedAgentsAgentMcpToolUseEvent, T> agentMcpToolUseEvent,
        Func<BetaManagedAgentsBedrockAgentMcpToolResultEvent, T> bedrockAgentMcpToolResultEvent,
        Func<BetaManagedAgentsAgentToolUseEvent, T> agentToolUseEvent,
        Func<BetaManagedAgentsBedrockAgentToolResultEvent, T> bedrockAgentToolResultEvent,
        Func<BetaManagedAgentsAgentThreadMessageReceivedEvent, T> agentThreadMessageReceivedEvent,
        Func<BetaManagedAgentsAgentThreadMessageSentEvent, T> agentThreadMessageSentEvent,
        Func<BetaManagedAgentsAgentThreadContextCompactedEvent, T> agentThreadContextCompactedEvent,
        Func<BetaManagedAgentsBedrockSessionErrorEvent, T> bedrockSessionErrorEvent,
        Func<BetaManagedAgentsSessionStatusRescheduledEvent, T> sessionStatusRescheduledEvent,
        Func<BetaManagedAgentsSessionStatusRunningEvent, T> sessionStatusRunningEvent,
        Func<BetaManagedAgentsSessionStatusIdleEvent, T> sessionStatusIdleEvent,
        Func<BetaManagedAgentsSessionStatusTerminatedEvent, T> sessionStatusTerminatedEvent,
        Func<BetaManagedAgentsSessionThreadCreatedEvent, T> sessionThreadCreatedEvent,
        Func<BetaManagedAgentsSessionThreadStatusRunningEvent, T> sessionThreadStatusRunningEvent,
        Func<BetaManagedAgentsSessionThreadStatusIdleEvent, T> sessionThreadStatusIdleEvent,
        Func<
            BetaManagedAgentsSessionThreadStatusTerminatedEvent,
            T
        > sessionThreadStatusTerminatedEvent,
        Func<
            BetaManagedAgentsSessionThreadStatusRescheduledEvent,
            T
        > sessionThreadStatusRescheduledEvent,
        Func<BetaManagedAgentsBedrockSessionUpdatedEvent, T> bedrockSessionUpdatedEvent,
        Func<BetaManagedAgentsSessionDeletedEvent, T> sessionDeletedEvent,
        Func<BetaManagedAgentsSessionUsageEvent, T> sessionUsageEvent,
        Func<BetaManagedAgentsBedrockAgentMcpElicitationEvent, T> bedrockAgentMcpElicitationEvent,
        Func<
            BetaManagedAgentsBedrockUserMcpElicitationResponseEvent,
            T
        > bedrockUserMcpElicitationResponseEvent,
        Func<BetaManagedAgentsSpanModelRequestStartEvent, T> spanModelRequestStartEvent,
        Func<BetaManagedAgentsSpanModelRequestEndEvent, T> spanModelRequestEndEvent,
        Func<BetaManagedAgentsSpanOutcomeEvaluationStartEvent, T> spanOutcomeEvaluationStartEvent,
        Func<
            BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent,
            T
        > spanOutcomeEvaluationOngoingEvent,
        Func<BetaManagedAgentsSpanOutcomeEvaluationEndEvent, T> spanOutcomeEvaluationEndEvent,
        Func<BetaManagedAgentsStartEvent, T> startEvent,
        Func<BetaManagedAgentsDeltaEvent, T> deltaEvent
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsBedrockUserMessageEvent value => bedrockUserMessageEvent(value),
            BetaManagedAgentsBedrockUserInterruptEvent value => bedrockUserInterruptEvent(value),
            BetaManagedAgentsBedrockUserToolConfirmationEvent value =>
                bedrockUserToolConfirmationEvent(value),
            BetaManagedAgentsBedrockUserCustomToolResultEvent value =>
                bedrockUserCustomToolResultEvent(value),
            BetaManagedAgentsBedrockUserDefineOutcomeEvent value => bedrockUserDefineOutcomeEvent(
                value
            ),
            BetaManagedAgentsUserToolResultEvent value => userToolResultEvent(value),
            BetaManagedAgentsBedrockSystemMessageEvent value => bedrockSystemMessageEvent(value),
            BetaManagedAgentsAgentCustomToolUseEvent value => agentCustomToolUseEvent(value),
            BetaManagedAgentsAgentMessageEvent value => agentMessageEvent(value),
            BetaManagedAgentsAgentThinkingEvent value => agentThinkingEvent(value),
            BetaManagedAgentsAgentMcpToolUseEvent value => agentMcpToolUseEvent(value),
            BetaManagedAgentsBedrockAgentMcpToolResultEvent value => bedrockAgentMcpToolResultEvent(
                value
            ),
            BetaManagedAgentsAgentToolUseEvent value => agentToolUseEvent(value),
            BetaManagedAgentsBedrockAgentToolResultEvent value => bedrockAgentToolResultEvent(
                value
            ),
            BetaManagedAgentsAgentThreadMessageReceivedEvent value =>
                agentThreadMessageReceivedEvent(value),
            BetaManagedAgentsAgentThreadMessageSentEvent value => agentThreadMessageSentEvent(
                value
            ),
            BetaManagedAgentsAgentThreadContextCompactedEvent value =>
                agentThreadContextCompactedEvent(value),
            BetaManagedAgentsBedrockSessionErrorEvent value => bedrockSessionErrorEvent(value),
            BetaManagedAgentsSessionStatusRescheduledEvent value => sessionStatusRescheduledEvent(
                value
            ),
            BetaManagedAgentsSessionStatusRunningEvent value => sessionStatusRunningEvent(value),
            BetaManagedAgentsSessionStatusIdleEvent value => sessionStatusIdleEvent(value),
            BetaManagedAgentsSessionStatusTerminatedEvent value => sessionStatusTerminatedEvent(
                value
            ),
            BetaManagedAgentsSessionThreadCreatedEvent value => sessionThreadCreatedEvent(value),
            BetaManagedAgentsSessionThreadStatusRunningEvent value =>
                sessionThreadStatusRunningEvent(value),
            BetaManagedAgentsSessionThreadStatusIdleEvent value => sessionThreadStatusIdleEvent(
                value
            ),
            BetaManagedAgentsSessionThreadStatusTerminatedEvent value =>
                sessionThreadStatusTerminatedEvent(value),
            BetaManagedAgentsSessionThreadStatusRescheduledEvent value =>
                sessionThreadStatusRescheduledEvent(value),
            BetaManagedAgentsBedrockSessionUpdatedEvent value => bedrockSessionUpdatedEvent(value),
            BetaManagedAgentsSessionDeletedEvent value => sessionDeletedEvent(value),
            BetaManagedAgentsSessionUsageEvent value => sessionUsageEvent(value),
            BetaManagedAgentsBedrockAgentMcpElicitationEvent value =>
                bedrockAgentMcpElicitationEvent(value),
            BetaManagedAgentsBedrockUserMcpElicitationResponseEvent value =>
                bedrockUserMcpElicitationResponseEvent(value),
            BetaManagedAgentsSpanModelRequestStartEvent value => spanModelRequestStartEvent(value),
            BetaManagedAgentsSpanModelRequestEndEvent value => spanModelRequestEndEvent(value),
            BetaManagedAgentsSpanOutcomeEvaluationStartEvent value =>
                spanOutcomeEvaluationStartEvent(value),
            BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent value =>
                spanOutcomeEvaluationOngoingEvent(value),
            BetaManagedAgentsSpanOutcomeEvaluationEndEvent value => spanOutcomeEvaluationEndEvent(
                value
            ),
            BetaManagedAgentsStartEvent value => startEvent(value),
            BetaManagedAgentsDeltaEvent value => deltaEvent(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsStreamBedrockSessionThreadEvents"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockUserMessageEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockUserInterruptEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockUserToolConfirmationEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockUserCustomToolResultEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockUserDefineOutcomeEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsUserToolResultEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockSystemMessageEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsAgentCustomToolUseEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsAgentMessageEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsAgentThinkingEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsAgentMcpToolUseEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockAgentMcpToolResultEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsAgentToolUseEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockAgentToolResultEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsAgentThreadMessageReceivedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsAgentThreadMessageSentEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsAgentThreadContextCompactedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockSessionErrorEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionStatusRescheduledEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionStatusRunningEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionStatusIdleEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionStatusTerminatedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionThreadCreatedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionThreadStatusRunningEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionThreadStatusIdleEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionThreadStatusTerminatedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionThreadStatusRescheduledEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockSessionUpdatedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionDeletedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSessionUsageEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockAgentMcpElicitationEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsBedrockUserMcpElicitationResponseEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSpanModelRequestStartEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSpanModelRequestEndEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSpanOutcomeEvaluationStartEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsSpanOutcomeEvaluationEndEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsStartEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEvents(
        BetaManagedAgentsDeltaEvent value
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
                "Data did not match any variant of BetaManagedAgentsStreamBedrockSessionThreadEvents"
            );
        }
        this.Switch(
            (bedrockUserMessageEvent) => bedrockUserMessageEvent.Validate(),
            (bedrockUserInterruptEvent) => bedrockUserInterruptEvent.Validate(),
            (bedrockUserToolConfirmationEvent) => bedrockUserToolConfirmationEvent.Validate(),
            (bedrockUserCustomToolResultEvent) => bedrockUserCustomToolResultEvent.Validate(),
            (bedrockUserDefineOutcomeEvent) => bedrockUserDefineOutcomeEvent.Validate(),
            (userToolResultEvent) => userToolResultEvent.Validate(),
            (bedrockSystemMessageEvent) => bedrockSystemMessageEvent.Validate(),
            (agentCustomToolUseEvent) => agentCustomToolUseEvent.Validate(),
            (agentMessageEvent) => agentMessageEvent.Validate(),
            (agentThinkingEvent) => agentThinkingEvent.Validate(),
            (agentMcpToolUseEvent) => agentMcpToolUseEvent.Validate(),
            (bedrockAgentMcpToolResultEvent) => bedrockAgentMcpToolResultEvent.Validate(),
            (agentToolUseEvent) => agentToolUseEvent.Validate(),
            (bedrockAgentToolResultEvent) => bedrockAgentToolResultEvent.Validate(),
            (agentThreadMessageReceivedEvent) => agentThreadMessageReceivedEvent.Validate(),
            (agentThreadMessageSentEvent) => agentThreadMessageSentEvent.Validate(),
            (agentThreadContextCompactedEvent) => agentThreadContextCompactedEvent.Validate(),
            (bedrockSessionErrorEvent) => bedrockSessionErrorEvent.Validate(),
            (sessionStatusRescheduledEvent) => sessionStatusRescheduledEvent.Validate(),
            (sessionStatusRunningEvent) => sessionStatusRunningEvent.Validate(),
            (sessionStatusIdleEvent) => sessionStatusIdleEvent.Validate(),
            (sessionStatusTerminatedEvent) => sessionStatusTerminatedEvent.Validate(),
            (sessionThreadCreatedEvent) => sessionThreadCreatedEvent.Validate(),
            (sessionThreadStatusRunningEvent) => sessionThreadStatusRunningEvent.Validate(),
            (sessionThreadStatusIdleEvent) => sessionThreadStatusIdleEvent.Validate(),
            (sessionThreadStatusTerminatedEvent) => sessionThreadStatusTerminatedEvent.Validate(),
            (sessionThreadStatusRescheduledEvent) => sessionThreadStatusRescheduledEvent.Validate(),
            (bedrockSessionUpdatedEvent) => bedrockSessionUpdatedEvent.Validate(),
            (sessionDeletedEvent) => sessionDeletedEvent.Validate(),
            (sessionUsageEvent) => sessionUsageEvent.Validate(),
            (bedrockAgentMcpElicitationEvent) => bedrockAgentMcpElicitationEvent.Validate(),
            (bedrockUserMcpElicitationResponseEvent) =>
                bedrockUserMcpElicitationResponseEvent.Validate(),
            (spanModelRequestStartEvent) => spanModelRequestStartEvent.Validate(),
            (spanModelRequestEndEvent) => spanModelRequestEndEvent.Validate(),
            (spanOutcomeEvaluationStartEvent) => spanOutcomeEvaluationStartEvent.Validate(),
            (spanOutcomeEvaluationOngoingEvent) => spanOutcomeEvaluationOngoingEvent.Validate(),
            (spanOutcomeEvaluationEndEvent) => spanOutcomeEvaluationEndEvent.Validate(),
            (startEvent) => startEvent.Validate(),
            (deltaEvent) => deltaEvent.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsStreamBedrockSessionThreadEvents? other) =>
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
            BetaManagedAgentsStartEvent _ => 37,
            BetaManagedAgentsDeltaEvent _ => 38,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsStreamBedrockSessionThreadEventsConverter
    : JsonConverter<BetaManagedAgentsStreamBedrockSessionThreadEvents>
{
    public override BetaManagedAgentsStreamBedrockSessionThreadEvents? Read(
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
            case "event_start":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStartEvent>(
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
            case "event_delta":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsDeltaEvent>(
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
                return new BetaManagedAgentsStreamBedrockSessionThreadEvents(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsStreamBedrockSessionThreadEvents value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsStreamBedrockSessionThreadEventsTypeConverter))]
public enum BetaManagedAgentsStreamBedrockSessionThreadEventsType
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
    EventStart = 43887692,
    EventDelta = 1863176772,
}

sealed class BetaManagedAgentsStreamBedrockSessionThreadEventsTypeConverter
    : JsonConverter<BetaManagedAgentsStreamBedrockSessionThreadEventsType>
{
    public override BetaManagedAgentsStreamBedrockSessionThreadEventsType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user.message" => BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserMessage,
            "user.interrupt" => BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserInterrupt,
            "user.tool_confirmation" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserToolConfirmation,
            "user.custom_tool_result" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserCustomToolResult,
            "user.define_outcome" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserDefineOutcome,
            "user.tool_result" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserToolResult,
            "system.message" => BetaManagedAgentsStreamBedrockSessionThreadEventsType.SystemMessage,
            "agent.custom_tool_use" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentCustomToolUse,
            "agent.message" => BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMessage,
            "agent.thinking" => BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThinking,
            "agent.mcp_tool_use" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMcpToolUse,
            "agent.mcp_tool_result" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMcpToolResult,
            "agent.tool_use" => BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentToolUse,
            "agent.tool_result" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentToolResult,
            "agent.thread_message_received" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThreadMessageReceived,
            "agent.thread_message_sent" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThreadMessageSent,
            "agent.thread_context_compacted" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThreadContextCompacted,
            "session.error" => BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionError,
            "session.status_rescheduled" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusRescheduled,
            "session.status_running" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusRunning,
            "session.status_idle" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusIdle,
            "session.status_terminated" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusTerminated,
            "session.thread_created" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadCreated,
            "session.thread_status_running" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusRunning,
            "session.thread_status_idle" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusIdle,
            "session.thread_status_terminated" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusTerminated,
            "session.thread_status_rescheduled" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusRescheduled,
            "session.updated" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionUpdated,
            "session.deleted" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionDeleted,
            "session.usage" => BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionUsage,
            "agent.mcp_elicitation" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMcpElicitation,
            "user.mcp_elicitation_response" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserMcpElicitationResponse,
            "span.model_request_start" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanModelRequestStart,
            "span.model_request_end" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanModelRequestEnd,
            "span.outcome_evaluation_start" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanOutcomeEvaluationStart,
            "span.outcome_evaluation_ongoing" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanOutcomeEvaluationOngoing,
            "span.outcome_evaluation_end" =>
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanOutcomeEvaluationEnd,
            "event_start" => BetaManagedAgentsStreamBedrockSessionThreadEventsType.EventStart,
            "event_delta" => BetaManagedAgentsStreamBedrockSessionThreadEventsType.EventDelta,
            _ => (BetaManagedAgentsStreamBedrockSessionThreadEventsType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsStreamBedrockSessionThreadEventsType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserMessage => "user.message",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserInterrupt =>
                    "user.interrupt",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserToolConfirmation =>
                    "user.tool_confirmation",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserCustomToolResult =>
                    "user.custom_tool_result",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserDefineOutcome =>
                    "user.define_outcome",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserToolResult =>
                    "user.tool_result",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SystemMessage =>
                    "system.message",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentCustomToolUse =>
                    "agent.custom_tool_use",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMessage =>
                    "agent.message",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThinking =>
                    "agent.thinking",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMcpToolUse =>
                    "agent.mcp_tool_use",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMcpToolResult =>
                    "agent.mcp_tool_result",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentToolUse =>
                    "agent.tool_use",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentToolResult =>
                    "agent.tool_result",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThreadMessageReceived =>
                    "agent.thread_message_received",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThreadMessageSent =>
                    "agent.thread_message_sent",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThreadContextCompacted =>
                    "agent.thread_context_compacted",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionError =>
                    "session.error",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusRescheduled =>
                    "session.status_rescheduled",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusRunning =>
                    "session.status_running",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusIdle =>
                    "session.status_idle",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusTerminated =>
                    "session.status_terminated",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadCreated =>
                    "session.thread_created",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusRunning =>
                    "session.thread_status_running",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusIdle =>
                    "session.thread_status_idle",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusTerminated =>
                    "session.thread_status_terminated",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusRescheduled =>
                    "session.thread_status_rescheduled",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionUpdated =>
                    "session.updated",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionDeleted =>
                    "session.deleted",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionUsage =>
                    "session.usage",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMcpElicitation =>
                    "agent.mcp_elicitation",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserMcpElicitationResponse =>
                    "user.mcp_elicitation_response",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanModelRequestStart =>
                    "span.model_request_start",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanModelRequestEnd =>
                    "span.model_request_end",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanOutcomeEvaluationStart =>
                    "span.outcome_evaluation_start",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanOutcomeEvaluationOngoing =>
                    "span.outcome_evaluation_ongoing",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanOutcomeEvaluationEnd =>
                    "span.outcome_evaluation_end",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.EventStart => "event_start",
                BetaManagedAgentsStreamBedrockSessionThreadEventsType.EventDelta => "event_delta",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
