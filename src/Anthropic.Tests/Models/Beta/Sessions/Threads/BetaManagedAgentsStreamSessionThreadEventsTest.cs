using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Sessions;
using Anthropic.Models.Beta.Sessions.Events;
using Anthropic.Models.Beta.Sessions.Threads;
using Agents = Anthropic.Models.Beta.Agents;

namespace Anthropic.Tests.Models.Beta.Sessions.Threads;

public class BetaManagedAgentsStreamSessionThreadEventsTest : TestBase
{
    [Fact]
    public void UserMessageEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsUserMessageEvent()
        {
            ID = "sevt_011CZkZGPp1iBcp4kaQSihUm",
            Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
            ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };
        value.Validate();
    }

    [Fact]
    public void UserInterruptEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsUserInterruptEvent()
        {
            ID = "id",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "session_thread_id",
        };
        value.Validate();
    }

    [Fact]
    public void UserToolConfirmationEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsUserToolConfirmationEvent()
            {
                ID = "id",
                Result = Result.Allow,
                ToolUseID = "tool_use_id",
                DenyMessage = "deny_message",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        value.Validate();
    }

    [Fact]
    public void UserCustomToolResultEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsUserCustomToolResultEvent()
            {
                ID = "id",
                CustomToolUseID = "custom_tool_use_id",
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        value.Validate();
    }

    [Fact]
    public void AgentCustomToolUseEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentCustomToolUseEvent()
            {
                ID = "id",
                Input = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Name = "name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EvaluatedPermission = BetaManagedAgentsAgentEvaluatedPermission.Allow,
                Evaluation = new BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
                SessionThreadID = "session_thread_id",
            };
        value.Validate();
    }

    [Fact]
    public void AgentMessageEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsAgentMessageEvent()
        {
            ID = "sevt_011CZkZHPq1jCdq5mbRTjiVn",
            Content = [new BetaManagedAgentsTextBlock("Let me look up order #1234 for you.")],
            ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };
        value.Validate();
    }

    [Fact]
    public void AgentThinkingEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsAgentThinkingEvent()
        {
            ID = "id",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void AgentMcpToolUseEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentMcpToolUseEvent()
            {
                ID = "id",
                Input = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                McpServerName = "mcp_server_name",
                Name = "name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EvaluatedPermission = BetaManagedAgentsAgentEvaluatedPermission.Allow,
                Evaluation = new BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
                SessionThreadID = "session_thread_id",
            };
        value.Validate();
    }

    [Fact]
    public void AgentMcpToolResultEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentMcpToolResultEvent()
            {
                ID = "id",
                McpToolUseID = "mcp_tool_use_id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
            };
        value.Validate();
    }

    [Fact]
    public void AgentToolUseEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsAgentToolUseEvent()
        {
            ID = "id",
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = "name",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            EvaluatedPermission = BetaManagedAgentsAgentEvaluatedPermission.Allow,
            Evaluation = new BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
            SessionThreadID = "session_thread_id",
        };
        value.Validate();
    }

    [Fact]
    public void AgentToolResultEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentToolResultEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ToolUseID = "tool_use_id",
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
            };
        value.Validate();
    }

    [Fact]
    public void AgentThreadMessageReceivedEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentThreadMessageReceivedEvent()
            {
                ID = "id",
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                FromSessionThreadID = "from_session_thread_id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                FromAgentName = "from_agent_name",
            };
        value.Validate();
    }

    [Fact]
    public void AgentThreadMessageSentEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentThreadMessageSentEvent()
            {
                ID = "id",
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ToSessionThreadID = "to_session_thread_id",
                ToAgentName = "to_agent_name",
            };
        value.Validate();
    }

    [Fact]
    public void AgentThreadContextCompactedEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentThreadContextCompactedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SessionErrorEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsSessionErrorEvent()
        {
            ID = "id",
            Error = new BetaManagedAgentsToolUseLimitReachedError()
            {
                Message =
                    "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
                RetryStatus = new BetaManagedAgentsRetryStatusExhausted(),
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SessionStatusRescheduledEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionStatusRescheduledEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SessionStatusRunningEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionStatusRunningEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SessionStatusIdleEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionStatusIdleEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StopDetails = new() { Category = Category.Cyber, Explanation = "explanation" },
                StopReason = new BetaManagedAgentsSessionEndTurn(),
            };
        value.Validate();
    }

    [Fact]
    public void SessionStatusTerminatedEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionStatusTerminatedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SessionThreadCreatedEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionThreadCreatedEvent()
            {
                ID = "sevt_011CZkZWXb7pJkx1shYaqoCu",
                AgentName = "Researcher",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                WorkflowRunID = null,
            };
        value.Validate();
    }

    [Fact]
    public void SpanOutcomeEvaluationStartEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSpanOutcomeEvaluationStartEvent()
            {
                ID = "sevt_011CZkZTUy4mGhu8peVXnmzr",
                Iteration = 0,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SpanOutcomeEvaluationEndEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSpanOutcomeEvaluationEndEvent()
            {
                ID = "sevt_011CZkZUVz5nHiv9qfWYomas",
                Explanation = "All five sections present with inline citations.",
                Iteration = 0,
                OutcomeEvaluationStartID = "sevt_011CZkZTUy4mGhu8peVXnmzr",
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:31Z"),
                Result = "satisfied",
                Usage = new()
                {
                    CacheCreationInputTokens = 0,
                    CacheReadInputTokens = 1536,
                    InputTokens = 1842,
                    OutputTokens = 213,
                    Speed = Speed.Standard,
                },
            };
        value.Validate();
    }

    [Fact]
    public void SpanModelRequestStartEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSpanModelRequestStartEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SpanModelRequestEndEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSpanModelRequestEndEvent()
            {
                ID = "id",
                IsError = true,
                ModelRequestStartID = "model_request_start_id",
                ModelUsage = new()
                {
                    CacheCreationInputTokens = 0,
                    CacheReadInputTokens = 0,
                    InputTokens = 0,
                    OutputTokens = 0,
                    Speed = Speed.Standard,
                },
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SpanOutcomeEvaluationOngoingEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent()
            {
                ID = "sevt_011CZkZbCG2uPpc6xmDfvTzh",
                Iteration = 0,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
            };
        value.Validate();
    }

    [Fact]
    public void UserDefineOutcomeEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsUserDefineOutcomeEvent()
            {
                ID = "sevt_011CZkZSTx3mFgt7odUWmkyq",
                Description = "Produce a 2-page summary as summary.md",
                MaxIterations = 3,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
                Rubric = new BetaManagedAgentsTextRubric(
                    "Must cover all five sections; cite sources inline."
                ),
            };
        value.Validate();
    }

    [Fact]
    public void SessionDeletedEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionDeletedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SessionThreadStatusRunningEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionThreadStatusRunningEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        value.Validate();
    }

    [Fact]
    public void SessionThreadStatusIdleEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionThreadStatusIdleEvent()
            {
                ID = "sevt_011CZkZXYc8qKmy2tiZbrpDv",
                AgentName = "Researcher",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                StopDetails = null,
                StopReason = new BetaManagedAgentsSessionEndTurn(),
            };
        value.Validate();
    }

    [Fact]
    public void SessionThreadStatusTerminatedEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionThreadStatusTerminatedEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        value.Validate();
    }

    [Fact]
    public void UserToolResultEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsUserToolResultEvent()
            {
                ID = "id",
                ToolUseID = "tool_use_id",
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        value.Validate();
    }

    [Fact]
    public void SessionThreadStatusRescheduledEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionThreadStatusRescheduledEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        value.Validate();
    }

    [Fact]
    public void SessionUpdatedEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionUpdatedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Agent = new()
                {
                    ID = "agent_011CZkYpogX7uDKUyvBTophP",
                    Description = "A general-purpose starter agent.",
                    ExecutionIdentity =
                        new Agents::BetaManagedAgentsServiceAccountExecutionIdentity(),
                    McpServers =
                    [
                        new()
                        {
                            Name = "example-mcp",
                            Skills = new Agents::BetaManagedAgentsMcpSkillsDisabled(),
                            Url = "https://example-server.modelcontextprotocol.io/sse",
                        },
                    ],
                    Model = new()
                    {
                        ID = Agents::BetaManagedAgentsModel.ClaudeOpus5_5,
                        Effort = new Agents::BetaManagedAgentsEffortLow(),
                        InferenceGeo = "inference_geo",
                        Speed = Agents::Speed.Standard,
                    },
                    Multiagent = null,
                    Name = "My First Agent",
                    Skills =
                    [
                        new Agents::BetaManagedAgentsAnthropicSkill()
                        {
                            SkillID = "xlsx",
                            Version = "1",
                        },
                        new Agents::BetaManagedAgentsCustomSkill()
                        {
                            SkillID = "skill_011CZkZFNu9hAbo3jZPRgTmx",
                            Version = "2",
                        },
                    ],
                    System =
                        "You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user's task end to end.",
                    Tools =
                    [
                        new Agents::BetaManagedAgentsAgentToolset20260401()
                        {
                            Configs = [],
                            DefaultConfig = new()
                            {
                                Enabled = true,
                                PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAskPolicy(),
                            },
                        },
                    ],
                    Version = 1,
                },
                Budget = new(
                    new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }
                ),
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Title = "title",
            };
        value.Validate();
    }

    [Fact]
    public void StartEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsStartEvent(
            new BetaManagedAgentsAgentMessagePreview("id")
        );
        value.Validate();
    }

    [Fact]
    public void DeltaEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsDeltaEvent()
        {
            Delta = new() { Content = new("Where is my order #1234?"), Index = 0 },
            EventID = "event_id",
        };
        value.Validate();
    }

    [Fact]
    public void SystemMessageEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsSystemMessageEvent()
        {
            ID = "id",
            Content = [new("Where is my order #1234?")],
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SessionUsageEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsSessionUsageEvent()
        {
            ID = "id",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Usage = new()
            {
                ActiveSeconds = 0,
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheReadInputTokens = 0,
                InputTokens = 0,
                ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                OutputTokens = 0,
                ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
            },
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
        };
        value.Validate();
    }

    [Fact]
    public void AgentMcpSkillReadEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentMcpSkillReadEvent()
            {
                ID = "id",
                EvaluatedPermission = BetaManagedAgentsAgentEvaluatedPermission.Allow,
                Evaluation = new BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
                McpServerName = "mcp_server_name",
                Path = "path",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
                SkillDescription = "skill_description",
                SkillName = "skill_name",
                SkillUri = "skill_uri",
                SkillVersion = "skill_version",
            };
        value.Validate();
    }

    [Fact]
    public void AgentMcpSkillReadResultEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentMcpSkillReadResultEvent()
            {
                ID = "id",
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                McpSkillReadID = "mcp_skill_read_id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void UserMcpSkillConfirmationEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsUserMcpSkillConfirmationEvent()
            {
                ID = "id",
                Decision = new BetaManagedAgentsMcpSkillDecisionAllow(),
                McpSkillReadID = "mcp_skill_read_id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        value.Validate();
    }

    [Fact]
    public void WorkflowRunCreatedEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsWorkflowRunCreatedEvent()
            {
                ID = "sevt_01JQ8Z6X8K2N4V7T9B3C5D1E",
                Description = "Reads each vendor's pricing page and tabulates the plans.",
                Name = "Compare the vendors",
                Phases =
                [
                    new()
                    {
                        ID = "wrph_011CZm4Kq7RtY2Wn8Vx3LbHd",
                        Description = null,
                        Name = "Collect the sources",
                    },
                ],
                ProcessedAt = DateTimeOffset.Parse("2026-10-01T18:02:11.412Z"),
                WorkflowRunID = "wrun_011CZm3vQ8pKx2Lr7Nq9TbYd",
            };
        value.Validate();
    }

    [Fact]
    public void WorkflowRunStatusEndedEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsWorkflowRunStatusEndedEvent()
            {
                ID = "sevt_01JQ8ZC1V5B7N9M1K3J5H7GA",
                ProcessedAt = DateTimeOffset.Parse("2026-10-01T18:05:02.337Z"),
                Result = new BetaManagedAgentsWorkflowRunResultCompleted(),
                WorkflowRunID = "wrun_011CZm3vQ8pKx2Lr7Nq9TbYd",
            };
        value.Validate();
    }

    [Fact]
    public void WorkflowRunPhaseStartedEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsWorkflowRunPhaseStartedEvent()
            {
                ID = "sevt_01JQ8Z7M3P5R7T9V1X3Z5B7D",
                ProcessedAt = DateTimeOffset.Parse("2026-10-01T18:02:14.020Z"),
                WorkflowRunID = "wrun_011CZm3vQ8pKx2Lr7Nq9TbYd",
                WorkflowRunPhaseID = "wrph_011CZm4Kq7RtY2Wn8Vx3LbHd",
            };
        value.Validate();
    }

    [Fact]
    public void WorkflowRunPhaseEndedEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsWorkflowRunPhaseEndedEvent()
            {
                ID = "sevt_01JQ8ZB9W2Y4A6C8E1G2J4L6",
                PhaseStartedID = "sevt_01JQ8Z7M3P5R7T9V1X3Z5B7D",
                ProcessedAt = DateTimeOffset.Parse("2026-10-01T18:04:47.905Z"),
                WorkflowRunID = "wrun_011CZm3vQ8pKx2Lr7Nq9TbYd",
                WorkflowRunPhaseID = "wrph_011CZm4Kq7RtY2Wn8Vx3LbHd",
            };
        value.Validate();
    }

    [Fact]
    public void WorkflowRunStatusRunningEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsWorkflowRunStatusRunningEvent()
            {
                ID = "sevt_01JQ8Z6Y1M3P5R7T9V1X3Z5B",
                ProcessedAt = DateTimeOffset.Parse("2026-10-01T18:02:11.430Z"),
                WorkflowRunID = "wrun_011CZm3vQ8pKx2Lr7Nq9TbYd",
            };
        value.Validate();
    }

    [Fact]
    public void WorkflowRunStatusIdleEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsWorkflowRunStatusIdleEvent()
            {
                ID = "sevt_01JQ8Z9A4C6E8G1J2L4N6Q8S",
                ProcessedAt = DateTimeOffset.Parse("2026-10-01T18:03:20.118Z"),
                WorkflowRunID = "wrun_011CZm3vQ8pKx2Lr7Nq9TbYd",
            };
        value.Validate();
    }

    [Fact]
    public void WorkflowRunErrorEventValidationWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsWorkflowRunErrorEvent()
            {
                ID = "sevt_01JQ8ZB7T3X5Z7C9E1G3J5L7",
                Error = new BetaManagedAgentsProgramWorkflowRunError(
                    "The workflow run's plan failed."
                ),
                ProcessedAt = DateTimeOffset.Parse("2026-10-01T18:05:02.301Z"),
                WorkflowRunID = "wrun_011CZm5tR2nHw6Jc9Ys4PdKf",
            };
        value.Validate();
    }

    [Fact]
    public void UserMessageEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsUserMessageEvent()
        {
            ID = "sevt_011CZkZGPp1iBcp4kaQSihUm",
            Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
            ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserInterruptEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsUserInterruptEvent()
        {
            ID = "id",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "session_thread_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserToolConfirmationEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsUserToolConfirmationEvent()
            {
                ID = "id",
                Result = Result.Allow,
                ToolUseID = "tool_use_id",
                DenyMessage = "deny_message",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserCustomToolResultEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsUserCustomToolResultEvent()
            {
                ID = "id",
                CustomToolUseID = "custom_tool_use_id",
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentCustomToolUseEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentCustomToolUseEvent()
            {
                ID = "id",
                Input = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Name = "name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EvaluatedPermission = BetaManagedAgentsAgentEvaluatedPermission.Allow,
                Evaluation = new BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentMessageEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsAgentMessageEvent()
        {
            ID = "sevt_011CZkZHPq1jCdq5mbRTjiVn",
            Content = [new BetaManagedAgentsTextBlock("Let me look up order #1234 for you.")],
            ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentThinkingEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsAgentThinkingEvent()
        {
            ID = "id",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentMcpToolUseEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentMcpToolUseEvent()
            {
                ID = "id",
                Input = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                McpServerName = "mcp_server_name",
                Name = "name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EvaluatedPermission = BetaManagedAgentsAgentEvaluatedPermission.Allow,
                Evaluation = new BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentMcpToolResultEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentMcpToolResultEvent()
            {
                ID = "id",
                McpToolUseID = "mcp_tool_use_id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentToolUseEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsAgentToolUseEvent()
        {
            ID = "id",
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = "name",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            EvaluatedPermission = BetaManagedAgentsAgentEvaluatedPermission.Allow,
            Evaluation = new BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
            SessionThreadID = "session_thread_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentToolResultEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentToolResultEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ToolUseID = "tool_use_id",
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentThreadMessageReceivedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentThreadMessageReceivedEvent()
            {
                ID = "id",
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                FromSessionThreadID = "from_session_thread_id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                FromAgentName = "from_agent_name",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentThreadMessageSentEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentThreadMessageSentEvent()
            {
                ID = "id",
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ToSessionThreadID = "to_session_thread_id",
                ToAgentName = "to_agent_name",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentThreadContextCompactedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentThreadContextCompactedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionErrorEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsSessionErrorEvent()
        {
            ID = "id",
            Error = new BetaManagedAgentsToolUseLimitReachedError()
            {
                Message =
                    "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
                RetryStatus = new BetaManagedAgentsRetryStatusExhausted(),
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionStatusRescheduledEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionStatusRescheduledEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionStatusRunningEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionStatusRunningEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionStatusIdleEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionStatusIdleEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StopDetails = new() { Category = Category.Cyber, Explanation = "explanation" },
                StopReason = new BetaManagedAgentsSessionEndTurn(),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionStatusTerminatedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionStatusTerminatedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadCreatedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionThreadCreatedEvent()
            {
                ID = "sevt_011CZkZWXb7pJkx1shYaqoCu",
                AgentName = "Researcher",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                WorkflowRunID = null,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SpanOutcomeEvaluationStartEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSpanOutcomeEvaluationStartEvent()
            {
                ID = "sevt_011CZkZTUy4mGhu8peVXnmzr",
                Iteration = 0,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SpanOutcomeEvaluationEndEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSpanOutcomeEvaluationEndEvent()
            {
                ID = "sevt_011CZkZUVz5nHiv9qfWYomas",
                Explanation = "All five sections present with inline citations.",
                Iteration = 0,
                OutcomeEvaluationStartID = "sevt_011CZkZTUy4mGhu8peVXnmzr",
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:31Z"),
                Result = "satisfied",
                Usage = new()
                {
                    CacheCreationInputTokens = 0,
                    CacheReadInputTokens = 1536,
                    InputTokens = 1842,
                    OutputTokens = 213,
                    Speed = Speed.Standard,
                },
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SpanModelRequestStartEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSpanModelRequestStartEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SpanModelRequestEndEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSpanModelRequestEndEvent()
            {
                ID = "id",
                IsError = true,
                ModelRequestStartID = "model_request_start_id",
                ModelUsage = new()
                {
                    CacheCreationInputTokens = 0,
                    CacheReadInputTokens = 0,
                    InputTokens = 0,
                    OutputTokens = 0,
                    Speed = Speed.Standard,
                },
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SpanOutcomeEvaluationOngoingEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent()
            {
                ID = "sevt_011CZkZbCG2uPpc6xmDfvTzh",
                Iteration = 0,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserDefineOutcomeEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsUserDefineOutcomeEvent()
            {
                ID = "sevt_011CZkZSTx3mFgt7odUWmkyq",
                Description = "Produce a 2-page summary as summary.md",
                MaxIterations = 3,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
                Rubric = new BetaManagedAgentsTextRubric(
                    "Must cover all five sections; cite sources inline."
                ),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionDeletedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionDeletedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadStatusRunningEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionThreadStatusRunningEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadStatusIdleEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionThreadStatusIdleEvent()
            {
                ID = "sevt_011CZkZXYc8qKmy2tiZbrpDv",
                AgentName = "Researcher",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                StopDetails = null,
                StopReason = new BetaManagedAgentsSessionEndTurn(),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadStatusTerminatedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionThreadStatusTerminatedEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserToolResultEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsUserToolResultEvent()
            {
                ID = "id",
                ToolUseID = "tool_use_id",
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadStatusRescheduledEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionThreadStatusRescheduledEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionUpdatedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionUpdatedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Agent = new()
                {
                    ID = "agent_011CZkYpogX7uDKUyvBTophP",
                    Description = "A general-purpose starter agent.",
                    ExecutionIdentity =
                        new Agents::BetaManagedAgentsServiceAccountExecutionIdentity(),
                    McpServers =
                    [
                        new()
                        {
                            Name = "example-mcp",
                            Skills = new Agents::BetaManagedAgentsMcpSkillsDisabled(),
                            Url = "https://example-server.modelcontextprotocol.io/sse",
                        },
                    ],
                    Model = new()
                    {
                        ID = Agents::BetaManagedAgentsModel.ClaudeOpus5_5,
                        Effort = new Agents::BetaManagedAgentsEffortLow(),
                        InferenceGeo = "inference_geo",
                        Speed = Agents::Speed.Standard,
                    },
                    Multiagent = null,
                    Name = "My First Agent",
                    Skills =
                    [
                        new Agents::BetaManagedAgentsAnthropicSkill()
                        {
                            SkillID = "xlsx",
                            Version = "1",
                        },
                        new Agents::BetaManagedAgentsCustomSkill()
                        {
                            SkillID = "skill_011CZkZFNu9hAbo3jZPRgTmx",
                            Version = "2",
                        },
                    ],
                    System =
                        "You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user's task end to end.",
                    Tools =
                    [
                        new Agents::BetaManagedAgentsAgentToolset20260401()
                        {
                            Configs = [],
                            DefaultConfig = new()
                            {
                                Enabled = true,
                                PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAskPolicy(),
                            },
                        },
                    ],
                    Version = 1,
                },
                Budget = new(
                    new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }
                ),
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Title = "title",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StartEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsStartEvent(
            new BetaManagedAgentsAgentMessagePreview("id")
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DeltaEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsDeltaEvent()
        {
            Delta = new() { Content = new("Where is my order #1234?"), Index = 0 },
            EventID = "event_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SystemMessageEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsSystemMessageEvent()
        {
            ID = "id",
            Content = [new("Where is my order #1234?")],
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionUsageEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsSessionUsageEvent()
        {
            ID = "id",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Usage = new()
            {
                ActiveSeconds = 0,
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheReadInputTokens = 0,
                InputTokens = 0,
                ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                OutputTokens = 0,
                ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
            },
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentMcpSkillReadEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentMcpSkillReadEvent()
            {
                ID = "id",
                EvaluatedPermission = BetaManagedAgentsAgentEvaluatedPermission.Allow,
                Evaluation = new BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
                McpServerName = "mcp_server_name",
                Path = "path",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
                SkillDescription = "skill_description",
                SkillName = "skill_name",
                SkillUri = "skill_uri",
                SkillVersion = "skill_version",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentMcpSkillReadResultEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentMcpSkillReadResultEvent()
            {
                ID = "id",
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                McpSkillReadID = "mcp_skill_read_id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserMcpSkillConfirmationEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsUserMcpSkillConfirmationEvent()
            {
                ID = "id",
                Decision = new BetaManagedAgentsMcpSkillDecisionAllow(),
                McpSkillReadID = "mcp_skill_read_id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WorkflowRunCreatedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsWorkflowRunCreatedEvent()
            {
                ID = "sevt_01JQ8Z6X8K2N4V7T9B3C5D1E",
                Description = "Reads each vendor's pricing page and tabulates the plans.",
                Name = "Compare the vendors",
                Phases =
                [
                    new()
                    {
                        ID = "wrph_011CZm4Kq7RtY2Wn8Vx3LbHd",
                        Description = null,
                        Name = "Collect the sources",
                    },
                ],
                ProcessedAt = DateTimeOffset.Parse("2026-10-01T18:02:11.412Z"),
                WorkflowRunID = "wrun_011CZm3vQ8pKx2Lr7Nq9TbYd",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WorkflowRunStatusEndedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsWorkflowRunStatusEndedEvent()
            {
                ID = "sevt_01JQ8ZC1V5B7N9M1K3J5H7GA",
                ProcessedAt = DateTimeOffset.Parse("2026-10-01T18:05:02.337Z"),
                Result = new BetaManagedAgentsWorkflowRunResultCompleted(),
                WorkflowRunID = "wrun_011CZm3vQ8pKx2Lr7Nq9TbYd",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WorkflowRunPhaseStartedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsWorkflowRunPhaseStartedEvent()
            {
                ID = "sevt_01JQ8Z7M3P5R7T9V1X3Z5B7D",
                ProcessedAt = DateTimeOffset.Parse("2026-10-01T18:02:14.020Z"),
                WorkflowRunID = "wrun_011CZm3vQ8pKx2Lr7Nq9TbYd",
                WorkflowRunPhaseID = "wrph_011CZm4Kq7RtY2Wn8Vx3LbHd",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WorkflowRunPhaseEndedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsWorkflowRunPhaseEndedEvent()
            {
                ID = "sevt_01JQ8ZB9W2Y4A6C8E1G2J4L6",
                PhaseStartedID = "sevt_01JQ8Z7M3P5R7T9V1X3Z5B7D",
                ProcessedAt = DateTimeOffset.Parse("2026-10-01T18:04:47.905Z"),
                WorkflowRunID = "wrun_011CZm3vQ8pKx2Lr7Nq9TbYd",
                WorkflowRunPhaseID = "wrph_011CZm4Kq7RtY2Wn8Vx3LbHd",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WorkflowRunStatusRunningEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsWorkflowRunStatusRunningEvent()
            {
                ID = "sevt_01JQ8Z6Y1M3P5R7T9V1X3Z5B",
                ProcessedAt = DateTimeOffset.Parse("2026-10-01T18:02:11.430Z"),
                WorkflowRunID = "wrun_011CZm3vQ8pKx2Lr7Nq9TbYd",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WorkflowRunStatusIdleEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsWorkflowRunStatusIdleEvent()
            {
                ID = "sevt_01JQ8Z9A4C6E8G1J2L4N6Q8S",
                ProcessedAt = DateTimeOffset.Parse("2026-10-01T18:03:20.118Z"),
                WorkflowRunID = "wrun_011CZm3vQ8pKx2Lr7Nq9TbYd",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WorkflowRunErrorEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsWorkflowRunErrorEvent()
            {
                ID = "sevt_01JQ8ZB7T3X5Z7C9E1G3J5L7",
                Error = new BetaManagedAgentsProgramWorkflowRunError(
                    "The workflow run's plan failed."
                ),
                ProcessedAt = DateTimeOffset.Parse("2026-10-01T18:05:02.301Z"),
                WorkflowRunID = "wrun_011CZm5tR2nHw6Jc9Ys4PdKf",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamSessionThreadEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserMessageEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsUserMessageEvent()
        {
            ID = "sevt_011CZkZGPp1iBcp4kaQSihUm",
            Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
            ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.UserMessage,
            value.Type.Value()
        );
    }

    [Fact]
    public void UserInterruptEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsUserInterruptEvent()
        {
            ID = "id",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "session_thread_id",
        };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.UserInterrupt,
            value.Type.Value()
        );
    }

    [Fact]
    public void UserToolConfirmationEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsUserToolConfirmationEvent()
            {
                ID = "id",
                Result = Result.Allow,
                ToolUseID = "tool_use_id",
                DenyMessage = "deny_message",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.UserToolConfirmation,
            value.Type.Value()
        );
    }

    [Fact]
    public void UserCustomToolResultEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsUserCustomToolResultEvent()
            {
                ID = "id",
                CustomToolUseID = "custom_tool_use_id",
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.UserCustomToolResult,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentCustomToolUseEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentCustomToolUseEvent()
            {
                ID = "id",
                Input = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Name = "name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EvaluatedPermission = BetaManagedAgentsAgentEvaluatedPermission.Allow,
                Evaluation = new BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.AgentCustomToolUse,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentMessageEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsAgentMessageEvent()
        {
            ID = "sevt_011CZkZHPq1jCdq5mbRTjiVn",
            Content = [new BetaManagedAgentsTextBlock("Let me look up order #1234 for you.")],
            ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
        };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.AgentMessage,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentThinkingEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsAgentThinkingEvent()
        {
            ID = "id",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.AgentThinking,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentMcpToolUseEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentMcpToolUseEvent()
            {
                ID = "id",
                Input = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                McpServerName = "mcp_server_name",
                Name = "name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EvaluatedPermission = BetaManagedAgentsAgentEvaluatedPermission.Allow,
                Evaluation = new BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpToolUse,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentMcpToolResultEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentMcpToolResultEvent()
            {
                ID = "id",
                McpToolUseID = "mcp_tool_use_id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpToolResult,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentToolUseEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsAgentToolUseEvent()
        {
            ID = "id",
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = "name",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            EvaluatedPermission = BetaManagedAgentsAgentEvaluatedPermission.Allow,
            Evaluation = new BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
            SessionThreadID = "session_thread_id",
        };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.AgentToolUse,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentToolResultEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentToolResultEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ToolUseID = "tool_use_id",
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.AgentToolResult,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentThreadMessageReceivedEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentThreadMessageReceivedEvent()
            {
                ID = "id",
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                FromSessionThreadID = "from_session_thread_id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                FromAgentName = "from_agent_name",
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.AgentThreadMessageReceived,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentThreadMessageSentEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentThreadMessageSentEvent()
            {
                ID = "id",
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ToSessionThreadID = "to_session_thread_id",
                ToAgentName = "to_agent_name",
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.AgentThreadMessageSent,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentThreadContextCompactedEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentThreadContextCompactedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.AgentThreadContextCompacted,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionErrorEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsSessionErrorEvent()
        {
            ID = "id",
            Error = new BetaManagedAgentsToolUseLimitReachedError()
            {
                Message =
                    "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
                RetryStatus = new BetaManagedAgentsRetryStatusExhausted(),
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.SessionError,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionStatusRescheduledEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionStatusRescheduledEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusRescheduled,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionStatusRunningEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionStatusRunningEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusRunning,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionStatusIdleEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionStatusIdleEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StopDetails = new() { Category = Category.Cyber, Explanation = "explanation" },
                StopReason = new BetaManagedAgentsSessionEndTurn(),
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusIdle,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionStatusTerminatedEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionStatusTerminatedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusTerminated,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionThreadCreatedEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionThreadCreatedEvent()
            {
                ID = "sevt_011CZkZWXb7pJkx1shYaqoCu",
                AgentName = "Researcher",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                WorkflowRunID = null,
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadCreated,
            value.Type.Value()
        );
    }

    [Fact]
    public void SpanOutcomeEvaluationStartEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSpanOutcomeEvaluationStartEvent()
            {
                ID = "sevt_011CZkZTUy4mGhu8peVXnmzr",
                Iteration = 0,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.SpanOutcomeEvaluationStart,
            value.Type.Value()
        );
    }

    [Fact]
    public void SpanOutcomeEvaluationEndEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSpanOutcomeEvaluationEndEvent()
            {
                ID = "sevt_011CZkZUVz5nHiv9qfWYomas",
                Explanation = "All five sections present with inline citations.",
                Iteration = 0,
                OutcomeEvaluationStartID = "sevt_011CZkZTUy4mGhu8peVXnmzr",
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:31Z"),
                Result = "satisfied",
                Usage = new()
                {
                    CacheCreationInputTokens = 0,
                    CacheReadInputTokens = 1536,
                    InputTokens = 1842,
                    OutputTokens = 213,
                    Speed = Speed.Standard,
                },
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.SpanOutcomeEvaluationEnd,
            value.Type.Value()
        );
    }

    [Fact]
    public void SpanModelRequestStartEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSpanModelRequestStartEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.SpanModelRequestStart,
            value.Type.Value()
        );
    }

    [Fact]
    public void SpanModelRequestEndEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSpanModelRequestEndEvent()
            {
                ID = "id",
                IsError = true,
                ModelRequestStartID = "model_request_start_id",
                ModelUsage = new()
                {
                    CacheCreationInputTokens = 0,
                    CacheReadInputTokens = 0,
                    InputTokens = 0,
                    OutputTokens = 0,
                    Speed = Speed.Standard,
                },
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.SpanModelRequestEnd,
            value.Type.Value()
        );
    }

    [Fact]
    public void SpanOutcomeEvaluationOngoingEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent()
            {
                ID = "sevt_011CZkZbCG2uPpc6xmDfvTzh",
                Iteration = 0,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.SpanOutcomeEvaluationOngoing,
            value.Type.Value()
        );
    }

    [Fact]
    public void UserDefineOutcomeEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsUserDefineOutcomeEvent()
            {
                ID = "sevt_011CZkZSTx3mFgt7odUWmkyq",
                Description = "Produce a 2-page summary as summary.md",
                MaxIterations = 3,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
                Rubric = new BetaManagedAgentsTextRubric(
                    "Must cover all five sections; cite sources inline."
                ),
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.UserDefineOutcome,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionDeletedEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionDeletedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.SessionDeleted,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionThreadStatusRunningEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionThreadStatusRunningEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusRunning,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionThreadStatusIdleEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionThreadStatusIdleEvent()
            {
                ID = "sevt_011CZkZXYc8qKmy2tiZbrpDv",
                AgentName = "Researcher",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                StopDetails = null,
                StopReason = new BetaManagedAgentsSessionEndTurn(),
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusIdle,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionThreadStatusTerminatedEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionThreadStatusTerminatedEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusTerminated,
            value.Type.Value()
        );
    }

    [Fact]
    public void UserToolResultEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsUserToolResultEvent()
            {
                ID = "id",
                ToolUseID = "tool_use_id",
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.UserToolResult,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionThreadStatusRescheduledEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionThreadStatusRescheduledEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusRescheduled,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionUpdatedEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsSessionUpdatedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Agent = new()
                {
                    ID = "agent_011CZkYpogX7uDKUyvBTophP",
                    Description = "A general-purpose starter agent.",
                    ExecutionIdentity =
                        new Agents::BetaManagedAgentsServiceAccountExecutionIdentity(),
                    McpServers =
                    [
                        new()
                        {
                            Name = "example-mcp",
                            Skills = new Agents::BetaManagedAgentsMcpSkillsDisabled(),
                            Url = "https://example-server.modelcontextprotocol.io/sse",
                        },
                    ],
                    Model = new()
                    {
                        ID = Agents::BetaManagedAgentsModel.ClaudeOpus5_5,
                        Effort = new Agents::BetaManagedAgentsEffortLow(),
                        InferenceGeo = "inference_geo",
                        Speed = Agents::Speed.Standard,
                    },
                    Multiagent = null,
                    Name = "My First Agent",
                    Skills =
                    [
                        new Agents::BetaManagedAgentsAnthropicSkill()
                        {
                            SkillID = "xlsx",
                            Version = "1",
                        },
                        new Agents::BetaManagedAgentsCustomSkill()
                        {
                            SkillID = "skill_011CZkZFNu9hAbo3jZPRgTmx",
                            Version = "2",
                        },
                    ],
                    System =
                        "You are a general-purpose agent that can research, write code, run commands, and use connected tools to complete the user's task end to end.",
                    Tools =
                    [
                        new Agents::BetaManagedAgentsAgentToolset20260401()
                        {
                            Configs = [],
                            DefaultConfig = new()
                            {
                                Enabled = true,
                                PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAskPolicy(),
                            },
                        },
                    ],
                    Version = 1,
                },
                Budget = new(
                    new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }
                ),
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Title = "title",
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.SessionUpdated,
            value.Type.Value()
        );
    }

    [Fact]
    public void StartEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsStartEvent(
            new BetaManagedAgentsAgentMessagePreview("id")
        );
        Assert.Equal(BetaManagedAgentsStreamSessionThreadEventsType.EventStart, value.Type.Value());
    }

    [Fact]
    public void DeltaEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsDeltaEvent()
        {
            Delta = new() { Content = new("Where is my order #1234?"), Index = 0 },
            EventID = "event_id",
        };
        Assert.Equal(BetaManagedAgentsStreamSessionThreadEventsType.EventDelta, value.Type.Value());
    }

    [Fact]
    public void SystemMessageEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsSystemMessageEvent()
        {
            ID = "id",
            Content = [new("Where is my order #1234?")],
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.SystemMessage,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionUsageEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new BetaManagedAgentsSessionUsageEvent()
        {
            ID = "id",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Usage = new()
            {
                ActiveSeconds = 0,
                CacheCreation = new() { Ephemeral1hInputTokens = 0, Ephemeral5mInputTokens = 0 },
                CacheReadInputTokens = 0,
                InputTokens = 0,
                ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                OutputTokens = 0,
                ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
            },
            Budget = new(new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }),
        };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.SessionUsage,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentMcpSkillReadEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentMcpSkillReadEvent()
            {
                ID = "id",
                EvaluatedPermission = BetaManagedAgentsAgentEvaluatedPermission.Allow,
                Evaluation = new BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
                McpServerName = "mcp_server_name",
                Path = "path",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
                SkillDescription = "skill_description",
                SkillName = "skill_name",
                SkillUri = "skill_uri",
                SkillVersion = "skill_version",
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpSkillRead,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentMcpSkillReadResultEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsAgentMcpSkillReadResultEvent()
            {
                ID = "id",
                Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                McpSkillReadID = "mcp_skill_read_id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpSkillReadResult,
            value.Type.Value()
        );
    }

    [Fact]
    public void UserMcpSkillConfirmationEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsUserMcpSkillConfirmationEvent()
            {
                ID = "id",
                Decision = new BetaManagedAgentsMcpSkillDecisionAllow(),
                McpSkillReadID = "mcp_skill_read_id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.UserMcpSkillConfirmation,
            value.Type.Value()
        );
    }

    [Fact]
    public void WorkflowRunCreatedEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsWorkflowRunCreatedEvent()
            {
                ID = "sevt_01JQ8Z6X8K2N4V7T9B3C5D1E",
                Description = "Reads each vendor's pricing page and tabulates the plans.",
                Name = "Compare the vendors",
                Phases =
                [
                    new()
                    {
                        ID = "wrph_011CZm4Kq7RtY2Wn8Vx3LbHd",
                        Description = null,
                        Name = "Collect the sources",
                    },
                ],
                ProcessedAt = DateTimeOffset.Parse("2026-10-01T18:02:11.412Z"),
                WorkflowRunID = "wrun_011CZm3vQ8pKx2Lr7Nq9TbYd",
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunCreated,
            value.Type.Value()
        );
    }

    [Fact]
    public void WorkflowRunStatusEndedEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsWorkflowRunStatusEndedEvent()
            {
                ID = "sevt_01JQ8ZC1V5B7N9M1K3J5H7GA",
                ProcessedAt = DateTimeOffset.Parse("2026-10-01T18:05:02.337Z"),
                Result = new BetaManagedAgentsWorkflowRunResultCompleted(),
                WorkflowRunID = "wrun_011CZm3vQ8pKx2Lr7Nq9TbYd",
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunStatusEnded,
            value.Type.Value()
        );
    }

    [Fact]
    public void WorkflowRunPhaseStartedEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsWorkflowRunPhaseStartedEvent()
            {
                ID = "sevt_01JQ8Z7M3P5R7T9V1X3Z5B7D",
                ProcessedAt = DateTimeOffset.Parse("2026-10-01T18:02:14.020Z"),
                WorkflowRunID = "wrun_011CZm3vQ8pKx2Lr7Nq9TbYd",
                WorkflowRunPhaseID = "wrph_011CZm4Kq7RtY2Wn8Vx3LbHd",
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunPhaseStarted,
            value.Type.Value()
        );
    }

    [Fact]
    public void WorkflowRunPhaseEndedEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsWorkflowRunPhaseEndedEvent()
            {
                ID = "sevt_01JQ8ZB9W2Y4A6C8E1G2J4L6",
                PhaseStartedID = "sevt_01JQ8Z7M3P5R7T9V1X3Z5B7D",
                ProcessedAt = DateTimeOffset.Parse("2026-10-01T18:04:47.905Z"),
                WorkflowRunID = "wrun_011CZm3vQ8pKx2Lr7Nq9TbYd",
                WorkflowRunPhaseID = "wrph_011CZm4Kq7RtY2Wn8Vx3LbHd",
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunPhaseEnded,
            value.Type.Value()
        );
    }

    [Fact]
    public void WorkflowRunStatusRunningEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsWorkflowRunStatusRunningEvent()
            {
                ID = "sevt_01JQ8Z6Y1M3P5R7T9V1X3Z5B",
                ProcessedAt = DateTimeOffset.Parse("2026-10-01T18:02:11.430Z"),
                WorkflowRunID = "wrun_011CZm3vQ8pKx2Lr7Nq9TbYd",
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunStatusRunning,
            value.Type.Value()
        );
    }

    [Fact]
    public void WorkflowRunStatusIdleEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsWorkflowRunStatusIdleEvent()
            {
                ID = "sevt_01JQ8Z9A4C6E8G1J2L4N6Q8S",
                ProcessedAt = DateTimeOffset.Parse("2026-10-01T18:03:20.118Z"),
                WorkflowRunID = "wrun_011CZm3vQ8pKx2Lr7Nq9TbYd",
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunStatusIdle,
            value.Type.Value()
        );
    }

    [Fact]
    public void WorkflowRunErrorEventTypeWorks()
    {
        BetaManagedAgentsStreamSessionThreadEvents value =
            new BetaManagedAgentsWorkflowRunErrorEvent()
            {
                ID = "sevt_01JQ8ZB7T3X5Z7C9E1G3J5L7",
                Error = new BetaManagedAgentsProgramWorkflowRunError(
                    "The workflow run's plan failed."
                ),
                ProcessedAt = DateTimeOffset.Parse("2026-10-01T18:05:02.301Z"),
                WorkflowRunID = "wrun_011CZm5tR2nHw6Jc9Ys4PdKf",
            };
        Assert.Equal(
            BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunError,
            value.Type.Value()
        );
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsStreamSessionThreadEvents value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "id": "sevt_011CZkZGPp1iBcp4kaQSihUm",
                  "type": "user.message",
                  "processed_at": "2026-03-15T10:00:00+00:00",
                  "session_thread_id": "session_thread_id",
                  "tool_use_id": "tool_use_id",
                  "is_error": true,
                  "name": "name",
                  "evaluated_permission": "allow",
                  "evaluation": {
                    "type": "always_allow"
                  },
                  "mcp_server_name": "mcp_server_name",
                  "stop_details": {
                    "category": "cyber",
                    "explanation": "explanation",
                    "type": "refusal"
                  },
                  "agent_name": "Researcher",
                  "workflow_run_id": null,
                  "iteration": 0,
                  "outcome_id": "outc_011CZkZRSw2kEfs6ncTVmjxP",
                  "description": "Produce a 2-page summary as summary.md",
                  "budget": {
                    "max_list_cost": {
                      "amount": "2500",
                      "currency": "USD"
                    },
                    "type": "limit"
                  },
                  "mcp_skill_read_id": "mcp_skill_read_id",
                  "workflow_run_phase_id": "wrph_011CZm4Kq7RtY2Wn8Vx3LbHd"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        string expectedID = "sevt_011CZkZGPp1iBcp4kaQSihUm";
        ApiEnum<string, BetaManagedAgentsStreamSessionThreadEventsType> expectedType =
            BetaManagedAgentsStreamSessionThreadEventsType.UserMessage;
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00+00:00");
        string expectedSessionThreadID = "session_thread_id";
        string expectedToolUseID = "tool_use_id";
        bool expectedIsError = true;
        string expectedName = "name";
        ApiEnum<string, BetaManagedAgentsAgentEvaluatedPermission> expectedEvaluatedPermission =
            BetaManagedAgentsAgentEvaluatedPermission.Allow;
        BetaManagedAgentsAgentToolEvaluation expectedEvaluation =
            new BetaManagedAgentsAgentToolEvaluationAlwaysAllow();
        string expectedMcpServerName = "mcp_server_name";
        BetaManagedAgentsSessionRefusalStopDetails expectedStopDetails = new()
        {
            Category = Category.Cyber,
            Explanation = "explanation",
        };
        string expectedAgentName = "Researcher";
        int expectedIteration = 0;
        string expectedOutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP";
        string expectedDescription = "Produce a 2-page summary as summary.md";
        BetaManagedAgentsBudgetLimit expectedBudget = new(
            new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }
        );
        string expectedMcpSkillReadID = "mcp_skill_read_id";
        string expectedWorkflowRunPhaseID = "wrph_011CZm4Kq7RtY2Wn8Vx3LbHd";

        Assert.Equal(expectedID, value.ID);
        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedProcessedAt, value.ProcessedAt);
        Assert.Equal(expectedSessionThreadID, value.SessionThreadID);
        Assert.Equal(expectedToolUseID, value.ToolUseID);
        Assert.Equal(expectedIsError, value.IsError);
        Assert.Equal(expectedName, value.Name);
        Assert.Equal(expectedEvaluatedPermission, value.EvaluatedPermission);
        Assert.Equal(expectedEvaluation, value.Evaluation);
        Assert.Equal(expectedMcpServerName, value.McpServerName);
        Assert.Equal(expectedStopDetails, value.StopDetails);
        Assert.Equal(expectedAgentName, value.AgentName);
        Assert.Null(value.WorkflowRunID);
        Assert.Equal(expectedIteration, value.Iteration);
        Assert.Equal(expectedOutcomeID, value.OutcomeID);
        Assert.Equal(expectedDescription, value.Description);
        Assert.Equal(expectedBudget, value.Budget);
        Assert.Equal(expectedMcpSkillReadID, value.McpSkillReadID);
        Assert.Equal(expectedWorkflowRunPhaseID, value.WorkflowRunPhaseID);

        BetaManagedAgentsStreamSessionThreadEvents emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Null(emptyValue.ID);
        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.ProcessedAt);
        Assert.Null(emptyValue.SessionThreadID);
        Assert.Null(emptyValue.ToolUseID);
        Assert.Null(emptyValue.IsError);
        Assert.Null(emptyValue.Name);
        Assert.Null(emptyValue.EvaluatedPermission);
        Assert.Null(emptyValue.Evaluation);
        Assert.Null(emptyValue.McpServerName);
        Assert.Null(emptyValue.StopDetails);
        Assert.Null(emptyValue.AgentName);
        Assert.Null(emptyValue.WorkflowRunID);
        Assert.Null(emptyValue.Iteration);
        Assert.Null(emptyValue.OutcomeID);
        Assert.Null(emptyValue.Description);
        Assert.Null(emptyValue.Budget);
        Assert.Null(emptyValue.McpSkillReadID);
        Assert.Null(emptyValue.WorkflowRunPhaseID);

        BetaManagedAgentsStreamSessionThreadEvents mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "id": [
                    "invalid"
                  ],
                  "processed_at": [
                    "invalid"
                  ],
                  "session_thread_id": [
                    "invalid"
                  ],
                  "tool_use_id": [
                    "invalid"
                  ],
                  "is_error": [
                    "invalid"
                  ],
                  "name": [
                    "invalid"
                  ],
                  "mcp_server_name": [
                    "invalid"
                  ],
                  "stop_details": [
                    "invalid"
                  ],
                  "agent_name": [
                    "invalid"
                  ],
                  "workflow_run_id": [
                    "invalid"
                  ],
                  "iteration": [
                    "invalid"
                  ],
                  "outcome_id": [
                    "invalid"
                  ],
                  "description": [
                    "invalid"
                  ],
                  "budget": [
                    "invalid"
                  ],
                  "mcp_skill_read_id": [
                    "invalid"
                  ],
                  "workflow_run_phase_id": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Null(mismatchedValue.ID);
        Assert.Null(mismatchedValue.ProcessedAt);
        Assert.Null(mismatchedValue.SessionThreadID);
        Assert.Null(mismatchedValue.ToolUseID);
        Assert.Null(mismatchedValue.IsError);
        Assert.Null(mismatchedValue.Name);
        Assert.Null(mismatchedValue.McpServerName);
        Assert.Null(mismatchedValue.StopDetails);
        Assert.Null(mismatchedValue.AgentName);
        Assert.Null(mismatchedValue.WorkflowRunID);
        Assert.Null(mismatchedValue.Iteration);
        Assert.Null(mismatchedValue.OutcomeID);
        Assert.Null(mismatchedValue.Description);
        Assert.Null(mismatchedValue.Budget);
        Assert.Null(mismatchedValue.McpSkillReadID);
        Assert.Null(mismatchedValue.WorkflowRunPhaseID);
    }
}

public class BetaManagedAgentsStreamSessionThreadEventsTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.UserMessage)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.UserInterrupt)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.UserToolConfirmation)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.UserCustomToolResult)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.AgentCustomToolUse)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.AgentMessage)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.AgentThinking)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpToolUse)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpToolResult)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.AgentToolUse)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.AgentToolResult)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.AgentThreadMessageReceived)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.AgentThreadMessageSent)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.AgentThreadContextCompacted)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SessionError)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusRescheduled)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusRunning)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusIdle)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusTerminated)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadCreated)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SpanOutcomeEvaluationStart)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SpanOutcomeEvaluationEnd)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SpanModelRequestStart)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SpanModelRequestEnd)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SpanOutcomeEvaluationOngoing)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.UserDefineOutcome)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SessionDeleted)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusRunning)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusIdle)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusTerminated)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.UserToolResult)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusRescheduled)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SessionUpdated)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.EventStart)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.EventDelta)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SystemMessage)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SessionUsage)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpSkillRead)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpSkillReadResult)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.UserMcpSkillConfirmation)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunCreated)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunStatusEnded)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunPhaseStarted)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunPhaseEnded)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunStatusRunning)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunStatusIdle)]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunError)]
    public void Validation_Works(BetaManagedAgentsStreamSessionThreadEventsType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsStreamSessionThreadEventsType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsStreamSessionThreadEventsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.UserMessage, 0, "user.message")]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.UserInterrupt, 1, "user.interrupt")]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.UserToolConfirmation,
        2,
        "user.tool_confirmation"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.UserCustomToolResult,
        3,
        "user.custom_tool_result"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.AgentCustomToolUse,
        4,
        "agent.custom_tool_use"
    )]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.AgentMessage, 5, "agent.message")]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.AgentThinking, 6, "agent.thinking")]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpToolUse,
        7,
        "agent.mcp_tool_use"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpToolResult,
        8,
        "agent.mcp_tool_result"
    )]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.AgentToolUse, 9, "agent.tool_use")]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.AgentToolResult,
        10,
        "agent.tool_result"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.AgentThreadMessageReceived,
        11,
        "agent.thread_message_received"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.AgentThreadMessageSent,
        12,
        "agent.thread_message_sent"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.AgentThreadContextCompacted,
        13,
        "agent.thread_context_compacted"
    )]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SessionError, 14, "session.error")]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusRescheduled,
        15,
        "session.status_rescheduled"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusRunning,
        16,
        "session.status_running"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusIdle,
        17,
        "session.status_idle"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.SessionStatusTerminated,
        18,
        "session.status_terminated"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadCreated,
        19,
        "session.thread_created"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.SpanOutcomeEvaluationStart,
        20,
        "span.outcome_evaluation_start"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.SpanOutcomeEvaluationEnd,
        21,
        "span.outcome_evaluation_end"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.SpanModelRequestStart,
        22,
        "span.model_request_start"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.SpanModelRequestEnd,
        23,
        "span.model_request_end"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.SpanOutcomeEvaluationOngoing,
        24,
        "span.outcome_evaluation_ongoing"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.UserDefineOutcome,
        25,
        "user.define_outcome"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.SessionDeleted,
        26,
        "session.deleted"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusRunning,
        27,
        "session.thread_status_running"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusIdle,
        28,
        "session.thread_status_idle"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusTerminated,
        29,
        "session.thread_status_terminated"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.UserToolResult,
        30,
        "user.tool_result"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.SessionThreadStatusRescheduled,
        31,
        "session.thread_status_rescheduled"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.SessionUpdated,
        32,
        "session.updated"
    )]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.EventStart, 33, "event_start")]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.EventDelta, 34, "event_delta")]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SystemMessage, 35, "system.message")]
    [InlineData(BetaManagedAgentsStreamSessionThreadEventsType.SessionUsage, 36, "session.usage")]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpSkillRead,
        1285440736,
        "agent.mcp_skill_read"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.AgentMcpSkillReadResult,
        174223786,
        "agent.mcp_skill_read_result"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.UserMcpSkillConfirmation,
        1217274032,
        "user.mcp_skill_confirmation"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunCreated,
        37,
        "workflow_run.created"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunStatusEnded,
        38,
        "workflow_run.status_ended"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunPhaseStarted,
        39,
        "workflow_run.phase_started"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunPhaseEnded,
        40,
        "workflow_run.phase_ended"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunStatusRunning,
        41,
        "workflow_run.status_running"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunStatusIdle,
        42,
        "workflow_run.status_idle"
    )]
    [InlineData(
        BetaManagedAgentsStreamSessionThreadEventsType.WorkflowRunError,
        43,
        "workflow_run.error"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsStreamSessionThreadEventsType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsStreamSessionThreadEventsType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsStreamSessionThreadEventsType>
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
            ApiEnum<string, BetaManagedAgentsStreamSessionThreadEventsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsStreamSessionThreadEventsType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
