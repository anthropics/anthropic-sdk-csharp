using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Anthropic.Core;
using Microsoft.Extensions.AI;

namespace Anthropic.Tests.Core;

public sealed class ToolResultHistoryTest
{
    [Fact]
    public void KeepOn_PutsNewMarksUpToTheFirstTextOrCall()
    {
        const string marks = "content:toolu_01 error:toolu_01";
        FunctionResultContent result = new("toolu_01", "Failed") { Exception = new Exception() };
        ToolResultHistory history = new([]);
        history.GetResult(result);
        history.IsError(result);
        AIContent[] reply =
        [
            new TextReasoningContent("") { ProtectedData = "" },
            new TextReasoningContent("H"),
            new TextReasoningContent("m."),
            new TextReasoningContent(null) { ProtectedData = "sig" },
            new AIContent(),
            new FunctionCallContent("toolu_02", "lookup"),
            new TextContent("Done."),
            new FunctionCallContent("toolu_03", "lookup"),
            Thinking(),
            new TextContent("Done."),
        ];

        history.KeepOn(reply.Take(2));
        history.KeepOn(reply.Skip(2).Take(5));
        history.KeepOn(reply.Skip(7));

        Assert.Equal(
            [marks, marks, null, marks, null, marks, null, "", "", null],
            reply.Select(Record)
        );
        Assert.Null(result.AdditionalProperties);
    }

    [Fact]
    public void KeepOn_LeavesOutJsonResultsAndMarksOfEarlierReplies()
    {
        FunctionResultContent marked = new("toolu_01", "Alice");
        ToolResultHistory history = new([Tool(marked), Reply("content:toolu_01", isLoaded: false)]);
        history.GetResult(marked);
        history.GetResult(new("toolu_02", JsonElement.Parse("\"Bob\"")));
        history.IsError(new("toolu_02", null));
        AIContent[] reply = [new TextContent("Done"), new TextContent(".")];

        history.KeepOn(reply);

        Assert.Equal(["", null], reply.Select(Record));
    }

    [Fact]
    public void KeepOn_WritesNothingIfNoResultIsMarked()
    {
        ToolResultHistory history = new([]);
        history.GetResult(new("toolu_01", JsonElement.Parse("\"Bob\"")));
        history.GetResult(new("toolu_02", new TextReasoningContent("Hm.")));
        history.GetResult(new("toolu_03", new[] { new TextReasoningContent("Hm.") }));
        history.GetResult(
            new("toolu_04", new AIContent[] { new TextContent("A"), new ErrorContent("B") })
        );
        AIContent[] reply =
        [
            Thinking(),
            new TextContent("Done."),
            new FunctionCallContent("toolu_05", "lookup"),
        ];

        history.KeepOn(reply);

        Assert.All(reply, c => Assert.Null(c.AdditionalProperties));
    }

    [Fact]
    public void MarksOnThinkingCountAndAreWrittenAgain()
    {
        FunctionResultContent result = new("toolu_01", JsonElement.Parse("\"Alice\""));
        TextReasoningContent thinking = Thinking();
        thinking.AdditionalProperties = Reply("content:toolu_01").Contents[0].AdditionalProperties;
        ToolResultHistory history = new([Tool(result), new(ChatRole.Assistant, [thinking])]);
        TextContent text = new("Done.");

        Assert.Equal("Alice", history.GetResult(result));
        history.KeepOn([text]);

        Assert.Equal("content:toolu_01", Record(text));
    }

    [Fact]
    public void ThinkingWithoutARecordEndsTheMarksBeforeIt()
    {
        FunctionResultContent loaded = new("toolu_01", JsonElement.Parse("\"Alice\""));
        FunctionResultContent inMemory = new("toolu_02", "Bob");
        FunctionResultContent later = new("toolu_03", JsonElement.Parse("\"Carol\""));
        ToolResultHistory history = new(
            [
                Tool(loaded),
                Tool(inMemory),
                Reply("content:toolu_01 error:toolu_01 content:toolu_02"),
                new(ChatRole.Assistant, [Thinking(), new TextContent("Done.")]),
                Tool(later),
                Reply("content:toolu_03"),
            ]
        );
        TextContent text = new("Done.");

        Assert.IsType<JsonElement>(history.GetResult(loaded));
        Assert.False(history.IsError(loaded));
        Assert.Equal("Bob", history.GetResult(inMemory));
        Assert.Equal("Carol", history.GetResult(later));
        history.KeepOn([text]);

        Assert.Equal("content:toolu_02", Record(text));
    }

    [Fact]
    public void OtherMessagesWithoutARecordKeepTheMarks()
    {
        FunctionResultContent result = new("toolu_01", JsonElement.Parse("\"Alice\""));
        ToolResultHistory history = new(
            [
                Tool(result),
                Reply("content:toolu_01"),
                new(ChatRole.Assistant, "Written by the application."),
                new(ChatRole.Assistant, [new TextReasoningContent("Not signed.")]),
                new(ChatRole.Assistant, [new TextReasoningContent("") { ProtectedData = "" }]),
                new(ChatRole.Assistant, [Thinking(), .. Reply("").Contents]),
                new(ChatRole.System, [Thinking()]),
            ]
        );

        Assert.Equal("Alice", history.GetResult(result));
    }

