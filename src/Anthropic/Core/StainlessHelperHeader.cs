using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;

namespace Anthropic.Core;

/// <summary>
/// Single source of truth for the <c>x-stainless-helper</c> telemetry header — the key, the
/// closed set of tag values shared verbatim across SDKs, and the comma-append merge.
/// </summary>
internal static class StainlessHelperHeader
{
    /// <summary>
    /// Telemetry header naming the SDK helper(s) a request came from. Always this lowercase form;
    /// header lookups are case-insensitive but a single canonical casing keeps every call site
    /// greppable.
    /// </summary>
    internal const string Name = "x-stainless-helper";

    // Closed value vocabulary. Existing values keep their original spellings — telemetry consumers
    // match on them, so renames lose history. New tags are hyphenated lowercase.
    internal const string AutoResumeMiddleware = "auto-resume-middleware";
    internal const string BetaToolRunner = "BetaToolRunner";
    internal const string FallbackRefusalMiddleware = "fallback-refusal-middleware";
    internal const string MessageThread = "message-thread";

    /// <summary>
    /// Returns the <see cref="Name"/> header value to set after appending <paramref name="value"/>
    /// to whatever is already present in <paramref name="headers"/> — existing tags keep their
    /// position, the new tag goes at the end, duplicates are dropped, joined as one
    /// comma-separated string. The new tag is merged into the existing value rather than replacing
    /// it, because a second header line or a clobbered value loses data.
    /// </summary>
    internal static string MergedValue(
        IEnumerable<KeyValuePair<string, string[]>> headers,
        string value
    ) =>
        string.Join(
            ", ",
            headers
                .Where(header =>
                    string.Equals(header.Key, Name, StringComparison.OrdinalIgnoreCase)
                )
                .SelectMany(header => header.Value)
                .SelectMany(existing => existing.Split(','))
                .Select(existing => existing.Trim())
                .Where(token => token.Length > 0)
                .Append(value)
                .Distinct()
        );

    internal static bool Has(HttpRequestMessage request, string value) =>
        request.Headers.TryGetValues(Name, out var tags)
        && tags.SelectMany(existing => existing.Split(','))
            .Any(existing => existing.Trim() == value);

    internal static void Append(HttpRequestMessage request, string value)
    {
        var merged = MergedValue(RequestTemplate.Copy(request.Headers), value);
        request.Headers.Remove(Name);
        request.Headers.TryAddWithoutValidation(Name, merged);
    }

    /// <summary>
    /// Returns the raw header data of request params with <paramref name="value"/> appended to
    /// their <see cref="Name"/> header, as by <see cref="MergedValue"/>. The result holds the
    /// header once, under <see cref="Name"/>.
    /// </summary>
    internal static IReadOnlyDictionary<string, JsonElement> Tagged(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        string value
    )
    {
        var headers = rawHeaderData.ToLookup(header =>
            string.Equals(header.Key, Name, StringComparison.OrdinalIgnoreCase)
        );
        var tagged = headers[false].ToDictionary(header => header.Key, header => header.Value);
        tagged[Name] = JsonSerializer.SerializeToElement(
            MergedValue(
                headers[true]
                    .Select(header => new KeyValuePair<string, string[]>(
                        header.Key,
                        header.Value.ValueKind == JsonValueKind.Array
                            ? [.. header.Value.EnumerateArray().Select(item => item.ToString())]
                            : [header.Value.ToString()]
                    )),
                value
            )
        );
        return tagged;
    }
}
