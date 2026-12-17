using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Models.Beta.Sessions.Threads;

/// <summary>
/// Server-sent event in a single thread's stream.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsStreamSessionThreadEventsConverter))]
public record class BetaManagedAgentsStreamSessionThreadEvents : ModelBase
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
                BetaManagedAgentsUserMessageEvent x => x.ID,
                BetaManagedAgentsUserInterruptEvent x => x.ID,
                BetaManagedAgentsUserToolConfirmationEvent x => x.ID,
                BetaManagedAgentsUserCustomToolResultEvent x => x.ID,
                BetaManagedAgentsAgentCustomToolUseEvent x => x.ID,
                BetaManagedAgentsAgentMessageEvent x => x.ID,
                BetaManagedAgentsAgentThinkingEvent x => x.ID,
                BetaManagedAgentsAgentMcpToolUseEvent x => x.ID,
                BetaManagedAgentsAgentMcpToolResultEvent x => x.ID,
                BetaManagedAgentsAgentToolUseEvent x => x.ID,
                BetaManagedAgentsAgentToolResultEvent x => x.ID,
                BetaManagedAgentsAgentThreadMessageReceivedEvent x => x.ID,
                BetaManagedAgentsAgentThreadMessageSentEvent x => x.ID,
                BetaManagedAgentsAgentThreadContextCompactedEvent x => x.ID,
                BetaManagedAgentsSessionErrorEvent x => x.ID,
                BetaManagedAgentsSessionStatusRescheduledEvent x => x.ID,
                BetaManagedAgentsSessionStatusRunningEvent x => x.ID,
                BetaManagedAgentsSessionStatusIdleEvent x => x.ID,
                BetaManagedAgentsSessionStatusTerminatedEvent x => x.ID,
                BetaManagedAgentsSessionThreadCreatedEvent x => x.ID,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent x => x.ID,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent x => x.ID,
                BetaManagedAgentsSpanModelRequestStartEvent x => x.ID,
                BetaManagedAgentsSpanModelRequestEndEvent x => x.ID,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent x => x.ID,
                BetaManagedAgentsUserDefineOutcomeEvent x => x.ID,
                BetaManagedAgentsSessionDeletedEvent x => x.ID,
                BetaManagedAgentsSessionThreadStatusRunningEvent x => x.ID,
                BetaManagedAgentsSessionThreadStatusIdleEvent x => x.ID,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent x => x.ID,
                BetaManagedAgentsUserToolResultEvent x => x.ID,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent x => x.ID,
                BetaManagedAgentsSessionUpdatedEvent x => x.ID,
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
                BetaManagedAgentsSystemMessageEvent x => x.ID,
                BetaManagedAgentsSessionUsageEvent x => x.ID,
                BetaManagedAgentsAgentMcpSkillReadEvent x => x.ID,
                BetaManagedAgentsAgentMcpSkillReadResultEvent x => x.ID,
                BetaManagedAgentsUserMcpSkillConfirmationEvent x => x.ID,
                BetaManagedAgentsWorkflowRunCreatedEvent x => x.ID,
                BetaManagedAgentsWorkflowRunStatusEndedEvent x => x.ID,
                BetaManagedAgentsWorkflowRunPhaseStartedEvent x => x.ID,
                BetaManagedAgentsWorkflowRunPhaseEndedEvent x => x.ID,
                BetaManagedAgentsWorkflowRunStatusRunningEvent x => x.ID,
                BetaManagedAgentsWorkflowRunStatusIdleEvent x => x.ID,
                BetaManagedAgentsWorkflowRunErrorEvent x => x.ID,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "id"),
            };
        }
    }

    public ApiEnum<string, BetaManagedAgentsStreamSessionThreadEventsType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsUserMessageEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.UserMessage,
                BetaManagedAgentsUserInterruptEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.UserInterrupt,
                BetaManagedAgentsUserToolConfirmationEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.UserToolConfirmation,
                BetaManagedAgentsUserCustomToolResultEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.UserCustomToolResult,
                BetaManagedAgentsAgentCustomToolUseEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.AgentCustomToolUse,
                BetaManagedAgentsAgentMessageEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.AgentMessage,
                BetaManagedAgentsAgentThinkingEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.AgentThinking,
                BetaManagedAgentsAgentMcpToolUseEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpToolUse,
                BetaManagedAgentsAgentMcpToolResultEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpToolResult,
                BetaManagedAgentsAgentToolUseEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.AgentToolUse,
                BetaManagedAgentsAgentToolResultEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.AgentToolResult,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.AgentThreadMessageReceived,
                BetaManagedAgentsAgentThreadMessageSentEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.AgentThreadMessageSent,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.AgentThreadContextCompacted,
                BetaManagedAgentsSessionErrorEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.SessionError,
                BetaManagedAgentsSessionStatusRescheduledEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusRescheduled,
                BetaManagedAgentsSessionStatusRunningEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusRunning,
                BetaManagedAgentsSessionStatusIdleEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusIdle,
                BetaManagedAgentsSessionStatusTerminatedEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusTerminated,
                BetaManagedAgentsSessionThreadCreatedEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadCreated,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.SpanOutcomeEvaluationStart,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.SpanOutcomeEvaluationEnd,
                BetaManagedAgentsSpanModelRequestStartEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.SpanModelRequestStart,
                BetaManagedAgentsSpanModelRequestEndEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.SpanModelRequestEnd,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.SpanOutcomeEvaluationOngoing,
                BetaManagedAgentsUserDefineOutcomeEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.UserDefineOutcome,
                BetaManagedAgentsSessionDeletedEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.SessionDeleted,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusRunning,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusIdle,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusTerminated,
                BetaManagedAgentsUserToolResultEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.UserToolResult,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusRescheduled,
                BetaManagedAgentsSessionUpdatedEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.SessionUpdated,
                BetaManagedAgentsStartEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.EventStart,
                BetaManagedAgentsDeltaEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.EventDelta,
                BetaManagedAgentsSystemMessageEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.SystemMessage,
                BetaManagedAgentsSessionUsageEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.SessionUsage,
                BetaManagedAgentsAgentMcpSkillReadEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpSkillRead,
                BetaManagedAgentsAgentMcpSkillReadResultEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpSkillReadResult,
                BetaManagedAgentsUserMcpSkillConfirmationEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.UserMcpSkillConfirmation,
                BetaManagedAgentsWorkflowRunCreatedEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunCreated,
                BetaManagedAgentsWorkflowRunStatusEndedEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunStatusEnded,
                BetaManagedAgentsWorkflowRunPhaseStartedEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunPhaseStarted,
                BetaManagedAgentsWorkflowRunPhaseEndedEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunPhaseEnded,
                BetaManagedAgentsWorkflowRunStatusRunningEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunStatusRunning,
                BetaManagedAgentsWorkflowRunStatusIdleEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunStatusIdle,
                BetaManagedAgentsWorkflowRunErrorEvent _ =>
                    BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunError,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsStreamSessionThreadEventsType>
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
                BetaManagedAgentsUserMessageEvent x => x.ProcessedAt,
                BetaManagedAgentsUserInterruptEvent x => x.ProcessedAt,
                BetaManagedAgentsUserToolConfirmationEvent x => x.ProcessedAt,
                BetaManagedAgentsUserCustomToolResultEvent x => x.ProcessedAt,
                BetaManagedAgentsAgentCustomToolUseEvent x => x.ProcessedAt,
                BetaManagedAgentsAgentMessageEvent x => x.ProcessedAt,
                BetaManagedAgentsAgentThinkingEvent x => x.ProcessedAt,
                BetaManagedAgentsAgentMcpToolUseEvent x => x.ProcessedAt,
                BetaManagedAgentsAgentMcpToolResultEvent x => x.ProcessedAt,
                BetaManagedAgentsAgentToolUseEvent x => x.ProcessedAt,
                BetaManagedAgentsAgentToolResultEvent x => x.ProcessedAt,
                BetaManagedAgentsAgentThreadMessageReceivedEvent x => x.ProcessedAt,
                BetaManagedAgentsAgentThreadMessageSentEvent x => x.ProcessedAt,
                BetaManagedAgentsAgentThreadContextCompactedEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionErrorEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionStatusRescheduledEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionStatusRunningEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionStatusIdleEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionStatusTerminatedEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionThreadCreatedEvent x => x.ProcessedAt,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent x => x.ProcessedAt,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent x => x.ProcessedAt,
                BetaManagedAgentsSpanModelRequestStartEvent x => x.ProcessedAt,
                BetaManagedAgentsSpanModelRequestEndEvent x => x.ProcessedAt,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent x => x.ProcessedAt,
                BetaManagedAgentsUserDefineOutcomeEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionDeletedEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionThreadStatusRunningEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionThreadStatusIdleEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent x => x.ProcessedAt,
                BetaManagedAgentsUserToolResultEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionUpdatedEvent x => x.ProcessedAt,
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
                BetaManagedAgentsSystemMessageEvent x => x.ProcessedAt,
                BetaManagedAgentsSessionUsageEvent x => x.ProcessedAt,
                BetaManagedAgentsAgentMcpSkillReadEvent x => x.ProcessedAt,
                BetaManagedAgentsAgentMcpSkillReadResultEvent x => x.ProcessedAt,
                BetaManagedAgentsUserMcpSkillConfirmationEvent x => x.ProcessedAt,
                BetaManagedAgentsWorkflowRunCreatedEvent x => x.ProcessedAt,
                BetaManagedAgentsWorkflowRunStatusEndedEvent x => x.ProcessedAt,
                BetaManagedAgentsWorkflowRunPhaseStartedEvent x => x.ProcessedAt,
                BetaManagedAgentsWorkflowRunPhaseEndedEvent x => x.ProcessedAt,
                BetaManagedAgentsWorkflowRunStatusRunningEvent x => x.ProcessedAt,
                BetaManagedAgentsWorkflowRunStatusIdleEvent x => x.ProcessedAt,
                BetaManagedAgentsWorkflowRunErrorEvent x => x.ProcessedAt,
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
                BetaManagedAgentsUserMessageEvent _ => null,
                BetaManagedAgentsUserInterruptEvent x => x.SessionThreadID,
                BetaManagedAgentsUserToolConfirmationEvent x => x.SessionThreadID,
                BetaManagedAgentsUserCustomToolResultEvent x => x.SessionThreadID,
                BetaManagedAgentsAgentCustomToolUseEvent x => x.SessionThreadID,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent x => x.SessionThreadID,
                BetaManagedAgentsAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent x => x.SessionThreadID,
                BetaManagedAgentsAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent x => x.SessionThreadID,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent x => x.SessionThreadID,
                BetaManagedAgentsSessionThreadStatusIdleEvent x => x.SessionThreadID,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent x => x.SessionThreadID,
                BetaManagedAgentsUserToolResultEvent x => x.SessionThreadID,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent x => x.SessionThreadID,
                BetaManagedAgentsSessionUpdatedEvent _ => null,
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
                BetaManagedAgentsSystemMessageEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadEvent x => x.SessionThreadID,
                BetaManagedAgentsAgentMcpSkillReadResultEvent _ => null,
                BetaManagedAgentsUserMcpSkillConfirmationEvent x => x.SessionThreadID,
                BetaManagedAgentsWorkflowRunCreatedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseStartedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusRunningEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusIdleEvent _ => null,
                BetaManagedAgentsWorkflowRunErrorEvent _ => null,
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
                BetaManagedAgentsUserMessageEvent _ => null,
                BetaManagedAgentsUserInterruptEvent _ => null,
                BetaManagedAgentsUserToolConfirmationEvent x => x.ToolUseID,
                BetaManagedAgentsUserCustomToolResultEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent _ => null,
                BetaManagedAgentsAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsAgentToolResultEvent x => x.ToolUseID,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsUserToolResultEvent x => x.ToolUseID,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionUpdatedEvent _ => null,
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
                BetaManagedAgentsSystemMessageEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadResultEvent _ => null,
                BetaManagedAgentsUserMcpSkillConfirmationEvent _ => null,
                BetaManagedAgentsWorkflowRunCreatedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseStartedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusRunningEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusIdleEvent _ => null,
                BetaManagedAgentsWorkflowRunErrorEvent _ => null,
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
                BetaManagedAgentsUserMessageEvent _ => null,
                BetaManagedAgentsUserInterruptEvent _ => null,
                BetaManagedAgentsUserToolConfirmationEvent _ => null,
                BetaManagedAgentsUserCustomToolResultEvent x => x.IsError,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent _ => null,
                BetaManagedAgentsAgentMcpToolResultEvent x => x.IsError,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsAgentToolResultEvent x => x.IsError,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent x => x.IsError,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsUserToolResultEvent x => x.IsError,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionUpdatedEvent _ => null,
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
                BetaManagedAgentsSystemMessageEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadResultEvent x => x.IsError,
                BetaManagedAgentsUserMcpSkillConfirmationEvent _ => null,
                BetaManagedAgentsWorkflowRunCreatedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseStartedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusRunningEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusIdleEvent _ => null,
                BetaManagedAgentsWorkflowRunErrorEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<bool>(this.Json, "is_error"),
            };
        }
    }

    public string? Name
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsUserMessageEvent _ => null,
                BetaManagedAgentsUserInterruptEvent _ => null,
                BetaManagedAgentsUserToolConfirmationEvent _ => null,
                BetaManagedAgentsUserCustomToolResultEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent x => x.Name,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent x => x.Name,
                BetaManagedAgentsAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent x => x.Name,
                BetaManagedAgentsAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionUpdatedEvent _ => null,
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
                BetaManagedAgentsSystemMessageEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadResultEvent _ => null,
                BetaManagedAgentsUserMcpSkillConfirmationEvent _ => null,
                BetaManagedAgentsWorkflowRunCreatedEvent x => x.Name,
                BetaManagedAgentsWorkflowRunStatusEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseStartedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusRunningEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusIdleEvent _ => null,
                BetaManagedAgentsWorkflowRunErrorEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "name"),
            };
        }
    }

    public ApiEnum<string, BetaManagedAgentsAgentEvaluatedPermission>? EvaluatedPermission
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsUserMessageEvent _ => null,
                BetaManagedAgentsUserInterruptEvent _ => null,
                BetaManagedAgentsUserToolConfirmationEvent _ => null,
                BetaManagedAgentsUserCustomToolResultEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent x => x.EvaluatedPermission,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent x => x.EvaluatedPermission,
                BetaManagedAgentsAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent x => x.EvaluatedPermission,
                BetaManagedAgentsAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionUpdatedEvent _ => null,
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
                BetaManagedAgentsSystemMessageEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadEvent x => x.EvaluatedPermission,
                BetaManagedAgentsAgentMcpSkillReadResultEvent _ => null,
                BetaManagedAgentsUserMcpSkillConfirmationEvent _ => null,
                BetaManagedAgentsWorkflowRunCreatedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseStartedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusRunningEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusIdleEvent _ => null,
                BetaManagedAgentsWorkflowRunErrorEvent _ => null,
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
                BetaManagedAgentsUserMessageEvent _ => null,
                BetaManagedAgentsUserInterruptEvent _ => null,
                BetaManagedAgentsUserToolConfirmationEvent _ => null,
                BetaManagedAgentsUserCustomToolResultEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent x => x.Evaluation,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent x => x.Evaluation,
                BetaManagedAgentsAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent x => x.Evaluation,
                BetaManagedAgentsAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionUpdatedEvent _ => null,
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
                BetaManagedAgentsSystemMessageEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadEvent x => x.Evaluation,
                BetaManagedAgentsAgentMcpSkillReadResultEvent _ => null,
                BetaManagedAgentsUserMcpSkillConfirmationEvent _ => null,
                BetaManagedAgentsWorkflowRunCreatedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseStartedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusRunningEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusIdleEvent _ => null,
                BetaManagedAgentsWorkflowRunErrorEvent _ => null,
                _ =>
                    WrappedJsonSerializer.GetNullableClassProperty<BetaManagedAgentsAgentToolEvaluation>(
                        this.Json,
                        "evaluation"
                    ),
            };
        }
    }

    public string? McpServerName
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsUserMessageEvent _ => null,
                BetaManagedAgentsUserInterruptEvent _ => null,
                BetaManagedAgentsUserToolConfirmationEvent _ => null,
                BetaManagedAgentsUserCustomToolResultEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent x => x.McpServerName,
                BetaManagedAgentsAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionUpdatedEvent _ => null,
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
                BetaManagedAgentsSystemMessageEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadEvent x => x.McpServerName,
                BetaManagedAgentsAgentMcpSkillReadResultEvent _ => null,
                BetaManagedAgentsUserMcpSkillConfirmationEvent _ => null,
                BetaManagedAgentsWorkflowRunCreatedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseStartedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusRunningEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusIdleEvent _ => null,
                BetaManagedAgentsWorkflowRunErrorEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "mcp_server_name"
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
                BetaManagedAgentsUserMessageEvent _ => null,
                BetaManagedAgentsUserInterruptEvent _ => null,
                BetaManagedAgentsUserToolConfirmationEvent _ => null,
                BetaManagedAgentsUserCustomToolResultEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent _ => null,
                BetaManagedAgentsAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent x => x.StopDetails,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent x => x.StopDetails,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionUpdatedEvent _ => null,
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
                BetaManagedAgentsSystemMessageEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadResultEvent _ => null,
                BetaManagedAgentsUserMcpSkillConfirmationEvent _ => null,
                BetaManagedAgentsWorkflowRunCreatedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseStartedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusRunningEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusIdleEvent _ => null,
                BetaManagedAgentsWorkflowRunErrorEvent _ => null,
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
                BetaManagedAgentsUserMessageEvent _ => null,
                BetaManagedAgentsUserInterruptEvent _ => null,
                BetaManagedAgentsUserToolConfirmationEvent _ => null,
                BetaManagedAgentsUserCustomToolResultEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent _ => null,
                BetaManagedAgentsAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent x => x.AgentName,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent x => x.AgentName,
                BetaManagedAgentsSessionThreadStatusIdleEvent x => x.AgentName,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent x => x.AgentName,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent x => x.AgentName,
                BetaManagedAgentsSessionUpdatedEvent _ => null,
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
                BetaManagedAgentsSystemMessageEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadResultEvent _ => null,
                BetaManagedAgentsUserMcpSkillConfirmationEvent _ => null,
                BetaManagedAgentsWorkflowRunCreatedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseStartedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusRunningEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusIdleEvent _ => null,
                BetaManagedAgentsWorkflowRunErrorEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "agent_name"
                ),
            };
        }
    }

    public string? WorkflowRunID
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsUserMessageEvent _ => null,
                BetaManagedAgentsUserInterruptEvent _ => null,
                BetaManagedAgentsUserToolConfirmationEvent _ => null,
                BetaManagedAgentsUserCustomToolResultEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent _ => null,
                BetaManagedAgentsAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent x => x.WorkflowRunID,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionUpdatedEvent _ => null,
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
                BetaManagedAgentsSystemMessageEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadResultEvent _ => null,
                BetaManagedAgentsUserMcpSkillConfirmationEvent _ => null,
                BetaManagedAgentsWorkflowRunCreatedEvent x => x.WorkflowRunID,
                BetaManagedAgentsWorkflowRunStatusEndedEvent x => x.WorkflowRunID,
                BetaManagedAgentsWorkflowRunPhaseStartedEvent x => x.WorkflowRunID,
                BetaManagedAgentsWorkflowRunPhaseEndedEvent x => x.WorkflowRunID,
                BetaManagedAgentsWorkflowRunStatusRunningEvent x => x.WorkflowRunID,
                BetaManagedAgentsWorkflowRunStatusIdleEvent x => x.WorkflowRunID,
                BetaManagedAgentsWorkflowRunErrorEvent x => x.WorkflowRunID,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "workflow_run_id"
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
                BetaManagedAgentsUserMessageEvent _ => null,
                BetaManagedAgentsUserInterruptEvent _ => null,
                BetaManagedAgentsUserToolConfirmationEvent _ => null,
                BetaManagedAgentsUserCustomToolResultEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent _ => null,
                BetaManagedAgentsAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent x => x.Iteration,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent x => x.Iteration,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent x => x.Iteration,
                BetaManagedAgentsUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionUpdatedEvent _ => null,
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
                BetaManagedAgentsSystemMessageEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadResultEvent _ => null,
                BetaManagedAgentsUserMcpSkillConfirmationEvent _ => null,
                BetaManagedAgentsWorkflowRunCreatedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseStartedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusRunningEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusIdleEvent _ => null,
                BetaManagedAgentsWorkflowRunErrorEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<int>(this.Json, "iteration"),
            };
        }
    }

    public string? OutcomeID
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsUserMessageEvent _ => null,
                BetaManagedAgentsUserInterruptEvent _ => null,
                BetaManagedAgentsUserToolConfirmationEvent _ => null,
                BetaManagedAgentsUserCustomToolResultEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent _ => null,
                BetaManagedAgentsAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent x => x.OutcomeID,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent x => x.OutcomeID,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent x => x.OutcomeID,
                BetaManagedAgentsUserDefineOutcomeEvent x => x.OutcomeID,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionUpdatedEvent _ => null,
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
                BetaManagedAgentsSystemMessageEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadResultEvent _ => null,
                BetaManagedAgentsUserMcpSkillConfirmationEvent _ => null,
                BetaManagedAgentsWorkflowRunCreatedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseStartedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusRunningEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusIdleEvent _ => null,
                BetaManagedAgentsWorkflowRunErrorEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "outcome_id"
                ),
            };
        }
    }

    public string? Description
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsUserMessageEvent _ => null,
                BetaManagedAgentsUserInterruptEvent _ => null,
                BetaManagedAgentsUserToolConfirmationEvent _ => null,
                BetaManagedAgentsUserCustomToolResultEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent _ => null,
                BetaManagedAgentsAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsUserDefineOutcomeEvent x => x.Description,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionUpdatedEvent _ => null,
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
                BetaManagedAgentsSystemMessageEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadResultEvent _ => null,
                BetaManagedAgentsUserMcpSkillConfirmationEvent _ => null,
                BetaManagedAgentsWorkflowRunCreatedEvent x => x.Description,
                BetaManagedAgentsWorkflowRunStatusEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseStartedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusRunningEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusIdleEvent _ => null,
                BetaManagedAgentsWorkflowRunErrorEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "description"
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
                BetaManagedAgentsUserMessageEvent _ => null,
                BetaManagedAgentsUserInterruptEvent _ => null,
                BetaManagedAgentsUserToolConfirmationEvent _ => null,
                BetaManagedAgentsUserCustomToolResultEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent _ => null,
                BetaManagedAgentsAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionUpdatedEvent x => x.Budget,
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
                BetaManagedAgentsSystemMessageEvent _ => null,
                BetaManagedAgentsSessionUsageEvent x => x.Budget,
                BetaManagedAgentsAgentMcpSkillReadEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadResultEvent _ => null,
                BetaManagedAgentsUserMcpSkillConfirmationEvent _ => null,
                BetaManagedAgentsWorkflowRunCreatedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseStartedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusRunningEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusIdleEvent _ => null,
                BetaManagedAgentsWorkflowRunErrorEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<BetaManagedAgentsBudgetLimit>(
                    this.Json,
                    "budget"
                ),
            };
        }
    }

    public string? McpSkillReadID
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsUserMessageEvent _ => null,
                BetaManagedAgentsUserInterruptEvent _ => null,
                BetaManagedAgentsUserToolConfirmationEvent _ => null,
                BetaManagedAgentsUserCustomToolResultEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent _ => null,
                BetaManagedAgentsAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionUpdatedEvent _ => null,
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
                BetaManagedAgentsSystemMessageEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadResultEvent x => x.McpSkillReadID,
                BetaManagedAgentsUserMcpSkillConfirmationEvent x => x.McpSkillReadID,
                BetaManagedAgentsWorkflowRunCreatedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseStartedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusRunningEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusIdleEvent _ => null,
                BetaManagedAgentsWorkflowRunErrorEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "mcp_skill_read_id"
                ),
            };
        }
    }

    public string? WorkflowRunPhaseID
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsUserMessageEvent _ => null,
                BetaManagedAgentsUserInterruptEvent _ => null,
                BetaManagedAgentsUserToolConfirmationEvent _ => null,
                BetaManagedAgentsUserCustomToolResultEvent _ => null,
                BetaManagedAgentsAgentCustomToolUseEvent _ => null,
                BetaManagedAgentsAgentMessageEvent _ => null,
                BetaManagedAgentsAgentThinkingEvent _ => null,
                BetaManagedAgentsAgentMcpToolUseEvent _ => null,
                BetaManagedAgentsAgentMcpToolResultEvent _ => null,
                BetaManagedAgentsAgentToolUseEvent _ => null,
                BetaManagedAgentsAgentToolResultEvent _ => null,
                BetaManagedAgentsAgentThreadMessageReceivedEvent _ => null,
                BetaManagedAgentsAgentThreadMessageSentEvent _ => null,
                BetaManagedAgentsAgentThreadContextCompactedEvent _ => null,
                BetaManagedAgentsSessionErrorEvent _ => null,
                BetaManagedAgentsSessionStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionStatusRunningEvent _ => null,
                BetaManagedAgentsSessionStatusIdleEvent _ => null,
                BetaManagedAgentsSessionStatusTerminatedEvent _ => null,
                BetaManagedAgentsSessionThreadCreatedEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => null,
                BetaManagedAgentsSpanModelRequestStartEvent _ => null,
                BetaManagedAgentsSpanModelRequestEndEvent _ => null,
                BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => null,
                BetaManagedAgentsUserDefineOutcomeEvent _ => null,
                BetaManagedAgentsSessionDeletedEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRunningEvent _ => null,
                BetaManagedAgentsSessionThreadStatusIdleEvent _ => null,
                BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => null,
                BetaManagedAgentsUserToolResultEvent _ => null,
                BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => null,
                BetaManagedAgentsSessionUpdatedEvent _ => null,
                BetaManagedAgentsStartEvent _ => null,
                BetaManagedAgentsDeltaEvent _ => null,
                BetaManagedAgentsSystemMessageEvent _ => null,
                BetaManagedAgentsSessionUsageEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadEvent _ => null,
                BetaManagedAgentsAgentMcpSkillReadResultEvent _ => null,
                BetaManagedAgentsUserMcpSkillConfirmationEvent _ => null,
                BetaManagedAgentsWorkflowRunCreatedEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusEndedEvent _ => null,
                BetaManagedAgentsWorkflowRunPhaseStartedEvent x => x.WorkflowRunPhaseID,
                BetaManagedAgentsWorkflowRunPhaseEndedEvent x => x.WorkflowRunPhaseID,
                BetaManagedAgentsWorkflowRunStatusRunningEvent _ => null,
                BetaManagedAgentsWorkflowRunStatusIdleEvent _ => null,
                BetaManagedAgentsWorkflowRunErrorEvent _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "workflow_run_phase_id"
                ),
            };
        }
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsUserMessageEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsUserInterruptEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsUserToolConfirmationEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsUserCustomToolResultEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentCustomToolUseEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentMessageEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentThinkingEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentMcpToolUseEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentMcpToolResultEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentToolUseEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentToolResultEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentThreadMessageReceivedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentThreadMessageSentEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentThreadContextCompactedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionErrorEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionStatusRescheduledEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionStatusRunningEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionStatusIdleEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionStatusTerminatedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionThreadCreatedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSpanOutcomeEvaluationStartEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSpanOutcomeEvaluationEndEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSpanModelRequestStartEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSpanModelRequestEndEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsUserDefineOutcomeEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionDeletedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionThreadStatusRunningEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionThreadStatusIdleEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionThreadStatusTerminatedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsUserToolResultEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionThreadStatusRescheduledEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionUpdatedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsStartEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsDeltaEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSystemMessageEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionUsageEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentMcpSkillReadEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentMcpSkillReadResultEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsUserMcpSkillConfirmationEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsWorkflowRunCreatedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsWorkflowRunStatusEndedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsWorkflowRunPhaseStartedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsWorkflowRunPhaseEndedEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsWorkflowRunStatusRunningEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsWorkflowRunStatusIdleEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsWorkflowRunErrorEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsStreamSessionThreadEvents(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserMessageEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserMessageEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserMessageEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserMessageEvent(
        [NotNullWhen(true)] out BetaManagedAgentsUserMessageEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsUserMessageEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserInterruptEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserInterruptEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserInterruptEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserInterruptEvent(
        [NotNullWhen(true)] out BetaManagedAgentsUserInterruptEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsUserInterruptEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserToolConfirmationEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserToolConfirmationEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserToolConfirmationEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserToolConfirmationEvent(
        [NotNullWhen(true)] out BetaManagedAgentsUserToolConfirmationEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsUserToolConfirmationEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserCustomToolResultEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserCustomToolResultEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserCustomToolResultEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserCustomToolResultEvent(
        [NotNullWhen(true)] out BetaManagedAgentsUserCustomToolResultEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsUserCustomToolResultEvent;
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
    /// type <see cref="BetaManagedAgentsAgentMcpToolResultEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAgentMcpToolResultEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentMcpToolResultEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentMcpToolResultEvent(
        [NotNullWhen(true)] out BetaManagedAgentsAgentMcpToolResultEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsAgentMcpToolResultEvent;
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
    /// type <see cref="BetaManagedAgentsAgentToolResultEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAgentToolResultEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentToolResultEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentToolResultEvent(
        [NotNullWhen(true)] out BetaManagedAgentsAgentToolResultEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsAgentToolResultEvent;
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
    /// type <see cref="BetaManagedAgentsSessionErrorEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSessionErrorEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionErrorEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionErrorEvent(
        [NotNullWhen(true)] out BetaManagedAgentsSessionErrorEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsSessionErrorEvent;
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
    /// type <see cref="BetaManagedAgentsUserDefineOutcomeEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserDefineOutcomeEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserDefineOutcomeEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserDefineOutcomeEvent(
        [NotNullWhen(true)] out BetaManagedAgentsUserDefineOutcomeEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsUserDefineOutcomeEvent;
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
    /// type <see cref="BetaManagedAgentsSessionUpdatedEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSessionUpdatedEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSessionUpdatedEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSessionUpdatedEvent(
        [NotNullWhen(true)] out BetaManagedAgentsSessionUpdatedEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsSessionUpdatedEvent;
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
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSystemMessageEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSystemMessageEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSystemMessageEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSystemMessageEvent(
        [NotNullWhen(true)] out BetaManagedAgentsSystemMessageEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsSystemMessageEvent;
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
    /// type <see cref="BetaManagedAgentsAgentMcpSkillReadEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAgentMcpSkillReadEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentMcpSkillReadEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentMcpSkillReadEvent(
        [NotNullWhen(true)] out BetaManagedAgentsAgentMcpSkillReadEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsAgentMcpSkillReadEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsAgentMcpSkillReadResultEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAgentMcpSkillReadResultEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentMcpSkillReadResultEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentMcpSkillReadResultEvent(
        [NotNullWhen(true)] out BetaManagedAgentsAgentMcpSkillReadResultEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsAgentMcpSkillReadResultEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserMcpSkillConfirmationEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserMcpSkillConfirmationEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserMcpSkillConfirmationEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserMcpSkillConfirmationEvent(
        [NotNullWhen(true)] out BetaManagedAgentsUserMcpSkillConfirmationEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsUserMcpSkillConfirmationEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsWorkflowRunCreatedEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWorkflowRunCreatedEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsWorkflowRunCreatedEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWorkflowRunCreatedEvent(
        [NotNullWhen(true)] out BetaManagedAgentsWorkflowRunCreatedEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsWorkflowRunCreatedEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsWorkflowRunStatusEndedEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWorkflowRunStatusEndedEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsWorkflowRunStatusEndedEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWorkflowRunStatusEndedEvent(
        [NotNullWhen(true)] out BetaManagedAgentsWorkflowRunStatusEndedEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsWorkflowRunStatusEndedEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsWorkflowRunPhaseStartedEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWorkflowRunPhaseStartedEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsWorkflowRunPhaseStartedEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWorkflowRunPhaseStartedEvent(
        [NotNullWhen(true)] out BetaManagedAgentsWorkflowRunPhaseStartedEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsWorkflowRunPhaseStartedEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsWorkflowRunPhaseEndedEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWorkflowRunPhaseEndedEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsWorkflowRunPhaseEndedEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWorkflowRunPhaseEndedEvent(
        [NotNullWhen(true)] out BetaManagedAgentsWorkflowRunPhaseEndedEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsWorkflowRunPhaseEndedEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsWorkflowRunStatusRunningEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWorkflowRunStatusRunningEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsWorkflowRunStatusRunningEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWorkflowRunStatusRunningEvent(
        [NotNullWhen(true)] out BetaManagedAgentsWorkflowRunStatusRunningEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsWorkflowRunStatusRunningEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsWorkflowRunStatusIdleEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWorkflowRunStatusIdleEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsWorkflowRunStatusIdleEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWorkflowRunStatusIdleEvent(
        [NotNullWhen(true)] out BetaManagedAgentsWorkflowRunStatusIdleEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsWorkflowRunStatusIdleEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsWorkflowRunErrorEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWorkflowRunErrorEvent(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsWorkflowRunErrorEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWorkflowRunErrorEvent(
        [NotNullWhen(true)] out BetaManagedAgentsWorkflowRunErrorEvent? value
    )
    {
        value = this.Value as BetaManagedAgentsWorkflowRunErrorEvent;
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
    ///     (BetaManagedAgentsUserMessageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserInterruptEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserToolConfirmationEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserCustomToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentCustomToolUseEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentMessageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentThinkingEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentMcpToolUseEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentMcpToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentToolUseEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentThreadMessageReceivedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentThreadMessageSentEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentThreadContextCompactedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionErrorEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionStatusRescheduledEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionStatusRunningEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionStatusIdleEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionStatusTerminatedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionThreadCreatedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSpanOutcomeEvaluationStartEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSpanOutcomeEvaluationEndEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSpanModelRequestStartEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSpanModelRequestEndEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserDefineOutcomeEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionDeletedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionThreadStatusRunningEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionThreadStatusIdleEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionThreadStatusTerminatedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionThreadStatusRescheduledEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionUpdatedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsStartEvent value) =&gt; {...},
    ///     (BetaManagedAgentsDeltaEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSystemMessageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionUsageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentMcpSkillReadEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentMcpSkillReadResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserMcpSkillConfirmationEvent value) =&gt; {...},
    ///     (BetaManagedAgentsWorkflowRunCreatedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsWorkflowRunStatusEndedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsWorkflowRunPhaseStartedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsWorkflowRunPhaseEndedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsWorkflowRunStatusRunningEvent value) =&gt; {...},
    ///     (BetaManagedAgentsWorkflowRunStatusIdleEvent value) =&gt; {...},
    ///     (BetaManagedAgentsWorkflowRunErrorEvent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsUserMessageEvent> userMessageEvent,
        Action<BetaManagedAgentsUserInterruptEvent> userInterruptEvent,
        Action<BetaManagedAgentsUserToolConfirmationEvent> userToolConfirmationEvent,
        Action<BetaManagedAgentsUserCustomToolResultEvent> userCustomToolResultEvent,
        Action<BetaManagedAgentsAgentCustomToolUseEvent> agentCustomToolUseEvent,
        Action<BetaManagedAgentsAgentMessageEvent> agentMessageEvent,
        Action<BetaManagedAgentsAgentThinkingEvent> agentThinkingEvent,
        Action<BetaManagedAgentsAgentMcpToolUseEvent> agentMcpToolUseEvent,
        Action<BetaManagedAgentsAgentMcpToolResultEvent> agentMcpToolResultEvent,
        Action<BetaManagedAgentsAgentToolUseEvent> agentToolUseEvent,
        Action<BetaManagedAgentsAgentToolResultEvent> agentToolResultEvent,
        Action<BetaManagedAgentsAgentThreadMessageReceivedEvent> agentThreadMessageReceivedEvent,
        Action<BetaManagedAgentsAgentThreadMessageSentEvent> agentThreadMessageSentEvent,
        Action<BetaManagedAgentsAgentThreadContextCompactedEvent> agentThreadContextCompactedEvent,
        Action<BetaManagedAgentsSessionErrorEvent> sessionErrorEvent,
        Action<BetaManagedAgentsSessionStatusRescheduledEvent> sessionStatusRescheduledEvent,
        Action<BetaManagedAgentsSessionStatusRunningEvent> sessionStatusRunningEvent,
        Action<BetaManagedAgentsSessionStatusIdleEvent> sessionStatusIdleEvent,
        Action<BetaManagedAgentsSessionStatusTerminatedEvent> sessionStatusTerminatedEvent,
        Action<BetaManagedAgentsSessionThreadCreatedEvent> sessionThreadCreatedEvent,
        Action<BetaManagedAgentsSpanOutcomeEvaluationStartEvent> spanOutcomeEvaluationStartEvent,
        Action<BetaManagedAgentsSpanOutcomeEvaluationEndEvent> spanOutcomeEvaluationEndEvent,
        Action<BetaManagedAgentsSpanModelRequestStartEvent> spanModelRequestStartEvent,
        Action<BetaManagedAgentsSpanModelRequestEndEvent> spanModelRequestEndEvent,
        Action<BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent> spanOutcomeEvaluationOngoingEvent,
        Action<BetaManagedAgentsUserDefineOutcomeEvent> userDefineOutcomeEvent,
        Action<BetaManagedAgentsSessionDeletedEvent> sessionDeletedEvent,
        Action<BetaManagedAgentsSessionThreadStatusRunningEvent> sessionThreadStatusRunningEvent,
        Action<BetaManagedAgentsSessionThreadStatusIdleEvent> sessionThreadStatusIdleEvent,
        Action<BetaManagedAgentsSessionThreadStatusTerminatedEvent> sessionThreadStatusTerminatedEvent,
        Action<BetaManagedAgentsUserToolResultEvent> userToolResultEvent,
        Action<BetaManagedAgentsSessionThreadStatusRescheduledEvent> sessionThreadStatusRescheduledEvent,
        Action<BetaManagedAgentsSessionUpdatedEvent> sessionUpdatedEvent,
        Action<BetaManagedAgentsStartEvent> startEvent,
        Action<BetaManagedAgentsDeltaEvent> deltaEvent,
        Action<BetaManagedAgentsSystemMessageEvent> systemMessageEvent,
        Action<BetaManagedAgentsSessionUsageEvent> sessionUsageEvent,
        Action<BetaManagedAgentsAgentMcpSkillReadEvent> agentMcpSkillReadEvent,
        Action<BetaManagedAgentsAgentMcpSkillReadResultEvent> agentMcpSkillReadResultEvent,
        Action<BetaManagedAgentsUserMcpSkillConfirmationEvent> userMcpSkillConfirmationEvent,
        Action<BetaManagedAgentsWorkflowRunCreatedEvent> workflowRunCreatedEvent,
        Action<BetaManagedAgentsWorkflowRunStatusEndedEvent> workflowRunStatusEndedEvent,
        Action<BetaManagedAgentsWorkflowRunPhaseStartedEvent> workflowRunPhaseStartedEvent,
        Action<BetaManagedAgentsWorkflowRunPhaseEndedEvent> workflowRunPhaseEndedEvent,
        Action<BetaManagedAgentsWorkflowRunStatusRunningEvent> workflowRunStatusRunningEvent,
        Action<BetaManagedAgentsWorkflowRunStatusIdleEvent> workflowRunStatusIdleEvent,
        Action<BetaManagedAgentsWorkflowRunErrorEvent> workflowRunErrorEvent
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsUserMessageEvent value:
                userMessageEvent(value);
                break;
            case BetaManagedAgentsUserInterruptEvent value:
                userInterruptEvent(value);
                break;
            case BetaManagedAgentsUserToolConfirmationEvent value:
                userToolConfirmationEvent(value);
                break;
            case BetaManagedAgentsUserCustomToolResultEvent value:
                userCustomToolResultEvent(value);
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
            case BetaManagedAgentsAgentMcpToolResultEvent value:
                agentMcpToolResultEvent(value);
                break;
            case BetaManagedAgentsAgentToolUseEvent value:
                agentToolUseEvent(value);
                break;
            case BetaManagedAgentsAgentToolResultEvent value:
                agentToolResultEvent(value);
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
            case BetaManagedAgentsSessionErrorEvent value:
                sessionErrorEvent(value);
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
            case BetaManagedAgentsSpanOutcomeEvaluationStartEvent value:
                spanOutcomeEvaluationStartEvent(value);
                break;
            case BetaManagedAgentsSpanOutcomeEvaluationEndEvent value:
                spanOutcomeEvaluationEndEvent(value);
                break;
            case BetaManagedAgentsSpanModelRequestStartEvent value:
                spanModelRequestStartEvent(value);
                break;
            case BetaManagedAgentsSpanModelRequestEndEvent value:
                spanModelRequestEndEvent(value);
                break;
            case BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent value:
                spanOutcomeEvaluationOngoingEvent(value);
                break;
            case BetaManagedAgentsUserDefineOutcomeEvent value:
                userDefineOutcomeEvent(value);
                break;
            case BetaManagedAgentsSessionDeletedEvent value:
                sessionDeletedEvent(value);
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
            case BetaManagedAgentsUserToolResultEvent value:
                userToolResultEvent(value);
                break;
            case BetaManagedAgentsSessionThreadStatusRescheduledEvent value:
                sessionThreadStatusRescheduledEvent(value);
                break;
            case BetaManagedAgentsSessionUpdatedEvent value:
                sessionUpdatedEvent(value);
                break;
            case BetaManagedAgentsStartEvent value:
                startEvent(value);
                break;
            case BetaManagedAgentsDeltaEvent value:
                deltaEvent(value);
                break;
            case BetaManagedAgentsSystemMessageEvent value:
                systemMessageEvent(value);
                break;
            case BetaManagedAgentsSessionUsageEvent value:
                sessionUsageEvent(value);
                break;
            case BetaManagedAgentsAgentMcpSkillReadEvent value:
                agentMcpSkillReadEvent(value);
                break;
            case BetaManagedAgentsAgentMcpSkillReadResultEvent value:
                agentMcpSkillReadResultEvent(value);
                break;
            case BetaManagedAgentsUserMcpSkillConfirmationEvent value:
                userMcpSkillConfirmationEvent(value);
                break;
            case BetaManagedAgentsWorkflowRunCreatedEvent value:
                workflowRunCreatedEvent(value);
                break;
            case BetaManagedAgentsWorkflowRunStatusEndedEvent value:
                workflowRunStatusEndedEvent(value);
                break;
            case BetaManagedAgentsWorkflowRunPhaseStartedEvent value:
                workflowRunPhaseStartedEvent(value);
                break;
            case BetaManagedAgentsWorkflowRunPhaseEndedEvent value:
                workflowRunPhaseEndedEvent(value);
                break;
            case BetaManagedAgentsWorkflowRunStatusRunningEvent value:
                workflowRunStatusRunningEvent(value);
                break;
            case BetaManagedAgentsWorkflowRunStatusIdleEvent value:
                workflowRunStatusIdleEvent(value);
                break;
            case BetaManagedAgentsWorkflowRunErrorEvent value:
                workflowRunErrorEvent(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsStreamSessionThreadEvents"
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
    ///     (BetaManagedAgentsUserMessageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserInterruptEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserToolConfirmationEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserCustomToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentCustomToolUseEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentMessageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentThinkingEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentMcpToolUseEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentMcpToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentToolUseEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentThreadMessageReceivedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentThreadMessageSentEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentThreadContextCompactedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionErrorEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionStatusRescheduledEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionStatusRunningEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionStatusIdleEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionStatusTerminatedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionThreadCreatedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSpanOutcomeEvaluationStartEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSpanOutcomeEvaluationEndEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSpanModelRequestStartEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSpanModelRequestEndEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserDefineOutcomeEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionDeletedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionThreadStatusRunningEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionThreadStatusIdleEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionThreadStatusTerminatedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserToolResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionThreadStatusRescheduledEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionUpdatedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsStartEvent value) =&gt; {...},
    ///     (BetaManagedAgentsDeltaEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSystemMessageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsSessionUsageEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentMcpSkillReadEvent value) =&gt; {...},
    ///     (BetaManagedAgentsAgentMcpSkillReadResultEvent value) =&gt; {...},
    ///     (BetaManagedAgentsUserMcpSkillConfirmationEvent value) =&gt; {...},
    ///     (BetaManagedAgentsWorkflowRunCreatedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsWorkflowRunStatusEndedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsWorkflowRunPhaseStartedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsWorkflowRunPhaseEndedEvent value) =&gt; {...},
    ///     (BetaManagedAgentsWorkflowRunStatusRunningEvent value) =&gt; {...},
    ///     (BetaManagedAgentsWorkflowRunStatusIdleEvent value) =&gt; {...},
    ///     (BetaManagedAgentsWorkflowRunErrorEvent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsUserMessageEvent, T> userMessageEvent,
        Func<BetaManagedAgentsUserInterruptEvent, T> userInterruptEvent,
        Func<BetaManagedAgentsUserToolConfirmationEvent, T> userToolConfirmationEvent,
        Func<BetaManagedAgentsUserCustomToolResultEvent, T> userCustomToolResultEvent,
        Func<BetaManagedAgentsAgentCustomToolUseEvent, T> agentCustomToolUseEvent,
        Func<BetaManagedAgentsAgentMessageEvent, T> agentMessageEvent,
        Func<BetaManagedAgentsAgentThinkingEvent, T> agentThinkingEvent,
        Func<BetaManagedAgentsAgentMcpToolUseEvent, T> agentMcpToolUseEvent,
        Func<BetaManagedAgentsAgentMcpToolResultEvent, T> agentMcpToolResultEvent,
        Func<BetaManagedAgentsAgentToolUseEvent, T> agentToolUseEvent,
        Func<BetaManagedAgentsAgentToolResultEvent, T> agentToolResultEvent,
        Func<BetaManagedAgentsAgentThreadMessageReceivedEvent, T> agentThreadMessageReceivedEvent,
        Func<BetaManagedAgentsAgentThreadMessageSentEvent, T> agentThreadMessageSentEvent,
        Func<BetaManagedAgentsAgentThreadContextCompactedEvent, T> agentThreadContextCompactedEvent,
        Func<BetaManagedAgentsSessionErrorEvent, T> sessionErrorEvent,
        Func<BetaManagedAgentsSessionStatusRescheduledEvent, T> sessionStatusRescheduledEvent,
        Func<BetaManagedAgentsSessionStatusRunningEvent, T> sessionStatusRunningEvent,
        Func<BetaManagedAgentsSessionStatusIdleEvent, T> sessionStatusIdleEvent,
        Func<BetaManagedAgentsSessionStatusTerminatedEvent, T> sessionStatusTerminatedEvent,
        Func<BetaManagedAgentsSessionThreadCreatedEvent, T> sessionThreadCreatedEvent,
        Func<BetaManagedAgentsSpanOutcomeEvaluationStartEvent, T> spanOutcomeEvaluationStartEvent,
        Func<BetaManagedAgentsSpanOutcomeEvaluationEndEvent, T> spanOutcomeEvaluationEndEvent,
        Func<BetaManagedAgentsSpanModelRequestStartEvent, T> spanModelRequestStartEvent,
        Func<BetaManagedAgentsSpanModelRequestEndEvent, T> spanModelRequestEndEvent,
        Func<
            BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent,
            T
        > spanOutcomeEvaluationOngoingEvent,
        Func<BetaManagedAgentsUserDefineOutcomeEvent, T> userDefineOutcomeEvent,
        Func<BetaManagedAgentsSessionDeletedEvent, T> sessionDeletedEvent,
        Func<BetaManagedAgentsSessionThreadStatusRunningEvent, T> sessionThreadStatusRunningEvent,
        Func<BetaManagedAgentsSessionThreadStatusIdleEvent, T> sessionThreadStatusIdleEvent,
        Func<
            BetaManagedAgentsSessionThreadStatusTerminatedEvent,
            T
        > sessionThreadStatusTerminatedEvent,
        Func<BetaManagedAgentsUserToolResultEvent, T> userToolResultEvent,
        Func<
            BetaManagedAgentsSessionThreadStatusRescheduledEvent,
            T
        > sessionThreadStatusRescheduledEvent,
        Func<BetaManagedAgentsSessionUpdatedEvent, T> sessionUpdatedEvent,
        Func<BetaManagedAgentsStartEvent, T> startEvent,
        Func<BetaManagedAgentsDeltaEvent, T> deltaEvent,
        Func<BetaManagedAgentsSystemMessageEvent, T> systemMessageEvent,
        Func<BetaManagedAgentsSessionUsageEvent, T> sessionUsageEvent,
        Func<BetaManagedAgentsAgentMcpSkillReadEvent, T> agentMcpSkillReadEvent,
        Func<BetaManagedAgentsAgentMcpSkillReadResultEvent, T> agentMcpSkillReadResultEvent,
        Func<BetaManagedAgentsUserMcpSkillConfirmationEvent, T> userMcpSkillConfirmationEvent,
        Func<BetaManagedAgentsWorkflowRunCreatedEvent, T> workflowRunCreatedEvent,
        Func<BetaManagedAgentsWorkflowRunStatusEndedEvent, T> workflowRunStatusEndedEvent,
        Func<BetaManagedAgentsWorkflowRunPhaseStartedEvent, T> workflowRunPhaseStartedEvent,
        Func<BetaManagedAgentsWorkflowRunPhaseEndedEvent, T> workflowRunPhaseEndedEvent,
        Func<BetaManagedAgentsWorkflowRunStatusRunningEvent, T> workflowRunStatusRunningEvent,
        Func<BetaManagedAgentsWorkflowRunStatusIdleEvent, T> workflowRunStatusIdleEvent,
        Func<BetaManagedAgentsWorkflowRunErrorEvent, T> workflowRunErrorEvent
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsUserMessageEvent value => userMessageEvent(value),
            BetaManagedAgentsUserInterruptEvent value => userInterruptEvent(value),
            BetaManagedAgentsUserToolConfirmationEvent value => userToolConfirmationEvent(value),
            BetaManagedAgentsUserCustomToolResultEvent value => userCustomToolResultEvent(value),
            BetaManagedAgentsAgentCustomToolUseEvent value => agentCustomToolUseEvent(value),
            BetaManagedAgentsAgentMessageEvent value => agentMessageEvent(value),
            BetaManagedAgentsAgentThinkingEvent value => agentThinkingEvent(value),
            BetaManagedAgentsAgentMcpToolUseEvent value => agentMcpToolUseEvent(value),
            BetaManagedAgentsAgentMcpToolResultEvent value => agentMcpToolResultEvent(value),
            BetaManagedAgentsAgentToolUseEvent value => agentToolUseEvent(value),
            BetaManagedAgentsAgentToolResultEvent value => agentToolResultEvent(value),
            BetaManagedAgentsAgentThreadMessageReceivedEvent value =>
                agentThreadMessageReceivedEvent(value),
            BetaManagedAgentsAgentThreadMessageSentEvent value => agentThreadMessageSentEvent(
                value
            ),
            BetaManagedAgentsAgentThreadContextCompactedEvent value =>
                agentThreadContextCompactedEvent(value),
            BetaManagedAgentsSessionErrorEvent value => sessionErrorEvent(value),
            BetaManagedAgentsSessionStatusRescheduledEvent value => sessionStatusRescheduledEvent(
                value
            ),
            BetaManagedAgentsSessionStatusRunningEvent value => sessionStatusRunningEvent(value),
            BetaManagedAgentsSessionStatusIdleEvent value => sessionStatusIdleEvent(value),
            BetaManagedAgentsSessionStatusTerminatedEvent value => sessionStatusTerminatedEvent(
                value
            ),
            BetaManagedAgentsSessionThreadCreatedEvent value => sessionThreadCreatedEvent(value),
            BetaManagedAgentsSpanOutcomeEvaluationStartEvent value =>
                spanOutcomeEvaluationStartEvent(value),
            BetaManagedAgentsSpanOutcomeEvaluationEndEvent value => spanOutcomeEvaluationEndEvent(
                value
            ),
            BetaManagedAgentsSpanModelRequestStartEvent value => spanModelRequestStartEvent(value),
            BetaManagedAgentsSpanModelRequestEndEvent value => spanModelRequestEndEvent(value),
            BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent value =>
                spanOutcomeEvaluationOngoingEvent(value),
            BetaManagedAgentsUserDefineOutcomeEvent value => userDefineOutcomeEvent(value),
            BetaManagedAgentsSessionDeletedEvent value => sessionDeletedEvent(value),
            BetaManagedAgentsSessionThreadStatusRunningEvent value =>
                sessionThreadStatusRunningEvent(value),
            BetaManagedAgentsSessionThreadStatusIdleEvent value => sessionThreadStatusIdleEvent(
                value
            ),
            BetaManagedAgentsSessionThreadStatusTerminatedEvent value =>
                sessionThreadStatusTerminatedEvent(value),
            BetaManagedAgentsUserToolResultEvent value => userToolResultEvent(value),
            BetaManagedAgentsSessionThreadStatusRescheduledEvent value =>
                sessionThreadStatusRescheduledEvent(value),
            BetaManagedAgentsSessionUpdatedEvent value => sessionUpdatedEvent(value),
            BetaManagedAgentsStartEvent value => startEvent(value),
            BetaManagedAgentsDeltaEvent value => deltaEvent(value),
            BetaManagedAgentsSystemMessageEvent value => systemMessageEvent(value),
            BetaManagedAgentsSessionUsageEvent value => sessionUsageEvent(value),
            BetaManagedAgentsAgentMcpSkillReadEvent value => agentMcpSkillReadEvent(value),
            BetaManagedAgentsAgentMcpSkillReadResultEvent value => agentMcpSkillReadResultEvent(
                value
            ),
            BetaManagedAgentsUserMcpSkillConfirmationEvent value => userMcpSkillConfirmationEvent(
                value
            ),
            BetaManagedAgentsWorkflowRunCreatedEvent value => workflowRunCreatedEvent(value),
            BetaManagedAgentsWorkflowRunStatusEndedEvent value => workflowRunStatusEndedEvent(
                value
            ),
            BetaManagedAgentsWorkflowRunPhaseStartedEvent value => workflowRunPhaseStartedEvent(
                value
            ),
            BetaManagedAgentsWorkflowRunPhaseEndedEvent value => workflowRunPhaseEndedEvent(value),
            BetaManagedAgentsWorkflowRunStatusRunningEvent value => workflowRunStatusRunningEvent(
                value
            ),
            BetaManagedAgentsWorkflowRunStatusIdleEvent value => workflowRunStatusIdleEvent(value),
            BetaManagedAgentsWorkflowRunErrorEvent value => workflowRunErrorEvent(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsStreamSessionThreadEvents"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsUserMessageEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsUserInterruptEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsUserToolConfirmationEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsUserCustomToolResultEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentCustomToolUseEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentMessageEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentThinkingEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentMcpToolUseEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentMcpToolResultEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentToolUseEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentToolResultEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentThreadMessageReceivedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentThreadMessageSentEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentThreadContextCompactedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionErrorEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionStatusRescheduledEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionStatusRunningEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionStatusIdleEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionStatusTerminatedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionThreadCreatedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSpanOutcomeEvaluationStartEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSpanOutcomeEvaluationEndEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSpanModelRequestStartEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSpanModelRequestEndEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsUserDefineOutcomeEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionDeletedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionThreadStatusRunningEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionThreadStatusIdleEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionThreadStatusTerminatedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsUserToolResultEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionThreadStatusRescheduledEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionUpdatedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsStartEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsDeltaEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSystemMessageEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsSessionUsageEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentMcpSkillReadEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsAgentMcpSkillReadResultEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsUserMcpSkillConfirmationEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsWorkflowRunCreatedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsWorkflowRunStatusEndedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsWorkflowRunPhaseStartedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsWorkflowRunPhaseEndedEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsWorkflowRunStatusRunningEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsWorkflowRunStatusIdleEvent value
    ) => new(value);

    public static implicit operator BetaManagedAgentsStreamSessionThreadEvents(
        BetaManagedAgentsWorkflowRunErrorEvent value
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
                "Data did not match any variant of BetaManagedAgentsStreamSessionThreadEvents"
            );
        }
        this.Switch(
            (userMessageEvent) => userMessageEvent.Validate(),
            (userInterruptEvent) => userInterruptEvent.Validate(),
            (userToolConfirmationEvent) => userToolConfirmationEvent.Validate(),
            (userCustomToolResultEvent) => userCustomToolResultEvent.Validate(),
            (agentCustomToolUseEvent) => agentCustomToolUseEvent.Validate(),
            (agentMessageEvent) => agentMessageEvent.Validate(),
            (agentThinkingEvent) => agentThinkingEvent.Validate(),
            (agentMcpToolUseEvent) => agentMcpToolUseEvent.Validate(),
            (agentMcpToolResultEvent) => agentMcpToolResultEvent.Validate(),
            (agentToolUseEvent) => agentToolUseEvent.Validate(),
            (agentToolResultEvent) => agentToolResultEvent.Validate(),
            (agentThreadMessageReceivedEvent) => agentThreadMessageReceivedEvent.Validate(),
            (agentThreadMessageSentEvent) => agentThreadMessageSentEvent.Validate(),
            (agentThreadContextCompactedEvent) => agentThreadContextCompactedEvent.Validate(),
            (sessionErrorEvent) => sessionErrorEvent.Validate(),
            (sessionStatusRescheduledEvent) => sessionStatusRescheduledEvent.Validate(),
            (sessionStatusRunningEvent) => sessionStatusRunningEvent.Validate(),
            (sessionStatusIdleEvent) => sessionStatusIdleEvent.Validate(),
            (sessionStatusTerminatedEvent) => sessionStatusTerminatedEvent.Validate(),
            (sessionThreadCreatedEvent) => sessionThreadCreatedEvent.Validate(),
            (spanOutcomeEvaluationStartEvent) => spanOutcomeEvaluationStartEvent.Validate(),
            (spanOutcomeEvaluationEndEvent) => spanOutcomeEvaluationEndEvent.Validate(),
            (spanModelRequestStartEvent) => spanModelRequestStartEvent.Validate(),
            (spanModelRequestEndEvent) => spanModelRequestEndEvent.Validate(),
            (spanOutcomeEvaluationOngoingEvent) => spanOutcomeEvaluationOngoingEvent.Validate(),
            (userDefineOutcomeEvent) => userDefineOutcomeEvent.Validate(),
            (sessionDeletedEvent) => sessionDeletedEvent.Validate(),
            (sessionThreadStatusRunningEvent) => sessionThreadStatusRunningEvent.Validate(),
            (sessionThreadStatusIdleEvent) => sessionThreadStatusIdleEvent.Validate(),
            (sessionThreadStatusTerminatedEvent) => sessionThreadStatusTerminatedEvent.Validate(),
            (userToolResultEvent) => userToolResultEvent.Validate(),
            (sessionThreadStatusRescheduledEvent) => sessionThreadStatusRescheduledEvent.Validate(),
            (sessionUpdatedEvent) => sessionUpdatedEvent.Validate(),
            (startEvent) => startEvent.Validate(),
            (deltaEvent) => deltaEvent.Validate(),
            (systemMessageEvent) => systemMessageEvent.Validate(),
            (sessionUsageEvent) => sessionUsageEvent.Validate(),
            (agentMcpSkillReadEvent) => agentMcpSkillReadEvent.Validate(),
            (agentMcpSkillReadResultEvent) => agentMcpSkillReadResultEvent.Validate(),
            (userMcpSkillConfirmationEvent) => userMcpSkillConfirmationEvent.Validate(),
            (workflowRunCreatedEvent) => workflowRunCreatedEvent.Validate(),
            (workflowRunStatusEndedEvent) => workflowRunStatusEndedEvent.Validate(),
            (workflowRunPhaseStartedEvent) => workflowRunPhaseStartedEvent.Validate(),
            (workflowRunPhaseEndedEvent) => workflowRunPhaseEndedEvent.Validate(),
            (workflowRunStatusRunningEvent) => workflowRunStatusRunningEvent.Validate(),
            (workflowRunStatusIdleEvent) => workflowRunStatusIdleEvent.Validate(),
            (workflowRunErrorEvent) => workflowRunErrorEvent.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsStreamSessionThreadEvents? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        FriendlyJsonPrinter.Redact(
            JsonSerializer.Serialize(
                FriendlyJsonPrinter.PrintValue(this.Json),
                ModelBase.ToStringSerializerOptions
            ),
            "mcp_servers.url"
        );

    internal override bool OwnsJson() => this._element.OwnsJson(this.Value);

    internal void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options) =>
        this._element.WriteTo(this.Value, writer, options);

    int VariantIndex()
    {
        return this.Value switch
        {
            BetaManagedAgentsUserMessageEvent _ => 0,
            BetaManagedAgentsUserInterruptEvent _ => 1,
            BetaManagedAgentsUserToolConfirmationEvent _ => 2,
            BetaManagedAgentsUserCustomToolResultEvent _ => 3,
            BetaManagedAgentsAgentCustomToolUseEvent _ => 4,
            BetaManagedAgentsAgentMessageEvent _ => 5,
            BetaManagedAgentsAgentThinkingEvent _ => 6,
            BetaManagedAgentsAgentMcpToolUseEvent _ => 7,
            BetaManagedAgentsAgentMcpToolResultEvent _ => 8,
            BetaManagedAgentsAgentToolUseEvent _ => 9,
            BetaManagedAgentsAgentToolResultEvent _ => 10,
            BetaManagedAgentsAgentThreadMessageReceivedEvent _ => 11,
            BetaManagedAgentsAgentThreadMessageSentEvent _ => 12,
            BetaManagedAgentsAgentThreadContextCompactedEvent _ => 13,
            BetaManagedAgentsSessionErrorEvent _ => 14,
            BetaManagedAgentsSessionStatusRescheduledEvent _ => 15,
            BetaManagedAgentsSessionStatusRunningEvent _ => 16,
            BetaManagedAgentsSessionStatusIdleEvent _ => 17,
            BetaManagedAgentsSessionStatusTerminatedEvent _ => 18,
            BetaManagedAgentsSessionThreadCreatedEvent _ => 19,
            BetaManagedAgentsSpanOutcomeEvaluationStartEvent _ => 20,
            BetaManagedAgentsSpanOutcomeEvaluationEndEvent _ => 21,
            BetaManagedAgentsSpanModelRequestStartEvent _ => 22,
            BetaManagedAgentsSpanModelRequestEndEvent _ => 23,
            BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent _ => 24,
            BetaManagedAgentsUserDefineOutcomeEvent _ => 25,
            BetaManagedAgentsSessionDeletedEvent _ => 26,
            BetaManagedAgentsSessionThreadStatusRunningEvent _ => 27,
            BetaManagedAgentsSessionThreadStatusIdleEvent _ => 28,
            BetaManagedAgentsSessionThreadStatusTerminatedEvent _ => 29,
            BetaManagedAgentsUserToolResultEvent _ => 30,
            BetaManagedAgentsSessionThreadStatusRescheduledEvent _ => 31,
            BetaManagedAgentsSessionUpdatedEvent _ => 32,
            BetaManagedAgentsStartEvent _ => 33,
            BetaManagedAgentsDeltaEvent _ => 34,
            BetaManagedAgentsSystemMessageEvent _ => 35,
            BetaManagedAgentsSessionUsageEvent _ => 36,
            BetaManagedAgentsAgentMcpSkillReadEvent _ => 37,
            BetaManagedAgentsAgentMcpSkillReadResultEvent _ => 38,
            BetaManagedAgentsUserMcpSkillConfirmationEvent _ => 39,
            BetaManagedAgentsWorkflowRunCreatedEvent _ => 40,
            BetaManagedAgentsWorkflowRunStatusEndedEvent _ => 41,
            BetaManagedAgentsWorkflowRunPhaseStartedEvent _ => 42,
            BetaManagedAgentsWorkflowRunPhaseEndedEvent _ => 43,
            BetaManagedAgentsWorkflowRunStatusRunningEvent _ => 44,
            BetaManagedAgentsWorkflowRunStatusIdleEvent _ => 45,
            BetaManagedAgentsWorkflowRunErrorEvent _ => 46,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsStreamSessionThreadEventsConverter
    : JsonConverter<BetaManagedAgentsStreamSessionThreadEvents>
{
    public override BetaManagedAgentsStreamSessionThreadEvents? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonElement.ParseValue(ref reader);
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
                        JsonSerializer.Deserialize<BetaManagedAgentsUserMessageEvent>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsUserInterruptEvent>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsUserToolConfirmationEvent>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsUserCustomToolResultEvent>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsAgentMcpToolResultEvent>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsAgentToolResultEvent>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsSessionErrorEvent>(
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
            case "user.define_outcome":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsUserDefineOutcomeEvent>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsSessionUpdatedEvent>(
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
            case "system.message":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSystemMessageEvent>(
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
            case "agent.mcp_skill_read":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsAgentMcpSkillReadEvent>(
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
            case "agent.mcp_skill_read_result":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsAgentMcpSkillReadResultEvent>(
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
            case "user.mcp_skill_confirmation":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsUserMcpSkillConfirmationEvent>(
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
            case "workflow_run.created":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsWorkflowRunCreatedEvent>(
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
            case "workflow_run.status_ended":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsWorkflowRunStatusEndedEvent>(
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
            case "workflow_run.phase_started":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsWorkflowRunPhaseStartedEvent>(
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
            case "workflow_run.phase_ended":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsWorkflowRunPhaseEndedEvent>(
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
            case "workflow_run.status_running":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsWorkflowRunStatusRunningEvent>(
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
            case "workflow_run.status_idle":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsWorkflowRunStatusIdleEvent>(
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
            case "workflow_run.error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsWorkflowRunErrorEvent>(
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
                return new BetaManagedAgentsStreamSessionThreadEvents(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsStreamSessionThreadEvents value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsStreamSessionThreadEventsTypeConverter))]
public enum BetaManagedAgentsStreamSessionThreadEventsType
{
    UserMessage = 0,
    UserInterrupt = 1,
    UserToolConfirmation = 2,
    UserCustomToolResult = 3,
    AgentCustomToolUse = 4,
    AgentMessage = 5,
    AgentThinking = 6,
    AgentMcpToolUse = 7,
    AgentMcpToolResult = 8,
    AgentToolUse = 9,
    AgentToolResult = 10,
    AgentThreadMessageReceived = 11,
    AgentThreadMessageSent = 12,
    AgentThreadContextCompacted = 13,
    SessionError = 14,
    SessionStatusRescheduled = 15,
    SessionStatusRunning = 16,
    SessionStatusIdle = 17,
    SessionStatusTerminated = 18,
    SessionThreadCreated = 19,
    SpanOutcomeEvaluationStart = 20,
    SpanOutcomeEvaluationEnd = 21,
    SpanModelRequestStart = 22,
    SpanModelRequestEnd = 23,
    SpanOutcomeEvaluationOngoing = 24,
    UserDefineOutcome = 25,
    SessionDeleted = 26,
    SessionThreadStatusRunning = 27,
    SessionThreadStatusIdle = 28,
    SessionThreadStatusTerminated = 29,
    UserToolResult = 30,
    SessionThreadStatusRescheduled = 31,
    SessionUpdated = 32,
    EventStart = 33,
    EventDelta = 34,
    SystemMessage = 35,
    SessionUsage = 36,
    AgentMcpSkillRead = 1285440736,
    AgentMcpSkillReadResult = 174223786,
    UserMcpSkillConfirmation = 1217274032,
    WorkflowRunCreated = 37,
    WorkflowRunStatusEnded = 38,
    WorkflowRunPhaseStarted = 39,
    WorkflowRunPhaseEnded = 40,
    WorkflowRunStatusRunning = 41,
    WorkflowRunStatusIdle = 42,
    WorkflowRunError = 43,
}

sealed class BetaManagedAgentsStreamSessionThreadEventsTypeConverter
    : JsonConverter<BetaManagedAgentsStreamSessionThreadEventsType>
{
    public override BetaManagedAgentsStreamSessionThreadEventsType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user.message" => BetaManagedAgentsStreamSessionThreadEventsType.UserMessage,
            "user.interrupt" => BetaManagedAgentsStreamSessionThreadEventsType.UserInterrupt,
            "user.tool_confirmation" =>
                BetaManagedAgentsStreamSessionThreadEventsType.UserToolConfirmation,
            "user.custom_tool_result" =>
                BetaManagedAgentsStreamSessionThreadEventsType.UserCustomToolResult,
            "agent.custom_tool_use" =>
                BetaManagedAgentsStreamSessionThreadEventsType.AgentCustomToolUse,
            "agent.message" => BetaManagedAgentsStreamSessionThreadEventsType.AgentMessage,
            "agent.thinking" => BetaManagedAgentsStreamSessionThreadEventsType.AgentThinking,
            "agent.mcp_tool_use" => BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpToolUse,
            "agent.mcp_tool_result" =>
                BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpToolResult,
            "agent.tool_use" => BetaManagedAgentsStreamSessionThreadEventsType.AgentToolUse,
            "agent.tool_result" => BetaManagedAgentsStreamSessionThreadEventsType.AgentToolResult,
            "agent.thread_message_received" =>
                BetaManagedAgentsStreamSessionThreadEventsType.AgentThreadMessageReceived,
            "agent.thread_message_sent" =>
                BetaManagedAgentsStreamSessionThreadEventsType.AgentThreadMessageSent,
            "agent.thread_context_compacted" =>
                BetaManagedAgentsStreamSessionThreadEventsType.AgentThreadContextCompacted,
            "session.error" => BetaManagedAgentsStreamSessionThreadEventsType.SessionError,
            "session.status_rescheduled" =>
                BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusRescheduled,
            "session.status_running" =>
                BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusRunning,
            "session.status_idle" =>
                BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusIdle,
            "session.status_terminated" =>
                BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusTerminated,
            "session.thread_created" =>
                BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadCreated,
            "span.outcome_evaluation_start" =>
                BetaManagedAgentsStreamSessionThreadEventsType.SpanOutcomeEvaluationStart,
            "span.outcome_evaluation_end" =>
                BetaManagedAgentsStreamSessionThreadEventsType.SpanOutcomeEvaluationEnd,
            "span.model_request_start" =>
                BetaManagedAgentsStreamSessionThreadEventsType.SpanModelRequestStart,
            "span.model_request_end" =>
                BetaManagedAgentsStreamSessionThreadEventsType.SpanModelRequestEnd,
            "span.outcome_evaluation_ongoing" =>
                BetaManagedAgentsStreamSessionThreadEventsType.SpanOutcomeEvaluationOngoing,
            "user.define_outcome" =>
                BetaManagedAgentsStreamSessionThreadEventsType.UserDefineOutcome,
            "session.deleted" => BetaManagedAgentsStreamSessionThreadEventsType.SessionDeleted,
            "session.thread_status_running" =>
                BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusRunning,
            "session.thread_status_idle" =>
                BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusIdle,
            "session.thread_status_terminated" =>
                BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusTerminated,
            "user.tool_result" => BetaManagedAgentsStreamSessionThreadEventsType.UserToolResult,
            "session.thread_status_rescheduled" =>
                BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusRescheduled,
            "session.updated" => BetaManagedAgentsStreamSessionThreadEventsType.SessionUpdated,
            "event_start" => BetaManagedAgentsStreamSessionThreadEventsType.EventStart,
            "event_delta" => BetaManagedAgentsStreamSessionThreadEventsType.EventDelta,
            "system.message" => BetaManagedAgentsStreamSessionThreadEventsType.SystemMessage,
            "session.usage" => BetaManagedAgentsStreamSessionThreadEventsType.SessionUsage,
            "agent.mcp_skill_read" =>
                BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpSkillRead,
            "agent.mcp_skill_read_result" =>
                BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpSkillReadResult,
            "user.mcp_skill_confirmation" =>
                BetaManagedAgentsStreamSessionThreadEventsType.UserMcpSkillConfirmation,
            "workflow_run.created" =>
                BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunCreated,
            "workflow_run.status_ended" =>
                BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunStatusEnded,
            "workflow_run.phase_started" =>
                BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunPhaseStarted,
            "workflow_run.phase_ended" =>
                BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunPhaseEnded,
            "workflow_run.status_running" =>
                BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunStatusRunning,
            "workflow_run.status_idle" =>
                BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunStatusIdle,
            "workflow_run.error" => BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunError,
            _ => (BetaManagedAgentsStreamSessionThreadEventsType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsStreamSessionThreadEventsType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsStreamSessionThreadEventsType.UserMessage => "user.message",
                BetaManagedAgentsStreamSessionThreadEventsType.UserInterrupt => "user.interrupt",
                BetaManagedAgentsStreamSessionThreadEventsType.UserToolConfirmation =>
                    "user.tool_confirmation",
                BetaManagedAgentsStreamSessionThreadEventsType.UserCustomToolResult =>
                    "user.custom_tool_result",
                BetaManagedAgentsStreamSessionThreadEventsType.AgentCustomToolUse =>
                    "agent.custom_tool_use",
                BetaManagedAgentsStreamSessionThreadEventsType.AgentMessage => "agent.message",
                BetaManagedAgentsStreamSessionThreadEventsType.AgentThinking => "agent.thinking",
                BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpToolUse =>
                    "agent.mcp_tool_use",
                BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpToolResult =>
                    "agent.mcp_tool_result",
                BetaManagedAgentsStreamSessionThreadEventsType.AgentToolUse => "agent.tool_use",
                BetaManagedAgentsStreamSessionThreadEventsType.AgentToolResult =>
                    "agent.tool_result",
                BetaManagedAgentsStreamSessionThreadEventsType.AgentThreadMessageReceived =>
                    "agent.thread_message_received",
                BetaManagedAgentsStreamSessionThreadEventsType.AgentThreadMessageSent =>
                    "agent.thread_message_sent",
                BetaManagedAgentsStreamSessionThreadEventsType.AgentThreadContextCompacted =>
                    "agent.thread_context_compacted",
                BetaManagedAgentsStreamSessionThreadEventsType.SessionError => "session.error",
                BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusRescheduled =>
                    "session.status_rescheduled",
                BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusRunning =>
                    "session.status_running",
                BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusIdle =>
                    "session.status_idle",
                BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusTerminated =>
                    "session.status_terminated",
                BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadCreated =>
                    "session.thread_created",
                BetaManagedAgentsStreamSessionThreadEventsType.SpanOutcomeEvaluationStart =>
                    "span.outcome_evaluation_start",
                BetaManagedAgentsStreamSessionThreadEventsType.SpanOutcomeEvaluationEnd =>
                    "span.outcome_evaluation_end",
                BetaManagedAgentsStreamSessionThreadEventsType.SpanModelRequestStart =>
                    "span.model_request_start",
                BetaManagedAgentsStreamSessionThreadEventsType.SpanModelRequestEnd =>
                    "span.model_request_end",
                BetaManagedAgentsStreamSessionThreadEventsType.SpanOutcomeEvaluationOngoing =>
                    "span.outcome_evaluation_ongoing",
                BetaManagedAgentsStreamSessionThreadEventsType.UserDefineOutcome =>
                    "user.define_outcome",
                BetaManagedAgentsStreamSessionThreadEventsType.SessionDeleted => "session.deleted",
                BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusRunning =>
                    "session.thread_status_running",
                BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusIdle =>
                    "session.thread_status_idle",
                BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusTerminated =>
                    "session.thread_status_terminated",
                BetaManagedAgentsStreamSessionThreadEventsType.UserToolResult => "user.tool_result",
                BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusRescheduled =>
                    "session.thread_status_rescheduled",
                BetaManagedAgentsStreamSessionThreadEventsType.SessionUpdated => "session.updated",
                BetaManagedAgentsStreamSessionThreadEventsType.EventStart => "event_start",
                BetaManagedAgentsStreamSessionThreadEventsType.EventDelta => "event_delta",
                BetaManagedAgentsStreamSessionThreadEventsType.SystemMessage => "system.message",
                BetaManagedAgentsStreamSessionThreadEventsType.SessionUsage => "session.usage",
                BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpSkillRead =>
                    "agent.mcp_skill_read",
                BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpSkillReadResult =>
                    "agent.mcp_skill_read_result",
                BetaManagedAgentsStreamSessionThreadEventsType.UserMcpSkillConfirmation =>
                    "user.mcp_skill_confirmation",
                BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunCreated =>
                    "workflow_run.created",
                BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunStatusEnded =>
                    "workflow_run.status_ended",
                BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunPhaseStarted =>
                    "workflow_run.phase_started",
                BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunPhaseEnded =>
                    "workflow_run.phase_ended",
                BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunStatusRunning =>
                    "workflow_run.status_running",
                BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunStatusIdle =>
                    "workflow_run.status_idle",
                BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunError =>
                    "workflow_run.error",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
