using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using Anthropic.Models.Beta.Messages;
using Anthropic.Models.Messages;
using Microsoft.Extensions.AI;

namespace Anthropic.Core;

/// <summary>Keeps each server tool call and result in a chat history, as the JSON that the API sent.
/// It goes in <see cref="AIContent.AdditionalProperties"/>, because a history serialized to JSON
/// keeps those and drops <see cref="AIContent.RawRepresentation"/>.</summary>
internal static class ServerToolHistory
{
    internal const string Key = "anthropic:server_tool_block";

    // The JSON of each call that a response left waiting, for as long as its response object lives.
#pragma warning disable IDE0028 // The collection expression it asks for does not compile on netstandard2.0.
    static readonly ConditionalWeakTable<object, string> s_waitingCalls = new();
#pragma warning restore IDE0028

    /// <summary>Keeps the server tool blocks of one response.</summary>
    internal sealed class Keeper
    {
        readonly Dictionary<string, (object ResponseObject, string Json)> _unansweredCalls = [];

        /// <param name="sent">The contents whose blocks the request sent.</param>
        internal Keeper(IEnumerable<AIContent> sent)
        {
            // The response continues the turn of the calls that an earlier response left waiting.
            foreach (ToolCallContent call in sent.OfType<ToolCallContent>())
            {
                if (
                    call.RawRepresentation is { } responseObject
                    && s_waitingCalls.TryGetValue(responseObject, out string? json)
                )
                {
                    _unansweredCalls[call.CallId] = (responseObject, json);
                }
            }
        }

        /// <summary>Takes each block of the response when it starts.</summary>
        internal void Start(JsonElement block)
        {
            if (
                GetString(block, "tool_use_id") is { } id
                && _unansweredCalls.TryGetValue(id, out var call)
            )
            {
                s_waitingCalls.Remove(call.ResponseObject);
                _unansweredCalls.Remove(id);
            }

            // The calls before a fallback block belong to an attempt that has ended.
            if (GetString(block, "type") == "fallback")
            {
                Stop(null);
                _unansweredCalls.Clear();
            }
        }

        /// <summary>Returns the content to use in place of this one, with the block stored on it if
        /// the block is a server tool's call or result.</summary>
        internal AIContent Keep(AIContent content, JsonElement block)
        {
            if (GetToolUseID(block, out bool isCall) is not { } id)
            {
                return content;
            }

            // A result with no content type of its own, such as an advisor result, gets its call's ID.
            if (!isCall && content.GetType() == typeof(AIContent))
            {
                content = new ToolResultContent(id)
                {
                    RawRepresentation = content.RawRepresentation,
                };
            }

            // As text, because a source-generated serializer can lack metadata for JsonElement.
            string json = block.GetRawText();
            (content.AdditionalProperties ??= [])[Key] = json;

            if (isCall && content.RawRepresentation is { } responseObject)
            {
                _unansweredCalls[id] = (responseObject, json);
            }

            return content;
        }

        /// <summary>Takes the stop reason. A call waits for its result only if the last stop reason
        /// says that the turn goes on.</summary>
        internal void Stop(string? stopReason)
        {
            foreach ((object responseObject, string json) in _unansweredCalls.Values)
            {
                if (stopReason is "pause_turn" or "tool_use")
                {
                    s_waitingCalls.GetValue(responseObject, _ => json);
                }
                else
                {
                    s_waitingCalls.Remove(responseObject);
                }
            }
        }
    }

