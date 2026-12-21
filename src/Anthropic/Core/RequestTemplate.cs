using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Anthropic.Core;

/// <summary>Copies a request eagerly, since it is disposed when its response arrives.</summary>
internal class RequestTemplate(Uri uri, HttpRequestMessage original)
{
    static readonly JsonSerializerOptions s_bodyOptions = new()
    {
        Encoder = ModelBase.SerializerOptions.Encoder,
        MaxDepth = 1000,
    };

    readonly Version _version = original.Version;
#if NET
    readonly HttpVersionPolicy _versionPolicy = original.VersionPolicy;
    readonly IReadOnlyList<KeyValuePair<string, object?>> _options = [.. original.Options];
#else
    readonly IReadOnlyList<KeyValuePair<string, object>> _properties = [.. original.Properties];
#endif

    public required IReadOnlyList<KeyValuePair<string, string[]>> Headers { get; init; }

    public required IReadOnlyList<KeyValuePair<string, string[]>> ContentHeaders { get; init; }

    public static List<KeyValuePair<string, string[]>> Copy(HttpHeaders headers) =>
        [
            .. headers
                .Where(header =>
                    !string.Equals(header.Key, "Content-Length", StringComparison.OrdinalIgnoreCase)
                )
                .Select(header => new KeyValuePair<string, string[]>(
                    header.Key,
                    [.. header.Value]
                )),
        ];

    public static byte[] Serialize(JsonObject body) =>
        JsonSerializer.SerializeToUtf8Bytes(body, s_bodyOptions);

    public HttpRequestMessage Build(JsonObject body) => Build(Serialize(body));

    public HttpRequestMessage Build(byte[] bodyBytes)
    {
        HttpRequestMessage request = new(HttpMethod.Post, uri) { Version = _version };
#if NET
        request.VersionPolicy = _versionPolicy;
        foreach (var option in _options)
        {
            ((IDictionary<string, object?>)request.Options)[option.Key] = option.Value;
        }
#else
        foreach (var property in _properties)
        {
            request.Properties[property.Key] = property.Value;
        }
#endif
        foreach (var header in Headers)
        {
            request.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }
        ByteArrayContent content = new(bodyBytes);
        foreach (var header in ContentHeaders)
        {
            content.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }
        request.Content = content;
        return request;
    }
}
