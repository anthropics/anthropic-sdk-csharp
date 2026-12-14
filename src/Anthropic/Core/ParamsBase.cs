using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Anthropic.Exceptions;

namespace Anthropic.Core;

public abstract record class ParamsBase
{
    static readonly IReadOnlyDictionary<string, string> defaultHeaders;

    static ParamsBase()
    {
        var runtime = GetRuntime();
        var headers = new Dictionary<string, string>
        {
            ["User-Agent"] = GetUserAgent(),
            ["X-Stainless-Arch"] = GetOSArch(),
            ["X-Stainless-Lang"] = "csharp",
            ["X-Stainless-OS"] = GetOS(),
            ["X-Stainless-Package-Version"] = GetPackageVersion(),
            ["X-Stainless-Runtime"] = runtime.Name,
            ["X-Stainless-Runtime-Version"] = runtime.Version,
            ["anthropic-version"] = "2026-10-21",
        };

        var customHeadersEnv = Environment.GetEnvironmentVariable("ANTHROPIC_CUSTOM_HEADERS");
        if (customHeadersEnv != null)
        {
            foreach (var line in customHeadersEnv.Split('\n'))
            {
                var colon = line.IndexOf(':');
                if (colon >= 0)
                {
                    headers[line.Substring(0, colon).Trim()] = line.Substring(colon + 1).Trim();
                }
            }
        }

        defaultHeaders = headers;
    }

    private protected JsonDictionary _rawQueryData = new();

    private protected JsonDictionary _rawHeaderData = new();

    protected ParamsBase(ParamsBase paramsBase)
    {
        this._rawHeaderData = new(paramsBase._rawHeaderData);
        this._rawQueryData = new(paramsBase._rawQueryData);
    }

    public IReadOnlyDictionary<string, JsonElement> RawQueryData
    {
        get { return this._rawQueryData.Freeze(); }
    }

    public IReadOnlyDictionary<string, JsonElement> RawHeaderData
    {
        get { return this._rawHeaderData.Freeze(); }
    }

    public abstract Uri Url(ClientOptions options);

    /// <summary>
    /// The path of the endpoint that these parameters are for, as the API's description gives it:
    /// with the name of each path parameter in place of its value, such as
    /// <c>/v1/files/{file_id}</c>. The call span has it as <c>http.route</c>.
    /// </summary>
    internal virtual string? Route => null;

    /// <summary>
    /// The names of the query parameters that the endpoint's description defines, as the API
    /// spells them. The call span's <c>url.query</c> leaves out every other part of a query
    /// string.
    /// </summary>
    internal virtual IReadOnlyList<string> QueryParams => [];

    /// <summary>The query parameters whose value is content on this endpoint only.</summary>
    internal virtual IReadOnlyList<string> ContentQueryParams => [];

    /// <summary>
    /// The JSON body of the request, for the attributes that the call span takes from it. Null
    /// for an endpoint whose spans take none, and for one whose body is not a JSON object.
    /// </summary>
    internal virtual IReadOnlyDictionary<string, JsonElement>? SpanBody => null;