    /// <summary>For each content whose kept block can be sent, the block to send. Kept text can be
    /// changed after the response, so a call that waits for its result is sent only from the
    /// response object that the adapter returned.</summary>
    internal static Dictionary<AIContent, JsonElement> GetSendableBlocks(
        IReadOnlyList<ChatMessage> messages,
        ChatOptions? options,
        bool canAddBetas
    )
    {
        // A response holds no client tool results. So an assistant message with one is not an
        // adapter's, and no kept block is sent.
        if (
            messages.Any(m =>
                m.Role == ChatRole.Assistant && m.Contents.Any(c => c is FunctionResultContent)
            )
        )
        {
            return [];
        }

        // Client tool results continue a turn. Any other content starts a new one.
        int openTurn = messages.Count - 1;
        while (openTurn >= 0 && messages[openTurn].Contents.All(c => c is FunctionResultContent))
        {
            openTurn--;
        }

        // Approving a client tool can split the turn over several assistant messages.
        int turnStart = openTurn;
        while (
            turnStart > 0
            && messages[turnStart].Role == ChatRole.Assistant
            && messages[turnStart - 1].Role == ChatRole.Assistant
        )
        {
            turnStart--;
        }

        Dictionary<AIContent, (string ID, JsonElement Block)> blocks = [];
        HashSet<string> calls = [];
        Dictionary<string, (string? Type, (string?, string?) Caller)> awaitedResults = [];
        HashSet<string> sent = [];
        HashSet<string> openTurnIDs = [];
        Dictionary<string, string> callers = [];

        // Leave out a server tool block whose ID a client tool call or result also uses.
        HashSet<string> refused =
        [
            .. messages
                .SelectMany(m => m.Contents)
                .Select(c =>
                    (c as FunctionCallContent)?.CallId ?? (c as FunctionResultContent)?.CallId
                )
                .OfType<string>(),
        ];

        // From a system message that follows a reply until the next user text, no block is sent.
        bool isInTurn = false;
        bool isTurnSplit = false;

        for (int i = 0; i < messages.Count; i++)
        {
            if (messages[i].Role != ChatRole.Assistant)
            {
                if (!messages[i].Contents.All(c => c is FunctionResultContent))
                {
                    awaitedResults.Clear();
                }

                if (messages[i].Role == ChatRole.System)
                {
                    isTurnSplit = isInTurn;
                }
                else if (messages[i].Contents.Any(IsText))
                {
                    isInTurn = isTurnSplit = false;
                }

                continue;
            }

            isInTurn = true;

            foreach (AIContent content in messages[i].Contents.OfType<AIContent>())
            {
                if (
                    GetBlock(content, out bool isWaiting) is not { } block
                    || GetToolUseID(block, out bool isCall) is not { } id
                    || !IsServerToolContent(content, isCall)
                    || (content is ToolResultContent { CallId: var callID } && callID != id)
                )
                {
                    // The call of a result that can't be sent is left out too, because the call
                    // has an answer.
                    if (content is ToolResultContent result)
                    {
                        refused.Add(result.CallId);
                    }

                    continue;
                }

                blocks[content] = (id, block);

                if (i >= turnStart)
                {
                    openTurnIDs.Add(id);
                }

                var caller = GetCaller(block);

                // An ID has one call and at most one result that fits it, later in the same turn.
                bool isInOrder = isCall
                    ? calls.Add(id)
                    : awaitedResults.TryGetValue(id, out var awaited)
                        && awaited == (GetString(block, "type"), caller)
                        && awaitedResults.Remove(id);

                if (
                    !isInOrder
                    || isTurnSplit
                    || (!canAddBetas && GetRequiredBeta(block) is not null)
                    || (
                        isCall
                            ? block.TryGetProperty("cache_control", out _)
                            : HasCacheControl(block)
                    )
                    || HasNameOfClientTool(block, options)
                    || NamesUndeclaredTool(block, options)
                )
                {
                    refused.Add(id);
                }

                if (!isCall)
                {
                    sent.Add(id);
                    continue;
                }

                awaitedResults[id] = (GetResultType(block), caller);

                if (caller.ToolID is { } callerID)
                {
                    callers[id] = callerID;
                }

                // A code execution call that waits for a client tool can resume only in its
                // container, and a chat history doesn't keep the container ID. So it is sent
                // without a result only when no client tool results follow.
                if (
                    isWaiting
                    && i >= turnStart
                    && (
                        openTurn == messages.Count - 1
                        || GetString(block, "name") != "code_execution"
                    )
                )
                {
                    sent.Add(id);
                }
            }
        }

        sent.ExceptWith(refused);

        // A paused turn without its waiting call can end in a result, which some models refuse. So
        // when the history ends in a turn, that turn's blocks are sent only if all of them can be.
        if (openTurn == messages.Count - 1 && !sent.IsSupersetOf(openTurnIDs))
        {
            sent.ExceptWith(openTurnIDs);
        }

        // The API refuses a call made from code execution when the code execution call is left out.
        sent.ExceptWith([.. callers.Where(c => !sent.Contains(c.Value)).Select(c => c.Key)]);

        return blocks
            .Where(b => sent.Contains(b.Value.ID))
            .ToDictionary(b => b.Key, b => WithCacheControlOf(b.Key, b.Value.Block));
    }

    /// <summary>The beta without which the API refuses the block, if there is one.</summary>
    internal static string? GetRequiredBeta(JsonElement block) =>
        GetString(block, "type") switch
        {
            "mcp_tool_result" when HasImage(block) => "mcp-client-2026-11-21",
            "mcp_tool_use" or "mcp_tool_result" => "mcp-client-2025-11-20",
            "advisor_tool_result" => "advisor-tool-2026-03-01",
            "server_tool_use" when GetString(block, "name") == "advisor" =>
                "advisor-tool-2026-03-01",
            _ => null,
        };

    static bool HasImage(JsonElement result) =>
        result.TryGetProperty("content", out JsonElement content)
        && content.ValueKind == JsonValueKind.Array
        && content.EnumerateArray().Any(item => GetString(item, "type") == "image");

    static bool IsText(AIContent content) =>
        content is TextContent text && !string.IsNullOrWhiteSpace(text.Text);

    // The content types that the adapters make for these blocks. Kept text on other types is ignored.
    static bool IsServerToolContent(AIContent content, bool isCall) =>
        isCall
            ? content is ToolCallContent and not FunctionCallContent
            : content is ToolResultContent;

