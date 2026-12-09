using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Agents;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Bedrock.Sessions;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;
using Anthropic.Models.Beta.Bedrock.Sessions.Threads;
using Anthropic.Models.Beta.Sessions;
using Events = Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Threads;

public class BetaManagedAgentsStreamBedrockSessionThreadEventsTest : TestBase
{
    [Fact]
    public void BedrockUserMessageEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockUserMessageEvent()
            {
                ID = "sevt_011CZkZGPp1iBcp4kaQSihUm",
                Content = [new Events::BetaManagedAgentsTextBlock("Summarize claim 2291.")],
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            };
        value.Validate();
    }

    [Fact]
    public void BedrockUserInterruptEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockUserInterruptEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        value.Validate();
    }

    [Fact]
    public void BedrockUserToolConfirmationEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockUserToolConfirmationEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Result = Result.Allow,
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                ToolUseID = "sevt_c",
                DenyMessage = "deny_message",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        value.Validate();
    }

    [Fact]
    public void BedrockUserCustomToolResultEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockUserCustomToolResultEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                CustomToolUseID = "custom_tool_use_id",
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        value.Validate();
    }

    [Fact]
    public void BedrockUserDefineOutcomeEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockUserDefineOutcomeEvent()
            {
                ID = "sevt_011CZkZSTx3mFgt7odUWmkyq",
                Description = "Produce a 2-page summary as summary.md",
                MaxIterations = 3,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
                Rubric = new Events::BetaManagedAgentsTextRubric(
                    "Must cover all five sections; cite sources inline."
                ),
                SentBy = null,
            };
        value.Validate();
    }

    [Fact]
    public void UserToolResultEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsUserToolResultEvent()
            {
                ID = "id",
                ToolUseID = "tool_use_id",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        value.Validate();
    }

    [Fact]
    public void BedrockSystemMessageEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockSystemMessageEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Content = [new("Where is my order #1234?")],
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void AgentCustomToolUseEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentCustomToolUseEvent()
            {
                ID = "id",
                Input = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Name = "name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EvaluatedPermission = Events::BetaManagedAgentsAgentEvaluatedPermission.Allow,
                Evaluation = new Events::BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
                SessionThreadID = "session_thread_id",
            };
        value.Validate();
    }

    [Fact]
    public void AgentMessageEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentMessageEvent()
            {
                ID = "sevt_011CZkZHPq1jCdq5mbRTjiVn",
                Content =
                [
                    new Events::BetaManagedAgentsTextBlock("Let me look up order #1234 for you."),
                ],
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            };
        value.Validate();
    }

    [Fact]
    public void AgentThinkingEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentThinkingEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void AgentMcpToolUseEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentMcpToolUseEvent()
            {
                ID = "id",
                Input = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                McpServerName = "mcp_server_name",
                Name = "name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EvaluatedPermission = Events::BetaManagedAgentsAgentEvaluatedPermission.Allow,
                Evaluation = new Events::BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
                SessionThreadID = "session_thread_id",
            };
        value.Validate();
    }

    [Fact]
    public void BedrockAgentMcpToolResultEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockAgentMcpToolResultEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                McpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void AgentToolUseEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentToolUseEvent()
            {
                ID = "id",
                Input = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Name = "name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EvaluatedPermission = Events::BetaManagedAgentsAgentEvaluatedPermission.Allow,
                Evaluation = new Events::BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
                SessionThreadID = "session_thread_id",
            };
        value.Validate();
    }

    [Fact]
    public void BedrockAgentToolResultEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockAgentToolResultEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            };
        value.Validate();
    }

    [Fact]
    public void AgentThreadMessageReceivedEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentThreadMessageReceivedEvent()
            {
                ID = "id",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                FromSessionThreadID = "from_session_thread_id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                FromAgentName = "from_agent_name",
            };
        value.Validate();
    }

    [Fact]
    public void AgentThreadMessageSentEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentThreadMessageSentEvent()
            {
                ID = "id",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ToSessionThreadID = "to_session_thread_id",
                ToAgentName = "to_agent_name",
            };
        value.Validate();
    }

    [Fact]
    public void AgentThreadContextCompactedEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentThreadContextCompactedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void BedrockSessionErrorEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockSessionErrorEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Error = new Events::BetaManagedAgentsToolUseLimitReachedError()
                {
                    Message =
                        "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
                    RetryStatus = new Events::BetaManagedAgentsRetryStatusExhausted(),
                },
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SessionStatusRescheduledEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionStatusRescheduledEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SessionStatusRunningEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionStatusRunningEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SessionStatusIdleEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionStatusIdleEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StopDetails = new()
                {
                    Category = Events::Category.Cyber,
                    Explanation = "explanation",
                },
                StopReason = new Events::BetaManagedAgentsSessionEndTurn(),
            };
        value.Validate();
    }

    [Fact]
    public void SessionStatusTerminatedEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionStatusTerminatedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SessionThreadCreatedEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionThreadCreatedEvent()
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
    public void SessionThreadStatusRunningEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionThreadStatusRunningEvent()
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
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionThreadStatusIdleEvent()
            {
                ID = "sevt_011CZkZXYc8qKmy2tiZbrpDv",
                AgentName = "Researcher",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                StopDetails = null,
                StopReason = new Events::BetaManagedAgentsSessionEndTurn(),
            };
        value.Validate();
    }

    [Fact]
    public void SessionThreadStatusTerminatedEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionThreadStatusTerminatedEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        value.Validate();
    }

    [Fact]
    public void SessionThreadStatusRescheduledEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionThreadStatusRescheduledEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        value.Validate();
    }

    [Fact]
    public void BedrockSessionUpdatedEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockSessionUpdatedEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                Agent = new()
                {
                    ID = "id",
                    Description = "description",
                    McpServers =
                    [
                        new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                        {
                            GatewayArn =
                                "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                            Name = "example-mcp",
                        },
                    ],
                    Model = new()
                    {
                        ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                        Effort = new BetaManagedAgentsEffortLow(),
                        InferenceGeo = "inference_geo",
                        Speed = Speed.Standard,
                    },
                    Multiagent = new BetaManagedAgentsBedrockSessionMultiagentCoordinator(
                        [
                            new BetaManagedAgentsBedrockSessionThreadAgent()
                            {
                                ID = "id",
                                Description = "description",
                                McpServers =
                                [
                                    new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                                    {
                                        GatewayArn =
                                            "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                                        Name = "example-mcp",
                                    },
                                ],
                                Model = new()
                                {
                                    ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                                    Effort = new BetaManagedAgentsEffortLow(),
                                    InferenceGeo = "inference_geo",
                                    Speed = Speed.Standard,
                                },
                                Name = "name",
                                Skills =
                                [
                                    new BetaManagedAgentsSandboxPathSkill("/workspace/skills"),
                                ],
                                System = "system",
                                Tools =
                                [
                                    new BetaManagedAgentsAgentToolset20260401()
                                    {
                                        Configs =
                                        [
                                            new BetaManagedAgentsBashToolConfig()
                                            {
                                                Enabled = true,
                                                PermissionPolicy =
                                                    new BetaManagedAgentsAlwaysAllowPolicy(),
                                            },
                                        ],
                                        DefaultConfig = new()
                                        {
                                            Enabled = true,
                                            PermissionPolicy =
                                                new BetaManagedAgentsAlwaysAllowPolicy(),
                                        },
                                    },
                                ],
                                Version = 0,
                            },
                        ]
                    ),
                    Name = "name",
                    Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                    System = "system",
                    Tools =
                    [
                        new BetaManagedAgentsAgentToolset20260401()
                        {
                            Configs =
                            [
                                new BetaManagedAgentsBashToolConfig()
                                {
                                    Enabled = true,
                                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                                },
                            ],
                            DefaultConfig = new()
                            {
                                Enabled = true,
                                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                            },
                        },
                    ],
                    Version = 0,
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
    public void SessionDeletedEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionDeletedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SessionUsageEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsSessionUsageEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Usage = new()
                {
                    ActiveSeconds = 0,
                    CacheCreation = new()
                    {
                        Ephemeral1hInputTokens = 0,
                        Ephemeral5mInputTokens = 0,
                    },
                    CacheReadInputTokens = 0,
                    InputTokens = 0,
                    ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                    OutputTokens = 0,
                    ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
                },
                Budget = new(
                    new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }
                ),
            };
        value.Validate();
    }

    [Fact]
    public void BedrockAgentMcpElicitationEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockAgentMcpElicitationEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                McpServerName = "mcp_server_name",
                McpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Request = new BetaManagedAgentsBedrockMcpElicitationUrlRequest()
                {
                    Message = "message",
                    Url = "url",
                },
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        value.Validate();
    }

    [Fact]
    public void BedrockUserMcpElicitationResponseEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockUserMcpElicitationResponseEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                McpElicitationID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Response = new BetaManagedAgentsBedrockMcpElicitationAccept(),
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        value.Validate();
    }

    [Fact]
    public void SpanModelRequestStartEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSpanModelRequestStartEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SpanModelRequestEndEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSpanModelRequestEndEvent()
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
                    Speed = Events::Speed.Standard,
                },
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SpanOutcomeEvaluationStartEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSpanOutcomeEvaluationStartEvent()
            {
                ID = "sevt_011CZkZTUy4mGhu8peVXnmzr",
                Iteration = 0,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SpanOutcomeEvaluationOngoingEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent()
            {
                ID = "sevt_011CZkZbCG2uPpc6xmDfvTzh",
                Iteration = 0,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SpanOutcomeEvaluationEndEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSpanOutcomeEvaluationEndEvent()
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
                    Speed = Events::Speed.Standard,
                },
            };
        value.Validate();
    }

    [Fact]
    public void StartEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value = new BetaManagedAgentsStartEvent(
            new BetaManagedAgentsAgentMessagePreview("id")
        );
        value.Validate();
    }

    [Fact]
    public void DeltaEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value = new BetaManagedAgentsDeltaEvent()
        {
            Delta = new() { Content = new("Where is my order #1234?"), Index = 0 },
            EventID = "event_id",
        };
        value.Validate();
    }

    [Fact]
    public void BedrockUserMessageEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockUserMessageEvent()
            {
                ID = "sevt_011CZkZGPp1iBcp4kaQSihUm",
                Content = [new Events::BetaManagedAgentsTextBlock("Summarize claim 2291.")],
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockUserInterruptEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockUserInterruptEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockUserToolConfirmationEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockUserToolConfirmationEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Result = Result.Allow,
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                ToolUseID = "sevt_c",
                DenyMessage = "deny_message",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockUserCustomToolResultEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockUserCustomToolResultEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                CustomToolUseID = "custom_tool_use_id",
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockUserDefineOutcomeEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockUserDefineOutcomeEvent()
            {
                ID = "sevt_011CZkZSTx3mFgt7odUWmkyq",
                Description = "Produce a 2-page summary as summary.md",
                MaxIterations = 3,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
                Rubric = new Events::BetaManagedAgentsTextRubric(
                    "Must cover all five sections; cite sources inline."
                ),
                SentBy = null,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserToolResultEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsUserToolResultEvent()
            {
                ID = "id",
                ToolUseID = "tool_use_id",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockSystemMessageEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockSystemMessageEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Content = [new("Where is my order #1234?")],
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentCustomToolUseEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentCustomToolUseEvent()
            {
                ID = "id",
                Input = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Name = "name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EvaluatedPermission = Events::BetaManagedAgentsAgentEvaluatedPermission.Allow,
                Evaluation = new Events::BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentMessageEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentMessageEvent()
            {
                ID = "sevt_011CZkZHPq1jCdq5mbRTjiVn",
                Content =
                [
                    new Events::BetaManagedAgentsTextBlock("Let me look up order #1234 for you."),
                ],
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentThinkingEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentThinkingEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentMcpToolUseEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentMcpToolUseEvent()
            {
                ID = "id",
                Input = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                McpServerName = "mcp_server_name",
                Name = "name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EvaluatedPermission = Events::BetaManagedAgentsAgentEvaluatedPermission.Allow,
                Evaluation = new Events::BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockAgentMcpToolResultEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockAgentMcpToolResultEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                McpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentToolUseEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentToolUseEvent()
            {
                ID = "id",
                Input = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Name = "name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EvaluatedPermission = Events::BetaManagedAgentsAgentEvaluatedPermission.Allow,
                Evaluation = new Events::BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockAgentToolResultEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockAgentToolResultEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentThreadMessageReceivedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentThreadMessageReceivedEvent()
            {
                ID = "id",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                FromSessionThreadID = "from_session_thread_id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                FromAgentName = "from_agent_name",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentThreadMessageSentEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentThreadMessageSentEvent()
            {
                ID = "id",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ToSessionThreadID = "to_session_thread_id",
                ToAgentName = "to_agent_name",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentThreadContextCompactedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentThreadContextCompactedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockSessionErrorEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockSessionErrorEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Error = new Events::BetaManagedAgentsToolUseLimitReachedError()
                {
                    Message =
                        "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
                    RetryStatus = new Events::BetaManagedAgentsRetryStatusExhausted(),
                },
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionStatusRescheduledEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionStatusRescheduledEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionStatusRunningEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionStatusRunningEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionStatusIdleEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionStatusIdleEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StopDetails = new()
                {
                    Category = Events::Category.Cyber,
                    Explanation = "explanation",
                },
                StopReason = new Events::BetaManagedAgentsSessionEndTurn(),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionStatusTerminatedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionStatusTerminatedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadCreatedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionThreadCreatedEvent()
            {
                ID = "sevt_011CZkZWXb7pJkx1shYaqoCu",
                AgentName = "Researcher",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                WorkflowRunID = null,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadStatusRunningEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionThreadStatusRunningEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadStatusIdleEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionThreadStatusIdleEvent()
            {
                ID = "sevt_011CZkZXYc8qKmy2tiZbrpDv",
                AgentName = "Researcher",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                StopDetails = null,
                StopReason = new Events::BetaManagedAgentsSessionEndTurn(),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadStatusTerminatedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionThreadStatusTerminatedEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadStatusRescheduledEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionThreadStatusRescheduledEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockSessionUpdatedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockSessionUpdatedEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                Agent = new()
                {
                    ID = "id",
                    Description = "description",
                    McpServers =
                    [
                        new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                        {
                            GatewayArn =
                                "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                            Name = "example-mcp",
                        },
                    ],
                    Model = new()
                    {
                        ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                        Effort = new BetaManagedAgentsEffortLow(),
                        InferenceGeo = "inference_geo",
                        Speed = Speed.Standard,
                    },
                    Multiagent = new BetaManagedAgentsBedrockSessionMultiagentCoordinator(
                        [
                            new BetaManagedAgentsBedrockSessionThreadAgent()
                            {
                                ID = "id",
                                Description = "description",
                                McpServers =
                                [
                                    new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                                    {
                                        GatewayArn =
                                            "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                                        Name = "example-mcp",
                                    },
                                ],
                                Model = new()
                                {
                                    ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                                    Effort = new BetaManagedAgentsEffortLow(),
                                    InferenceGeo = "inference_geo",
                                    Speed = Speed.Standard,
                                },
                                Name = "name",
                                Skills =
                                [
                                    new BetaManagedAgentsSandboxPathSkill("/workspace/skills"),
                                ],
                                System = "system",
                                Tools =
                                [
                                    new BetaManagedAgentsAgentToolset20260401()
                                    {
                                        Configs =
                                        [
                                            new BetaManagedAgentsBashToolConfig()
                                            {
                                                Enabled = true,
                                                PermissionPolicy =
                                                    new BetaManagedAgentsAlwaysAllowPolicy(),
                                            },
                                        ],
                                        DefaultConfig = new()
                                        {
                                            Enabled = true,
                                            PermissionPolicy =
                                                new BetaManagedAgentsAlwaysAllowPolicy(),
                                        },
                                    },
                                ],
                                Version = 0,
                            },
                        ]
                    ),
                    Name = "name",
                    Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                    System = "system",
                    Tools =
                    [
                        new BetaManagedAgentsAgentToolset20260401()
                        {
                            Configs =
                            [
                                new BetaManagedAgentsBashToolConfig()
                                {
                                    Enabled = true,
                                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                                },
                            ],
                            DefaultConfig = new()
                            {
                                Enabled = true,
                                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                            },
                        },
                    ],
                    Version = 0,
                },
                Budget = new(
                    new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }
                ),
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Title = "title",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionDeletedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionDeletedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionUsageEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsSessionUsageEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Usage = new()
                {
                    ActiveSeconds = 0,
                    CacheCreation = new()
                    {
                        Ephemeral1hInputTokens = 0,
                        Ephemeral5mInputTokens = 0,
                    },
                    CacheReadInputTokens = 0,
                    InputTokens = 0,
                    ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                    OutputTokens = 0,
                    ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
                },
                Budget = new(
                    new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }
                ),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockAgentMcpElicitationEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockAgentMcpElicitationEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                McpServerName = "mcp_server_name",
                McpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Request = new BetaManagedAgentsBedrockMcpElicitationUrlRequest()
                {
                    Message = "message",
                    Url = "url",
                },
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockUserMcpElicitationResponseEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockUserMcpElicitationResponseEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                McpElicitationID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Response = new BetaManagedAgentsBedrockMcpElicitationAccept(),
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SpanModelRequestStartEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSpanModelRequestStartEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SpanModelRequestEndEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSpanModelRequestEndEvent()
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
                    Speed = Events::Speed.Standard,
                },
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SpanOutcomeEvaluationStartEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSpanOutcomeEvaluationStartEvent()
            {
                ID = "sevt_011CZkZTUy4mGhu8peVXnmzr",
                Iteration = 0,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SpanOutcomeEvaluationOngoingEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent()
            {
                ID = "sevt_011CZkZbCG2uPpc6xmDfvTzh",
                Iteration = 0,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SpanOutcomeEvaluationEndEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSpanOutcomeEvaluationEndEvent()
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
                    Speed = Events::Speed.Standard,
                },
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StartEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value = new BetaManagedAgentsStartEvent(
            new BetaManagedAgentsAgentMessagePreview("id")
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DeltaEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value = new BetaManagedAgentsDeltaEvent()
        {
            Delta = new() { Content = new("Where is my order #1234?"), Index = 0 },
            EventID = "event_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockUserMessageEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockUserMessageEvent()
            {
                ID = "sevt_011CZkZGPp1iBcp4kaQSihUm",
                Content = [new Events::BetaManagedAgentsTextBlock("Summarize claim 2291.")],
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserMessage,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockUserInterruptEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockUserInterruptEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserInterrupt,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockUserToolConfirmationEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockUserToolConfirmationEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Result = Result.Allow,
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                ToolUseID = "sevt_c",
                DenyMessage = "deny_message",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserToolConfirmation,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockUserCustomToolResultEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockUserCustomToolResultEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                CustomToolUseID = "custom_tool_use_id",
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserCustomToolResult,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockUserDefineOutcomeEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockUserDefineOutcomeEvent()
            {
                ID = "sevt_011CZkZSTx3mFgt7odUWmkyq",
                Description = "Produce a 2-page summary as summary.md",
                MaxIterations = 3,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
                Rubric = new Events::BetaManagedAgentsTextRubric(
                    "Must cover all five sections; cite sources inline."
                ),
                SentBy = null,
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserDefineOutcome,
            value.Type.Value()
        );
    }

    [Fact]
    public void UserToolResultEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsUserToolResultEvent()
            {
                ID = "id",
                ToolUseID = "tool_use_id",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserToolResult,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockSystemMessageEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockSystemMessageEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Content = [new("Where is my order #1234?")],
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.SystemMessage,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentCustomToolUseEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentCustomToolUseEvent()
            {
                ID = "id",
                Input = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Name = "name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EvaluatedPermission = Events::BetaManagedAgentsAgentEvaluatedPermission.Allow,
                Evaluation = new Events::BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentCustomToolUse,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentMessageEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentMessageEvent()
            {
                ID = "sevt_011CZkZHPq1jCdq5mbRTjiVn",
                Content =
                [
                    new Events::BetaManagedAgentsTextBlock("Let me look up order #1234 for you."),
                ],
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMessage,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentThinkingEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentThinkingEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThinking,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentMcpToolUseEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentMcpToolUseEvent()
            {
                ID = "id",
                Input = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                McpServerName = "mcp_server_name",
                Name = "name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EvaluatedPermission = Events::BetaManagedAgentsAgentEvaluatedPermission.Allow,
                Evaluation = new Events::BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMcpToolUse,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockAgentMcpToolResultEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockAgentMcpToolResultEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                McpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMcpToolResult,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentToolUseEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentToolUseEvent()
            {
                ID = "id",
                Input = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Name = "name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EvaluatedPermission = Events::BetaManagedAgentsAgentEvaluatedPermission.Allow,
                Evaluation = new Events::BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentToolUse,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockAgentToolResultEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockAgentToolResultEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentToolResult,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentThreadMessageReceivedEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentThreadMessageReceivedEvent()
            {
                ID = "id",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                FromSessionThreadID = "from_session_thread_id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                FromAgentName = "from_agent_name",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThreadMessageReceived,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentThreadMessageSentEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentThreadMessageSentEvent()
            {
                ID = "id",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ToSessionThreadID = "to_session_thread_id",
                ToAgentName = "to_agent_name",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThreadMessageSent,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentThreadContextCompactedEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsAgentThreadContextCompactedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThreadContextCompacted,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockSessionErrorEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockSessionErrorEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Error = new Events::BetaManagedAgentsToolUseLimitReachedError()
                {
                    Message =
                        "This turn stopped because the agent loop reached its limit of 500 tool-use rounds since the turn started or last resumed. A round is one model response that calls tools, plus running those tools. Nothing failed. Send the session a new message to continue; nothing from the stopped turn is discarded.",
                    RetryStatus = new Events::BetaManagedAgentsRetryStatusExhausted(),
                },
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionError,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionStatusRescheduledEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionStatusRescheduledEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusRescheduled,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionStatusRunningEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionStatusRunningEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusRunning,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionStatusIdleEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionStatusIdleEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StopDetails = new()
                {
                    Category = Events::Category.Cyber,
                    Explanation = "explanation",
                },
                StopReason = new Events::BetaManagedAgentsSessionEndTurn(),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusIdle,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionStatusTerminatedEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionStatusTerminatedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusTerminated,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionThreadCreatedEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionThreadCreatedEvent()
            {
                ID = "sevt_011CZkZWXb7pJkx1shYaqoCu",
                AgentName = "Researcher",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                WorkflowRunID = null,
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadCreated,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionThreadStatusRunningEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionThreadStatusRunningEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusRunning,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionThreadStatusIdleEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionThreadStatusIdleEvent()
            {
                ID = "sevt_011CZkZXYc8qKmy2tiZbrpDv",
                AgentName = "Researcher",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                StopDetails = null,
                StopReason = new Events::BetaManagedAgentsSessionEndTurn(),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusIdle,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionThreadStatusTerminatedEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionThreadStatusTerminatedEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusTerminated,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionThreadStatusRescheduledEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionThreadStatusRescheduledEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusRescheduled,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockSessionUpdatedEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockSessionUpdatedEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                Agent = new()
                {
                    ID = "id",
                    Description = "description",
                    McpServers =
                    [
                        new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                        {
                            GatewayArn =
                                "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                            Name = "example-mcp",
                        },
                    ],
                    Model = new()
                    {
                        ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                        Effort = new BetaManagedAgentsEffortLow(),
                        InferenceGeo = "inference_geo",
                        Speed = Speed.Standard,
                    },
                    Multiagent = new BetaManagedAgentsBedrockSessionMultiagentCoordinator(
                        [
                            new BetaManagedAgentsBedrockSessionThreadAgent()
                            {
                                ID = "id",
                                Description = "description",
                                McpServers =
                                [
                                    new BetaManagedAgentsAwsAgentCoreGatewayMcpServer()
                                    {
                                        GatewayArn =
                                            "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                                        Name = "example-mcp",
                                    },
                                ],
                                Model = new()
                                {
                                    ID = BetaManagedAgentsModel.ClaudeOpus5_5,
                                    Effort = new BetaManagedAgentsEffortLow(),
                                    InferenceGeo = "inference_geo",
                                    Speed = Speed.Standard,
                                },
                                Name = "name",
                                Skills =
                                [
                                    new BetaManagedAgentsSandboxPathSkill("/workspace/skills"),
                                ],
                                System = "system",
                                Tools =
                                [
                                    new BetaManagedAgentsAgentToolset20260401()
                                    {
                                        Configs =
                                        [
                                            new BetaManagedAgentsBashToolConfig()
                                            {
                                                Enabled = true,
                                                PermissionPolicy =
                                                    new BetaManagedAgentsAlwaysAllowPolicy(),
                                            },
                                        ],
                                        DefaultConfig = new()
                                        {
                                            Enabled = true,
                                            PermissionPolicy =
                                                new BetaManagedAgentsAlwaysAllowPolicy(),
                                        },
                                    },
                                ],
                                Version = 0,
                            },
                        ]
                    ),
                    Name = "name",
                    Skills = [new BetaManagedAgentsSandboxPathSkill("/workspace/skills")],
                    System = "system",
                    Tools =
                    [
                        new BetaManagedAgentsAgentToolset20260401()
                        {
                            Configs =
                            [
                                new BetaManagedAgentsBashToolConfig()
                                {
                                    Enabled = true,
                                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                                },
                            ],
                            DefaultConfig = new()
                            {
                                Enabled = true,
                                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                            },
                        },
                    ],
                    Version = 0,
                },
                Budget = new(
                    new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }
                ),
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Title = "title",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionUpdated,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionDeletedEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSessionDeletedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionDeleted,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionUsageEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsSessionUsageEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Usage = new()
                {
                    ActiveSeconds = 0,
                    CacheCreation = new()
                    {
                        Ephemeral1hInputTokens = 0,
                        Ephemeral5mInputTokens = 0,
                    },
                    CacheReadInputTokens = 0,
                    InputTokens = 0,
                    ListCost = new() { Amount = "2500", Currency = BetaCurrency.Usd },
                    OutputTokens = 0,
                    ServerToolUse = new() { WebFetchRequests = 0, WebSearchRequests = 3 },
                },
                Budget = new(
                    new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }
                ),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionUsage,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockAgentMcpElicitationEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockAgentMcpElicitationEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                McpServerName = "mcp_server_name",
                McpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Request = new BetaManagedAgentsBedrockMcpElicitationUrlRequest()
                {
                    Message = "message",
                    Url = "url",
                },
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMcpElicitation,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockUserMcpElicitationResponseEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new BetaManagedAgentsBedrockUserMcpElicitationResponseEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                McpElicitationID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Response = new BetaManagedAgentsBedrockMcpElicitationAccept(),
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserMcpElicitationResponse,
            value.Type.Value()
        );
    }

    [Fact]
    public void SpanModelRequestStartEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSpanModelRequestStartEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanModelRequestStart,
            value.Type.Value()
        );
    }

    [Fact]
    public void SpanModelRequestEndEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSpanModelRequestEndEvent()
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
                    Speed = Events::Speed.Standard,
                },
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanModelRequestEnd,
            value.Type.Value()
        );
    }

    [Fact]
    public void SpanOutcomeEvaluationStartEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSpanOutcomeEvaluationStartEvent()
            {
                ID = "sevt_011CZkZTUy4mGhu8peVXnmzr",
                Iteration = 0,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanOutcomeEvaluationStart,
            value.Type.Value()
        );
    }

    [Fact]
    public void SpanOutcomeEvaluationOngoingEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent()
            {
                ID = "sevt_011CZkZbCG2uPpc6xmDfvTzh",
                Iteration = 0,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanOutcomeEvaluationOngoing,
            value.Type.Value()
        );
    }

    [Fact]
    public void SpanOutcomeEvaluationEndEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value =
            new Events::BetaManagedAgentsSpanOutcomeEvaluationEndEvent()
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
                    Speed = Events::Speed.Standard,
                },
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanOutcomeEvaluationEnd,
            value.Type.Value()
        );
    }

    [Fact]
    public void StartEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value = new BetaManagedAgentsStartEvent(
            new BetaManagedAgentsAgentMessagePreview("id")
        );
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.EventStart,
            value.Type.Value()
        );
    }

    [Fact]
    public void DeltaEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value = new BetaManagedAgentsDeltaEvent()
        {
            Delta = new() { Content = new("Where is my order #1234?"), Index = 0 },
            EventID = "event_id",
        };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.EventDelta,
            value.Type.Value()
        );
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsStreamBedrockSessionThreadEvents value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "id": "sevt_011CZkZGPp1iBcp4kaQSihUm",
                  "sent_by": {
                    "arn": "arn:aws:iam::111122223333:role/ExampleRole",
                    "role_id": "AROAEXAMPLEID",
                    "type": "role_actor"
                  },
                  "type": "user.message",
                  "processed_at": "2026-03-15T10:00:00+00:00",
                  "session_thread_id": "sthr_012LX7dNApLCnCkFdLAa4pCh",
                  "tool_use_id": "sevt_c",
                  "is_error": true,
                  "outcome_id": "outc_011CZkZRSw2kEfs6ncTVmjxP",
                  "name": "name",
                  "evaluated_permission": "allow",
                  "evaluation": {
                    "type": "always_allow"
                  },
                  "mcp_server_name": "mcp_server_name",
                  "mcp_tool_use_id": "sevt_012LX7dNApLCnCkFdLAa4pCh",
                  "stop_details": {
                    "category": "cyber",
                    "explanation": "explanation",
                    "type": "refusal"
                  },
                  "agent_name": "Researcher",
                  "budget": {
                    "max_list_cost": {
                      "amount": "2500",
                      "currency": "USD"
                    },
                    "type": "limit"
                  },
                  "iteration": 0
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        string expectedID = "sevt_011CZkZGPp1iBcp4kaQSihUm";
        BetaManagedAgentsCallerIdentity expectedSentBy = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn:aws:iam::111122223333:role/ExampleRole",
            RoleID = "AROAEXAMPLEID",
        };
        ApiEnum<string, BetaManagedAgentsStreamBedrockSessionThreadEventsType> expectedType =
            BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserMessage;
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00+00:00");
        string expectedSessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh";
        string expectedToolUseID = "sevt_c";
        bool expectedIsError = true;
        string expectedOutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP";
        string expectedName = "name";
        ApiEnum<
            string,
            Events::BetaManagedAgentsAgentEvaluatedPermission
        > expectedEvaluatedPermission = Events::BetaManagedAgentsAgentEvaluatedPermission.Allow;
        Events::BetaManagedAgentsAgentToolEvaluation expectedEvaluation =
            new Events::BetaManagedAgentsAgentToolEvaluationAlwaysAllow();
        string expectedMcpServerName = "mcp_server_name";
        string expectedMcpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        Events::BetaManagedAgentsSessionRefusalStopDetails expectedStopDetails = new()
        {
            Category = Events::Category.Cyber,
            Explanation = "explanation",
        };
        string expectedAgentName = "Researcher";
        BetaManagedAgentsBudgetLimit expectedBudget = new(
            new BetaMonetaryAmount() { Amount = "2500", Currency = BetaCurrency.Usd }
        );
        int expectedIteration = 0;

        Assert.Equal(expectedID, value.ID);
        Assert.Equal(expectedSentBy, value.SentBy);
        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedProcessedAt, value.ProcessedAt);
        Assert.Equal(expectedSessionThreadID, value.SessionThreadID);
        Assert.Equal(expectedToolUseID, value.ToolUseID);
        Assert.Equal(expectedIsError, value.IsError);
        Assert.Equal(expectedOutcomeID, value.OutcomeID);
        Assert.Equal(expectedName, value.Name);
        Assert.Equal(expectedEvaluatedPermission, value.EvaluatedPermission);
        Assert.Equal(expectedEvaluation, value.Evaluation);
        Assert.Equal(expectedMcpServerName, value.McpServerName);
        Assert.Equal(expectedMcpToolUseID, value.McpToolUseID);
        Assert.Equal(expectedStopDetails, value.StopDetails);
        Assert.Equal(expectedAgentName, value.AgentName);
        Assert.Equal(expectedBudget, value.Budget);
        Assert.Equal(expectedIteration, value.Iteration);

        BetaManagedAgentsStreamBedrockSessionThreadEvents emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Null(emptyValue.ID);
        Assert.Null(emptyValue.SentBy);
        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.ProcessedAt);
        Assert.Null(emptyValue.SessionThreadID);
        Assert.Null(emptyValue.ToolUseID);
        Assert.Null(emptyValue.IsError);
        Assert.Null(emptyValue.OutcomeID);
        Assert.Null(emptyValue.Name);
        Assert.Null(emptyValue.EvaluatedPermission);
        Assert.Null(emptyValue.Evaluation);
        Assert.Null(emptyValue.McpServerName);
        Assert.Null(emptyValue.McpToolUseID);
        Assert.Null(emptyValue.StopDetails);
        Assert.Null(emptyValue.AgentName);
        Assert.Null(emptyValue.Budget);
        Assert.Null(emptyValue.Iteration);

        BetaManagedAgentsStreamBedrockSessionThreadEvents mismatchedValue = new(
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
                  "outcome_id": [
                    "invalid"
                  ],
                  "name": [
                    "invalid"
                  ],
                  "mcp_server_name": [
                    "invalid"
                  ],
                  "mcp_tool_use_id": [
                    "invalid"
                  ],
                  "stop_details": [
                    "invalid"
                  ],
                  "agent_name": [
                    "invalid"
                  ],
                  "budget": [
                    "invalid"
                  ],
                  "iteration": [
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
        Assert.Null(mismatchedValue.OutcomeID);
        Assert.Null(mismatchedValue.Name);
        Assert.Null(mismatchedValue.McpServerName);
        Assert.Null(mismatchedValue.McpToolUseID);
        Assert.Null(mismatchedValue.StopDetails);
        Assert.Null(mismatchedValue.AgentName);
        Assert.Null(mismatchedValue.Budget);
        Assert.Null(mismatchedValue.Iteration);
    }
}

