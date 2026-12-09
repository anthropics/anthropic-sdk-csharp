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

public class BetaManagedAgentsBedrockSessionEventTest : TestBase
{
    [Fact]
    public void UserMessageValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value = new BetaManagedAgentsBedrockUserMessageEvent()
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
    public void UserInterruptValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void UserToolConfirmationValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void UserCustomToolResultValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void UserDefineOutcomeValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void UserToolResultValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value = new BetaManagedAgentsUserToolResultEvent()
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
    public void SystemMessageValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void AgentCustomToolUseValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void AgentMessageValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void AgentThinkingValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsAgentThinkingEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void AgentMcpToolUseValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void AgentMcpToolResultValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void AgentToolUseValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void AgentToolResultValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void AgentThreadMessageReceivedValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void AgentThreadMessageSentValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void AgentThreadContextCompactedValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsAgentThreadContextCompactedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void ErrorValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value = new BetaManagedAgentsBedrockSessionErrorEvent()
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
    public void SessionStatusRescheduledValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSessionStatusRescheduledEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SessionStatusRunningValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSessionStatusRunningEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SessionStatusIdleValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void SessionStatusTerminatedValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSessionStatusTerminatedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SessionThreadCreatedValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void SessionThreadStatusRunningValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void SessionThreadStatusIdleValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void SessionThreadStatusTerminatedValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void SessionThreadStatusRescheduledValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void UpdatedValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void SessionDeletedValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSessionDeletedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SessionUsageValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value = new BetaManagedAgentsSessionUsageEvent()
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
    public void AgentMcpElicitationValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void UserMcpElicitationResponseValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void SpanModelRequestStartValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSpanModelRequestStartEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        value.Validate();
    }

    [Fact]
    public void SpanModelRequestEndValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void SpanOutcomeEvaluationStartValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void SpanOutcomeEvaluationOngoingValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void SpanOutcomeEvaluationEndValidationWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
    public void UserMessageSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value = new BetaManagedAgentsBedrockUserMessageEvent()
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserInterruptSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserToolConfirmationSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserCustomToolResultSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserDefineOutcomeSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserToolResultSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value = new BetaManagedAgentsUserToolResultEvent()
        {
            ID = "id",
            ToolUseID = "tool_use_id",
            Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
            IsError = true,
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "session_thread_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SystemMessageSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentCustomToolUseSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentMessageSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentThinkingSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsAgentThinkingEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentMcpToolUseSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentMcpToolResultSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new BetaManagedAgentsBedrockAgentMcpToolResultEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                McpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentToolUseSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentToolResultSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new BetaManagedAgentsBedrockAgentToolResultEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentThreadMessageReceivedSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsAgentThreadMessageReceivedEvent()
            {
                ID = "id",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                FromSessionThreadID = "from_session_thread_id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                FromAgentName = "from_agent_name",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentThreadMessageSentSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsAgentThreadMessageSentEvent()
            {
                ID = "id",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ToSessionThreadID = "to_session_thread_id",
                ToAgentName = "to_agent_name",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentThreadContextCompactedSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsAgentThreadContextCompactedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ErrorSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value = new BetaManagedAgentsBedrockSessionErrorEvent()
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionStatusRescheduledSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSessionStatusRescheduledEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionStatusRunningSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSessionStatusRunningEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionStatusIdleSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionStatusTerminatedSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSessionStatusTerminatedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadCreatedSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSessionThreadCreatedEvent()
            {
                ID = "sevt_011CZkZWXb7pJkx1shYaqoCu",
                AgentName = "Researcher",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                WorkflowRunID = null,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadStatusRunningSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSessionThreadStatusRunningEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadStatusIdleSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadStatusTerminatedSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSessionThreadStatusTerminatedEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadStatusRescheduledSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSessionThreadStatusRescheduledEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UpdatedSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionDeletedSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSessionDeletedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionUsageSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value = new BetaManagedAgentsSessionUsageEvent()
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentMcpElicitationSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserMcpElicitationResponseSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SpanModelRequestStartSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSpanModelRequestStartEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SpanModelRequestEndSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SpanOutcomeEvaluationStartSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSpanOutcomeEvaluationStartEvent()
            {
                ID = "sevt_011CZkZTUy4mGhu8peVXnmzr",
                Iteration = 0,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SpanOutcomeEvaluationOngoingSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent()
            {
                ID = "sevt_011CZkZbCG2uPpc6xmDfvTzh",
                Iteration = 0,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SpanOutcomeEvaluationEndSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserMessageTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value = new BetaManagedAgentsBedrockUserMessageEvent()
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
        Assert.Equal(BetaManagedAgentsBedrockSessionEventTypeValue.UserMessage, value.Type.Value());
    }

    [Fact]
    public void UserInterruptTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
            BetaManagedAgentsBedrockSessionEventTypeValue.UserInterrupt,
            value.Type.Value()
        );
    }

    [Fact]
    public void UserToolConfirmationTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
            BetaManagedAgentsBedrockSessionEventTypeValue.UserToolConfirmation,
            value.Type.Value()
        );
    }

    [Fact]
    public void UserCustomToolResultTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
            BetaManagedAgentsBedrockSessionEventTypeValue.UserCustomToolResult,
            value.Type.Value()
        );
    }

    [Fact]
    public void UserDefineOutcomeTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
            BetaManagedAgentsBedrockSessionEventTypeValue.UserDefineOutcome,
            value.Type.Value()
        );
    }

    [Fact]
    public void UserToolResultTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value = new BetaManagedAgentsUserToolResultEvent()
        {
            ID = "id",
            ToolUseID = "tool_use_id",
            Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
            IsError = true,
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "session_thread_id",
        };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionEventTypeValue.UserToolResult,
            value.Type.Value()
        );
    }

    [Fact]
    public void SystemMessageTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
            BetaManagedAgentsBedrockSessionEventTypeValue.SystemMessage,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentCustomToolUseTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
            BetaManagedAgentsBedrockSessionEventTypeValue.AgentCustomToolUse,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentMessageTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
            BetaManagedAgentsBedrockSessionEventTypeValue.AgentMessage,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentThinkingTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsAgentThinkingEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionEventTypeValue.AgentThinking,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentMcpToolUseTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
            BetaManagedAgentsBedrockSessionEventTypeValue.AgentMcpToolUse,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentMcpToolResultTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new BetaManagedAgentsBedrockAgentMcpToolResultEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                McpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionEventTypeValue.AgentMcpToolResult,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentToolUseTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
            BetaManagedAgentsBedrockSessionEventTypeValue.AgentToolUse,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentToolResultTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new BetaManagedAgentsBedrockAgentToolResultEvent()
            {
                ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                IsError = true,
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionEventTypeValue.AgentToolResult,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentThreadMessageReceivedTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsAgentThreadMessageReceivedEvent()
            {
                ID = "id",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                FromSessionThreadID = "from_session_thread_id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                FromAgentName = "from_agent_name",
            };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionEventTypeValue.AgentThreadMessageReceived,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentThreadMessageSentTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsAgentThreadMessageSentEvent()
            {
                ID = "id",
                Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ToSessionThreadID = "to_session_thread_id",
                ToAgentName = "to_agent_name",
            };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionEventTypeValue.AgentThreadMessageSent,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentThreadContextCompactedTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsAgentThreadContextCompactedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionEventTypeValue.AgentThreadContextCompacted,
            value.Type.Value()
        );
    }

    [Fact]
    public void ErrorTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value = new BetaManagedAgentsBedrockSessionErrorEvent()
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
            BetaManagedAgentsBedrockSessionEventTypeValue.SessionError,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionStatusRescheduledTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSessionStatusRescheduledEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusRescheduled,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionStatusRunningTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSessionStatusRunningEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusRunning,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionStatusIdleTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
            BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusIdle,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionStatusTerminatedTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSessionStatusTerminatedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusTerminated,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionThreadCreatedTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSessionThreadCreatedEvent()
            {
                ID = "sevt_011CZkZWXb7pJkx1shYaqoCu",
                AgentName = "Researcher",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                WorkflowRunID = null,
            };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadCreated,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionThreadStatusRunningTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSessionThreadStatusRunningEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusRunning,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionThreadStatusIdleTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
            BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusIdle,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionThreadStatusTerminatedTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSessionThreadStatusTerminatedEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusTerminated,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionThreadStatusRescheduledTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSessionThreadStatusRescheduledEvent()
            {
                ID = "id",
                AgentName = "agent_name",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SessionThreadID = "session_thread_id",
            };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusRescheduled,
            value.Type.Value()
        );
    }

    [Fact]
    public void UpdatedTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
            BetaManagedAgentsBedrockSessionEventTypeValue.SessionUpdated,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionDeletedTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSessionDeletedEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionEventTypeValue.SessionDeleted,
            value.Type.Value()
        );
    }

    [Fact]
    public void SessionUsageTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value = new BetaManagedAgentsSessionUsageEvent()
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
            BetaManagedAgentsBedrockSessionEventTypeValue.SessionUsage,
            value.Type.Value()
        );
    }

    [Fact]
    public void AgentMcpElicitationTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
            BetaManagedAgentsBedrockSessionEventTypeValue.AgentMcpElicitation,
            value.Type.Value()
        );
    }

    [Fact]
    public void UserMcpElicitationResponseTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
            BetaManagedAgentsBedrockSessionEventTypeValue.UserMcpElicitationResponse,
            value.Type.Value()
        );
    }

    [Fact]
    public void SpanModelRequestStartTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSpanModelRequestStartEvent()
            {
                ID = "id",
                ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionEventTypeValue.SpanModelRequestStart,
            value.Type.Value()
        );
    }

    [Fact]
    public void SpanModelRequestEndTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
            BetaManagedAgentsBedrockSessionEventTypeValue.SpanModelRequestEnd,
            value.Type.Value()
        );
    }

    [Fact]
    public void SpanOutcomeEvaluationStartTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSpanOutcomeEvaluationStartEvent()
            {
                ID = "sevt_011CZkZTUy4mGhu8peVXnmzr",
                Iteration = 0,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
            };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionEventTypeValue.SpanOutcomeEvaluationStart,
            value.Type.Value()
        );
    }

    [Fact]
    public void SpanOutcomeEvaluationOngoingTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
            new Events::BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent()
            {
                ID = "sevt_011CZkZbCG2uPpc6xmDfvTzh",
                Iteration = 0,
                OutcomeID = "outc_011CZkZRSw2kEfs6ncTVmjxP",
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:02:14Z"),
            };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionEventTypeValue.SpanOutcomeEvaluationOngoing,
            value.Type.Value()
        );
    }

    [Fact]
    public void SpanOutcomeEvaluationEndTypeWorks()
    {
        BetaManagedAgentsBedrockSessionEvent value =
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
            BetaManagedAgentsBedrockSessionEventTypeValue.SpanOutcomeEvaluationEnd,
            value.Type.Value()
        );
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsBedrockSessionEvent value = new(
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
        ApiEnum<string, BetaManagedAgentsBedrockSessionEventTypeValue> expectedType =
            BetaManagedAgentsBedrockSessionEventTypeValue.UserMessage;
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

        BetaManagedAgentsBedrockSessionEvent emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.ID);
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

        BetaManagedAgentsBedrockSessionEvent mismatchedValue = new(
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

        Assert.Throws<AnthropicInvalidDataException>(() => mismatchedValue.ID);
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

public class BetaManagedAgentsBedrockSessionEventTypeValueTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.UserMessage)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.UserInterrupt)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.UserToolConfirmation)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.UserCustomToolResult)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.UserDefineOutcome)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.UserToolResult)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.SystemMessage)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.AgentCustomToolUse)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.AgentMessage)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.AgentThinking)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.AgentMcpToolUse)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.AgentMcpToolResult)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.AgentToolUse)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.AgentToolResult)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.AgentThreadMessageReceived)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.AgentThreadMessageSent)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.AgentThreadContextCompacted)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.SessionError)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusRescheduled)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusRunning)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusIdle)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusTerminated)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadCreated)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusRunning)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusIdle)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusTerminated)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusRescheduled)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.SessionUpdated)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.SessionDeleted)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.SessionUsage)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.AgentMcpElicitation)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.UserMcpElicitationResponse)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.SpanModelRequestStart)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.SpanModelRequestEnd)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.SpanOutcomeEvaluationStart)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.SpanOutcomeEvaluationOngoing)]
    [InlineData(BetaManagedAgentsBedrockSessionEventTypeValue.SpanOutcomeEvaluationEnd)]
    public void Validation_Works(BetaManagedAgentsBedrockSessionEventTypeValue rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockSessionEventTypeValue> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionEventTypeValue>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.UserMessage,
        1141805294,
        "user.message"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.UserInterrupt,
        1549801020,
        "user.interrupt"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.UserToolConfirmation,
        1860202315,
        "user.tool_confirmation"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.UserCustomToolResult,
        649671870,
        "user.custom_tool_result"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.UserDefineOutcome,
        292363930,
        "user.define_outcome"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.UserToolResult,
        2066679433,
        "user.tool_result"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.SystemMessage,
        668319283,
        "system.message"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.AgentCustomToolUse,
        2109902850,
        "agent.custom_tool_use"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.AgentMessage,
        1316618648,
        "agent.message"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.AgentThinking,
        1864550341,
        "agent.thinking"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.AgentMcpToolUse,
        2117364737,
        "agent.mcp_tool_use"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.AgentMcpToolResult,
        1085461425,
        "agent.mcp_tool_result"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.AgentToolUse,
        338034116,
        "agent.tool_use"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.AgentToolResult,
        241267149,
        "agent.tool_result"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.AgentThreadMessageReceived,
        1326995350,
        "agent.thread_message_received"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.AgentThreadMessageSent,
        1490315933,
        "agent.thread_message_sent"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.AgentThreadContextCompacted,
        1637490055,
        "agent.thread_context_compacted"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.SessionError,
        915392937,
        "session.error"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusRescheduled,
        916496568,
        "session.status_rescheduled"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusRunning,
        628108249,
        "session.status_running"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusIdle,
        1726157771,
        "session.status_idle"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.SessionStatusTerminated,
        1810919773,
        "session.status_terminated"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadCreated,
        1170057047,
        "session.thread_created"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusRunning,
        490351154,
        "session.thread_status_running"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusIdle,
        456142501,
        "session.thread_status_idle"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusTerminated,
        1908028861,
        "session.thread_status_terminated"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.SessionThreadStatusRescheduled,
        1855693284,
        "session.thread_status_rescheduled"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.SessionUpdated,
        1590819447,
        "session.updated"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.SessionDeleted,
        1615115741,
        "session.deleted"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.SessionUsage,
        1631885665,
        "session.usage"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.AgentMcpElicitation,
        1794756265,
        "agent.mcp_elicitation"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.UserMcpElicitationResponse,
        1485303173,
        "user.mcp_elicitation_response"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.SpanModelRequestStart,
        1533406719,
        "span.model_request_start"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.SpanModelRequestEnd,
        1072079851,
        "span.model_request_end"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.SpanOutcomeEvaluationStart,
        2051242780,
        "span.outcome_evaluation_start"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.SpanOutcomeEvaluationOngoing,
        792946511,
        "span.outcome_evaluation_ongoing"
    )]
    [InlineData(
        BetaManagedAgentsBedrockSessionEventTypeValue.SpanOutcomeEvaluationEnd,
        288397751,
        "span.outcome_evaluation_end"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockSessionEventTypeValue rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockSessionEventTypeValue> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionEventTypeValue>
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
            ApiEnum<string, BetaManagedAgentsBedrockSessionEventTypeValue>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionEventTypeValue>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