    static string GetResultType(JsonElement call) =>
        GetString(call, "type") == "mcp_tool_use" ? "mcp_tool_result"
        : GetString(call, "name") is { } name
        && name.StartsWith("tool_search_tool_", StringComparison.Ordinal)
            ? "tool_search_tool_result"
        : $"{GetString(call, "name")}_tool_result";

    static (string? Type, string? ToolID) GetCaller(JsonElement block) =>
        block.TryGetProperty("caller", out JsonElement caller)
        && GetString(caller, "type") is not "direct" and var type
            ? (type, GetString(caller, "tool_id"))
            : ("direct", null);

    // A response has no cache control, so a kept block with one is not an adapter's. A call's input
    // is not searched, because a tool's argument can have any name.
    static bool HasCacheControl(JsonElement json) =>
        json.ValueKind switch
        {
            JsonValueKind.Object => json.EnumerateObject()
                .Any(p => p.NameEquals("cache_control") || HasCacheControl(p.Value)),
            JsonValueKind.Array => json.EnumerateArray().Any(HasCacheControl),
            _ => false,
        };

    // The API refuses a server tool call that has the name of a client tool in the request.
    static bool HasNameOfClientTool(JsonElement block, ChatOptions? options) =>
        GetString(block, "type") == "server_tool_use"
        && GetString(block, "name") is { } name
        && options?.Tools?.Any(t =>
            t.Name == name
            && (
                t is AIFunctionDeclaration
                || t.GetService<ToolUnion>()?.Value is Models.Messages.Tool
                || t.GetService<BetaToolUnion>()?.Value is BetaTool
            )
        ) == true;

    // The API refuses a tool search result that names a tool the request doesn't declare. A
    // RawRepresentationFactory or an MCP server can declare tools whose names aren't known here.
    static bool NamesUndeclaredTool(JsonElement block, ChatOptions? options) =>
        options?.RawRepresentationFactory is null
        && GetString(block, "type") == "tool_search_tool_result"
        && block.TryGetProperty("content", out JsonElement content)
        && content.ValueKind == JsonValueKind.Object
        && content.TryGetProperty("tool_references", out JsonElement references)
        && references.ValueKind == JsonValueKind.Array
        && references
            .EnumerateArray()
            .Select(r => GetString(r, "tool_name"))
            .Any(name =>
                options?.Tools?.Any(t =>
                    t is HostedMcpServerTool || t.Name == name || IsToolset(t, name)
                ) != true
            );

    // A toolset has no name, so a tool search result names it by the start of its type: "browser"
    // for browser_toolset_20260801.
    static bool IsToolset(AITool tool, string? name) =>
        (tool.GetService<ToolUnion>()?.Json ?? tool.GetService<BetaToolUnion>()?.Json) is { } json
        && GetString(json, "type")?.StartsWith($"{name}_toolset_", StringComparison.Ordinal)
            == true;

    static JsonElement WithCacheControlOf(AIContent content, JsonElement block)
    {
        if (content.GetCacheControl() is not { } cacheControl)
        {
            return block;
        }

        JsonObject withCacheControl = JsonObject.Create(block)!;
        withCacheControl["cache_control"] = JsonSerializer.SerializeToNode(
            cacheControl,
            ModelBase.SerializerOptions
        );
        return JsonSerializer.SerializeToElement(withCacheControl, ModelBase.SerializerOptions);
    }

    static JsonElement? GetBlock(AIContent content, out bool isWaiting)
    {
        object? value = null;
        content.AdditionalProperties?.TryGetValue(Key, out value);

        string? json = null;
        isWaiting =
            value is not null
            && content.RawRepresentation is { } responseObject
            && s_waitingCalls.TryGetValue(responseObject, out json);

        return ParseKeptText(json ?? value);
    }

    /// <summary>The JSON in a value that was kept as text, or null if there is no valid JSON.</summary>
    internal static JsonElement? ParseKeptText(object? value)
    {
        try
        {
            // Text comes back as a JsonElement when a history is loaded from JSON.
            string? json = value is JsonElement { ValueKind: JsonValueKind.String } element
                ? element.GetString()
                : value as string;
            return json is null
                ? null
                : JsonElement.Parse(json, new() { AllowDuplicateProperties = false });
        }
        // Text with half of a surrogate pair throws InvalidOperationException or ArgumentException.
        catch (Exception e)
            when (e is JsonException or InvalidOperationException or ArgumentException)
        {
            return null;
        }
    }

    static string? GetToolUseID(JsonElement block, out bool isCall)
    {
        string? type = GetString(block, "type");
        isCall = type is "server_tool_use" or "mcp_tool_use";
        return isCall ? GetString(block, "id")
            : type?.EndsWith("_tool_result", StringComparison.Ordinal) == true
                ? GetString(block, "tool_use_id")
            : null;
    }

    static string? GetString(JsonElement block, string name) =>
        block.ValueKind == JsonValueKind.Object
        && block.TryGetProperty(name, out JsonElement value)
        && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
}
