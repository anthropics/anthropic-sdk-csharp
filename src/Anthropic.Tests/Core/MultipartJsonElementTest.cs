using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Anthropic.Core;

namespace Anthropic.Tests.Core;

public class MultipartJsonElementTest
{
    [Fact]
    public void MultipartSerializerReleasesUnusedOptions()
    {
        var options = RoundTripWithTemporaryOptions();

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        Assert.False(options.IsAlive);
    }

    // Keep the local reference off the stack when the test forces a collection.
    [MethodImpl(MethodImplOptions.NoInlining)]
    static WeakReference RoundTripWithTemporaryOptions()
    {
        var options = new JsonSerializerOptions();
        BinaryContent file = Encoding.UTF8.GetBytes("text");
        var element = MultipartJsonSerializer.SerializeToElement(file, options);
        Assert.Same(file, MultipartJsonSerializer.Deserialize<BinaryContent>(element, options));
        return new WeakReference(options);
    }

    [Fact]
    public void NumberAndNumberEqual_Works()
    {
        MultipartJsonElement a = JsonSerializer.SerializeToElement(3);
        MultipartJsonElement b = JsonSerializer.SerializeToElement(3);
        Assert.True(MultipartJsonElement.DeepEquals(a, b));
    }

    [Fact]
    public void NumberAndNumberNotEqual_Works()
    {
        MultipartJsonElement a = JsonSerializer.SerializeToElement(3);
        MultipartJsonElement b = JsonSerializer.SerializeToElement(4);
        Assert.False(MultipartJsonElement.DeepEquals(a, b));
    }

    [Fact]
    public void StringAndStringEqual_Works()
    {
        MultipartJsonElement a = JsonSerializer.SerializeToElement("text");
        MultipartJsonElement b = JsonSerializer.SerializeToElement("text");
        Assert.True(MultipartJsonElement.DeepEquals(a, b));
    }

    [Fact]
    public void StringAndStringNotEqual_Works()
    {
        MultipartJsonElement a = JsonSerializer.SerializeToElement("text");
        MultipartJsonElement b = JsonSerializer.SerializeToElement("test");
        Assert.False(MultipartJsonElement.DeepEquals(a, b));
    }

    [Fact]
    public void StringAndNumberNotEqual1_Works()
    {
        MultipartJsonElement a = JsonSerializer.SerializeToElement("text");
        MultipartJsonElement b = JsonSerializer.SerializeToElement(3);
        Assert.False(MultipartJsonElement.DeepEquals(a, b));
    }

    [Fact]
    public void StringAndNumberNotEqual1_Works1()
    {
        MultipartJsonElement a = JsonSerializer.SerializeToElement("text");
        MultipartJsonElement b = JsonSerializer.SerializeToElement(3);
        Assert.False(MultipartJsonElement.DeepEquals(a, b));
    }

    [Fact]
    public void StringAndNumberNotEqual2_Works()
    {
        MultipartJsonElement a = JsonSerializer.SerializeToElement("3");
        MultipartJsonElement b = JsonSerializer.SerializeToElement(3);
        Assert.False(MultipartJsonElement.DeepEquals(a, b));
    }

    [Fact]
    public void BinaryContentEqual_Works()
    {
        BinaryContent content = Encoding.UTF8.GetBytes("text");

        MultipartJsonElement a = MultipartJsonSerializer.SerializeToElement(content);
        MultipartJsonElement b = MultipartJsonSerializer.SerializeToElement(content);

        Assert.True(MultipartJsonElement.DeepEquals(a, b));
    }

    [Fact]
    public void BinaryContentDifferentReferencesNotEqual_Works()
    {
        BinaryContent contentA = Encoding.UTF8.GetBytes("text");
        BinaryContent contentB = Encoding.UTF8.GetBytes("text");

        MultipartJsonElement a = MultipartJsonSerializer.SerializeToElement(contentA);
        MultipartJsonElement b = MultipartJsonSerializer.SerializeToElement(contentB);

        Assert.False(MultipartJsonElement.DeepEquals(a, b));
    }

