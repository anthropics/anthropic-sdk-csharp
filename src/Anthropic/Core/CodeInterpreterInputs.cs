using System;
using System.Collections.Generic;
using System.Linq;
using Anthropic.Core.Telemetry;
using Anthropic.Models.Messages;
using Microsoft.Extensions.AI;
using Beta = Anthropic.Models.Beta.Messages;

namespace Anthropic.Core;

/// <summary>Adds the code interpreter's files to the last user turn, the only one that the API
/// uploads from. The reply records them, because prompt caching and thinking signatures need that
/// turn to be sent the same way later.</summary>
internal sealed class CodeInterpreterInputs
{
    internal const string Key = "anthropic:container_uploads";

    string? _record;

    internal sealed class Upload(HostedFileContent file) : AIContent
    {
        internal HostedFileContent File { get; } = file;
    }

    internal (IEnumerable<ChatMessage>, ChatOptions?) AddTo(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options,
        IChatClient client
    )
    {
        List<HostedCodeInterpreterTool> tools =
        [
            .. (options?.Tools ?? []).OfType<HostedCodeInterpreterTool>(),
        ];

        // HostedCodeInterpreterTool.Inputs documents that unsupported inputs are ignored.
        List<HostedFileContent> files =
        [
            .. tools.SelectMany(tool => tool.Inputs ?? []).OfType<HostedFileContent>(),
        ];
        List<ChatMessage> history = [.. messages];
        var turns = FindTurns(history);
        int last = turns.Count - 1;

        if (tools.Count == 0)
        {
            // The API refuses uploads in the last turn of a request that can't run code.
            turns.RemoveAt(last);
        }
        else if (turns[last].FileIds is { } sent)
        {
            // An application can remove the turn's earlier replies, such as function calls.
            _record = string.Join(" ", sent);
        }
        else if (tools.Any(tool => tool.Inputs is not null))
        {
            string[] fileIds = [.. files.Select(file => file.FileId)];
            if (options?.RawRepresentationFactory is { } factory)
            {
                // The copy keeps the caller's factory from running a second time.
                object? raw = factory(client);
                options = options.Clone();
                options.RawRepresentationFactory = _ => raw;

                // A second upload to the same container would overwrite edits to the file.
                if (ReusesContainer(raw))
                {
                    fileIds = [.. fileIds.Except(turns.SelectMany(turn => turn.FileIds ?? []))];
                }
            }

            turns[last] = (turns[last].End, fileIds);
            _record = string.Join(" ", fileIds);
        }

        foreach (var (end, fileIds) in Enumerable.Reverse(turns))
        {
            if (fileIds is { Length: > 0 })
            {
                history.Insert(end, new(ChatRole.User, [.. fileIds.Select(CreateUpload)]));
            }
        }

        return (history, options);

        // Only a file's newest upload gets its cache control, as the API limits breakpoints.
        Upload CreateUpload(string id)
        {
            HostedFileContent file = files.Find(f => f.FileId == id) ?? new(id);
            files.Remove(file);
            return new(file);
        }
    }

    internal void KeepOn(IEnumerable<AIContent> reply)
    {
        if (_record is null)
        {
            return;
        }

        foreach (AIContent content in reply)
        {
            (content.AdditionalProperties ??= [])[Key] = _record;
        }
    }

    static List<(int End, string[]? FileIds)> FindTurns(List<ChatMessage> history)
    {
        List<(int End, string[]? FileIds)> turns =
        [
            (history.TakeWhile(message => message.Role == ChatRole.System).Count(), null),
        ];
        bool isAnswered = false;

        for (int i = 0; i < history.Count; i++)
        {
            ChatMessage message = history[i];
            int last = turns.Count - 1;
            if (message.Role == ChatRole.System)
            {
                continue;
            }

            if (message.Role == ChatRole.Assistant)
            {
                turns[last] = (turns[last].End, turns[last].FileIds ?? GetRecord(message));
                isAnswered = true;
            }
            else if (!isAnswered)
            {
                turns[last] = (i + 1, null);
            }
            else if (message.Contents.Any(StartsTurn))
            {
                turns.Add((i + 1, null));
                isAnswered = false;
            }
        }

        return turns;
    }

    // Tool results alone continue the previous turn, whose files still apply.
    static bool StartsTurn(AIContent content) =>
        content switch
        {
            { RawRepresentation: ContentBlockParam raw } => raw.Value is not ToolResultBlockParam,
            { RawRepresentation: Beta.BetaContentBlockParam raw } => raw.Value
                is not Beta.BetaToolResultBlockParam,
            TextContent text => !string.IsNullOrWhiteSpace(text.Text),
            _ => content is DataContent or UriContent or HostedFileContent,
        };

    // The record is a JsonElement in a history that was loaded from JSON.
    static string[]? GetRecord(ChatMessage reply) =>
        reply
            .Contents.Select(content =>
                content?.AdditionalProperties?.TryGetValue(Key, out object? value) is true
                    ? value?.ToString()
                    : null
            )
            .FirstOrDefault(record => record is not null)
            ?.Split([' '], StringSplitOptions.RemoveEmptyEntries);

    // Container.Value is null for raw JSON or an unknown skill type, so this reads the body.
    static bool ReusesContainer(object? raw)
    {
        var body =
            (raw as MessageCreateParams)?.RawBodyData
            ?? (raw as Beta.MessageCreateParams)?.RawBodyData;
        return body is not null
            && body.TryGetValue("container", out var container)
            && (container.StringValue() ?? container.Text("id")) is not null;
    }
}
