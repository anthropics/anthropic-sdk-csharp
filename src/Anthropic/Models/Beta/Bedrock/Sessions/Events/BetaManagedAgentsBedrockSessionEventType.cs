using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// The `type` of a session event on Amazon Bedrock.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsBedrockSessionEventTypeConverter))]
public enum BetaManagedAgentsBedrockSessionEventType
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
    SessionUsage = 1631885665,
    AgentMcpElicitation = 1794756265,
    UserMcpElicitationResponse = 1485303173,
    SpanModelRequestStart = 1533406719,
    SpanModelRequestEnd = 1072079851,
    SpanOutcomeEvaluationStart = 2051242780,
    SpanOutcomeEvaluationOngoing = 792946511,
    SpanOutcomeEvaluationEnd = 288397751,
}

sealed class BetaManagedAgentsBedrockSessionEventTypeConverter
    : JsonConverter<BetaManagedAgentsBedrockSessionEventType>
{
    public override BetaManagedAgentsBedrockSessionEventType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user.message" => BetaManagedAgentsBedrockSessionEventType.UserMessage,
            "user.interrupt" => BetaManagedAgentsBedrockSessionEventType.UserInterrupt,
            "user.tool_confirmation" =>
                BetaManagedAgentsBedrockSessionEventType.UserToolConfirmation,
            "user.custom_tool_result" =>
                BetaManagedAgentsBedrockSessionEventType.UserCustomToolResult,
            "user.define_outcome" => BetaManagedAgentsBedrockSessionEventType.UserDefineOutcome,
            "user.tool_result" => BetaManagedAgentsBedrockSessionEventType.UserToolResult,
            "system.message" => BetaManagedAgentsBedrockSessionEventType.SystemMessage,
            "agent.custom_tool_use" => BetaManagedAgentsBedrockSessionEventType.AgentCustomToolUse,
            "agent.message" => BetaManagedAgentsBedrockSessionEventType.AgentMessage,
            "agent.thinking" => BetaManagedAgentsBedrockSessionEventType.AgentThinking,
            "agent.mcp_tool_use" => BetaManagedAgentsBedrockSessionEventType.AgentMcpToolUse,
            "agent.mcp_tool_result" => BetaManagedAgentsBedrockSessionEventType.AgentMcpToolResult,
            "agent.tool_use" => BetaManagedAgentsBedrockSessionEventType.AgentToolUse,
            "agent.tool_result" => BetaManagedAgentsBedrockSessionEventType.AgentToolResult,
            "agent.thread_message_received" =>
                BetaManagedAgentsBedrockSessionEventType.AgentThreadMessageReceived,
            "agent.thread_message_sent" =>
                BetaManagedAgentsBedrockSessionEventType.AgentThreadMessageSent,
            "agent.thread_context_compacted" =>
                BetaManagedAgentsBedrockSessionEventType.AgentThreadContextCompacted,
            "session.error" => BetaManagedAgentsBedrockSessionEventType.SessionError,
            "session.status_rescheduled" =>
                BetaManagedAgentsBedrockSessionEventType.SessionStatusRescheduled,
            "session.status_running" =>
                BetaManagedAgentsBedrockSessionEventType.SessionStatusRunning,
            "session.status_idle" => BetaManagedAgentsBedrockSessionEventType.SessionStatusIdle,
            "session.status_terminated" =>
                BetaManagedAgentsBedrockSessionEventType.SessionStatusTerminated,
            "session.thread_created" =>
                BetaManagedAgentsBedrockSessionEventType.SessionThreadCreated,
            "session.thread_status_running" =>
                BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusRunning,
            "session.thread_status_idle" =>
                BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusIdle,
            "session.thread_status_terminated" =>
                BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusTerminated,
            "session.thread_status_rescheduled" =>
                BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusRescheduled,
            "session.updated" => BetaManagedAgentsBedrockSessionEventType.SessionUpdated,
            "session.usage" => BetaManagedAgentsBedrockSessionEventType.SessionUsage,
            "agent.mcp_elicitation" => BetaManagedAgentsBedrockSessionEventType.AgentMcpElicitation,
            "user.mcp_elicitation_response" =>
                BetaManagedAgentsBedrockSessionEventType.UserMcpElicitationResponse,
            "span.model_request_start" =>
                BetaManagedAgentsBedrockSessionEventType.SpanModelRequestStart,
            "span.model_request_end" =>
                BetaManagedAgentsBedrockSessionEventType.SpanModelRequestEnd,
            "span.outcome_evaluation_start" =>
                BetaManagedAgentsBedrockSessionEventType.SpanOutcomeEvaluationStart,
            "span.outcome_evaluation_ongoing" =>
                BetaManagedAgentsBedrockSessionEventType.SpanOutcomeEvaluationOngoing,
            "span.outcome_evaluation_end" =>
                BetaManagedAgentsBedrockSessionEventType.SpanOutcomeEvaluationEnd,
            _ => (BetaManagedAgentsBedrockSessionEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockSessionEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockSessionEventType.UserMessage => "user.message",
                BetaManagedAgentsBedrockSessionEventType.UserInterrupt => "user.interrupt",
                BetaManagedAgentsBedrockSessionEventType.UserToolConfirmation =>
                    "user.tool_confirmation",
                BetaManagedAgentsBedrockSessionEventType.UserCustomToolResult =>
                    "user.custom_tool_result",
                BetaManagedAgentsBedrockSessionEventType.UserDefineOutcome => "user.define_outcome",
                BetaManagedAgentsBedrockSessionEventType.UserToolResult => "user.tool_result",
                BetaManagedAgentsBedrockSessionEventType.SystemMessage => "system.message",
                BetaManagedAgentsBedrockSessionEventType.AgentCustomToolUse =>
                    "agent.custom_tool_use",
                BetaManagedAgentsBedrockSessionEventType.AgentMessage => "agent.message",
                BetaManagedAgentsBedrockSessionEventType.AgentThinking => "agent.thinking",
                BetaManagedAgentsBedrockSessionEventType.AgentMcpToolUse => "agent.mcp_tool_use",
                BetaManagedAgentsBedrockSessionEventType.AgentMcpToolResult =>
                    "agent.mcp_tool_result",
                BetaManagedAgentsBedrockSessionEventType.AgentToolUse => "agent.tool_use",
                BetaManagedAgentsBedrockSessionEventType.AgentToolResult => "agent.tool_result",
                BetaManagedAgentsBedrockSessionEventType.AgentThreadMessageReceived =>
                    "agent.thread_message_received",
                BetaManagedAgentsBedrockSessionEventType.AgentThreadMessageSent =>
                    "agent.thread_message_sent",
                BetaManagedAgentsBedrockSessionEventType.AgentThreadContextCompacted =>
                    "agent.thread_context_compacted",
                BetaManagedAgentsBedrockSessionEventType.SessionError => "session.error",
                BetaManagedAgentsBedrockSessionEventType.SessionStatusRescheduled =>
                    "session.status_rescheduled",
                BetaManagedAgentsBedrockSessionEventType.SessionStatusRunning =>
                    "session.status_running",
                BetaManagedAgentsBedrockSessionEventType.SessionStatusIdle => "session.status_idle",
                BetaManagedAgentsBedrockSessionEventType.SessionStatusTerminated =>
                    "session.status_terminated",
                BetaManagedAgentsBedrockSessionEventType.SessionThreadCreated =>
                    "session.thread_created",
                BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusRunning =>
                    "session.thread_status_running",
                BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusIdle =>
                    "session.thread_status_idle",
                BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusTerminated =>
                    "session.thread_status_terminated",
                BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusRescheduled =>
                    "session.thread_status_rescheduled",
                BetaManagedAgentsBedrockSessionEventType.SessionUpdated => "session.updated",
                BetaManagedAgentsBedrockSessionEventType.SessionUsage => "session.usage",
                BetaManagedAgentsBedrockSessionEventType.AgentMcpElicitation =>
                    "agent.mcp_elicitation",
                BetaManagedAgentsBedrockSessionEventType.UserMcpElicitationResponse =>
                    "user.mcp_elicitation_response",
                BetaManagedAgentsBedrockSessionEventType.SpanModelRequestStart =>
                    "span.model_request_start",
                BetaManagedAgentsBedrockSessionEventType.SpanModelRequestEnd =>
                    "span.model_request_end",
                BetaManagedAgentsBedrockSessionEventType.SpanOutcomeEvaluationStart =>
                    "span.outcome_evaluation_start",
                BetaManagedAgentsBedrockSessionEventType.SpanOutcomeEvaluationOngoing =>
                    "span.outcome_evaluation_ongoing",
                BetaManagedAgentsBedrockSessionEventType.SpanOutcomeEvaluationEnd =>
                    "span.outcome_evaluation_end",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
