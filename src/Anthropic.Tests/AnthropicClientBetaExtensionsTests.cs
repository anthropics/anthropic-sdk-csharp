using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Anthropic;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;
using Anthropic.Services;
using Anthropic.Tests.TestHelpers;

#pragma warning disable MEAI001 // [Experimental] APIs in Microsoft.Extensions.AI
#pragma warning disable IDE0130 // Namespace does not match folder structure

namespace Microsoft.Extensions.AI.Tests;

public class AnthropicClientBetaExtensionsTests : AnthropicClientExtensionsTestsBase
{
    protected override IChatClient CreateChatClient(
        AnthropicClient client,
        string? modelId = null,
        int? defaultMaxOutputTokens = null,
        AnthropicThinkingMode thinkingMode = AnthropicThinkingMode.Adaptive
    ) => client.Beta.AsIChatClient(modelId, defaultMaxOutputTokens, thinkingMode);

    protected override AITool CreateRawTool(string json) =>
        JsonSerializer.Deserialize<BetaToolUnion>(json)!.AsAITool();

    protected override object CreateRawBlock(string json) =>
        JsonSerializer.Deserialize<BetaContentBlockParam>(json)!;

    protected override System.Type ContentBlockUnion => typeof(BetaContentBlock);

    [Fact]
    public void AsIChatClient_ReturnsValidChatClient()
    {
        var client = new AnthropicClient { ApiKey = "test-key" }.Beta;
        Assert.NotNull(client.AsIChatClient("claude-haiku-4-5"));
    }

