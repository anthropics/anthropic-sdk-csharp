using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Anthropic.Core;

namespace Anthropic.Tests.Core;

public class LazyJsonElementTest : TestBase
{
    [Fact]
    public void Get_ReturnsGivenElement()
    {
        LazyJsonElement lazy = JsonSerializer.SerializeToElement("given");

        Assert.Equal("given", lazy.Get("value").GetString());
    }

    [Fact]
    public void Get_SerializesValueWhenGivenNull()
    {
        LazyJsonElement lazy = (JsonElement?)null;

        Assert.Equal("value", lazy.Get("value").GetString());
    }

    [Fact]
    public void Get_KeepsSerializedElement()
    {
        LazyJsonElement lazy = default;

        lazy.Get("first");

        Assert.Equal("first", lazy.Get("second").GetString());
    }

    [Fact]
    public async Task Get_ReturnsWholeElementToEveryThread()
    {
        // Threads race only on an element's first read, which serializes it. A thread that falls behind catches up
        // over elements that are already serialized, so the threads keep reaching new elements together.
        var lazies = new LazyJsonElement[50_000];
        void ReadAll()
        {
            for (var i = 0; i < lazies.Length; i++)
            {
                Assert.Equal(JsonValueKind.String, lazies[i].Get("value").ValueKind);
            }
        }

        await Task.WhenAll(
            Enumerable.Select(
                Enumerable.Range(0, 4),
                _ =>
                    Task.Factory.StartNew(
                        ReadAll,
                        TestContext.Current.CancellationToken,
                        TaskCreationOptions.LongRunning,
                        TaskScheduler.Default
                    )
            )
        );
    }

    [Fact]
    public void WriteTo_WritesGivenElement()
    {
        LazyJsonElement lazy = JsonSerializer.SerializeToElement("given");

        Assert.Equal("\"given\"", Write(ref lazy, "value", ModelBase.SerializerOptions));
    }

    [Fact]
    public void WriteTo_KeepsElementFromSecondWrite()
    {
        LazyJsonElement lazy = default;

        Assert.Equal("\"first\"", Write(ref lazy, "first", ModelBase.SerializerOptions));
        Assert.Equal("\"second\"", Write(ref lazy, "second", ModelBase.SerializerOptions));
        Assert.Equal("\"second\"", Write(ref lazy, "third", ModelBase.SerializerOptions));
    }

    [Fact]
    public void WriteTo_KeepsElementForOtherOptions()
    {
        LazyJsonElement lazy = default;

        Write(ref lazy, "first", new JsonSerializerOptions());

        Assert.Equal("first", lazy.Get("second").GetString());
    }

    [Fact]
    public void WriteTo_KeepsElementForValueItDoesNotOwn()
    {
        LazyJsonElement lazy = default;
        var value = new Dictionary<string, int> { ["key"] = 1 };

        Write(ref lazy, value, ModelBase.SerializerOptions);
        value["key"] = 2;

        Assert.Equal(1, lazy.Get(value).GetProperty("key").GetInt32());
    }

    static string Write(ref LazyJsonElement lazy, object? value, JsonSerializerOptions options)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            lazy.WriteTo(value, writer, options);
        }
        return Encoding.UTF8.GetString(stream.ToArray());
    }
}
