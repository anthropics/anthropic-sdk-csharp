using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.Extensions.AI;

namespace Anthropic.Core;

/// <summary>Records on a reply how its request sent the client tool results. A history saved as JSON
/// keeps neither a result's type nor its exception, and the API can refuse a thinking block if a
/// result before it changed.</summary>
internal sealed class ToolResultHistory
{
    internal const string Key = "anthropic:tool_results";

    // Each mark is "content:" (a string, or text and data content) or "error:", then a call ID.
    readonly HashSet<string> _marks = [];
    readonly HashSet<string> _loadedMarks = [];
    readonly List<string> _newMarks = [];

    // Whether the request sends a marked result, and whether a text or call has the new marks.
    bool _hasMarks;
    bool _isKept;
    bool _afterThinkingText;

    // Other providers can use a call ID again in a later turn, and a mark can't tell the two apart.
    readonly HashSet<string> _reusedIds = [];

    internal ToolResultHistory(IEnumerable<ChatMessage> messages)
    {
        HashSet<string> ids = [];
        foreach (ChatMessage message in messages)
        {
            // An earlier SDK version sends loaded results as JSON and writes no record. The
            // thinking in its reply is bound to that form.
            if (
                message.Role == ChatRole.Assistant
                && message.Contents.Any(c =>
                    c is TextReasoningContent { ProtectedData.Length: > 0 }
                )
                && message.Contents.All(c => GetRecord(c, out _) is null)
            )
            {
                _marks.Clear();
                _loadedMarks.Clear();
            }

            foreach (AIContent content in message.Contents)
            {
                if (content is FunctionResultContent result && !ids.Add(result.CallId))
                {
                    _reusedIds.Add(result.CallId);
                }

                if (
                    message.Role == ChatRole.Assistant
                    && GetRecord(content, out bool isLoaded) is { } record
                )
                {
                    // A reply's marks are for the results before it.
                    string[] marks =
                    [
                        .. record
                            .Split(' ')
                            .Where(m => ids.Contains(m.Substring(m.IndexOf(':') + 1))),
                    ];

                    // An application can remove thinking, so the next reply repeats its marks.
                    if (content is not TextReasoningContent)
                    {
                        _marks.UnionWith(marks);
                    }

                    if (isLoaded)
                    {
                        _loadedMarks.UnionWith(marks);
                    }
                }
            }
        }
    }

    internal bool IsError(FunctionResultContent content) =>
        Mark("error", content, content.Exception is not null);

    /// <summary>The result, as a string or content again if a reply recorded it as one.</summary>
    internal object? GetResult(FunctionResultContent content) =>
        Mark("content", content, CanRestore(content.Result)) && content.Result is JsonElement json
            ? Restore(json) ?? json
            : content.Result;

    /// <summary>After a request with marked results, puts the new marks on the reply's first text
    /// or call and on the thinking before it, and an empty record on later thinking and calls. The
    /// results get none, because an application can save them before they are sent.</summary>
    internal void KeepOn(IEnumerable<AIContent> reply)
    {
        foreach (AIContent content in reply)
        {
            // Joined updates keep the properties of the first, so later thinking text needs none.
            bool isThinking =
                content is TextReasoningContent thinking
                && (!_afterThinkingText || thinking.ProtectedData is not null);
            _afterThinkingText = content is TextReasoningContent { Text.Length: > 0 };

            bool isFirstText = content is TextContent && !_isKept;
            if (_hasMarks && (isThinking || isFirstText || content is ToolCallContent))
            {
                string record = _isKept ? "" : string.Join(" ", _newMarks);
                (content.AdditionalProperties ??= [])[Key] = record;
                _isKept |= !isThinking;
            }
        }
    }

    bool Mark(string kind, FunctionResultContent content, bool applies)
    {
        if (_reusedIds.Contains(content.CallId))
        {
            return applies;
        }

        string mark = $"{kind}:{content.CallId}";

        // A result of another type was set after the load, so it is sent as it is.
        bool isMarked =
            applies || (content.Result is JsonElement or null && _loadedMarks.Contains(mark));
        if (isMarked && _marks.Add(mark))
        {
            _newMarks.Add(mark);
        }

        _hasMarks |= isMarked;
        return isMarked;
    }

    static string? GetRecord(AIContent? content, out bool isLoaded)
    {
        object? value = null;
        content?.AdditionalProperties?.TryGetValue(Key, out value);

        // Text comes back as a JsonElement when a history is loaded from JSON.
        isLoaded = value is JsonElement;
        try
        {
            return value?.ToString();
        }
        // Text with half of a surrogate pair can't be read.
        catch (InvalidOperationException)
        {
            return null;
        }
    }

    static bool CanRestore(object? result) =>
        result is string or TextContent or DataContent
        || (
            result is IEnumerable<AIContent> contents
            && contents.All(c => c is TextContent or DataContent)
        );

    static object? Restore(JsonElement json)
    {
        try
        {
            if (json.ValueKind != JsonValueKind.Array)
            {
                return json.ValueKind == JsonValueKind.String ? json.GetString() : ToContent(json);
            }

            List<AIContent> contents =
            [
                .. json.EnumerateArray().Select(ToContent).OfType<AIContent>(),
            ];
            return contents.Count == json.GetArrayLength() ? contents : null;
        }
        // An application can edit a saved result, for example to remove an old image.
        catch (Exception e)
            when (e
                    is JsonException
                        or ArgumentException
                        or FormatException
                        or InvalidOperationException
            )
        {
            return null;
        }
    }

    // Only content that holds its own data. A file ID or a URL in a loaded result is sent as JSON.
    static AIContent? ToContent(JsonElement json)
    {
        if (json.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        // The items of a TextContent[] or a DataContent[] are saved without their type name.
        string? name =
            json.TryGetProperty("$type", out JsonElement typeName) ? typeName.ToString()
            : Has("text") ? "text"
            : Has("uri") ? "data"
            : null;
        Type? type = name switch
        {
            "text" => typeof(TextContent),
            "data" => typeof(DataContent),
            _ => null,
        };

        return type is null
            ? null
            : json.Deserialize(AIJsonUtilities.DefaultOptions.GetTypeInfo(type)) as AIContent;

        bool Has(string property) =>
            json.EnumerateObject()
                .Any(p => p.Name.Equals(property, StringComparison.OrdinalIgnoreCase));
    }
}
