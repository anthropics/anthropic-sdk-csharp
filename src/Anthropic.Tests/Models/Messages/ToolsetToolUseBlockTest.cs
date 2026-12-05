using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Messages;

namespace Anthropic.Tests.Models.Messages;

public class ToolsetToolUseBlockTest : TestBase
{
    [Fact]
    public void BrowserValidationWorks()
    {
        ToolsetToolUseBlock value = new BrowserToolUseBlock(
            new BrowserNavigateToolUseBlock()
            {
                ID = "id",
                Caller = new DirectCaller(),
                Input = new() { Url = "url", TabID = "tab_id" },
            }
        );
        value.Validate();
    }

    [Fact]
    public void ComputerValidationWorks()
    {
        ToolsetToolUseBlock value = new ComputerToolUseBlock(
            new ComputerKeyToolUseBlock()
            {
                ID = "id",
                Caller = new DirectCaller(),
                Input = new() { Text = "text", Repeat = 1 },
            }
        );
        value.Validate();
    }

    [Fact]
    public void ToolUseBlockValidationWorks()
    {
        ToolsetToolUseBlock value = new ToolUseBlock()
        {
            ID = "id",
            Caller = new DirectCaller(),
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = "x",
            ToolsetName = "toolset_name",
        };
        value.Validate();
    }

    [Fact]
    public void BrowserSerializationRoundtripWorks()
    {
        ToolsetToolUseBlock value = new BrowserToolUseBlock(
            new BrowserNavigateToolUseBlock()
            {
                ID = "id",
                Caller = new DirectCaller(),
                Input = new() { Url = "url", TabID = "tab_id" },
            }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ToolsetToolUseBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ComputerSerializationRoundtripWorks()
    {
        ToolsetToolUseBlock value = new ComputerToolUseBlock(
            new ComputerKeyToolUseBlock()
            {
                ID = "id",
                Caller = new DirectCaller(),
                Input = new() { Text = "text", Repeat = 1 },
            }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ToolsetToolUseBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ToolUseBlockSerializationRoundtripWorks()
    {
        ToolsetToolUseBlock value = new ToolUseBlock()
        {
            ID = "id",
            Caller = new DirectCaller(),
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = "x",
            ToolsetName = "toolset_name",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ToolsetToolUseBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

#if NET
    [Fact]
    public void BrowserSerializationWithoutCopyWorks()
    {
        string text = new('a', 1_000_000);
        using var writer = new Utf8JsonWriter(Stream.Null);
        // Grows the writer's buffer, so that its growth isn't counted below.
        JsonSerializer.Serialize(
            writer,
            new ToolsetToolUseBlock(
                new BrowserToolUseBlock(
                    new BrowserNavigateToolUseBlock()
                    {
                        ID = "id",
                        Caller = new DirectCaller(),
                        Input = new() { Url = "url", TabID = "tab_id" },
                    } with
                    {
                        ID = text,
                    }
                )
            ),
            ModelBase.SerializerOptions
        );
        writer.Reset();
        ToolsetToolUseBlock value = new(
            new BrowserToolUseBlock(
                new BrowserNavigateToolUseBlock()
                {
                    ID = "id",
                    Caller = new DirectCaller(),
                    Input = new() { Url = "url", TabID = "tab_id" },
                } with
                {
                    ID = text,
                }
            )
        );
        long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();

        JsonSerializer.Serialize(writer, value, ModelBase.SerializerOptions);

        Assert.InRange(
            GC.GetAllocatedBytesForCurrentThread() - allocatedBefore,
            0,
            text.Length - 1
        );
    }
#endif

    [Fact]
    public void BrowserSerializationAfterDocumentDisposalWorks()
    {
        var document = JsonDocument.Parse("true");
        ToolsetToolUseBlock value = new(new BrowserToolUseBlock(document.RootElement));
        string expected = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);

        document.Dispose();

        Assert.Equal(expected, JsonSerializer.Serialize(value, ModelBase.SerializerOptions));
    }
}
