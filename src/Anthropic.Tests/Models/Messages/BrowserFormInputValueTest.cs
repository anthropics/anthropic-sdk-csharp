using System;
using System.IO;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Messages;

namespace Anthropic.Tests.Models.Messages;

public class BrowserFormInputValueTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        BrowserFormInputValue value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        BrowserFormInputValue value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        BrowserFormInputValue value = true;
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        BrowserFormInputValue value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BrowserFormInputValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        BrowserFormInputValue value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BrowserFormInputValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        BrowserFormInputValue value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BrowserFormInputValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

#if NET
    [Fact]
    public void StringSerializationWithoutCopyWorks()
    {
        string text = new('a', 1_000_000);
        using var writer = new Utf8JsonWriter(Stream.Null);
        // Grows the writer's buffer, so that its growth isn't counted below.
        JsonSerializer.Serialize(
            writer,
            new BrowserFormInputValue(text),
            ModelBase.SerializerOptions
        );
        writer.Reset();
        BrowserFormInputValue value = new(text);
        long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();

        JsonSerializer.Serialize(writer, value, ModelBase.SerializerOptions);

        Assert.InRange(
            GC.GetAllocatedBytesForCurrentThread() - allocatedBefore,
            0,
            text.Length - 1
        );
    }
#endif
}