public class BetaManagedAgentsStreamBedrockSessionThreadEventsTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserMessage)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserInterrupt)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserToolConfirmation)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserCustomToolResult)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserDefineOutcome)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserToolResult)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.SystemMessage)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentCustomToolUse)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMessage)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThinking)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMcpToolUse)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMcpToolResult)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentToolUse)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentToolResult)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThreadMessageReceived)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThreadMessageSent)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThreadContextCompacted)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionError)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusRescheduled)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusRunning)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusIdle)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusTerminated)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadCreated)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusRunning)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusIdle)]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusTerminated
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusRescheduled
    )]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionUpdated)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionDeleted)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionUsage)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMcpElicitation)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserMcpElicitationResponse)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanModelRequestStart)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanModelRequestEnd)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanOutcomeEvaluationStart)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanOutcomeEvaluationOngoing)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanOutcomeEvaluationEnd)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.EventStart)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionThreadEventsType.EventDelta)]
    public void Validation_Works(BetaManagedAgentsStreamBedrockSessionThreadEventsType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsStreamBedrockSessionThreadEventsType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsStreamBedrockSessionThreadEventsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserMessage,
        1141805294,
        "user.message"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserInterrupt,
        1549801020,
        "user.interrupt"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserToolConfirmation,
        1860202315,
        "user.tool_confirmation"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserCustomToolResult,
        649671870,
        "user.custom_tool_result"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserDefineOutcome,
        292363930,
        "user.define_outcome"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserToolResult,
        2066679433,
        "user.tool_result"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.SystemMessage,
        668319283,
        "system.message"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentCustomToolUse,
        2109902850,
        "agent.custom_tool_use"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMessage,
        1316618648,
        "agent.message"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThinking,
        1864550341,
        "agent.thinking"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMcpToolUse,
        2117364737,
        "agent.mcp_tool_use"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMcpToolResult,
        1085461425,
        "agent.mcp_tool_result"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentToolUse,
        338034116,
        "agent.tool_use"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentToolResult,
        241267149,
        "agent.tool_result"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThreadMessageReceived,
        1326995350,
        "agent.thread_message_received"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThreadMessageSent,
        1490315933,
        "agent.thread_message_sent"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentThreadContextCompacted,
        1637490055,
        "agent.thread_context_compacted"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionError,
        915392937,
        "session.error"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusRescheduled,
        916496568,
        "session.status_rescheduled"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusRunning,
        628108249,
        "session.status_running"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusIdle,
        1726157771,
        "session.status_idle"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionStatusTerminated,
        1810919773,
        "session.status_terminated"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadCreated,
        1170057047,
        "session.thread_created"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusRunning,
        490351154,
        "session.thread_status_running"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusIdle,
        456142501,
        "session.thread_status_idle"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusTerminated,
        1908028861,
        "session.thread_status_terminated"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionThreadStatusRescheduled,
        1855693284,
        "session.thread_status_rescheduled"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionUpdated,
        1590819447,
        "session.updated"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionDeleted,
        1615115741,
        "session.deleted"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.SessionUsage,
        1631885665,
        "session.usage"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.AgentMcpElicitation,
        1794756265,
        "agent.mcp_elicitation"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.UserMcpElicitationResponse,
        1485303173,
        "user.mcp_elicitation_response"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanModelRequestStart,
        1533406719,
        "span.model_request_start"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanModelRequestEnd,
        1072079851,
        "span.model_request_end"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanOutcomeEvaluationStart,
        2051242780,
        "span.outcome_evaluation_start"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanOutcomeEvaluationOngoing,
        792946511,
        "span.outcome_evaluation_ongoing"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.SpanOutcomeEvaluationEnd,
        288397751,
        "span.outcome_evaluation_end"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.EventStart,
        43887692,
        "event_start"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType.EventDelta,
        1863176772,
        "event_delta"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsStreamBedrockSessionThreadEventsType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsStreamBedrockSessionThreadEventsType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsStreamBedrockSessionThreadEventsType>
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
            ApiEnum<string, BetaManagedAgentsStreamBedrockSessionThreadEventsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsStreamBedrockSessionThreadEventsType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