    [Fact]
    public void ARecordWithHalfOfASurrogatePairCountsAsNoRecord()
    {
        FunctionResultContent result = new("toolu_01", JsonElement.Parse("\"Alice\""));
        ChatMessage broken = Reply(@"content:toolu_01 \ud83d");
        ChatMessage thinking = new(ChatRole.Assistant, [Thinking(), .. broken.Contents]);

        Assert.IsType<JsonElement>(new ToolResultHistory([Tool(result), broken]).GetResult(result));
        Assert.IsType<JsonElement>(
            new ToolResultHistory([Tool(result), Reply("content:toolu_01"), thinking]).GetResult(
                result
            )
        );
    }

    [Theory]
    [InlineData("""[{ "text": "Alice" }, { "uri": "data:image/png;base64,AAEC" }]""")]
    [InlineData("""[{ "Text": "Alice" }, { "Uri": "data:image/png;base64,AAEC" }]""")]
    [InlineData(
        """[{ "text": "Alice", "$type": "text" }, { "uri": "data:image/png;base64,AAEC", "$type": "data" }]"""
    )]
    public void GetResult_RestoresContentWhereverItsTypeNameIs(string json)
    {
        object? result = GetMarkedResult(json);

        List<AIContent> contents = [.. Assert.IsType<IEnumerable<AIContent>>(result, false)];
        Assert.Equal("Alice", Assert.IsType<TextContent>(contents[0]).Text);
        Assert.Equal([0, 1, 2], Assert.IsType<DataContent>(contents[1]).Data.ToArray());
        Assert.Equal(2, contents.Count);
    }

    [Theory]
    [InlineData("""{ "$type": "hostedFile", "fileId": "file_01" }""")]
    [InlineData(
        """{ "$type": "uri", "uri": "https://acme.example/a.png", "mediaType": "image/png" }"""
    )]
    [InlineData("""{ "uri": "https://acme.example/a.png", "mediaType": "image/png" }""")]
    [InlineData("""{ "$type": "data", "uri": "data:image/png;base64,removed!" }""")]
    [InlineData("""{ "$type": "text", "text": 1 }""")]
    [InlineData("""{ "$type": 1, "text": "Alice" }""")]
    [InlineData("""{ "type": "tool_reference", "tool_name": "lookup" }""")]
    [InlineData(
        """[{ "$type": "text", "text": "Alice" }, { "$type": "hostedFile", "fileId": "file_01" }]"""
    )]
    [InlineData("""{ "$type": "\ud83d", "text": "Alice" }""")]
    [InlineData("""{ "\ud83d": 1, "text": "Alice" }""")]
    [InlineData(""" "\ud83d" """)]
    [InlineData("""["Alice"]""")]
    [InlineData("1")]
    public void GetResult_KeepsOtherResultsAsJson(string json) =>
        Assert.Equal(json.Trim(), Assert.IsType<JsonElement>(GetMarkedResult(json)).GetRawText());

    [Fact]
    public void MarksCountOnlyOnALaterLoadedReplyAndForTheirOwnCall()
    {
        const string marks = "content:toolu_01 error:toolu_01";
        FunctionResultContent result = new("toolu_01", JsonElement.Parse("\"Alice\""));
        ToolResultHistory history = new(
            [
                Reply(marks),
                Tool(result),
                Tool(new("toolu_02", null)),
                new(ChatRole.User, Reply(marks).Contents),
                Reply(marks, isLoaded: false),
                Reply("content:toolu_02 error:toolu_02"),
            ]
        );

        Assert.IsType<JsonElement>(history.GetResult(result));
        Assert.False(history.IsError(result));
    }

    [Fact]
    public void MarksDoNotCountForACallIdThatTwoResultsUse()
    {
        FunctionResultContent first = new("call_0", JsonElement.Parse("\"Alice\""));
        FunctionResultContent second = new("call_0", "Failed") { Exception = new Exception() };
        ToolResultHistory history = new(
            [Tool(first), Tool(second), Reply("content:call_0 error:call_0")]
        );

        Assert.IsType<JsonElement>(history.GetResult(first));
        Assert.False(history.IsError(first));
        Assert.True(history.IsError(second));
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("Alice", false)]
    public void IsError_UsesTheMarkUnlessTheResultWasSetAfterTheLoad(string? value, bool isError)
    {
        FunctionResultContent result = new("toolu_01", value);
        ToolResultHistory history = new([Tool(result), Reply("error:toolu_01")]);

        Assert.Equal(isError, history.IsError(result));
    }

    static object? GetMarkedResult(string json)
    {
        FunctionResultContent result = new("toolu_01", JsonElement.Parse(json));
        return new ToolResultHistory([Tool(result), Reply("content:toolu_01")]).GetResult(result);
    }

    static object? Record(AIContent content) =>
        content.AdditionalProperties?[ToolResultHistory.Key];

    static TextReasoningContent Thinking() => new("Hm.") { ProtectedData = "sig" };

    static ChatMessage Tool(FunctionResultContent result) => new(ChatRole.Tool, [result]);

    static ChatMessage Reply(string marks, bool isLoaded = true) =>
        new(
            ChatRole.Assistant,
            [
                new TextContent("Done.")
                {
                    AdditionalProperties = new()
                    {
                        [ToolResultHistory.Key] = isLoaded
                            ? JsonElement.Parse($"\"{marks}\"")
                            : marks,
                    },
                },
            ]
        );
}