    protected static void AddQueryElementToCollection(
        NameValueCollection collection,
        string key,
        JsonElement element
    )
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Undefined:
            case JsonValueKind.Null:
                collection.Add(key, "");
                break;
            case JsonValueKind.String:
            case JsonValueKind.Number:
                collection.Add(key, element.ToString());
                break;
            case JsonValueKind.True:
                collection.Add(key, "true");
                break;
            case JsonValueKind.False:
                collection.Add(key, "false");
                break;
            case JsonValueKind.Object:
                foreach (var item in element.EnumerateObject())
                {
                    AddQueryElementToCollection(
                        collection,
                        string.Format("{0}[{1}]", key, item.Name),
                        item.Value
                    );
                }
                break;
            case JsonValueKind.Array:
                foreach (var item in element.EnumerateArray())
                {
                    collection.Add(
                        string.Format("{0}[]", key),
                        item.ValueKind switch
                        {
                            JsonValueKind.Null => "",
                            JsonValueKind.True => "true",
                            JsonValueKind.False => "false",
                            JsonValueKind.Number => item.ToString(),
                            _ => item.GetString(),
                        }
                    );
                }
                break;
        }
    }

    protected static void AddHeaderElementToRequest(
        HttpRequestMessage request,
        string key,
        JsonElement element
    )
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Undefined:
            case JsonValueKind.Null:
                request.Headers.Add(key, "");
                break;
            case JsonValueKind.String:
            case JsonValueKind.Number:
                request.Headers.Add(key, element.ToString());
                break;
            case JsonValueKind.True:
                request.Headers.Add(key, "true");
                break;
            case JsonValueKind.False:
                request.Headers.Add(key, "false");
                break;
            case JsonValueKind.Object:
                foreach (var item in element.EnumerateObject())
                {
                    AddHeaderElementToRequest(
                        request,
                        string.Format("{0}.{1}", key, item.Name),
                        item.Value
                    );
                }
                break;
            case JsonValueKind.Array:
                if (element.GetArrayLength() > 0)
                {
                    var values = Enumerable.Select(
                        element.EnumerateArray(),
                        x =>
                            x.ValueKind switch
                            {
                                JsonValueKind.Null => "",
                                JsonValueKind.True => "true",
                                JsonValueKind.False => "false",
                                JsonValueKind.Number => x.ToString(),
                                _ => x.GetString(),
                            }
                    );
                    if (request.Headers.TryGetValues(key, out var existing))
                    {
                        values = Enumerable.Concat(values, existing);
                    }
                    var value = string.Join(",", values);
                    request.Headers.Remove(key);
                    request.Headers.Add(key, value);
                }
                break;
        }
    }

    internal string QueryString(ClientOptions options)
    {
        var collection = new NameValueCollection();
        foreach (var item in this.RawQueryData)
        {
            ParamsBase.AddQueryElementToCollection(collection, item.Key, item.Value);
        }
        StringBuilder sb = new();
        bool first = true;
        foreach (var key in collection.AllKeys)
        {
            foreach (var value in collection.GetValues(key) ?? Enumerable.Empty<string>())
            {
                if (!first)
                {
                    sb.Append('&');
                }
                first = false;
                sb.Append(WebUtility.UrlEncode(key));
                sb.Append('=');
                sb.Append(WebUtility.UrlEncode(value));
            }
        }
        return sb.ToString().Replace("+", "%20");
    }

    internal static string EncodePathSegment(string? value, string paramName)
    {
        // A server may drop ";" and what follows it from a segment, so the part before the first ";" is checked too.
        if (value == null || value == "" || value[0] == ';')
        {
            throw new AnthropicInvalidDataException(
                $"Expected a non-empty value for `{paramName}`"
            );
        }
        // "." is unreserved, so escaping leaves it as is and the segment would still resolve as a dot-segment.
        if (
            value == "."
            || value == ".."
            || value.StartsWith(".;", StringComparison.Ordinal)
            || value.StartsWith("..;", StringComparison.Ordinal)
        )
        {
            throw new AnthropicInvalidDataException(
                $"'{paramName}' value \"{value}\" is a dot-segment and can't be safely passed as a path parameter"
            );
        }
        var escaped = Uri.EscapeDataString(value);
        if (escaped.IndexOf('%') < 0)
        {
            return escaped;
        }
        // RFC 3986 section 3.3 allows the characters restored below in a path segment.
        var restored = new StringBuilder(escaped);
        foreach (var c in "!$&'()*+,;=:@")
        {
            restored.Replace(Uri.HexEscape(c), c.ToString());
        }
        return restored.ToString();
    }

    internal static string EncodePathSegment(JsonElement? value, string paramName)
    {
        return EncodePathSegment(
            value?.ValueKind switch
            {
                null or JsonValueKind.Undefined or JsonValueKind.Null => null,
                JsonValueKind.String => value.Value.GetString(),
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                _ => value.Value.GetRawText(),
            },
            paramName
        );
    }

    internal abstract void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options);

    internal virtual HttpContent? BodyContent()
    {
        return null;
    }

    internal static HttpContent JsonBodyContent<T>(T body) =>
        new ByteArrayContent(JsonSerializer.SerializeToUtf8Bytes(body, ModelBase.SerializerOptions))
        {
            Headers = { ContentType = new("application/json") { CharSet = "utf-8" } },
        };

    /// <summary>
    /// Whether <see cref="BodyContent"/> can produce the body again for a retry; when false the request is
    /// sent once. A multipart body with a part that reads from a caller's stream can't: the first attempt consumes it.
    /// </summary>
    internal virtual bool IsBodyRepeatable() => true;

    internal static void AddDefaultHeaders(HttpRequestMessage request, ClientOptions options)
    {
        foreach (var header in defaultHeaders)
        {
            request.Headers.Add(header.Key, header.Value);
        }

        if (options.ApiKey != null)
        {
            AddAuthHeader(
                request,
                "Authorization",
                string.Format("Bearer {0}", options.ApiKey.Trim())
            );
        }
        else if (options.AuthToken != null)
        {
            AddAuthHeader(
                request,
                "Authorization",
                string.Format("Bearer {0}", options.AuthToken.Trim())
            );
        }
        request.Headers.Add(
            "X-Stainless-Timeout",
            (options.Timeout ?? ClientOptions.DefaultTimeout).TotalSeconds.ToString(
                CultureInfo.InvariantCulture
            )
        );
    }

    static void AddAuthHeader(HttpRequestMessage request, string name, string value)
    {
        // .NET Framework sends a line break as it is, which ends the header.
        if (value.IndexOfAny(['\r', '\n']) >= 0)
        {
            throw new FormatException(
                $"The credential for the '{name}' header contains a line break."
            );
        }

        // .NET's exception quotes a value that it can't parse, and tools that record exceptions see
        // it even if it's caught.
        if (
            name.Equals("Authorization", StringComparison.OrdinalIgnoreCase)
            && !AuthenticationHeaderValue.TryParse(value, out _)
        )
        {
            throw new FormatException(
                $"The credential for the '{name}' header isn't a valid header value."
            );
        }

        request.Headers.Add(name, value);
    }

    static string GetUserAgent() => $"{typeof(AnthropicClient).Name}/C# {GetPackageVersion()}";

    static string GetPackageVersion() =>
        Assembly
            .GetExecutingAssembly()
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion
        ?? "unknown";

    static string GetOSArch()
    {
        var arch = RuntimeInformation.OSArchitecture;
#if !NETSTANDARD2_0
        if (arch == Architecture.Armv6)
        {
            return "arm64";
        }
        if (
            arch
            is Architecture.Wasm
                or Architecture.S390x
                or Architecture.LoongArch64
                or Architecture.Ppc64le
        )
        {
            return $"other:{arch}";
        }
#endif
        return arch switch
        {
            Architecture.X86 => "x32",
            Architecture.X64 => "x64",
            Architecture.Arm => "arm",
            Architecture.Arm64 => "arm64",
            _ => "unknown",
        };
    }

    static string GetOS()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return "Windows";
        }
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            return "MacOS";
        }
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return "Linux";
        }
        return $"Other:{RuntimeInformation.OSDescription}";
    }

    static Runtime GetRuntime()
    {
        var runtimeDescription = RuntimeInformation.FrameworkDescription;
        var lastSpaceIndex = runtimeDescription.LastIndexOf(' ');
        if (lastSpaceIndex == -1)
        {
            return new() { Name = runtimeDescription, Version = "unknown" };
        }

        var name = runtimeDescription.Substring(0, lastSpaceIndex).Trim();
        var version = runtimeDescription.Substring(lastSpaceIndex + 1).Trim();
        return new()
        {
            Name = name.Length == 0 ? "unknown" : name,
            Version = version.Length == 0 ? "unknown" : version,
        };
    }

    readonly record struct Runtime
    {
        public string Name { get; init; }

        public string Version { get; init; }
    }
}
