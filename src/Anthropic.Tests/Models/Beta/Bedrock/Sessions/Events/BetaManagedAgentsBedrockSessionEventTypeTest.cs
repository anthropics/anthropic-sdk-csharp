using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BetaManagedAgentsBedrockSessionEventTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.UserMessage)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.UserInterrupt)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.UserToolConfirmation)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.UserCustomToolResult)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.UserDefineOutcome)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.UserToolResult)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.SystemMessage)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.AgentCustomToolUse)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.AgentMessage)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.AgentThinking)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.AgentMcpToolUse)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.AgentMcpToolResult)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.AgentToolUse)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.AgentToolResult)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.AgentThreadMessageReceived)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.AgentThreadMessageSent)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.AgentThreadContextCompacted)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.SessionError)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.SessionStatusRescheduled)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.SessionStatusRunning)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.SessionStatusIdle)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.SessionStatusTerminated)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.SessionThreadCreated)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusRunning)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusIdle)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusTerminated)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusRescheduled)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.SessionUpdated)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.SessionUsage)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.AgentMcpElicitation)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.UserMcpElicitationResponse)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.SpanModelRequestStart)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.SpanModelRequestEnd)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.SpanOutcomeEvaluationStart)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.SpanOutcomeEvaluationOngoing)]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.SpanOutcomeEvaluationEnd)]
    public void Validation_Works(BetaManagedAgentsBedrockSessionEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockSessionEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.UserMessage, 1141805294, "user.message")]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.UserInterrupt,
        1549801020,
        "user.interrupt"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.UserToolConfirmation,
        1860202315,
        "user.tool_confirmation"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.UserCustomToolResult,
        649671870,
        "user.custom_tool_result"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.UserDefineOutcome,
        292363930,
        "user.define_outcome"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.UserToolResult,
        2066679433,
        "user.tool_result"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.SystemMessage,
        668319283,
        "system.message"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.AgentCustomToolUse,
        2109902850,
        "agent.custom_tool_use"
    )]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.AgentMessage, 1316618648, "agent.message")]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.AgentThinking,
        1864550341,
        "agent.thinking"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.AgentMcpToolUse,
        2117364737,
        "agent.mcp_tool_use"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.AgentMcpToolResult,
        1085461425,
        "agent.mcp_tool_result"
    )]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.AgentToolUse, 338034116, "agent.tool_use")]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.AgentToolResult,
        241267149,
        "agent.tool_result"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.AgentThreadMessageReceived,
        1326995350,
        "agent.thread_message_received"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.AgentThreadMessageSent,
        1490315933,
        "agent.thread_message_sent"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.AgentThreadContextCompacted,
        1637490055,
        "agent.thread_context_compacted"
    )]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.SessionError, 915392937, "session.error")]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.SessionStatusRescheduled,
        916496568,
        "session.status_rescheduled"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.SessionStatusRunning,
        628108249,
        "session.status_running"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.SessionStatusIdle,
        1726157771,
        "session.status_idle"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.SessionStatusTerminated,
        1810919773,
        "session.status_terminated"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.SessionThreadCreated,
        1170057047,
        "session.thread_created"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusRunning,
        490351154,
        "session.thread_status_running"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusIdle,
        456142501,
        "session.thread_status_idle"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusTerminated,
        1908028861,
        "session.thread_status_terminated"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusRescheduled,
        1855693284,
        "session.thread_status_rescheduled"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.SessionUpdated,
        1590819447,
        "session.updated"
    )]
    [InlineData(BetaManagedAgentsBedrockSessionEventType.SessionUsage, 1631885665, "session.usage")]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.AgentMcpElicitation,
        1794756265,
        "agent.mcp_elicitation"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.UserMcpElicitationResponse,
        1485303173,
        "user.mcp_elicitation_response"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.SpanModelRequestStart,
        1533406719,
        "span.model_request_start"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.SpanModelRequestEnd,
        1072079851,
        "span.model_request_end"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.SpanOutcomeEvaluationStart,
        2051242780,
        "span.outcome_evaluation_start"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.SpanOutcomeEvaluationOngoing,
        792946511,
        "span.outcome_evaluation_ongoing"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventType.SpanOutcomeEvaluationEnd,
        288397751,
        "span.outcome_evaluation_end"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockSessionEventType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockSessionEventType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionEventType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
