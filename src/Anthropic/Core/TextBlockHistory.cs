using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Anthropic.Models.Beta.Messages;
using Anthropic.Models.Messages;
using Microsoft.Extensions.AI;

namespace Anthropic.Core;

/// <summary>Keeps a reply's web search citations, so that a follow-up request can send them back
/// with their text. The API can refuse a thinking block if anything before it changed.</summary>
internal static class TextBlockHistory
{
    internal const string Key = "anthropic:citations";

    /// <summary>Stores a text block's web search citations on its content. Other kinds point by
    /// index at a document or search result, which a follow-up request may not hold.</summary>
    internal static TextContent KeepCitations(
        this TextContent content,
        IEnumerable<JsonElement> citations
    )
    {
        string[] kept = [.. citations.Where(IsWebSearchCitation).Select(c => c.GetRawText())];
        if (kept.Length > 0)
        {
            // As text, because a source-generated serializer can lack metadata for JsonElement.
            (content.AdditionalProperties ??= [])[Key] = $"[{string.Join(",", kept)}]";
        }

        return content;
    }

    internal static List<JsonElement> GetCitations(this AIContent content) =>
        content.AdditionalProperties?.TryGetValue(Key, out object? value) == true
        && ServerToolHistory.ParseKeptText(value) is { ValueKind: JsonValueKind.Array } citations
            ? [.. citations.EnumerateArray().Where(IsWebSearchCitation)]
            : [];

    /// <summary>Joins the text and citations that a streamed reply's cited text block arrived in.</summary>
    internal static IEnumerable<AIContent> JoinCitedText(IEnumerable<AIContent> contents)
    {
        List<TextContent> block = [];

        foreach (AIContent content in contents)
        {
            if (content is TextContent text)
            {
                block.Add(text);
                continue;
            }

            foreach (TextContent joined in Join(block))
            {
                yield return joined;
            }

            block = [];
            yield return content;
        }

        foreach (TextContent joined in Join(block))
        {
            yield return joined;
        }
    }

    static List<TextContent> Join(List<TextContent> block)
    {
        // Streaming gives a cited block as its text plus one empty text for each citation. Join
        // only such a run, and not when the caller set a request block on one of its texts.
        if (
            !block.Any(t => t.Text.Length == 0 && t.GetCitations().Count > 0)
            || block.Any(t => t.RawRepresentation is ContentBlockParam or BetaContentBlockParam)
        )
        {
            return block;
        }

        AdditionalPropertiesDictionary properties = [];
        foreach (KeyValuePair<string, object?> property in block.SelectMany(Properties))
        {
            properties[property.Key] = property.Value;
        }

        return
        [
            new TextContent(string.Concat(block.Select(t => t.Text)))
            {
                AdditionalProperties = properties,
            }.KeepCitations(block.SelectMany(t => t.GetCitations())),
        ];

        static IEnumerable<KeyValuePair<string, object?>> Properties(TextContent text) =>
            text.AdditionalProperties ?? [];
    }

    static bool IsWebSearchCitation(JsonElement citation) =>
        citation.ValueKind == JsonValueKind.Object
        && citation.TryGetProperty("type", out JsonElement type)
        && type.ValueKind == JsonValueKind.String
        && type.ValueEquals("web_search_result_location");
}
