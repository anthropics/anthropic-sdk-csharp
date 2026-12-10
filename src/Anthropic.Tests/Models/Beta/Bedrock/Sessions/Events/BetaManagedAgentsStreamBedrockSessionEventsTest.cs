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
using Anthropic.Models.Beta.Sessions;
using Events = Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BetaManagedAgentsStreamBedrockSessionEventsTest : TestBase
{
    [Fact]
    public void BedrockUserMessageEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value = new BetaManagedAgentsSessionUsageEvent()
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
    public void BedrockAgentMcpElicitationEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        BetaManagedAgentsStreamBedrockSessionEvents value = new BetaManagedAgentsStartEvent(
            new BetaManagedAgentsAgentMessagePreview("id")
        );
        value.Validate();
    }

    [Fact]
    public void DeltaEventValidationWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value = new BetaManagedAgentsDeltaEvent()
        {
            Delta = new() { Content = new("Where is my order #1234?"), Index = 0 },
            EventID = "event_id",
        };
        value.Validate();
    }

    [Fact]
    public void BedrockUserMessageEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockUserInterruptEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockUserToolConfirmationEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockUserCustomToolResultEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockUserDefineOutcomeEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserToolResultEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockSystemMessageEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentCustomToolUseEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentMessageEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentThinkingEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsAgentThinkingEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentMcpToolUseEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockAgentMcpToolResultEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new BetaManagedAgentsBedrockAgentMcpToolResultEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                McpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentToolUseEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockAgentToolResultEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new BetaManagedAgentsBedrockAgentToolResultEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentThreadMessageReceivedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsAgentThreadMessageReceivedEvent()
            {
                ID = "id",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                FromSessionThreadID = "from_session_thread_id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                FromAgentName = "from_agent_name",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentThreadMessageSentEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsAgentThreadMessageSentEvent()
            {
                ID = "id",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ToSessionThreadID = "to_session_thread_id",
                ToAgentName = "to_agent_name",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentThreadContextCompactedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsAgentThreadContextCompactedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockSessionErrorEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionStatusRescheduledEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSessionStatusRescheduledEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionStatusRunningEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSessionStatusRunningEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionStatusIdleEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionStatusTerminatedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSessionStatusTerminatedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadCreatedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSessionThreadCreatedEvent()
            {
                ID = "sevt_011CZkZWXb7pJkx1shYaqoCu",
                AgentName = "Researcher",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                WorkflowRunID = null,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadStatusRunningEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSessionThreadStatusRunningEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadStatusIdleEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadStatusTerminatedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSessionThreadStatusTerminatedEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadStatusRescheduledEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSessionThreadStatusRescheduledEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockSessionUpdatedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionDeletedEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSessionDeletedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionUsageEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value = new BetaManagedAgentsSessionUsageEvent()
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockAgentMcpElicitationEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockUserMcpElicitationResponseEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SpanModelRequestStartEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSpanModelRequestStartEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SpanModelRequestEndEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SpanOutcomeEvaluationStartEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSpanOutcomeEvaluationStartEvent()
            {
                ID = "sevt_011CZkZTUy4mGhu8peVXnmzr",
                Iteration = 0,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SpanOutcomeEvaluationOngoingEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent()
            {
                ID = "sevt_011CZkZbCG2uPpc6xmDfvTzh",
                Iteration = 0,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SpanOutcomeEvaluationEndEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StartEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value = new BetaManagedAgentsStartEvent(
            new BetaManagedAgentsAgentMessagePreview("id")
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DeltaEventSerializationRoundtripWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value = new BetaManagedAgentsDeltaEvent()
        {
            Delta = new() { Content = new("Where is my order #1234?"), Index = 0 },
            EventID = "event_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsStreamBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BedrockUserMessageEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
            BetaManagedAgentsStreamBedrockSessionEventsType.UserMessage,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockUserInterruptEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
            BetaManagedAgentsStreamBedrockSessionEventsType.UserInterrupt,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockUserToolConfirmationEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
            BetaManagedAgentsStreamBedrockSessionEventsType.UserToolConfirmation,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockUserCustomToolResultEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
            BetaManagedAgentsStreamBedrockSessionEventsType.UserCustomToolResult,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockUserDefineOutcomeEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
            BetaManagedAgentsStreamBedrockSessionEventsType.UserDefineOutcome,
            value.Type.Value()
        );
    }

    [Fact]
    public void UserToolResultEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
            BetaManagedAgentsStreamBedrockSessionEventsType.UserToolResult,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockSystemMessageEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
            BetaManagedAgentsStreamBedrockSessionEventsType.SystemMessage,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentCustomToolUseEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
            BetaManagedAgentsStreamBedrockSessionEventsType.AgentCustomToolUse,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentMessageEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
            BetaManagedAgentsStreamBedrockSessionEventsType.AgentMessage,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentThinkingEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsAgentThinkingEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionEventsType.AgentThinking,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentMcpToolUseEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
            BetaManagedAgentsStreamBedrockSessionEventsType.AgentMcpToolUse,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockAgentMcpToolResultEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new BetaManagedAgentsBedrockAgentMcpToolResultEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                McpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionEventsType.AgentMcpToolResult,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentToolUseEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
            BetaManagedAgentsStreamBedrockSessionEventsType.AgentToolUse,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockAgentToolResultEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new BetaManagedAgentsBedrockAgentToolResultEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionEventsType.AgentToolResult,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentThreadMessageReceivedEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsAgentThreadMessageReceivedEvent()
            {
                ID = "id",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                FromSessionThreadID = "from_session_thread_id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                FromAgentName = "from_agent_name",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionEventsType.AgentThreadMessageReceived,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentThreadMessageSentEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsAgentThreadMessageSentEvent()
            {
                ID = "id",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ToSessionThreadID = "to_session_thread_id",
                ToAgentName = "to_agent_name",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionEventsType.AgentThreadMessageSent,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentThreadContextCompactedEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsAgentThreadContextCompactedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionEventsType.AgentThreadContextCompacted,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockSessionErrorEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
            BetaManagedAgentsStreamBedrockSessionEventsType.SessionError,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionStatusRescheduledEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSessionStatusRescheduledEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionEventsType.SessionStatusRescheduled,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionStatusRunningEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSessionStatusRunningEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionEventsType.SessionStatusRunning,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionStatusIdleEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
            BetaManagedAgentsStreamBedrockSessionEventsType.SessionStatusIdle,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionStatusTerminatedEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSessionStatusTerminatedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionEventsType.SessionStatusTerminated,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionThreadCreatedEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSessionThreadCreatedEvent()
            {
                ID = "sevt_011CZkZWXb7pJkx1shYaqoCu",
                AgentName = "Researcher",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                WorkflowRunID = null,
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionEventsType.SessionThreadCreated,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionThreadStatusRunningEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSessionThreadStatusRunningEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionEventsType.SessionThreadStatusRunning,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionThreadStatusIdleEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
            BetaManagedAgentsStreamBedrockSessionEventsType.SessionThreadStatusIdle,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionThreadStatusTerminatedEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSessionThreadStatusTerminatedEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionEventsType.SessionThreadStatusTerminated,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionThreadStatusRescheduledEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSessionThreadStatusRescheduledEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionEventsType.SessionThreadStatusRescheduled,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockSessionUpdatedEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
            BetaManagedAgentsStreamBedrockSessionEventsType.SessionUpdated,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionDeletedEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSessionDeletedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionEventsType.SessionDeleted,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionUsageEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value = new BetaManagedAgentsSessionUsageEvent()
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
            BetaManagedAgentsStreamBedrockSessionEventsType.SessionUsage,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockAgentMcpElicitationEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
            BetaManagedAgentsStreamBedrockSessionEventsType.AgentMcpElicitation,
            value.Type.Value()
        );
    }

    [Fact]
    public void BedrockUserMcpElicitationResponseEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
            BetaManagedAgentsStreamBedrockSessionEventsType.UserMcpElicitationResponse,
            value.Type.Value()
        );
    }

    [Fact]
    public void SpanModelRequestStartEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSpanModelRequestStartEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionEventsType.SpanModelRequestStart,
            value.Type.Value()
        );
    }

    [Fact]
    public void SpanModelRequestEndEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
            BetaManagedAgentsStreamBedrockSessionEventsType.SpanModelRequestEnd,
            value.Type.Value()
        );
    }

    [Fact]
    public void SpanOutcomeEvaluationStartEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSpanOutcomeEvaluationStartEvent()
            {
                ID = "sevt_011CZkZTUy4mGhu8peVXnmzr",
                Iteration = 0,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionEventsType.SpanOutcomeEvaluationStart,
            value.Type.Value()
        );
    }

    [Fact]
    public void SpanOutcomeEvaluationOngoingEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
            new Events::BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent()
            {
                ID = "sevt_011CZkZbCG2uPpc6xmDfvTzh",
                Iteration = 0,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
            };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionEventsType.SpanOutcomeEvaluationOngoing,
            value.Type.Value()
        );
    }

    [Fact]
    public void SpanOutcomeEvaluationEndEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value =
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
            BetaManagedAgentsStreamBedrockSessionEventsType.SpanOutcomeEvaluationEnd,
            value.Type.Value()
        );
    }

    [Fact]
    public void StartEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value = new BetaManagedAgentsStartEvent(
            new BetaManagedAgentsAgentMessagePreview("id")
        );
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionEventsType.EventStart,
            value.Type.Value()
        );
    }

    [Fact]
    public void DeltaEventTypeWorks()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value = new BetaManagedAgentsDeltaEvent()
        {
            Delta = new() { Content = new("Where is my order #1234?"), Index = 0 },
            EventID = "event_id",
        };
        Assert.Equal(
            BetaManagedAgentsStreamBedrockSessionEventsType.EventDelta,
            value.Type.Value()
        );
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsStreamBedrockSessionEvents value = new(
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
        ApiEnum<string, BetaManagedAgentsStreamBedrockSessionEventsType> expectedType =
            BetaManagedAgentsStreamBedrockSessionEventsType.UserMessage;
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

        BetaManagedAgentsStreamBedrockSessionEvents emptyValue = new(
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

        BetaManagedAgentsStreamBedrockSessionEvents mismatchedValue = new(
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

public class BetaManagedAgentsStreamBedrockSessionEventsTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.UserMessage)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.UserInterrupt)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.UserToolConfirmation)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.UserCustomToolResult)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.UserDefineOutcome)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.UserToolResult)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.SystemMessage)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.AgentCustomToolUse)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.AgentMessage)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.AgentThinking)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.AgentMcpToolUse)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.AgentMcpToolResult)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.AgentToolUse)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.AgentToolResult)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.AgentThreadMessageReceived)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.AgentThreadMessageSent)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.AgentThreadContextCompacted)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.SessionError)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.SessionStatusRescheduled)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.SessionStatusRunning)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.SessionStatusIdle)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.SessionStatusTerminated)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.SessionThreadCreated)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.SessionThreadStatusRunning)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.SessionThreadStatusIdle)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.SessionThreadStatusTerminated)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.SessionThreadStatusRescheduled)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.SessionUpdated)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.SessionDeleted)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.SessionUsage)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.AgentMcpElicitation)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.UserMcpElicitationResponse)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.SpanModelRequestStart)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.SpanModelRequestEnd)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.SpanOutcomeEvaluationStart)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.SpanOutcomeEvaluationOngoing)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.SpanOutcomeEvaluationEnd)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.EventStart)]
    [InlineData(BetaManagedAgentsStreamBedrockSessionEventsType.EventDelta)]
    public void Validation_Works(BetaManagedAgentsStreamBedrockSessionEventsType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsStreamBedrockSessionEventsType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsStreamBedrockSessionEventsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.UserMessage,
        1141805294,
        "user.message"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.UserInterrupt,
        1549801020,
        "user.interrupt"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.UserToolConfirmation,
        1860202315,
        "user.tool_confirmation"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.UserCustomToolResult,
        649671870,
        "user.custom_tool_result"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.UserDefineOutcome,
        292363930,
        "user.define_outcome"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.UserToolResult,
        2066679433,
        "user.tool_result"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.SystemMessage,
        668319283,
        "system.message"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.AgentCustomToolUse,
        2109902850,
        "agent.custom_tool_use"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.AgentMessage,
        1316618648,
        "agent.message"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.AgentThinking,
        1864550341,
        "agent.thinking"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.AgentMcpToolUse,
        2117364737,
        "agent.mcp_tool_use"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.AgentMcpToolResult,
        1085461425,
        "agent.mcp_tool_result"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.AgentToolUse,
        338034116,
        "agent.tool_use"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.AgentToolResult,
        241267149,
        "agent.tool_result"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.AgentThreadMessageReceived,
        1326995350,
        "agent.thread_message_received"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.AgentThreadMessageSent,
        1490315933,
        "agent.thread_message_sent"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.AgentThreadContextCompacted,
        1637490055,
        "agent.thread_context_compacted"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.SessionError,
        915392937,
        "session.error"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.SessionStatusRescheduled,
        916496568,
        "session.status_rescheduled"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.SessionStatusRunning,
        628108249,
        "session.status_running"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.SessionStatusIdle,
        1726157771,
        "session.status_idle"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.SessionStatusTerminated,
        1810919773,
        "session.status_terminated"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.SessionThreadCreated,
        1170057047,
        "session.thread_created"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.SessionThreadStatusRunning,
        490351154,
        "session.thread_status_running"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.SessionThreadStatusIdle,
        456142501,
        "session.thread_status_idle"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.SessionThreadStatusTerminated,
        1908028861,
        "session.thread_status_terminated"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.SessionThreadStatusRescheduled,
        1855693284,
        "session.thread_status_rescheduled"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.SessionUpdated,
        1590819447,
        "session.updated"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.SessionDeleted,
        1615115741,
        "session.deleted"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.SessionUsage,
        1631885665,
        "session.usage"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.AgentMcpElicitation,
        1794756265,
        "agent.mcp_elicitation"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.UserMcpElicitationResponse,
        1485303173,
        "user.mcp_elicitation_response"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.SpanModelRequestStart,
        1533406719,
        "span.model_request_start"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.SpanModelRequestEnd,
        1072079851,
        "span.model_request_end"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.SpanOutcomeEvaluationStart,
        2051242780,
        "span.outcome_evaluation_start"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.SpanOutcomeEvaluationOngoing,
        792946511,
        "span.outcome_evaluation_ongoing"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.SpanOutcomeEvaluationEnd,
        288397751,
        "span.outcome_evaluation_end"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.EventStart,
        43887692,
        "event_start"
    )]
    [InlineData(
        BetaManagedAgentsStreamBedrockSessionEventsType.EventDelta,
        1863176772,
        "event_delta"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsStreamBedrockSessionEventsType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsStreamBedrockSessionEventsType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsStreamBedrockSessionEventsType>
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
            ApiEnum<string, BetaManagedAgentsStreamBedrockSessionEventsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsStreamBedrockSessionEventsType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
