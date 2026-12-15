using System;
using System.Collections.Concurrent;
using System.Net.Http;
using System.Runtime.ExceptionServices;
using System.Text.Json;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Tests.Core;

public class ParamsBaseTest : TestBase
{
    [Theory]
    [InlineData("abc-123_x.y~z", "abc-123_x.y~z")]
    [InlineData("card:1@x+y,z;w=v", "card:1@x+y,z;w=v")]
    [InlineData("a;b", "a;b")]
    [InlineData("...;x", "...;x")]
    [InlineData("a..;x", "a..;x")]
    [InlineData("x;..", "x;..")]
    [InlineData("a;", "a;")]
    [InlineData("it's(*)!", "it's(*)!")]
    [InlineData("a$b&c", "a$b&c")]
    [InlineData("a[0]", "a%5B0%5D")]
    [InlineData("a/b", "a%2Fb")]
    [InlineData("a\\b", "a%5Cb")]
    [InlineData("../secrets", "..%2Fsecrets")]
    [InlineData("what?", "what%3F")]
    [InlineData("item#123", "item%23123")]
    [InlineData("more%stuff", "more%25stuff")]
    [InlineData("%2e%2e", "%252e%252e")]
    [InlineData("%3A%40", "%253A%2540")]
    [InlineData("a b", "a%20b")]
    [InlineData("café", "caf%C3%A9")]
    [InlineData("😃", "%F0%9F%98%83")]
    public void EncodePathSegment_Works(string value, string expected)
    {
        Assert.Equal(expected, ParamsBase.EncodePathSegment(value, "id"));
    }

    [Theory]
    [InlineData("\"a/b\"", "a%2Fb")]
    [InlineData("12.5", "12.5")]
    [InlineData("true", "true")]
    [InlineData("{\"a\":[1]}", "%7B%22a%22:%5B1%5D%7D")]
    public void EncodePathSegment_JsonElementWorks(string json, string expected)
    {
        Assert.Equal(
            expected,
            ParamsBase.EncodePathSegment(JsonSerializer.Deserialize<JsonElement>(json), "id")
        );
    }

    [Theory]
    [InlineData(".")]
    [InlineData("..")]
    [InlineData(".;x")]
    [InlineData("..;x")]
    [InlineData("..;")]
    public void EncodePathSegment_RejectsDotSegments(string value)
    {
        var exception = Assert.Throws<AnthropicInvalidDataException>(() =>
            ParamsBase.EncodePathSegment(value, "id")
        );
        Assert.Contains("'id'", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData(";")]
    [InlineData(";x")]
    public void EncodePathSegment_RejectsEmpty(string? value)
    {
        var exception = Assert.Throws<AnthropicInvalidDataException>(() =>
            ParamsBase.EncodePathSegment(value, "id")
        );
        Assert.Contains("`id`", exception.Message);
    }

    [Theory]
    [InlineData("\"\"")]
    [InlineData("null")]
    public void EncodePathSegment_JsonElementRejectsEmpty(string json)
    {
        var exception = Assert.Throws<AnthropicInvalidDataException>(() =>
            ParamsBase.EncodePathSegment(JsonSerializer.Deserialize<JsonElement>(json), "id")
        );
        Assert.Contains("`id`", exception.Message);
    }

    [Fact]
    public async Task JsonBodyContent_Works()
    {
        using var content = ParamsBase.JsonBodyContent(JsonSerializer.SerializeToElement("a"));

        Assert.Equal("application/json; charset=utf-8", content.Headers.ContentType?.ToString());
        Assert.Equal(3, content.Headers.ContentLength);
        Assert.Equal(
            "\"a\"",
            await content.ReadAsStringAsync(
#if NET
                TestContext.Current.CancellationToken
#endif
            )
        );
    }

    [Theory]
    [InlineData("fake-token\n")]
    [InlineData("fake-token\r")]
    [InlineData("fake-token\r\n")]
    [InlineData("\r\n    fake-token\r\n  ")]
    public void AddDefaultHeaders_DropsWhitespaceAroundToken(string token)
    {
        using var request = new HttpRequestMessage();

        AddDefaultHeaders(request, token);

        Assert.Equal("fake-token", request.Headers.Authorization?.Parameter);
    }

    [Theory]
    [InlineData("fake-token\nX-Other: 1")]
    [InlineData("fake-token\rX-Other: 1")]
    [InlineData("fake-token,")]
    [InlineData("fake-token\"")]
    public void AddDefaultHeaders_RejectsInvalidTokenWithoutQuotingIt(string token)
    {
        using var request = new HttpRequestMessage();

        var exception = Assert.Throws<FormatException>(() => AddDefaultHeaders(request, token));

        Assert.Contains("'Authorization'", exception.Message);
        Assert.DoesNotContain("fake-token", exception.ToString());
    }

    [Fact]
    public void AddDefaultHeaders_KeepsInvalidTokenOutOfFirstChanceExceptions()
    {
        using var request = new HttpRequestMessage();
        ConcurrentQueue<string> messages = new();
        void Record(object? sender, FirstChanceExceptionEventArgs args) =>
            messages.Enqueue(args.Exception.Message);

        AppDomain.CurrentDomain.FirstChanceException += Record;
        try
        {
            Assert.Throws<FormatException>(() => AddDefaultHeaders(request, "fake-token,"));
        }
        finally
        {
            AppDomain.CurrentDomain.FirstChanceException -= Record;
        }

        Assert.DoesNotContain(messages, message => message.Contains("fake-token"));
    }

    static void AddDefaultHeaders(HttpRequestMessage request, string token)
    {
        ClientOptions options = new() { ApiKey = token };
        ParamsBase.AddDefaultHeaders(request, options);
    }
}
