using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Anthropic.Core;
using Microsoft.Extensions.AI;
using Beta = Anthropic.Models.Beta.Messages;
using Stable = Anthropic.Models.Messages;

#pragma warning disable MEAI001 // [Experimental] APIs in Microsoft.Extensions.AI

namespace Anthropic.Tests.Core;

public sealed class ServerToolHistoryTest
{
    [Fact]
    public void GetRequiredBeta_NamesABetaOnlyForBetaOnlyCallsAndResults()
    {
        // A block type or a server tool that the generator adds to the beta models, or moves out of
        // beta, fails this test until GetRequiredBeta or this list is changed.
        string[] neitherCallNorResult = ["compaction", "fallback", "mcp_tool_listing"];

        List<string> stable = Blocks(typeof(Stable::ContentBlock), typeof(Stable::Name), []);
        List<string> beta = Blocks(
            typeof(Beta::BetaContentBlock),
            typeof(Beta::Name),
            neitherCallNorResult
        );

        Assert.Equal(
            beta.Except(stable),
            beta.Where(json => ServerToolHistory.GetRequiredBeta(JsonElement.Parse(json)) != null)
        );
    }

    [Fact]
    public void GetSendableBlocks_FoundToolIsNotDeclared_LeavesTheSearchOut() =>
        Assert.Empty(SendToolSearch(new()));

    [Fact]
    public void GetSendableBlocks_FoundToolCanComeFromTheFactory_SendsTheSearch() =>
        Assert.Equal(2, SendToolSearch(new() { RawRepresentationFactory = _ => null }).Count);

    [Fact]
    public void GetSendableBlocks_FoundToolCanComeFromAnMcpServer_SendsTheSearch()
    {
        HostedMcpServerTool server = new("server", new Uri("https://mcp.example.com"));

        Assert.Equal(2, SendToolSearch(new() { Tools = [server] }).Count);
    }

    static Dictionary<AIContent, JsonElement> SendToolSearch(ChatOptions options)
    {
        ToolCallContent call = new("srvtoolu_01")
        {
            AdditionalProperties = new()
            {
                [ServerToolHistory.Key] = """
                    { "type": "server_tool_use", "id": "srvtoolu_01", "name": "tool_search_tool_regex", "input": {} }
                    """,
            },
        };
        ToolResultContent result = new("srvtoolu_01")
        {
            AdditionalProperties = new()
            {
                [ServerToolHistory.Key] = """
                    {
                        "type": "tool_search_tool_result",
                        "tool_use_id": "srvtoolu_01",
                        "content": {
                            "type": "tool_search_tool_search_result",
                            "tool_references": [{ "type": "tool_reference", "tool_name": "get_weather" }]
                        }
                    }
                    """,
            },
        };

        return ServerToolHistory.GetSendableBlocks(
            [
                new(ChatRole.User, "What is the weather?"),
                new(ChatRole.Assistant, [call, result]),
                new(ChatRole.User, "Thanks"),
            ],
            options,
            canAddBetas: true
        );
    }

    // One block for each type of the union, and one call for each server tool name.
    static List<string> Blocks(Type union, Type toolNames, string[] leftOut) =>
        [
            .. union
                .GetMethods()
                .Where(m => m.Name.StartsWith("TryPick", StringComparison.Ordinal))
                .Select(m =>
                    Activator.CreateInstance(m.GetParameters()[0].ParameterType.GetElementType()!)
                )
                .Select(block => ((JsonModel)block!).RawData["type"].GetString()!)
                .Except(leftOut)
                .Select(type => $$"""{ "type": "{{type}}" }"""),
            .. Enum.GetValues(toolNames)
                .Cast<object>()
                .Select(name => JsonSerializer.Serialize(name, toolNames))
                .Select(name => $$"""{ "type": "server_tool_use", "name": {{name}} }"""),
        ];
}
