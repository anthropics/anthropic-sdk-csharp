using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaTextEditorCodeExecutionStrReplaceResultBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaTextEditorCodeExecutionStrReplaceResultBlock
        {
            Lines = ["-  \"debug\": true", "+  \"debug\": false"],
            NewLines = 1,
            NewStart = 3,
            OldLines = 1,
            OldStart = 3,
        };

        List<string> expectedLines = ["-  \"debug\": true", "+  \"debug\": false"];
        long expectedNewLines = 1;
        long expectedNewStart = 3;
        long expectedOldLines = 1;
        long expectedOldStart = 3;
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "text_editor_code_execution_str_replace_result"
        );

        Assert.NotNull(model.Lines);
        Assert.Equal(expectedLines.Count, model.Lines.Count);
        for (int i = 0; i < expectedLines.Count; i++)
        {
            Assert.Equal(expectedLines[i], model.Lines[i]);
        }
        Assert.Equal(expectedNewLines, model.NewLines);
        Assert.Equal(expectedNewStart, model.NewStart);
        Assert.Equal(expectedOldLines, model.OldLines);
        Assert.Equal(expectedOldStart, model.OldStart);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaTextEditorCodeExecutionStrReplaceResultBlock
        {
            Lines = ["-  \"debug\": true", "+  \"debug\": false"],
            NewLines = 1,
            NewStart = 3,
            OldLines = 1,
            OldStart = 3,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaTextEditorCodeExecutionStrReplaceResultBlock>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaTextEditorCodeExecutionStrReplaceResultBlock
        {
            Lines = ["-  \"debug\": true", "+  \"debug\": false"],
            NewLines = 1,
            NewStart = 3,
            OldLines = 1,
            OldStart = 3,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaTextEditorCodeExecutionStrReplaceResultBlock>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<string> expectedLines = ["-  \"debug\": true", "+  \"debug\": false"];
        long expectedNewLines = 1;
        long expectedNewStart = 3;
        long expectedOldLines = 1;
        long expectedOldStart = 3;
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "text_editor_code_execution_str_replace_result"
        );

        Assert.NotNull(deserialized.Lines);
        Assert.Equal(expectedLines.Count, deserialized.Lines.Count);
        for (int i = 0; i < expectedLines.Count; i++)
        {
            Assert.Equal(expectedLines[i], deserialized.Lines[i]);
        }
        Assert.Equal(expectedNewLines, deserialized.NewLines);
        Assert.Equal(expectedNewStart, deserialized.NewStart);
        Assert.Equal(expectedOldLines, deserialized.OldLines);
        Assert.Equal(expectedOldStart, deserialized.OldStart);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaTextEditorCodeExecutionStrReplaceResultBlock
        {
            Lines = ["-  \"debug\": true", "+  \"debug\": false"],
            NewLines = 1,
            NewStart = 3,
            OldLines = 1,
            OldStart = 3,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaTextEditorCodeExecutionStrReplaceResultBlock
        {
            Lines = ["-  \"debug\": true", "+  \"debug\": false"],
            NewLines = 1,
            NewStart = 3,
            OldLines = 1,
            OldStart = 3,
        };

        BetaTextEditorCodeExecutionStrReplaceResultBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}