    [Fact]
    public void AsIChatClient_ThrowsOnNullClient()
    {
        IBetaService client = null!;
        Assert.Throws<ArgumentNullException>("betaService", () => client.AsIChatClient());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void AsIChatClient_ThrowsOnNonPositiveDefaultMaxTokens(int defaultMaxTokens)
    {
        var client = new AnthropicClient { ApiKey = "test-key" }.Beta;
        Assert.Throws<ArgumentOutOfRangeException>(
            "defaultMaxOutputTokens",
            () => client.AsIChatClient(defaultMaxOutputTokens: defaultMaxTokens)
        );
    }

    [Fact]
    public void AsIChatClient_GetService_ReturnsClient()
    {
        AnthropicClient client = new() { ApiKey = "test-key" };
        IChatClient chatClient = CreateChatClient(client, "claude-haiku-4-5");

        Assert.Same(client.Beta, chatClient.GetService<IBetaService>());
    }

    [Fact]
    public void AsAITool_ThrowsOnNullToolUnion()
    {
        Assert.Throws<ArgumentNullException>("tool", () => ((BetaToolUnion)null!).AsAITool());
    }

    [Fact]
    public async Task GetResponseAsync_WithRawRepresentation()
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Test"
                    }]
                }]
            }
            """,
            actualResponse: """
            {
                "id": "msg_raw_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "Response"
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 10,
                    "output_tokens": 5
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        ChatResponse response = await chatClient.GetResponseAsync(
            "Test",
            new(),
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
        Assert.NotNull(response.RawRepresentation);

        BetaMessage rawMessage = Assert.IsType<BetaMessage>(response.RawRepresentation);
        Assert.Equal("msg_raw_01", rawMessage.ID);
    }

    [Fact]
    public async Task GetResponseAsync_WithHostedMcpServerTool()
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Use the MCP server"
                    }]
                }],
                "mcp_servers": [{
                    "name": "my-mcp-server",
                    "type": "url",
                    "url": "https://mcp.example.com/server"
                }],
                "tools": [{
                    "type": "mcp_toolset",
                    "mcp_server_name": "my-mcp-server"
                }]
            }
            """,
            actualResponse: """
            {
                "id": "msg_mcp_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "I can help with that using the MCP server tools."
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 20,
                    "output_tokens": 15
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        ChatOptions options = new()
        {
            Tools =
            [
                new HostedMcpServerTool("my-mcp-server", new Uri("https://mcp.example.com/server")),
            ],
        };

        ChatResponse response = await chatClient.GetResponseAsync(
            "Use the MCP server",
            options,
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);

        TextContent textContent = Assert.IsType<TextContent>(response.Messages[0].Contents[0]);
        Assert.NotNull(textContent);
        Assert.Contains("MCP server", textContent.Text);
    }

    [Fact]
    public async Task GetResponseAsync_WithHostedMcpServerToolAndAllowedTools()
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [
                        {
                            "type": "text",
                            "text": "Use specific tools"
                        }
                    ]
                }],
                "mcp_servers": [{
                    "name": "my-mcp-server",
                    "type": "url",
                    "url": "https://mcp.example.com/server"
                }],
                "tools": [{
                    "type": "mcp_toolset",
                    "mcp_server_name": "my-mcp-server",
                    "default_config": { "enabled": false },
                    "configs": {
                        "tool1": { "enabled": true },
                        "tool2": { "enabled": true },
                        "tool3": { "enabled": true }
                    }
                }]
            }
            """,
            actualResponse: """
            {
                "id": "msg_mcp_02",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "I'll use the allowed tools from the MCP server."
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 25,
                    "output_tokens": 18
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        ChatOptions options = new()
        {
            Tools =
            [
                new HostedMcpServerTool("my-mcp-server", new Uri("https://mcp.example.com/server"))
                {
                    AllowedTools = ["tool1", "tool2", "tool3"],
                },
            ],
        };

        ChatResponse response = await chatClient.GetResponseAsync(
            "Use specific tools",
            options,
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
    }

    [Fact]
    public async Task GetResponseAsync_WithMultipleHostedMcpServerTools()
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [
                        {
                            "type": "text",
                            "text": "Use multiple servers"
                        }
                    ]
                }],
                "mcp_servers": [
                    {
                        "name": "server1",
                        "type": "url",
                        "url": "https://server1.example.com/"
                    },
                    {
                        "name": "server2",
                        "type": "url",
                        "url": "https://server2.example.com/"
                    }
                ],
                "tools": [
                    {
                        "type": "mcp_toolset",
                        "mcp_server_name": "server1"
                    },
                    {
                        "type": "mcp_toolset",
                        "mcp_server_name": "server2",
                        "default_config": { "enabled": false },
                        "configs": {
                            "tool_a": { "enabled": true },
                            "tool_b": { "enabled": true }
                        }
                    }
                ]
            }
            """,
            actualResponse: """
            {
                "id": "msg_mcp_03",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "I'll use tools from multiple MCP servers."
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 30,
                    "output_tokens": 20
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        ChatOptions options = new()
        {
            Tools =
            [
                new HostedMcpServerTool("server1", new Uri("https://server1.example.com")),
                new HostedMcpServerTool("server2", new Uri("https://server2.example.com"))
                {
                    AllowedTools = ["tool_a", "tool_b"],
                },
            ],
        };

        ChatResponse response = await chatClient.GetResponseAsync(
            "Use multiple servers",
            options,
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
    }

    [Fact]
    public Task GetResponseAsync_WithHostedMcpServerToolAndEmptyAllowedTools_EnablesNoTools() =>
        AssertMcpRequestAsync(
            new()
            {
                Tools =
                [
                    new HostedMcpServerTool("srv", new Uri("https://mcp.example.com/server"))
                    {
                        AllowedTools = [],
                    },
                ],
            },
            expectedTools: """
            [{
                "type": "mcp_toolset",
                "mcp_server_name": "srv",
                "default_config": { "enabled": false },
                "configs": {}
            }]
            """
        );

    [Fact]
    public Task GetResponseAsync_WithHostedMcpServerToolAndRepeatedAllowedTools_EnablesEachOnce() =>
        AssertMcpRequestAsync(
            new()
            {
                Tools =
                [
                    new HostedMcpServerTool("srv", new Uri("https://mcp.example.com/server"))
                    {
                        AllowedTools = ["search", "search"],
                    },
                ],
            },
            expectedTools: """
            [{
                "type": "mcp_toolset",
                "mcp_server_name": "srv",
                "default_config": { "enabled": false },
                "configs": { "search": { "enabled": true } }
            }]
            """
        );

    [Theory]
    [InlineData("before", false)]
    [InlineData("after", false)]
    [InlineData("factory", false)]
    [InlineData("before", true)]
    [InlineData("after", true)]
    [InlineData("factory", true)]
    public Task GetResponseAsync_WithHostedMcpServerToolAndOwnToolset_SendsOnlyTheOwnToolset(
        string ownToolsetPlace,
        bool asRawJson
    )
    {
        BetaToolUnion ownToolset = new BetaMcpToolset("srv")
        {
            DefaultConfig = new() { Enabled = false },
            Configs = new Dictionary<string, BetaMcpToolConfig>
            {
                ["search"] = new() { Enabled = true, DeferLoading = true },
            },
        };
        if (asRawJson)
        {
            ownToolset = new(ownToolset.Json);
        }
        AITool hostedTool = new HostedMcpServerTool(
            "srv",
            new Uri("https://mcp.example.com/server")
        );

        return AssertMcpRequestAsync(
            ownToolsetPlace switch
            {
                "before" => new() { Tools = [ownToolset.AsAITool(), hostedTool] },
                "after" => new() { Tools = [hostedTool, ownToolset.AsAITool()] },
                _ => new()
                {
                    RawRepresentationFactory = _ => new MessageCreateParams()
                    {
                        MaxTokens = 1024,
                        Model = "claude-haiku-4-5",
                        Messages = [],
                        Tools = [ownToolset],
                    },
                    Tools = [hostedTool],
                },
            },
            expectedTools: """
            [{
                "type": "mcp_toolset",
                "mcp_server_name": "srv",
                "default_config": { "enabled": false },
                "configs": { "search": { "enabled": true, "defer_loading": true } }
            }]
            """
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task GetResponseAsync_WithHostedMcpServerToolAndOwnToolsetNamingTheTool_NamesTheServerAfterTheTool(
        bool asRawJson
    )
    {
        HostedMcpServerTool hostedTool = new("srv", new Uri("https://mcp.example.com/server"));
        BetaToolUnion ownToolset = new BetaMcpToolset(hostedTool.Name);
        if (asRawJson)
        {
            ownToolset = new(ownToolset.Json);
        }

        return AssertMcpRequestAsync(
            new() { Tools = [hostedTool, ownToolset.AsAITool()] },
            expectedTools: """[{ "type": "mcp_toolset", "mcp_server_name": "mcp" }]""",
            expectedServers: """
            [{ "name": "mcp", "type": "url", "url": "https://mcp.example.com/server" }]
            """
        );
    }

    [Theory]
    [InlineData("other", "hosted tool")]
    [InlineData("mcp", "hosted tool")]
    [InlineData("mcp", "factory")]
    public Task GetResponseAsync_WithHostedMcpServerToolAndOwnToolsetForAnotherServer_SendsAToolsetForEach(
        string otherServer,
        string otherServerPlace
    )
    {
        BetaToolUnion ownToolset = new BetaMcpToolset(otherServer)
        {
            DefaultConfig = new() { DeferLoading = true },
        };
        AITool hostedTool = new HostedMcpServerTool(
            "srv",
            new Uri("https://mcp.example.com/server")
        );

        return AssertMcpRequestAsync(
            otherServerPlace switch
            {
                "hosted tool" => new()
                {
                    Tools =
                    [
                        ownToolset.AsAITool(),
                        hostedTool,
                        new HostedMcpServerTool(otherServer, new Uri("https://other.example.com")),
                    ],
                },
                _ => new()
                {
                    RawRepresentationFactory = _ => new MessageCreateParams()
                    {
                        MaxTokens = 1024,
                        Model = "claude-haiku-4-5",
                        Messages = [],
                        McpServers =
                        [
                            new() { Name = otherServer, Url = "https://other.example.com" },
                        ],
                        Tools = [ownToolset],
                    },
                    Tools = [hostedTool],
                },
            },
            expectedTools: $$"""
            [
                {
                    "type": "mcp_toolset",
                    "mcp_server_name": "{{otherServer}}",
                    "default_config": { "defer_loading": true }
                },
                { "type": "mcp_toolset", "mcp_server_name": "srv" }
            ]
            """,
            expectedServers: otherServerPlace switch
            {
                "hosted tool" => $$"""
                [
                    { "name": "srv", "type": "url", "url": "https://mcp.example.com/server" },
                    { "name": "{{otherServer}}", "type": "url", "url": "https://other.example.com/" }
                ]
                """,
                _ => $$"""
                [
                    { "name": "{{otherServer}}", "type": "url", "url": "https://other.example.com" },
                    { "name": "srv", "type": "url", "url": "https://mcp.example.com/server" }
                ]
                """,
            }
        );
    }

    // The API refuses two toolsets for one server. That tells the caller about the conflict, where
    // leaving one out would turn on tools that AllowedTools doesn't list.
    [Theory]
    [InlineData("srv", false)]
    [InlineData("srv", true)]
    [InlineData("mcp", false)]
    public Task GetResponseAsync_WithHostedMcpServerToolAllowedToolsAndOwnToolset_SendsBoth(
        string ownToolsetServer,
        bool asRawJson
    )
    {
        BetaToolUnion ownToolset = new BetaMcpToolset(ownToolsetServer)
        {
            DefaultConfig = new() { DeferLoading = true },
        };
        if (asRawJson)
        {
            ownToolset = new(ownToolset.Json);
        }

        return Assert.ThrowsAsync<AnthropicBadRequestException>(() =>
            AssertMcpRequestAsync(
                new()
                {
                    Tools =
                    [
                        ownToolset.AsAITool(),
                        new HostedMcpServerTool("srv", new Uri("https://mcp.example.com/server"))
                        {
                            AllowedTools = ["search"],
                        },
                    ],
                },
                expectedTools: $$"""
                [
                    {
                        "type": "mcp_toolset",
                        "mcp_server_name": "{{ownToolsetServer}}",
                        "default_config": { "defer_loading": true }
                    },
                    {
                        "type": "mcp_toolset",
                        "mcp_server_name": "{{ownToolsetServer}}",
                        "default_config": { "enabled": false },
                        "configs": { "search": { "enabled": true } }
                    }
                ]
                """,
                expectedServers: $$"""
                [{
                    "name": "{{ownToolsetServer}}",
                    "type": "url",
                    "url": "https://mcp.example.com/server"
                }]
                """,
                refusal: "tools: Each MCP server can only be configured once. "
                    + $"Duplicate server(s): {ownToolsetServer}"
            )
        );
    }

    [Fact]
    public Task GetResponseAsync_WithHostedMcpServerToolAndOwnToolsetsNamingTheServerAndTheTool_NamesTheServerAfterServerName()
    {
        BetaToolUnion serverToolset = new BetaMcpToolset("srv");
        BetaToolUnion toolToolset = new BetaMcpToolset("mcp");

        return Assert.ThrowsAsync<AnthropicBadRequestException>(() =>
            AssertMcpRequestAsync(
                new()
                {
                    Tools =
                    [
                        new HostedMcpServerTool("srv", new Uri("https://mcp.example.com/server")),
                        serverToolset.AsAITool(),
                        toolToolset.AsAITool(),
                    ],
                },
                expectedTools: """
                [
                    { "type": "mcp_toolset", "mcp_server_name": "srv" },
                    { "type": "mcp_toolset", "mcp_server_name": "mcp" }
                ]
                """,
                refusal: "`mcp_toolset` references server 'mcp' which is not defined in `mcp_servers`."
            )
        );
    }

    [Theory]
    [InlineData("Authorization", "Bearer my-token")]
    [InlineData("authorization", "bearer my-token")]
    public Task GetResponseAsync_WithHostedMcpServerToolAndBearerToken_SendsAuthorizationToken(
        string headerName,
        string headerValue
    ) =>
        AssertMcpRequestAsync(
            new()
            {
                Tools =
                [
                    new HostedMcpServerTool("srv", new Uri("https://mcp.example.com/server"))
                    {
                        Headers = new Dictionary<string, string> { [headerName] = headerValue },
                    },
                ],
            },
            expectedTools: """[{ "type": "mcp_toolset", "mcp_server_name": "srv" }]""",
            expectedServers: """
            [{
                "name": "srv",
                "type": "url",
                "url": "https://mcp.example.com/server",
                "authorization_token": "my-token"
            }]
            """
        );

    [Theory]
    [InlineData("X-Api-Key", "my-secret")]
    [InlineData("Authorization", "Basic my-secret")]
    [InlineData("Authorization", "my-secret")]
    [InlineData("Authorization", "Bearer")]
    public async Task GetResponseAsync_WithHostedMcpServerToolAndUnsupportedHeader_Throws(
        string headerName,
        string headerValue
    )
    {
        AnthropicException exception = await Assert.ThrowsAsync<AnthropicException>(() =>
            AssertMcpRequestAsync(
                new()
                {
                    Tools =
                    [
                        new HostedMcpServerTool("srv", new Uri("https://mcp.example.com/server"))
                        {
                            Headers = new Dictionary<string, string> { [headerName] = headerValue },
                        },
                    ],
                },
                expectedTools: "[]"
            )
        );

        Assert.Contains(headerName, exception.Message);
        Assert.DoesNotContain("my-secret", exception.Message);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("search", null)]
    [InlineData(null, "search")]
    public Task GetResponseAsync_WithHostedMcpServerToolRequiringApproval_Throws(
        string? alwaysRequireTool,
        string? neverRequireTool
    )
    {
        HostedMcpServerToolApprovalMode approvalMode = (alwaysRequireTool, neverRequireTool)
            is
            (null, null)
            ? HostedMcpServerToolApprovalMode.AlwaysRequire
            : HostedMcpServerToolApprovalMode.RequireSpecific(
                alwaysRequireTool is null ? null : [alwaysRequireTool],
                neverRequireTool is null ? null : [neverRequireTool]
            );
        BetaToolUnion ownToolset = new BetaMcpToolset("srv");

        return Assert.ThrowsAsync<AnthropicException>(() =>
            AssertMcpRequestAsync(
                new()
                {
                    Tools =
                    [
                        ownToolset.AsAITool(),
                        new HostedMcpServerTool("srv", new Uri("https://mcp.example.com/server"))
                        {
                            ApprovalMode = approvalMode,
                        },
                    ],
                },
                expectedTools: "[]"
            )
        );
    }

    [Fact]
    public Task GetResponseAsync_WithHostedMcpServerToolNeverRequiringApproval_SendsRequest() =>
        AssertMcpRequestAsync(
            new()
            {
                Tools =
                [
                    new HostedMcpServerTool("srv", new Uri("https://mcp.example.com/server"))
                    {
                        ApprovalMode = HostedMcpServerToolApprovalMode.NeverRequire,
                    },
                ],
            },
            expectedTools: """[{ "type": "mcp_toolset", "mcp_server_name": "srv" }]"""
        );

    private async Task AssertMcpRequestAsync(
        ChatOptions options,
        string expectedTools,
        string expectedServers =
            """[{ "name": "srv", "type": "url", "url": "https://mcp.example.com/server" }]""",
        string? refusal = null
    )
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: $$"""
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Use the MCP server"
                    }]
                }],
                "mcp_servers": {{expectedServers}},
                "tools": {{expectedTools}}
            }
            """,
            actualResponse: refusal is null
                ? """
                {
                    "id": "msg_mcp_04",
                    "type": "message",
                    "role": "assistant",
                    "model": "claude-haiku-4-5",
                    "content": [{
                        "type": "text",
                        "text": "Done."
                    }],
                    "stop_reason": "end_turn",
                    "usage": {
                        "input_tokens": 20,
                        "output_tokens": 5
                    }
                }
                """
                : $$"""
                {
                    "type": "error",
                    "error": { "type": "invalid_request_error", "message": "{{refusal}}" }
                }
                """
        )
        {
            StatusCode = refusal is null ? HttpStatusCode.OK : HttpStatusCode.BadRequest,
        };

        await CreateChatClient(handler, "claude-haiku-4-5")
            .GetResponseAsync("Use the MCP server", options, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task GetResponseAsync_VariousContentBlocks_HaveRawRepresentation()
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Test various content types"
                    }]
                }]
            }
            """,
            actualResponse: """
            {
                "id": "msg_multi_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [
                    {
                        "type": "text",
                        "text": "Here's my response"
                    },
                    {
                        "type": "thinking",
                        "thinking": "Let me think...",
                        "signature": "sig123"
                    },
                    {
                        "type": "tool_use",
                        "id": "tool_call_1",
                        "name": "test_tool",
                        "input": {},
                        "caller": {"type": "direct"}
                    }
                ],
                "stop_reason": "tool_use",
                "usage": {
                    "input_tokens": 20,
                    "output_tokens": 30
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        ChatResponse response = await chatClient.GetResponseAsync(
            "Test various content types",
            new(),
            TestContext.Current.CancellationToken
        );

        TextContent textContent = Assert.IsType<TextContent>(response.Messages[0].Contents[0]);
        Assert.NotNull(textContent.RawRepresentation);
        Assert.IsType<BetaTextBlock>(textContent.RawRepresentation);

        TextReasoningContent thinkingContent = Assert.IsType<TextReasoningContent>(
            response.Messages[0].Contents[1]
        );
        Assert.NotNull(thinkingContent);
        Assert.NotNull(thinkingContent.RawRepresentation);
        Assert.IsType<BetaThinkingBlock>(thinkingContent.RawRepresentation);

        FunctionCallContent toolCall = Assert.IsType<FunctionCallContent>(
            response.Messages[0].Contents[2]
        );
        Assert.NotNull(toolCall);
        Assert.NotNull(toolCall.RawRepresentation);
        Assert.IsType<BetaToolUseBlock>(toolCall.RawRepresentation);
    }

    [Fact]
    public async Task GetResponseAsync_McpToolUseBlock_CreatesCorrectContent()
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Use MCP tool"
                    }]
                }]
            }
            """,
            actualResponse: """
            {
                "id": "msg_mcp_tool_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "mcp_tool_use",
                    "id": "mcp_call_123",
                    "name": "search",
                    "server_name": "my-mcp-server",
                    "input": {
                        "query": "test query"
                    }
                }],
                "stop_reason": "tool_use",
                "usage": {
                    "input_tokens": 10,
                    "output_tokens": 15
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");
        ChatResponse response = await chatClient.GetResponseAsync(
            "Use MCP tool",
            new(),
            TestContext.Current.CancellationToken
        );

        McpServerToolCallContent mcpToolCall = Assert.IsType<McpServerToolCallContent>(
            response.Messages[0].Contents[0]
        );
        Assert.NotNull(mcpToolCall);
        Assert.Equal("mcp_call_123", mcpToolCall.CallId);
        Assert.Equal("search", mcpToolCall.Name);
        Assert.Equal("my-mcp-server", mcpToolCall.ServerName);
        Assert.NotNull(mcpToolCall.Arguments);
        Assert.True(mcpToolCall.Arguments.ContainsKey("query"));
        Assert.NotNull(mcpToolCall.RawRepresentation);
        Assert.IsType<BetaMcpToolUseBlock>(mcpToolCall.RawRepresentation);
    }

    [Fact]
    public async Task GetResponseAsync_McpToolResultBlock_WithTextContent()
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Test"
                    }]
                }]
            }
            """,
            actualResponse: """
            {
                "id": "msg_mcp_result_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "mcp_tool_result",
                    "tool_use_id": "mcp_call_456",
                    "is_error": false,
                    "content": [{
                        "type": "text",
                        "text": "Result from MCP tool"
                    }, {
                        "type": "image",
                        "source": { "type": "base64", "media_type": "image/png", "data": "AQID" }
                    }]
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 10,
                    "output_tokens": 15
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");
        ChatResponse response = await chatClient.GetResponseAsync(
            "Test",
            new(),
            TestContext.Current.CancellationToken
        );

        McpServerToolResultContent mcpResult = Assert.IsType<McpServerToolResultContent>(
            response.Messages[0].Contents[0]
        );
        Assert.NotNull(mcpResult);
        Assert.Equal("mcp_call_456", mcpResult.CallId);
        Assert.NotNull(mcpResult.Outputs);
        Assert.Equal(2, mcpResult.Outputs.Count);
        Assert.Equal("Result from MCP tool", ((TextContent)mcpResult.Outputs[0]).Text);
        DataContent image = Assert.IsType<DataContent>(mcpResult.Outputs[1]);
        Assert.Equal("image/png", image.MediaType);
        Assert.Equal(new byte[] { 1, 2, 3 }, image.Data.ToArray());
        Assert.NotNull(mcpResult.RawRepresentation);
        Assert.IsType<BetaMcpToolResultBlock>(mcpResult.RawRepresentation);
    }

    [Fact]
    public async Task GetResponseAsync_WithMultipleBetaToolUnionsAsAITools_FlowsThroughToRequest()
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "messages": [
                    {
                        "role": "user",
                        "content": [
                            {
                                "type": "text",
                                "text": "Use multiple tools"
                            }
                        ]
                    }
                ],
                "model": "claude-haiku-4-5",
                "tools": [
                    {
                        "name": "web_search",
                        "type": "web_search_20250305",
                        "allowed_domains": [
                            "github.com"
                        ],
                        "max_uses": 42,
                        "user_location": {
                            "type": "approximate",
                            "city": "Boston"
                        }
                    },
                    {
                        "name": "code_execution",
                        "type": "code_execution_20250825"
                    },
                    {
                        "name": "custom_tool",
                        "description": "Custom tool",
                        "input_schema": {
                            "type": "object"
                        }
                    }
                ]
            }
            """,
            actualResponse: """
            {
                "id": "msg_multi_beta_tools_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "I have access to multiple tools."
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 25,
                    "output_tokens": 10
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        BetaToolUnion webSearchTool = new BetaWebSearchTool20250305()
        {
            AllowedDomains = ["github.com"],
            MaxUses = 42,
            UserLocation = new() { City = "Boston" },
        };
        BetaToolUnion codeExecTool = new BetaCodeExecutionTool20250825();
        BetaToolUnion customTool = new BetaTool
        {
            Name = "custom_tool",
            Description = "Custom tool",
            InputSchema = new InputSchema(new Dictionary<string, JsonElement>()),
        };

        ChatOptions options = new()
        {
            Tools = [webSearchTool.AsAITool(), codeExecTool.AsAITool(), customTool.AsAITool()],
        };

        ChatResponse response = await chatClient.GetResponseAsync(
            "Use multiple tools",
            options,
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
    }

    [Fact]
    public async Task GetResponseAsync_SkillWithAnyCodeExecutionToolVersion_KeepsOneCodeExecutionTool()
    {
        var toolTypes = typeof(BetaToolUnion)
            .GetConstructors()
            .Select(c => c.GetParameters()[0].ParameterType)
            .Where(t => t.Name.StartsWith("BetaCodeExecutionTool", StringComparison.Ordinal))
            .ToList();
        Assert.True(
            toolTypes.Count >= 4,
            $"Found only {toolTypes.Count} code execution tool versions on BetaToolUnion."
        );

        foreach (var toolType in toolTypes)
        {
            BetaToolUnion codeExecTool = (BetaToolUnion)
                typeof(BetaToolUnion)
                    .GetConstructor([toolType, typeof(JsonElement?)])!
                    .Invoke([Activator.CreateInstance(toolType), null]);
            BetaSkillParams skill = new()
            {
                Type = BetaSkillParamsType.Anthropic,
                SkillID = "pptx",
                Version = "latest",
            };

            VerbatimHttpHandler handler = new(
                expectedRequest: "",
                actualResponse: """
                {
                    "id": "msg_skill_code_exec_02",
                    "type": "message",
                    "role": "assistant",
                    "model": "claude-haiku-4-5",
                    "content": [{
                        "type": "text",
                        "text": "Done."
                    }],
                    "stop_reason": "end_turn",
                    "usage": {
                        "input_tokens": 25,
                        "output_tokens": 10
                    }
                }
                """
            );
            Anthropic.Tests.WireRecordingHandler recorder = new(handler);
            AnthropicClient client = new()
            {
                HttpClient = new(recorder) { BaseAddress = new Uri("http://localhost") },
                ApiKey = "test-key",
            };
            IChatClient chatClient = CreateChatClient(client, "claude-haiku-4-5");

            ChatOptions options = new() { Tools = [codeExecTool.AsAITool(), skill.AsAITool()] };

            ChatResponse response = await chatClient.GetResponseAsync(
                "Make a deck",
                options,
                TestContext.Current.CancellationToken
            );
            Assert.NotNull(response);

            var tools = Assert.Single(recorder.Requests).JsonBody["tools"]!.AsArray();
            var toolNames = tools.Select(tool => tool!["name"]!.GetValue<string>()).ToList();
            Assert.True(
                toolNames.Count(name => name == "code_execution") == 1,
                $"{toolType.Name} with a skill sent the tools [{string.Join(", ", toolNames)}]."
                    + " Add it to IsCodeExecution in AnthropicBetaClientExtensions."
            );
        }
    }

    [Fact]
    public async Task GetResponseAsync_SkillWithNewerCodeExecutionTool_KeepsOneCodeExecutionTool()
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "messages": [
                    {
                        "role": "user",
                        "content": [
                            {
                                "type": "text",
                                "text": "Make a deck"
                            }
                        ]
                    }
                ],
                "model": "claude-haiku-4-5",
                "container": {
                    "skills": [
                        {
                            "skill_id": "pptx",
                            "type": "anthropic",
                            "version": "latest"
                        }
                    ]
                },
                "tools": [
                    {
                        "name": "code_execution",
                        "type": "code_execution_20260120"
                    }
                ]
            }
            """,
            actualResponse: """
            {
                "id": "msg_skill_code_exec_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "Done."
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 25,
                    "output_tokens": 10
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        BetaToolUnion codeExecTool = new BetaCodeExecutionTool20260120();
        BetaSkillParams skill = new()
        {
            Type = BetaSkillParamsType.Anthropic,
            SkillID = "pptx",
            Version = "latest",
        };

        ChatOptions options = new() { Tools = [codeExecTool.AsAITool(), skill.AsAITool()] };

        ChatResponse response = await chatClient.GetResponseAsync(
            "Make a deck",
            options,
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
    }

    [Fact]
    public async Task GetStreamingResponseAsync_FallbackBlock_SurfacesRawBlock()
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Hello"
                    }]
                }],
                "stream": true
            }
            """,
            actualResponse: """
            event: message_start
            data: {"type":"message_start","message":{"id":"msg_stream_fb_01","type":"message","role":"assistant","model":"claude-haiku-4-5","content":[],"stop_reason":null,"stop_sequence":null,"usage":{"input_tokens":10,"output_tokens":0}}}

            event: content_block_start
            data: {"type":"content_block_start","index":0,"content_block":{"type":"fallback","from":{"model":"claude-opus-4-6"},"to":{"model":"claude-haiku-4-5"},"trigger":{"type":"refusal","category":null}}}

            event: content_block_stop
            data: {"type":"content_block_stop","index":0}

            event: message_delta
            data: {"type":"message_delta","delta":{"stop_reason":"end_turn","stop_sequence":null},"usage":{"output_tokens":5}}

            event: message_stop
            data: {"type":"message_stop"}

            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        List<ChatResponseUpdate> updates = [];
        await foreach (
            var update in chatClient.GetStreamingResponseAsync(
                "Hello",
                new(),
                TestContext.Current.CancellationToken
            )
        )
        {
            updates.Add(update);
        }

        var fallbackBlocks = updates
            .SelectMany(u => u.Contents)
            .Select(c => c.RawRepresentation)
            .OfType<BetaFallbackBlock>()
            .ToList();
        Assert.Single(fallbackBlocks);
    }

    [Theory]
    [InlineData("\"Connection timeout\"", "Connection timeout")]
    [InlineData("""[{ "type": "text", "text": "Connection timeout" }]""", "Connection timeout")]
    [InlineData(
        """[{ "type": "text", "text": "Connection timeout" }, { "type": "text", "text": "Gave up" }]""",
        "Connection timeout\nGave up"
    )]
    [InlineData("[]", "")]
    public async Task GetResponseAsync_McpToolResultBlock_WithError(
        string content,
        string expectedMessage
    )
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Test MCP error"
                    }]
                }]
            }
            """,
            actualResponse: $$"""
            {
                "id": "msg_mcp_error_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "mcp_tool_result",
                    "tool_use_id": "mcp_call_error_1",
                    "is_error": true,
                    "content": {{content}}
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 10,
                    "output_tokens": 5
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");
        ChatResponse response = await chatClient.GetResponseAsync(
            "Test MCP error",
            new(),
            TestContext.Current.CancellationToken
        );

        McpServerToolResultContent mcpResult = Assert.IsType<McpServerToolResultContent>(
            response.Messages[0].Contents[0]
        );
        Assert.NotNull(mcpResult);
        Assert.Equal("mcp_call_error_1", mcpResult.CallId);
        Assert.NotNull(mcpResult.Outputs);
        Assert.Single(mcpResult.Outputs);

        ErrorContent errorContent = Assert.IsType<ErrorContent>(mcpResult.Outputs[0]);
        Assert.Equal(expectedMessage, errorContent.Message);
    }

    [Fact]
    public async Task GetResponseAsync_WithFunctionResultContent_HostedFileContent()
    {
        IEnumerable<string>? capturedBetaHeaders = null;
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [
                    {
                        "role": "user",
                        "content": [{
                            "type": "text",
                            "text": "Get file"
                        }]
                    },
                    {
                        "role": "assistant",
                        "content": [{
                            "type": "tool_use",
                            "id": "tool_file",
                            "name": "file_tool",
                            "input": {}
                        }]
                    },
                    {
                        "role": "user",
                        "content": [{
                            "type": "tool_result",
                            "tool_use_id": "tool_file",
                            "is_error": false,
                            "content": [{
                                "type": "document",
                                "source": {
                                    "type": "file",
                                    "file_id": "file_abc123"
                                }
                            }]
                        }]
                    }
                ]
            }
            """,
            actualResponse: """
            {
                "id": "msg_file_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "File received"
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 28,
                    "output_tokens": 7
                }
            }
            """
        )
        {
            OnRequestHeaders = headers =>
                headers.TryGetValues("anthropic-beta", out capturedBetaHeaders),
        };

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        List<ChatMessage> messages =
        [
            new ChatMessage(ChatRole.User, "Get file"),
            new ChatMessage(
                ChatRole.Assistant,
                [
                    new FunctionCallContent(
                        "tool_file",
                        "file_tool",
                        new Dictionary<string, object?>()
                    ),
                ]
            ),
            new ChatMessage(
                ChatRole.User,
                [new FunctionResultContent("tool_file", new HostedFileContent("file_abc123"))]
            ),
        ];

        ChatResponse response = await chatClient.GetResponseAsync(
            messages,
            new(),
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
        Assert.NotNull(capturedBetaHeaders);
        Assert.Contains("files-api-2025-04-14", capturedBetaHeaders);
    }

    [Fact]
    public async Task GetResponseAsync_WithFunctionResultContent_HostedFileContent_Image()
    {
        IEnumerable<string>? capturedBetaHeaders = null;
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [
                    {
                        "role": "user",
                        "content": [{
                            "type": "text",
                            "text": "Get image"
                        }]
                    },
                    {
                        "role": "assistant",
                        "content": [{
                            "type": "tool_use",
                            "id": "tool_image",
                            "name": "image_tool",
                            "input": {}
                        }]
                    },
                    {
                        "role": "user",
                        "content": [{
                            "type": "tool_result",
                            "tool_use_id": "tool_image",
                            "is_error": false,
                            "content": [{
                                "type": "image",
                                "source": {
                                    "type": "file",
                                    "file_id": "file_abc123"
                                }
                            }]
                        }]
                    }
                ]
            }
            """,
            actualResponse: """
            {
                "id": "msg_image_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "Image received"
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 28,
                    "output_tokens": 7
                }
            }
            """
        )
        {
            OnRequestHeaders = headers =>
                headers.TryGetValues("anthropic-beta", out capturedBetaHeaders),
        };

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        List<ChatMessage> messages =
        [
            new ChatMessage(ChatRole.User, "Get image"),
            new ChatMessage(
                ChatRole.Assistant,
                [
                    new FunctionCallContent(
                        "tool_image",
                        "image_tool",
                        new Dictionary<string, object?>()
                    ),
                ]
            ),
            new ChatMessage(
                ChatRole.User,
                [
                    new FunctionResultContent(
                        "tool_image",
                        new HostedFileContent("file_abc123") { MediaType = "image/png" }
                    ),
                ]
            ),
        ];

        ChatResponse response = await chatClient.GetResponseAsync(
            messages,
            new(),
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
        Assert.NotNull(capturedBetaHeaders);
        Assert.Contains("files-api-2025-04-14", capturedBetaHeaders);
    }

    [Fact]
    public void AsAITool_GetService_ReturnsToolUnion()
    {
        BetaToolUnion toolUnion = new BetaWebSearchTool20250305()
        {
            AllowedDomains = ["example.com"],
        };
        AITool aiTool = toolUnion.AsAITool();
        Assert.Same(toolUnion, aiTool.GetService<BetaToolUnion>());

        Assert.Null(aiTool.GetService<BetaToolUnion>("key"));
        Assert.Null(aiTool.GetService<string>());

        Assert.Equal("web_search", aiTool.Name);
    }

    [Fact]
    public void AsAITool_Name_ReturnsCustomToolName()
    {
        BetaToolUnion weather = new BetaTool
        {
            Name = "get_weather",
            InputSchema = new InputSchema(),
        };
        BetaToolUnion time = new BetaTool { Name = "get_time", InputSchema = new InputSchema() };

        Assert.Equal("get_weather", weather.AsAITool().Name);
        Assert.Equal("get_time", time.AsAITool().Name);
    }

    [Fact]
    public void AsAITool_GetService_ThrowsOnNullServiceType()
    {
        AITool aiTool = (
            (BetaToolUnion)new BetaWebSearchTool20250305() { AllowedDomains = ["example.com"] }
        ).AsAITool();
        Assert.Throws<ArgumentNullException>(() => aiTool.GetService(null!, null));
    }

    [Fact]
    public async Task GetResponseAsync_WithHostedFileContent()
    {
        IEnumerable<string>? capturedBetaHeaders = null;
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "document",
                        "source": {
                            "type": "file",
                            "file_id": "file_abc123"
                        }
                    }]
                }]
            }
            """,
            actualResponse: """
            {
                "id": "msg_hosted_file_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "I read the hosted file."
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 20,
                    "output_tokens": 6
                }
            }
            """
        )
        {
            OnRequestHeaders = headers =>
                headers.TryGetValues("anthropic-beta", out capturedBetaHeaders),
        };

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        var hostedFile = new HostedFileContent("file_abc123");

        ChatResponse response = await chatClient.GetResponseAsync(
            [new ChatMessage(ChatRole.User, [hostedFile])],
            new(),
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
        Assert.NotNull(capturedBetaHeaders);
        Assert.Contains("files-api-2025-04-14", capturedBetaHeaders);
    }

    [Fact]
    public async Task GetResponseAsync_WithHostedFileContent_Image()
    {
        IEnumerable<string>? capturedBetaHeaders = null;
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "image",
                        "source": {
                            "type": "file",
                            "file_id": "file_abc123"
                        }
                    }]
                }]
            }
            """,
            actualResponse: """
            {
                "id": "msg_hosted_image_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "I see an image."
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 20,
                    "output_tokens": 5
                }
            }
            """
        )
        {
            OnRequestHeaders = headers =>
                headers.TryGetValues("anthropic-beta", out capturedBetaHeaders),
        };

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        var hostedFile = new HostedFileContent("file_abc123") { MediaType = "image/png" };

        ChatResponse response = await chatClient.GetResponseAsync(
            [new ChatMessage(ChatRole.User, [hostedFile])],
            new(),
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
        Assert.Equal("I see an image.", response.Text);
        Assert.NotNull(capturedBetaHeaders);
        Assert.Contains("files-api-2025-04-14", capturedBetaHeaders);
    }

    [Fact]
    public async Task GetResponseAsync_WithResponseFormatAndPreconfiguredOutputConfig_MergesFormat()
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 2048,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Return JSON"
                    }]
                }],
                "output_config": {
                    "effort": "medium",
                    "format": {
                        "type": "json_schema",
                        "schema": {
                            "type": "object",
                            "properties": {
                                "answer": { "type": "string" }
                            },
                            "required": ["answer"],
                            "additionalProperties": false
                        }
                    }
                }
            }
            """,
            actualResponse: """
            {
                "id": "msg_factory_output_config_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "{\"answer\":\"Response\"}"
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 20,
                    "output_tokens": 5
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        ChatOptions options = new()
        {
            RawRepresentationFactory = _ => new MessageCreateParams()
            {
                MaxTokens = 2048,
                Model = "claude-haiku-4-5",
                Messages = [],
                OutputConfig = new BetaOutputConfig() { Effort = Effort.Medium },
            },
            ResponseFormat = ChatResponseFormat.ForJsonSchema(
                JsonElement.Parse(
                    """
                    {
                        "type": "object",
                        "properties": {
                            "answer": { "type": "string" }
                        },
                        "required": ["answer"]
                    }
                    """
                ),
                "answer_response"
            ),
        };

        ChatResponse response = await chatClient.GetResponseAsync(
            "Return JSON",
            options,
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
    }

    [Fact]
    public async Task GetResponseAsync_WithResponseFormatSchemaContainingDefs_PreservesDefs()
    {
        // Top-level JSON Schema keywords like $defs must survive forwarding to
        // output_config.format.schema; otherwise $ref references become
        // unresolvable and the server returns 400.
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Return JSON"
                    }]
                }],
                "output_config": {
                    "format": {
                        "type": "json_schema",
                        "schema": {
                            "type": "object",
                            "properties": {
                                "value": { "$ref": "#/$defs/Item" }
                            },
                            "required": ["value"],
                            "$defs": {
                                "Item": { "type": "string" }
                            },
                            "additionalProperties": false
                        }
                    }
                }
            }
            """,
            actualResponse: """
            {
                "id": "msg_defs_beta_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "{\"value\":\"hello\"}"
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 10,
                    "output_tokens": 5
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        ChatOptions options = new()
        {
            ResponseFormat = ChatResponseFormat.ForJsonSchema(
                JsonElement.Parse(
                    """
                    {
                        "type": "object",
                        "properties": {
                            "value": { "$ref": "#/$defs/Item" }
                        },
                        "required": ["value"],
                        "$defs": {
                            "Item": { "type": "string" }
                        }
                    }
                    """
                ),
                "result_with_defs"
            ),
        };

        ChatResponse response = await chatClient.GetResponseAsync(
            "Return JSON",
            options,
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
    }

    [Fact]
    public async Task GetResponseAsync_WithNonEmptyMessageParams_EmptyMessages()
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 2048,
                "model": "claude-haiku-4-5",
                "messages": [
                    {
                        "role": "user",
                        "content": [{
                            "type": "text",
                            "text": "Preconfigured message"
                        }]
                    }
                ]
            }
            """,
            actualResponse: """
            {
                "id": "msg_factory_02",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "Response"
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 10,
                    "output_tokens": 5
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        ChatOptions options = new()
        {
            RawRepresentationFactory = _ => new MessageCreateParams()
            {
                MaxTokens = 2048,
                Model = "claude-haiku-4-5",
                Messages =
                [
                    new BetaUserMessageParam()
                    {
                        Content = new BetaMessageContentParam(
                            [new BetaTextBlockParam() { Text = "Preconfigured message" }]
                        ),
                    },
                ],
            },
        };

        ChatResponse response = await chatClient.GetResponseAsync(
            [],
            options,
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
    }

    [Fact]
    public async Task GetResponseAsync_WithRawRepresentationFactory_SystemMessagesMerged()
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Test"
                    }]
                }],
                "system": [
                    {
                        "type": "text",
                        "text": "Existing system message"
                    },
                    {
                        "type": "text",
                        "text": "New system message"
                    }
                ]
            }
            """,
            actualResponse: """
            {
                "id": "msg_sys_merge_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "Response"
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 15,
                    "output_tokens": 5
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        ChatOptions options = new()
        {
            RawRepresentationFactory = _ => new MessageCreateParams()
            {
                MaxTokens = 1024,
                Model = "claude-haiku-4-5",
                Messages = [],
                System = "Existing system message",
            },
        };

        ChatResponse response = await chatClient.GetResponseAsync(
            [
                new ChatMessage(ChatRole.System, "New system message"),
                new ChatMessage(ChatRole.User, "Test"),
            ],
            options,
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
    }

    [Fact]
    public async Task GetResponseAsync_WithRawRepresentationFactory_SystemMessagesListMerged()
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Test"
                    }]
                }],
                "system": [
                    {
                        "type": "text",
                        "text": "First"
                    },
                    {
                        "type": "text",
                        "text": "Second"
                    },
                    {
                        "type": "text",
                        "text": "Third"
                    }
                ]
            }
            """,
            actualResponse: """
            {
                "id": "msg_sys_list_merge_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "Response"
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 15,
                    "output_tokens": 5
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        ChatOptions options = new()
        {
            RawRepresentationFactory = _ => new MessageCreateParams()
            {
                MaxTokens = 1024,
                Model = "claude-haiku-4-5",
                Messages = [],
                System = new System.Collections.Generic.List<BetaTextBlockParam>
                {
                    new() { Text = "First" },
                    new() { Text = "Second" },
                },
            },
        };

        ChatResponse response = await chatClient.GetResponseAsync(
            [new ChatMessage(ChatRole.System, "Third"), new ChatMessage(ChatRole.User, "Test")],
            options,
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
    }

    [Fact]
    public async Task GetResponseAsync_SystemMessageRawRepresentationPreserved()
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Test"
                    }]
                }],
                "system": [{
                    "type": "text",
                    "text": "Cached system message",
                    "cache_control": {
                        "type": "ephemeral"
                    }
                }]
            }
            """,
            actualResponse: """
            {
                "id": "msg_sys_cache_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "Response"
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 15,
                    "output_tokens": 5
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        var systemContent = new TextContent("Cached system message")
        {
            RawRepresentation = new BetaTextBlockParam()
            {
                Text = "Cached system message",
                CacheControl = new BetaCacheControlEphemeral(),
            },
        };

        ChatResponse response = await chatClient.GetResponseAsync(
            [
                new ChatMessage(ChatRole.System, [systemContent]),
                new ChatMessage(ChatRole.User, "Test"),
            ],
            new(),
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
    }

    [Fact]
    public async Task GetResponseAsync_MidConversationSystemMessage_WithRawToolChanges()
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [
                    {
                        "role": "user",
                        "content": [{ "type": "text", "text": "Summarize the report." }]
                    },
                    {
                        "role": "system",
                        "content": [
                            { "type": "text", "text": "The user sent a message." },
                            {
                                "type": "tool_addition",
                                "tool": {
                                    "type": "tool_definition",
                                    "definition": {
                                        "name": "reply_to_user",
                                        "input_schema": {
                                            "type": "object",
                                            "properties": { "text": { "type": "string" } }
                                        }
                                    }
                                }
                            },
                            {
                                "type": "tool_removal",
                                "tool": { "type": "tool_reference", "name": "get_weather" }
                            }
                        ]
                    }
                ]
            }
            """,
            actualResponse: """
            {
                "id": "msg_sys_tool_changes_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{ "type": "text", "text": "Response" }],
                "stop_reason": "end_turn",
                "usage": { "input_tokens": 15, "output_tokens": 5 }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        BetaTool replyTool = new()
        {
            Name = "reply_to_user",
            InputSchema = new()
            {
                Properties = new Dictionary<string, JsonElement>
                {
                    ["text"] = JsonSerializer.SerializeToElement(new { type = "string" }),
                },
            },
        };
        BetaContentBlockParam addition = new BetaRequestToolAdditionBlock(
            new BetaToolChangeToolDefinitionParam(replyTool)
        );
        BetaContentBlockParam removal = new BetaRequestToolRemovalBlock(
            new BetaToolChangeToolReference("get_weather")
        );

        ChatResponse response = await chatClient.GetResponseAsync(
            [
                new ChatMessage(ChatRole.User, "Summarize the report."),
                new ChatMessage(
                    ChatRole.System,
                    [
                        new TextContent("The user sent a message."),
                        new AIContent { RawRepresentation = addition },
                        new AIContent { RawRepresentation = removal },
                    ]
                ),
            ],
            new(),
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
    }

    [Fact]
    public async Task GetResponseAsync_LeadingSystemMessage_WithRawNonTextBlock_IsSentInPlace()
    {
        // Only text can go to the top-level `system` property, so a leading system message that
        // carries other blocks is sent as-is for the API to accept or reject, not dropped.
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [
                    {
                        "role": "system",
                        "content": [
                            { "type": "text", "text": "You are helpful." },
                            {
                                "type": "tool_removal",
                                "tool": { "type": "tool_reference", "name": "get_weather" }
                            }
                        ]
                    },
                    {
                        "role": "user",
                        "content": [{ "type": "text", "text": "Test" }]
                    }
                ]
            }
            """,
            actualResponse: """
            {
                "id": "msg_sys_tool_changes_02",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{ "type": "text", "text": "Response" }],
                "stop_reason": "end_turn",
                "usage": { "input_tokens": 15, "output_tokens": 5 }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        BetaContentBlockParam removal = new BetaRequestToolRemovalBlock(
            new BetaToolChangeToolReference("get_weather")
        );

        ChatResponse response = await chatClient.GetResponseAsync(
            [
                new ChatMessage(
                    ChatRole.System,
                    [
                        new TextContent("You are helpful."),
                        new AIContent { RawRepresentation = removal },
                    ]
                ),
                new ChatMessage(ChatRole.User, "Test"),
            ],
            new(),
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
    }

    [Fact]
    public async Task GetResponseAsync_McpToolResultWithTextList()
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Test MCP text list"
                    }]
                }]
            }
            """,
            actualResponse: """
            {
                "id": "msg_mcp_text_list_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "mcp_tool_result",
                    "tool_use_id": "mcp_call_789",
                    "is_error": false,
                    "content": [{
                        "type": "text",
                        "text": "First result"
                    }, {
                        "type": "text",
                        "text": "Second result"
                    }]
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 10,
                    "output_tokens": 15
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");
        ChatResponse response = await chatClient.GetResponseAsync(
            "Test MCP text list",
            new(),
            TestContext.Current.CancellationToken
        );

        McpServerToolResultContent mcpResult = Assert.IsType<McpServerToolResultContent>(
            response.Messages[0].Contents[0]
        );
        Assert.NotNull(mcpResult);
        Assert.Equal("mcp_call_789", mcpResult.CallId);
        Assert.NotNull(mcpResult.Outputs);
        Assert.Equal(2, mcpResult.Outputs.Count);
        Assert.Equal("First result", ((TextContent)mcpResult.Outputs[0]).Text);
        Assert.Equal("Second result", ((TextContent)mcpResult.Outputs[1]).Text);
    }

    [Fact]
    public async Task GetResponseAsync_WithHostedTools_AddsBetaHeaders()
    {
        IEnumerable<string>? capturedBetaHeaders = null;
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Use both tools"
                    }]
                }],
                "tools": [
                    {
                        "type": "code_execution_20250825",
                        "name": "code_execution"
                    },
                    {
                        "type": "mcp_toolset",
                        "mcp_server_name": "my-mcp-server"
                    }
                ],
                "mcp_servers": [{
                    "name": "my-mcp-server",
                    "type": "url",
                    "url": "https://mcp.example.com/server"
                }]
            }
            """,
            actualResponse: """
            {
                "id": "msg_both_beta_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "I have access to both tools."
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 25,
                    "output_tokens": 10
                }
            }
            """
        )
        {
            OnRequestHeaders = headers =>
                headers.TryGetValues("anthropic-beta", out capturedBetaHeaders),
        };

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        ChatOptions options = new()
        {
            Tools =
            [
                new HostedCodeInterpreterTool(),
                new HostedMcpServerTool("my-mcp-server", new Uri("https://mcp.example.com/server")),
            ],
        };

        ChatResponse response = await chatClient.GetResponseAsync(
            "Use both tools",
            options,
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
        Assert.NotNull(capturedBetaHeaders);
        string[] betas = [.. capturedBetaHeaders.SelectMany(h => h.Split(','))];
        Assert.Contains("code-execution-2025-08-25", betas);
        Assert.Contains("mcp-client-2025-11-20", betas);
    }

    [Fact]
    public async Task GetResponseAsync_WithHostedMcpServerAndImagesBeta_SendsOneMcpBeta()
    {
        IEnumerable<string>? betas = null;
        VerbatimHttpHandler handler = new(
            expectedRequest: "",
            actualResponse: """
            {
                "id": "msg_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [],
                "stop_reason": "end_turn",
                "usage": { "input_tokens": 1, "output_tokens": 1 }
            }
            """
        )
        {
            OnRequestHeaders = headers => headers.TryGetValues("anthropic-beta", out betas),
        };
        ChatOptions options = new()
        {
            Tools = [new HostedMcpServerTool("charts", new Uri("https://mcp.example.com"))],
            RawRepresentationFactory = _ => new MessageCreateParams
            {
                MaxTokens = 1024,
                Model = "claude-haiku-4-5",
                Messages = [],
                Betas = ["mcp-client-2026-11-21"],
            },
        };

        await CreateChatClient(handler, "claude-haiku-4-5")
            .GetResponseAsync("Draw", options, TestContext.Current.CancellationToken);

        Assert.Equal(["mcp-client-2026-11-21"], betas);
    }

    [Fact]
    public async Task GetResponseAsync_WithMcpImageInHistory_SendsImagesBeta()
    {
        IEnumerable<string>? betas = null;
        VerbatimHttpHandler handler = new(
            expectedRequest: "",
            actualResponse: """
            {
                "id": "msg_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [
                    { "type": "mcp_tool_use", "id": "mcptoolu_01", "name": "draw", "server_name": "charts", "input": {} },
                    { "type": "mcp_tool_result", "tool_use_id": "mcptoolu_01", "is_error": false, "content": [
                        { "type": "image", "source": { "type": "base64", "media_type": "image/png", "data": "AQID" } }
                    ] }
                ],
                "stop_reason": "end_turn",
                "usage": { "input_tokens": 1, "output_tokens": 1 }
            }
            """
        )
        {
            OnRequestHeaders = headers => headers.TryGetValues("anthropic-beta", out betas),
        };
        IChatClient client = CreateChatClient(handler, "claude-haiku-4-5");
        var token = TestContext.Current.CancellationToken;
        ChatResponse first = await client.GetResponseAsync("Draw", new(), token);

        await client.GetResponseAsync(
            [new(ChatRole.User, "Draw"), .. first.Messages, new(ChatRole.User, "Summarize")],
            new(),
            token
        );

        Assert.Equal(["mcp-client-2026-11-21"], betas);
    }

    [Fact]
    public async Task GetResponseAsync_WithHostedToolsAndExistingBetas_PreservesAndDeduplicatesBetas()
    {
        IEnumerable<string>? capturedBetaHeaders = null;
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Test"
                    }]
                }],
                "tools": [
                    {
                        "type": "code_execution_20250825",
                        "name": "code_execution"
                    },
                    {
                        "type": "mcp_toolset",
                        "mcp_server_name": "my-mcp-server"
                    }
                ],
                "mcp_servers": [{
                    "name": "my-mcp-server",
                    "type": "url",
                    "url": "https://mcp.example.com/server"
                }]
            }
            """,
            actualResponse: """
            {
                "id": "msg_preserve_beta_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "Response"
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 10,
                    "output_tokens": 5
                }
            }
            """
        )
        {
            OnRequestHeaders = headers =>
                headers.TryGetValues("anthropic-beta", out capturedBetaHeaders),
        };

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        ChatOptions options = new()
        {
            RawRepresentationFactory = _ => new MessageCreateParams()
            {
                MaxTokens = 1024,
                Model = "claude-haiku-4-5",
                Messages = [],
                Betas = ["custom-beta-feature", "code-execution-2025-08-25"],
            },
            Tools =
            [
                new HostedCodeInterpreterTool(),
                new HostedMcpServerTool("my-mcp-server", new Uri("https://mcp.example.com/server")),
            ],
        };

        ChatResponse response = await chatClient.GetResponseAsync(
            "Test",
            options,
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
        Assert.NotNull(capturedBetaHeaders);
        string[] betas = [.. capturedBetaHeaders.SelectMany(h => h.Split(','))];
        Assert.Equal(3, betas.Length);
        Assert.Contains("custom-beta-feature", betas);
        Assert.Contains("code-execution-2025-08-25", betas);
        Assert.Contains("mcp-client-2025-11-20", betas);
    }

    [Fact]
    public async Task GetResponseAsync_IncludesMeaiUserAgentHeader()
    {
        string[]? capturedUserAgentValues = null;
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Test"
                    }]
                }]
            }
            """,
            actualResponse: """
            {
                "id": "msg_meai_header_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "Response"
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 10,
                    "output_tokens": 5
                }
            }
            """
        )
        {
            OnRequestHeaders = headers =>
            {
                // Verify there's exactly one User-Agent header entry
                Assert.Single(headers, h => h.Key == "User-Agent");
                if (headers.TryGetValues("User-Agent", out var values))
                {
                    capturedUserAgentValues = [.. values];
                }
            },
        };

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        ChatResponse response = await chatClient.GetResponseAsync(
            "Test",
            new(),
            TestContext.Current.CancellationToken
        );

        Assert.NotNull(response);
        Assert.NotNull(capturedUserAgentValues);
        Assert.Contains(capturedUserAgentValues, v => v.Contains("MEAI"));
        Assert.Contains(capturedUserAgentValues, v => v.Contains("AnthropicClient"));
    }

    [Theory]
    [InlineData(false, null, "mcp-client-2025-11-20")]
    [InlineData(true, null, "mcp-client-2025-11-20")]
    [InlineData(false, "mcp-client-2025-04-04", "mcp-client-2025-04-04")]
    public async Task GetResponseAsync_SendsMcpCallsAndResultsBack(
        bool streaming,
        string? callerBeta,
        string expectedBeta
    )
    {
        VerbatimHttpHandler firstHandler = new(
            expectedRequest: "",
            actualResponse: streaming
                ? """
                event: message_start
                data: {"type":"message_start","message":{"id":"msg_01","type":"message","role":"assistant","model":"claude-haiku-4-5","content":[],"stop_reason":null,"stop_sequence":null,"usage":{"input_tokens":10,"output_tokens":0}}}

                event: content_block_start
                data: {"type":"content_block_start","index":0,"content_block":{"type":"mcp_tool_use","id":"mcptoolu_01","name":"lookup","server_name":"crm","input":{}}}

                event: content_block_delta
                data: {"type":"content_block_delta","index":0,"delta":{"type":"input_json_delta","partial_json":"{\"name\":\"Acme\"}"}}

                event: content_block_stop
                data: {"type":"content_block_stop","index":0}

                event: content_block_start
                data: {"type":"content_block_start","index":1,"content_block":{"type":"mcp_tool_result","tool_use_id":"mcptoolu_01","is_error":false,"content":[{"type":"text","text":"Gold plan"}]}}

                event: content_block_stop
                data: {"type":"content_block_stop","index":1}

                event: message_delta
                data: {"type":"message_delta","delta":{"stop_reason":"end_turn","stop_sequence":null},"usage":{"output_tokens":5}}

                event: message_stop
                data: {"type":"message_stop"}

                """
                : """
                {
                    "id": "msg_01",
                    "type": "message",
                    "role": "assistant",
                    "model": "claude-haiku-4-5",
                    "content": [
                        {
                            "type": "mcp_tool_use",
                            "id": "mcptoolu_01",
                            "name": "lookup",
                            "server_name": "crm",
                            "input": { "name": "Acme" }
                        },
                        {
                            "type": "mcp_tool_result",
                            "tool_use_id": "mcptoolu_01",
                            "is_error": false,
                            "content": [{ "type": "text", "text": "Gold plan" }]
                        }
                    ],
                    "stop_reason": "end_turn",
                    "usage": { "input_tokens": 10, "output_tokens": 5 }
                }
                """
        );
        IChatClient firstClient = CreateChatClient(firstHandler, "claude-haiku-4-5");
        ChatResponse first = streaming
            ? await firstClient
                .GetStreamingResponseAsync(
                    "Look up Acme",
                    new(),
                    TestContext.Current.CancellationToken
                )
                .ToChatResponseAsync(TestContext.Current.CancellationToken)
            : await firstClient.GetResponseAsync(
                "Look up Acme",
                new(),
                TestContext.Current.CancellationToken
            );
        McpServerToolCallContent call = Assert.Single(
            first.Messages[0].Contents.OfType<McpServerToolCallContent>()
        );
        Assert.Equal("Acme", call.Arguments?["name"]?.ToString());

        List<string> betas = [];
        VerbatimHttpHandler secondHandler = new(
            expectedRequest: """
            {
                "model": "claude-haiku-4-5",
                "messages": [
                    { "role": "user", "content": [{ "type": "text", "text": "Look up Acme" }] },
                    {
                        "role": "assistant",
                        "content": [
                            {
                                "type": "mcp_tool_use",
                                "id": "mcptoolu_01",
                                "name": "lookup",
                                "server_name": "crm",
                                "input": { "name": "Acme" }
                            },
                            {
                                "type": "mcp_tool_result",
                                "tool_use_id": "mcptoolu_01",
                                "is_error": false,
                                "content": [{ "type": "text", "text": "Gold plan" }]
                            }
                        ]
                    },
                    { "role": "user", "content": [{ "type": "text", "text": "Thanks" }] }
                ],
                "max_tokens": 1024
            }
            """,
            actualResponse: """
            {
                "id": "msg_02",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{ "type": "text", "text": "Done." }],
                "stop_reason": "end_turn",
                "usage": { "input_tokens": 10, "output_tokens": 5 }
            }
            """
        )
        {
            OnRequestHeaders = headers => betas.AddRange(headers.GetValues("anthropic-beta")),
        };
        ChatOptions options = new();
        if (callerBeta is not null)
        {
            options.RawRepresentationFactory = _ => new MessageCreateParams
            {
                MaxTokens = 1024,
                Messages = [],
                Model = "claude-haiku-4-5",
                Betas = [callerBeta],
            };
        }
        await CreateChatClient(secondHandler, "claude-haiku-4-5")
            .GetResponseAsync(
                [
                    new(ChatRole.User, "Look up Acme"),
                    .. first.Messages,
                    new(ChatRole.User, "Thanks"),
                ],
                options,
                TestContext.Current.CancellationToken
            );
        Assert.Equal(expectedBeta, Assert.Single(betas));
    }

    [Fact]
    public async Task GetResponseAsync_AddsNoMcpBetaWhenTheCallerSetsMcpServers()
    {
        const string call = """
            { "type": "mcp_tool_use", "id": "mcptoolu_01", "name": "lookup", "server_name": "crm", "input": {} }
            """;
        const string result = """
            { "type": "mcp_tool_result", "tool_use_id": "mcptoolu_01", "is_error": false, "content": [] }
            """;
        List<string> betas = [];
        VerbatimHttpHandler handler = new(
            expectedRequest: $$"""
            {
                "model": "claude-haiku-4-5",
                "messages": [
                    { "role": "user", "content": [{ "type": "text", "text": "Look up Acme" }] },
                    { "role": "assistant", "content": [{{call}}, {{result}}] },
                    { "role": "user", "content": [{ "type": "text", "text": "Thanks" }] }
                ],
                "max_tokens": 1024,
                "mcp_servers": [{ "name": "crm", "type": "url", "url": "https://mcp.example.com" }]
            }
            """,
            actualResponse: """
            {
                "id": "msg_02",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{ "type": "text", "text": "Done." }],
                "stop_reason": "end_turn",
                "usage": { "input_tokens": 10, "output_tokens": 5 }
            }
            """
        )
        {
            OnRequestHeaders = headers => betas.AddRange(headers.GetValues("anthropic-beta")),
        };
        ChatOptions options = new()
        {
            RawRepresentationFactory = _ => new MessageCreateParams
            {
                MaxTokens = 1024,
                Messages = [],
                Model = "claude-haiku-4-5",
                McpServers = [new() { Name = "crm", Url = "https://mcp.example.com" }],
            },
        };
        ToolCallContent callContent = new("mcptoolu_01")
        {
            AdditionalProperties = new() { ["anthropic:server_tool_block"] = call },
        };
        ToolResultContent resultContent = new("mcptoolu_01")
        {
            AdditionalProperties = new() { ["anthropic:server_tool_block"] = result },
        };
        AnthropicClient client = new()
        {
            HttpClient = new(handler),
            ApiKey = "test-key",
            ExtraHeaders = new Dictionary<string, string>
            {
                ["anthropic-beta"] = "mcp-client-2025-04-04",
            },
        };

        await CreateChatClient(client, "claude-haiku-4-5")
            .GetResponseAsync(
                [
                    new(ChatRole.User, "Look up Acme"),
                    new(ChatRole.Assistant, [callContent, resultContent]),
                    new(ChatRole.User, "Thanks"),
                ],
                options,
                TestContext.Current.CancellationToken
            );

        Assert.Equal("mcp-client-2025-04-04", Assert.Single(betas));
    }

    [Fact]
    public async Task GetStreamingResponseAsync_IncludesMeaiUserAgentHeader()
    {
        string[]? capturedUserAgentValues = null;
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Test streaming"
                    }]
                }],
                "stream": true
            }
            """,
            actualResponse: """
            event: message_start
            data: {"type":"message_start","message":{"id":"msg_stream_meai_01","type":"message","role":"assistant","model":"claude-haiku-4-5","content":[],"stop_reason":null,"stop_sequence":null,"usage":{"input_tokens":10,"output_tokens":0}}}

            event: content_block_start
            data: {"type":"content_block_start","index":0,"content_block":{"type":"text","text":""}}

            event: content_block_delta
            data: {"type":"content_block_delta","index":0,"delta":{"type":"text_delta","text":"Response"}}

            event: content_block_stop
            data: {"type":"content_block_stop","index":0}

            event: message_delta
            data: {"type":"message_delta","delta":{"stop_reason":"end_turn","stop_sequence":null},"usage":{"output_tokens":5}}

            event: message_stop
            data: {"type":"message_stop"}

            """
        )
        {
            OnRequestHeaders = headers =>
            {
                // Verify there's exactly one User-Agent header entry
                Assert.Single(headers, h => h.Key == "User-Agent");
                if (headers.TryGetValues("User-Agent", out var values))
                {
                    capturedUserAgentValues = [.. values];
                }
            },
        };

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        await foreach (
            var update in chatClient.GetStreamingResponseAsync(
                "Test streaming",
                new(),
                TestContext.Current.CancellationToken
            )
        )
        {
            // Consume the stream
        }

        Assert.NotNull(capturedUserAgentValues);
        Assert.Contains(capturedUserAgentValues, v => v.Contains("MEAI"));
        Assert.Contains(capturedUserAgentValues, v => v.Contains("AnthropicClient"));
    }

    [Fact]
    public async Task GetStreamingResponseAsync_LeavesOutIncompleteToolCalls()
    {
        var events = ResumptionStream.Events("tool_use", ResumptionStream.CallsAfterFallback);
        VerbatimHttpHandler handler = new("", ResumptionStream.Sse(events));

        var response = await CreateChatClient(handler, "claude-haiku-4-5")
            .GetStreamingResponseAsync("Hi", new(), TestContext.Current.CancellationToken)
            .ToChatResponseAsync(TestContext.Current.CancellationToken);

        Assert.Equal(
            ["toolu_a Paris", "toolu_b Rome"],
            response
                .Messages.SelectMany(message => message.Contents)
                .OfType<FunctionCallContent>()
                .Select(call => $"{call.CallId} {call.Arguments!["location"]}")
        );
    }

    [Fact]
    public async Task GetResponseAsync_KeepsIncompleteText()
    {
        VerbatimHttpHandler handler = new(
            "",
            """{"id":"m","model":"m","content":[],"incomplete_content":[{"type":"incomplete_text","text":"Take thr","citations":null}],"stop_reason":"max_tokens","usage":{"input_tokens":1,"output_tokens":1}}"""
        );

        var response = await CreateChatClient(handler, "claude-haiku-4-5")
            .GetResponseAsync("Hi", new(), TestContext.Current.CancellationToken);

        Assert.Equal("Take thr", response.Text);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task LeavesOutToolCallsBeforeAFallback(bool streams)
    {
        VerbatimHttpHandler handler = new(
            "",
            streams
                ? ResumptionStream.Sse(
                    ResumptionStream.Events(
                        "tool_use",
                        [
                            ResumptionStream.Call("toolu_refused"),
                            .. ResumptionStream.CallsAfterFallback,
                        ]
                    )
                )
                : """{"id":"m","model":"m","content":[{"type":"thinking","thinking":"","signature":"s"},{"type":"text","text":"Hi."},{"type":"tool_use","id":"toolu_refused","name":"f","input":{}},{"type":"fallback"},{"type":"tool_use","id":"toolu_a","name":"f","input":{}},{"type":"tool_use","id":"toolu_b","name":"f","input":{}}],"incomplete_content":[],"stop_reason":"tool_use","usage":{"input_tokens":1,"output_tokens":1}}"""
        );
        var client = CreateChatClient(handler, "model-a");
        ChatOptions options = new()
        {
            RawRepresentationFactory = _ => new MessageCreateParams
            {
                Model = "model-a",
                MaxTokens = 1024,
                Messages = [],
                Fallbacks = new List<BetaFallbackParam> { new("model-b") },
            },
        };
        var token = TestContext.Current.CancellationToken;

        var response = await (
            streams
                ? client.GetStreamingResponseAsync("Hi", options, token).ToChatResponseAsync(token)
                : client.GetResponseAsync("Hi", options, token)
        );

        var contents = response.Messages.Single().Contents;
        Assert.Equal("Hi.", response.Text);
        Assert.Equal(
            ["toolu_a", "toolu_b"],
            contents.OfType<FunctionCallContent>().Select(call => call.CallId)
        );
        Assert.Empty(contents.OfType<TextReasoningContent>());
    }

    [Fact]
    public async Task GetResponseAsync_MeaiUserAgentHeader_HasCorrectFormat()
    {
        string[]? capturedUserAgentValues = null;
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Test"
                    }]
                }]
            }
            """,
            actualResponse: """
            {
                "id": "msg_meai_format_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "Response"
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 10,
                    "output_tokens": 5
                }
            }
            """
        )
        {
            OnRequestHeaders = headers =>
            {
                // Verify there's exactly one User-Agent header entry
                Assert.Single(headers, h => h.Key == "User-Agent");
                if (headers.TryGetValues("User-Agent", out var values))
                {
                    capturedUserAgentValues = [.. values];
                }
            },
        };

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        ChatResponse response = await chatClient.GetResponseAsync(
            "Test",
            new(),
            TestContext.Current.CancellationToken
        );

        Assert.NotNull(response);
        Assert.NotNull(capturedUserAgentValues);
        // Verify the MEAI user-agent is present and has correct format (MEAI or MEAI/version)
        Assert.Contains(
            capturedUserAgentValues,
            v => v.StartsWith("MEAI", StringComparison.Ordinal)
        );
        Assert.Contains(capturedUserAgentValues, v => v.Contains("AnthropicClient"));
    }

    [Fact]
    public async Task GetResponseAsync_MeaiUserAgentHeader_PresentAlongsideDefaultHeaders()
    {
        bool hasAnthropicVersion = false;
        bool hasMeaiUserAgent = false;
        bool hasDefaultUserAgent = false;

        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Test"
                    }]
                }]
            }
            """,
            actualResponse: """
            {
                "id": "msg_headers_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "Response"
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 10,
                    "output_tokens": 5
                }
            }
            """
        )
        {
            OnRequestHeaders = headers =>
            {
                // Verify there's exactly one User-Agent header entry
                Assert.Single(headers, h => h.Key == "User-Agent");
                hasAnthropicVersion = headers.Contains("anthropic-version");
                if (headers.TryGetValues("User-Agent", out var values))
                {
                    var valuesArray = values.ToArray();
                    hasMeaiUserAgent = valuesArray.Any(v => v.Contains("MEAI"));
                    hasDefaultUserAgent = valuesArray.Any(v => v.Contains("AnthropicClient"));
                }
            },
        };

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        ChatResponse response = await chatClient.GetResponseAsync(
            "Test",
            new(),
            TestContext.Current.CancellationToken
        );

        Assert.NotNull(response);
        Assert.True(hasAnthropicVersion, "anthropic-version header should be present");
        Assert.True(hasMeaiUserAgent, "MEAI user-agent header should be present");
        Assert.True(
            hasDefaultUserAgent,
            "Default AnthropicClient user-agent header should be present"
        );
    }

    [Fact]
    public async Task GetResponseAsync_WithReasoningEffort_IgnoredWhenThinkingAlreadyConfigured()
    {
        // When RawRepresentationFactory pre-configures Thinking, the Reasoning option should be ignored.
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 50000,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Think carefully"
                    }]
                }],
                "thinking": {
                    "type": "enabled",
                    "budget_tokens": 5000
                }
            }
            """,
            actualResponse: """
            {
                "id": "msg_reasoning_preconfigured",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "Response"
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 10,
                    "output_tokens": 15
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        ChatOptions options = new()
        {
            // RawRepresentationFactory sets Thinking to enabled with 5000 budget.
            // Reasoning.Effort should be ignored since Thinking is already configured.
            RawRepresentationFactory = _ => new MessageCreateParams()
            {
                MaxTokens = 50000,
                Model = "claude-haiku-4-5",
                Messages = [],
                Thinking = new BetaThinkingConfigParam(new BetaThinkingConfigEnabled(5000)),
            },
            Reasoning = new() { Effort = ReasoningEffort.ExtraHigh },
        };

        ChatResponse response = await chatClient.GetResponseAsync(
            "Think carefully",
            options,
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
    }

    [Fact]
    public async Task GetResponseAsync_WithAIFunctionTool_AllowedCallers_FlowsThrough()
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Use tool"
                    }]
                }],
                "tools": [{
                    "name": "callers_tool",
                    "description": "A tool with allowed callers",
                    "input_schema": {
                        "type": "object",
                        "properties": {
                            "value": {
                                "type": "integer"
                            }
                        },
                        "required": ["value"],
                        "additionalProperties": false
                    },
                    "allowed_callers": [
                        "direct"
                    ]
                }]
            }
            """,
            actualResponse: """
            {
                "id": "msg_callers_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "Done"
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 30,
                    "output_tokens": 5
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        var function = AIFunctionFactory.Create(
            (int value) => value,
            new AIFunctionFactoryOptions
            {
                Name = "callers_tool",
                Description = "A tool with allowed callers",
                AdditionalProperties = new Dictionary<string, object?>
                {
                    [nameof(BetaTool.AllowedCallers)] = new List<
                        ApiEnum<string, BetaToolAllowedCaller>
                    >
                    {
                        new(JsonSerializer.SerializeToElement("direct")),
                    },
                },
            }
        );

        ChatOptions options = new() { Tools = [function] };

        ChatResponse response = await chatClient.GetResponseAsync(
            "Use tool",
            options,
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
    }

    /// <summary>
    /// The beta client also accepts <see cref="BetaCacheControlEphemeral"/> directly; the non-beta type is
    /// covered for both clients by the shared base test of the same shape.
    /// </summary>
    [Fact]
    public async Task GetResponseAsync_WithAIFunctionTool_BetaCacheControl_FlowsThrough()
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Use tool"
                    }]
                }],
                "tools": [{
                    "name": "cached_tool",
                    "description": "A tool with a cache breakpoint",
                    "input_schema": {
                        "type": "object",
                        "properties": {
                            "value": {
                                "type": "integer"
                            }
                        },
                        "required": ["value"],
                        "additionalProperties": false
                    },
                    "cache_control": {
                        "type": "ephemeral",
                        "ttl": "1h"
                    }
                }]
            }
            """,
            actualResponse: """
            {
                "id": "msg_cached_tool_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "Done"
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 30,
                    "output_tokens": 5
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        var function = AIFunctionFactory.Create(
            (int value) => value,
            new AIFunctionFactoryOptions
            {
                Name = "cached_tool",
                Description = "A tool with a cache breakpoint",
                AdditionalProperties = new Dictionary<string, object?>
                {
                    [nameof(BetaTool.CacheControl)] = new BetaCacheControlEphemeral
                    {
                        Ttl = Ttl.Ttl1h,
                    },
                },
            }
        );

        ChatOptions options = new() { Tools = [function] };

        ChatResponse response = await chatClient.GetResponseAsync(
            "Use tool",
            options,
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
    }

    [Fact]
    public async Task GetResponseAsync_WithRawRepresentationFactory()
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 2048,
                "model": "claude-haiku-4-5",
                "messages": [
                    {
                        "role": "user",
                        "content": [{
                            "type": "text",
                            "text": "Preconfigured message"
                        }]
                    },
                    {
                        "role": "user",
                        "content": [{
                            "type": "text",
                            "text": "New message"
                        }]
                    }
                ]
            }
            """,
            actualResponse: """
            {
                "id": "msg_factory_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "Response"
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 20,
                    "output_tokens": 5
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        ChatOptions options = new()
        {
            RawRepresentationFactory = _ => new MessageCreateParams()
            {
                MaxTokens = 2048,
                Model = "claude-haiku-4-5",
                Messages =
                [
                    new BetaUserMessageParam()
                    {
                        Content = new BetaMessageContentParam(
                            [new BetaTextBlockParam() { Text = "Preconfigured message" }]
                        ),
                    },
                ],
            },
        };

        ChatResponse response = await chatClient.GetResponseAsync(
            "New message",
            options,
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
    }

    [Fact]
    public void AsIHostedFileClient_ReturnsInstance()
    {
        var client = new AnthropicClient { ApiKey = "test-key" }.Beta;
        IHostedFileClient fileClient = client.AsIHostedFileClient();
        Assert.NotNull(fileClient);
    }

    [Fact]
    public void AsIHostedFileClient_ReturnsHostedFileClientMetadata()
    {
        var client = new AnthropicClient { ApiKey = "test-key" }.Beta;
        IHostedFileClient fileClient = client.AsIHostedFileClient();
        var metadata = fileClient.GetService<HostedFileClientMetadata>();
        Assert.NotNull(metadata);
        Assert.Equal("anthropic", metadata.ProviderName);
    }

    [Fact]
    public void AsIHostedFileClient_ThrowsOnNull()
    {
        Anthropic.Services.IBetaService betaService = null!;
        Anthropic.Services.Beta.IFileService fileService = null!;

        Assert.Throws<ArgumentNullException>(() => betaService.AsIHostedFileClient());
        Assert.Throws<ArgumentNullException>(() => fileService.AsIHostedFileClient());
    }

    [Fact]
    public async Task IHostedFileClient_UploadAsync_NullContent_Throws()
    {
        using IHostedFileClient fileClient = new AnthropicClient
        {
            ApiKey = "test-key",
        }.Beta.AsIHostedFileClient();
        await Assert.ThrowsAsync<ArgumentNullException>(
            "content",
            () =>
                fileClient.UploadAsync(
                    null!,
                    cancellationToken: TestContext.Current.CancellationToken
                )
        );
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task IHostedFileClient_DownloadAsync_InvalidFileId_Throws(string? fileId)
    {
        using IHostedFileClient fileClient = new AnthropicClient
        {
            ApiKey = "test-key",
        }.Beta.AsIHostedFileClient();
        ArgumentException ex = await Assert.ThrowsAnyAsync<ArgumentException>(() =>
            fileClient.DownloadAsync(
                fileId!,
                cancellationToken: TestContext.Current.CancellationToken
            )
        );
        Assert.Equal("fileId", ex.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task IHostedFileClient_GetFileInfoAsync_InvalidFileId_Throws(string? fileId)
    {
        using IHostedFileClient fileClient = new AnthropicClient
        {
            ApiKey = "test-key",
        }.Beta.AsIHostedFileClient();
        ArgumentException ex = await Assert.ThrowsAnyAsync<ArgumentException>(() =>
            fileClient.GetFileInfoAsync(
                fileId!,
                cancellationToken: TestContext.Current.CancellationToken
            )
        );
        Assert.Equal("fileId", ex.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task IHostedFileClient_DeleteAsync_InvalidFileId_Throws(string? fileId)
    {
        using IHostedFileClient fileClient = new AnthropicClient
        {
            ApiKey = "test-key",
        }.Beta.AsIHostedFileClient();
        ArgumentException ex = await Assert.ThrowsAnyAsync<ArgumentException>(() =>
            fileClient.DeleteAsync(
                fileId!,
                cancellationToken: TestContext.Current.CancellationToken
            )
        );
        Assert.Equal("fileId", ex.ParamName);
    }

    [Fact]
    public void IHostedFileClient_GetService_NullServiceType_Throws()
    {
        using IHostedFileClient fileClient = new AnthropicClient
        {
            ApiKey = "test-key",
        }.Beta.AsIHostedFileClient();
        Assert.Throws<ArgumentNullException>("serviceType", () => fileClient.GetService(null!));
    }

    [Fact]
    public void IHostedFileClient_GetService_NonNullServiceKey_ReturnsNull()
    {
        using IHostedFileClient fileClient = new AnthropicClient
        {
            ApiKey = "test-key",
        }.Beta.AsIHostedFileClient();
        Assert.Null(fileClient.GetService(typeof(HostedFileClientMetadata), "key"));
    }

    [Fact]
    public void IHostedFileClient_GetService_ReturnsSelf()
    {
        using IHostedFileClient fileClient = new AnthropicClient
        {
            ApiKey = "test-key",
        }.Beta.AsIHostedFileClient();
        Assert.Same(fileClient, fileClient.GetService<IHostedFileClient>());
    }

    [Fact]
    public void IHostedFileClient_GetService_UnknownType_ReturnsNull()
    {
        using IHostedFileClient fileClient = new AnthropicClient
        {
            ApiKey = "test-key",
        }.Beta.AsIHostedFileClient();
        Assert.Null(fileClient.GetService(typeof(string)));
    }

    [Fact]
    public void IHostedFileClient_GetService_Metadata_HasProviderUri()
    {
        using IHostedFileClient fileClient = new AnthropicClient
        {
            ApiKey = "test-key",
        }.Beta.AsIHostedFileClient();
        var metadata = fileClient.GetService<HostedFileClientMetadata>();
        Assert.NotNull(metadata);
        Assert.NotNull(metadata.ProviderUri);
    }

    [Fact]
    public async Task IHostedFileClient_GetFileInfoAsync_ReturnsHostedFileContent()
    {
        VerbatimHttpHandler handler = new(
            "",
            """
            {
                "id": "file_abc123",
                "created_at": "2024-01-01T00:00:00+00:00",
                "filename": "test.txt",
                "mime_type": "text/plain",
                "size_bytes": 100,
                "type": "file"
            }
            """
        );

        using IHostedFileClient fileClient = CreateAnthropicClient(handler)
            .Beta.AsIHostedFileClient();
        HostedFileContent? result = await fileClient.GetFileInfoAsync(
            "file_abc123",
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.NotNull(result);
        Assert.Equal("file_abc123", result.FileId);
        Assert.Equal("text/plain", result.MediaType);
        Assert.Equal("test.txt", result.Name);
        Assert.Equal(100, result.SizeInBytes);
        Assert.NotNull(result.CreatedAt);
        Assert.IsType<Anthropic.Models.Beta.Files.BetaFileMetadata>(result.RawRepresentation);
    }

    [Fact]
    public async Task IHostedFileClient_DeleteAsync_ReturnsTrue()
    {
        VerbatimHttpHandler handler = new(
            "",
            """
            {
                "id": "file_abc123",
                "type": "file_deleted"
            }
            """
        );

        using IHostedFileClient fileClient = CreateAnthropicClient(handler)
            .Beta.AsIHostedFileClient();
        bool result = await fileClient.DeleteAsync(
            "file_abc123",
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.True(result);
    }

    [Fact]
    public async Task IHostedFileClient_UploadAsync_ReturnsHostedFileContent()
    {
        VerbatimHttpHandler handler = new(
            "",
            """
            {
                "id": "file_new123",
                "created_at": "2024-06-15T10:30:00+00:00",
                "filename": "report.pdf",
                "mime_type": "application/pdf",
                "size_bytes": 5000,
                "type": "file"
            }
            """
        );

        using IHostedFileClient fileClient = CreateAnthropicClient(handler)
            .Beta.AsIHostedFileClient();
        using var stream = new MemoryStream([1, 2, 3]);

        HostedFileContent result = await fileClient.UploadAsync(
            stream,
            "application/pdf",
            "report.pdf",
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.Equal("file_new123", result.FileId);
        Assert.Equal("application/pdf", result.MediaType);
        Assert.Equal("report.pdf", result.Name);
        Assert.Equal(5000, result.SizeInBytes);
    }

    [Fact]
    public async Task IHostedFileClient_UploadAsync_NullMediaType_InfersFromFileName()
    {
        VerbatimHttpHandler handler = new(
            "",
            """
            {
                "id": "file_inferred",
                "created_at": "2024-06-15T10:30:00+00:00",
                "filename": "data.csv",
                "mime_type": "text/csv",
                "size_bytes": 500,
                "type": "file"
            }
            """
        );

        using IHostedFileClient fileClient = CreateAnthropicClient(handler)
            .Beta.AsIHostedFileClient();
        using var stream = new MemoryStream([1, 2, 3]);

        HostedFileContent result = await fileClient.UploadAsync(
            stream,
            null,
            "data.csv",
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.Equal("file_inferred", result.FileId);
    }

    [Fact]
    public async Task IHostedFileClient_UploadAsync_NullFileName_GeneratesFromMediaType()
    {
        VerbatimHttpHandler handler = new(
            "",
            """
            {
                "id": "file_gen",
                "created_at": "2024-06-15T10:30:00+00:00",
                "filename": "generated.pdf",
                "mime_type": "application/pdf",
                "size_bytes": 100,
                "type": "file"
            }
            """
        );

        using IHostedFileClient fileClient = CreateAnthropicClient(handler)
            .Beta.AsIHostedFileClient();
        using var stream = new MemoryStream([1, 2, 3]);

        HostedFileContent result = await fileClient.UploadAsync(
            stream,
            "application/pdf",
            null,
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.Equal("file_gen", result.FileId);
    }

    [Fact]
    public async Task IHostedFileClient_DownloadAsync_ReturnsReadableStream()
    {
        VerbatimHttpHandler handler = new("", "test file content");

        using IHostedFileClient fileClient = CreateAnthropicClient(handler)
            .Beta.AsIHostedFileClient();
        using HostedFileDownloadStream downloadStream = await fileClient.DownloadAsync(
            "file_abc123",
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.NotNull(downloadStream);
        Assert.True(downloadStream.CanRead);
        Assert.False(downloadStream.CanWrite);

        using var reader = new StreamReader(downloadStream);
        string content = await reader.ReadToEndAsync(
#if NET
            TestContext.Current.CancellationToken
#endif
        );
        Assert.Contains("test file content", content);
    }

    [Fact]
    public async Task IHostedFileClient_DownloadAsync_StreamWriteThrows()
    {
        VerbatimHttpHandler handler = new("", "content");

        using IHostedFileClient fileClient = CreateAnthropicClient(handler)
            .Beta.AsIHostedFileClient();
        using HostedFileDownloadStream stream = await fileClient.DownloadAsync(
            "file_abc123",
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.Throws<NotSupportedException>(() => stream.Write(new byte[1], 0, 1));
        Assert.Throws<NotSupportedException>(() => stream.SetLength(0));
    }

    [Fact]
    public async Task IHostedFileClient_ListFilesAsync_ReturnsFiles()
    {
        VerbatimHttpHandler handler = new(
            "",
            """
            {
                "data": [
                    {
                        "id": "file_1",
                        "created_at": "2024-01-01T00:00:00+00:00",
                        "filename": "a.txt",
                        "mime_type": "text/plain",
                        "size_bytes": 10,
                        "type": "file"
                    },
                    {
                        "id": "file_2",
                        "created_at": "2024-01-02T00:00:00+00:00",
                        "filename": "b.pdf",
                        "mime_type": "application/pdf",
                        "size_bytes": 2000,
                        "type": "file"
                    }
                ],
                "first_id": "file_1",
                "has_more": false,
                "last_id": null
            }
            """
        );

        using IHostedFileClient fileClient = CreateAnthropicClient(handler)
            .Beta.AsIHostedFileClient();

        List<HostedFileContent> files = [];
        await foreach (
            HostedFileContent file in fileClient.ListFilesAsync(
                cancellationToken: TestContext.Current.CancellationToken
            )
        )
        {
            files.Add(file);
        }

        Assert.Equal(2, files.Count);
        Assert.Equal("file_1", files[0].FileId);
        Assert.Equal("a.txt", files[0].Name);
        Assert.Equal("text/plain", files[0].MediaType);
        Assert.Equal(10, files[0].SizeInBytes);
        Assert.Equal("file_2", files[1].FileId);
        Assert.Equal("b.pdf", files[1].Name);
        Assert.Equal("application/pdf", files[1].MediaType);
        Assert.Equal(2000, files[1].SizeInBytes);
    }

    [Fact]
    public async Task GetResponseAsync_WithRawRepresentationFactory_ContextManagement_AddsBetaHeader()
    {
        IEnumerable<string>? capturedBetaHeaders = null;
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Test"
                    }]
                }],
                "context_management": {
                    "edits": [{
                        "type": "clear_tool_uses_20250919"
                    }]
                }
            }
            """,
            actualResponse: """
            {
                "id": "msg_ctx_mgmt_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "Response"
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 15,
                    "output_tokens": 5
                }
            }
            """
        )
        {
            OnRequestHeaders = headers =>
                headers.TryGetValues("anthropic-beta", out capturedBetaHeaders),
        };

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        ChatOptions options = new()
        {
            RawRepresentationFactory = _ => new MessageCreateParams()
            {
                MaxTokens = 1024,
                Model = "claude-haiku-4-5",
                Messages = [],
                ContextManagement = new() { Edits = [new BetaClearToolUses20250919Edit()] },
            },
        };

        ChatResponse response = await chatClient.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "Test")],
            options,
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
        Assert.NotNull(capturedBetaHeaders);
        Assert.Contains("context-management-2025-06-27", capturedBetaHeaders);
    }

    [Fact]
    public async Task GetResponseAsync_WithRawRepresentationFactory_NullContextManagement_AddsBetaHeader()
    {
        // A property explicitly initialized to null is recorded in the raw body data and
        // serialized as JSON null. Without the beta header the API rejects such a request
        // outright ("context_management: Extra inputs are not permitted"); with the header
        // an explicit null is accepted and means "no context management".
        IEnumerable<string>? capturedBetaHeaders = null;
        VerbatimHttpHandler handler = new(
            expectedRequest: """
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Test"
                    }]
                }],
                "context_management": null
            }
            """,
            actualResponse: """
            {
                "id": "msg_ctx_mgmt_02",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "Response"
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 15,
                    "output_tokens": 5
                }
            }
            """
        )
        {
            OnRequestHeaders = headers =>
                headers.TryGetValues("anthropic-beta", out capturedBetaHeaders),
        };

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        ChatOptions options = new()
        {
            RawRepresentationFactory = _ => new MessageCreateParams()
            {
                MaxTokens = 1024,
                Model = "claude-haiku-4-5",
                Messages = [],
                ContextManagement = null,
            },
        };

        ChatResponse response = await chatClient.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "Test")],
            options,
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
        Assert.NotNull(capturedBetaHeaders);
        Assert.Contains("context-management-2025-06-27", capturedBetaHeaders);
    }

    [Fact]
    public Task GetResponseAsync_WithSkillTool_WithoutContainer_SendsSkillsOnly() =>
        AssertContainerSentWithSkillTool(
            template => template,
            """
            { "skills": [{ "type": "anthropic", "skill_id": "pptx" }] }
            """
        );

    [Fact]
    public Task GetResponseAsync_WithSkillTool_KeepsContainerIdGivenAsString() =>
        AssertContainerSentWithSkillTool(
            template => template with { Container = "container_123" },
            """
            { "id": "container_123", "skills": [{ "type": "anthropic", "skill_id": "pptx" }] }
            """
        );

    [Fact]
    public Task GetResponseAsync_WithSkillTool_KeepsContainerIdAndSkills() =>
        AssertContainerSentWithSkillTool(
            template =>
                template with
                {
                    Container = new BetaContainerParams()
                    {
                        ID = "container_123",
                        Skills = [new() { Type = BetaSkillParamsType.Custom, SkillID = "skill_1" }],
                    },
                },
            """
            {
                "id": "container_123",
                "skills": [
                    { "type": "custom", "skill_id": "skill_1" },
                    { "type": "anthropic", "skill_id": "pptx" }
                ]
            }
            """
        );

    [Fact]
    public Task GetResponseAsync_WithSkillTool_KeepsRawContainerFields() =>
        AssertContainerSentWithSkillTool(
            template =>
            {
                // Disposed before the request is built, so only the body's own copy can be sent.
                using JsonDocument container = JsonDocument.Parse(
                    """
                    {
                        "id": "container_123",
                        "new_field": { "a": 1 },
                        "skills": [{ "type": "new_type", "skill_id": "skill_1", "new_field": 2 }]
                    }
                    """
                );
                return template with { Container = new(container.RootElement) };
            },
            """
            {
                "id": "container_123",
                "new_field": { "a": 1 },
                "skills": [
                    { "type": "new_type", "skill_id": "skill_1", "new_field": 2 },
                    { "type": "anthropic", "skill_id": "pptx" }
                ]
            }
            """
        );

    private async Task AssertContainerSentWithSkillTool(
        Func<MessageCreateParams, MessageCreateParams> setContainer,
        string expectedContainer
    )
    {
        VerbatimHttpHandler handler = new(
            expectedRequest: $$"""
            {
                "max_tokens": 1024,
                "model": "claude-haiku-4-5",
                "messages": [{
                    "role": "user",
                    "content": [{
                        "type": "text",
                        "text": "Test"
                    }]
                }],
                "container": {{expectedContainer}},
                "tools": [{
                    "name": "code_execution",
                    "type": "code_execution_20250825"
                }]
            }
            """,
            actualResponse: """
            {
                "id": "msg_skill_01",
                "type": "message",
                "role": "assistant",
                "model": "claude-haiku-4-5",
                "content": [{
                    "type": "text",
                    "text": "Response"
                }],
                "stop_reason": "end_turn",
                "usage": {
                    "input_tokens": 15,
                    "output_tokens": 5
                }
            }
            """
        );

        IChatClient chatClient = CreateChatClient(handler, "claude-haiku-4-5");

        ChatOptions options = new()
        {
            RawRepresentationFactory = _ =>
                setContainer(
                    new()
                    {
                        MaxTokens = 1024,
                        Model = "claude-haiku-4-5",
                        Messages = [],
                    }
                ),
            Tools =
            [
                new BetaSkillParams()
                {
                    Type = BetaSkillParamsType.Anthropic,
                    SkillID = "pptx",
                }.AsAITool(),
            ],
        };

        ChatResponse response = await chatClient.GetResponseAsync(
            "Test",
            options,
            TestContext.Current.CancellationToken
        );
        Assert.Equal("Response", response.Text);
    }
}