    [Fact]
    public void ArraysEqual_Works()
    {
        BinaryContent content1 = Encoding.UTF8.GetBytes("text");
        BinaryContent content2 = Encoding.UTF8.GetBytes("text");
        BinaryContent content3 = Encoding.UTF8.GetBytes("text");

        MultipartJsonElement a = MultipartJsonSerializer.SerializeToElement(
            new List<BinaryContent> { content1, content2, content3 }
        );
        MultipartJsonElement b = MultipartJsonSerializer.SerializeToElement(
            new List<BinaryContent> { content1, content2, content3 }
        );

        Assert.True(MultipartJsonElement.DeepEquals(a, b));
    }

    [Fact]
    public void ArrayMissingElementNotEqual_Works()
    {
        BinaryContent content1 = Encoding.UTF8.GetBytes("text");
        BinaryContent content2 = Encoding.UTF8.GetBytes("text");
        BinaryContent content3 = Encoding.UTF8.GetBytes("text");

        MultipartJsonElement a = MultipartJsonSerializer.SerializeToElement(
            new List<BinaryContent> { content1, content2, content3 }
        );
        MultipartJsonElement b = MultipartJsonSerializer.SerializeToElement(
            new List<BinaryContent> { content1, content2 }
        );

        Assert.False(MultipartJsonElement.DeepEquals(a, b));
    }

    [Fact]
    public void ArrayOutOfOrderNotEqual_Works()
    {
        BinaryContent content1 = Encoding.UTF8.GetBytes("text");
        BinaryContent content2 = Encoding.UTF8.GetBytes("text");
        BinaryContent content3 = Encoding.UTF8.GetBytes("text");

        MultipartJsonElement a = MultipartJsonSerializer.SerializeToElement(
            new List<BinaryContent> { content1, content2, content3 }
        );
        MultipartJsonElement b = MultipartJsonSerializer.SerializeToElement(
            new List<BinaryContent> { content1, content3, content2 }
        );

        Assert.False(MultipartJsonElement.DeepEquals(a, b));
    }

    [Fact]
    public void ObjectsEqual_Works()
    {
        BinaryContent content = Encoding.UTF8.GetBytes("text");

        MultipartJsonElement a = MultipartJsonSerializer.SerializeToElement(
            new Dictionary<string, object>
            {
                { "string", "text" },
                { "number", -5 },
                { "binary", content },
            }
        );
        MultipartJsonElement b = MultipartJsonSerializer.SerializeToElement(
            new Dictionary<string, object>
            {
                { "string", "text" },
                { "number", -5 },
                { "binary", content },
            }
        );

        Assert.True(MultipartJsonElement.DeepEquals(a, b));
    }

    [Fact]
    public void ObjectExtraKeyNotEqual_Works()
    {
        BinaryContent content = Encoding.UTF8.GetBytes("text");

        MultipartJsonElement a = MultipartJsonSerializer.SerializeToElement(
            new Dictionary<string, object>
            {
                { "string", "text" },
                { "number", -5 },
                { "binary", content },
            }
        );
        MultipartJsonElement b = MultipartJsonSerializer.SerializeToElement(
            new Dictionary<string, object>
            {
                { "string", "text" },
                { "number", -5 },
                { "binary", content },
                { "extra", "test" },
            }
        );

        Assert.False(MultipartJsonElement.DeepEquals(a, b));
    }

    [Fact]
    public void ObjectExtraKeyNotEqual_Works1()
    {
        BinaryContent content = Encoding.UTF8.GetBytes("text");

        MultipartJsonElement a = MultipartJsonSerializer.SerializeToElement(
            new Dictionary<string, object>
            {
                { "string", "text" },
                { "number", -5 },
                { "binary", content },
            }
        );
        MultipartJsonElement b = MultipartJsonSerializer.SerializeToElement(
            new Dictionary<string, object> { { "string", "text" }, { "binary", content } }
        );

        Assert.False(MultipartJsonElement.DeepEquals(a, b));
    }

#if NET
    [Fact]
    public async Task NonAsciiFileName_SentAsRawUtf8()
    {
        var file = new BinaryContent
        {
            Stream = new MemoryStream(Encoding.UTF8.GetBytes("text")),
            FileName = "naïve.txt",
        };

        using var content = MultipartJsonSerializer.Serialize(
            new Dictionary<string, object> { { "file", file } }
        );
        var body = Encoding.UTF8.GetString(
            await content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken)
        );

        Assert.Contains("; filename=\"naïve.txt\"\r\n", body);
        Assert.DoesNotContain("filename*", body);
    }
#endif
}
