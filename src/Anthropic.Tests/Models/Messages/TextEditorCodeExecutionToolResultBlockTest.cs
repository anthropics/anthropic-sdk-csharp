using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Messages;

namespace Anthropic.Tests.Models.Messages;

public class TextEditorCodeExecutionToolResultBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TextEditorCodeExecutionToolResultBlock
        {
            Content = new TextEditorCodeExecutionViewResultBlock()
            {
                Content = "{\n  \"setting\": \"value\",\n  \"debug\": true\n}",
                FileType = FileType.Text,
                NumLines = 4,
                StartLine = 1,
                TotalLines = 4,
            },
            ToolUseID = "srvtoolu_c",
        };

        TextEditorCodeExecutionToolResultBlockContent expectedContent =
            new TextEditorCodeExecutionViewResultBlock()
            {
                Content = "{\n  \"setting\": \"value\",\n  \"debug\": true\n}",
                FileType = FileType.Text,
                NumLines = 4,
                StartLine = 1,
                TotalLines = 4,
            };
        string expectedToolUseID = "srvtoolu_c";
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "text_editor_code_execution_tool_result"
        );

        Assert.Equal(expectedContent, model.Content);
        Assert.Equal(expectedToolUseID, model.ToolUseID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TextEditorCodeExecutionToolResultBlock
        {
            Content = new TextEditorCodeExecutionViewResultBlock()
            {
                Content = "{\n  \"setting\": \"value\",\n  \"debug\": true\n}",
                FileType = FileType.Text,
                NumLines = 4,
                StartLine = 1,
                TotalLines = 4,
            },
            ToolUseID = "srvtoolu_c",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TextEditorCodeExecutionToolResultBlock>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TextEditorCodeExecutionToolResultBlock
        {
            Content = new TextEditorCodeExecutionViewResultBlock()
            {
                Content = "{\n  \"setting\": \"value\",\n  \"debug\": true\n}",
                FileType = FileType.Text,
                NumLines = 4,
                StartLine = 1,
                TotalLines = 4,
            },
            ToolUseID = "srvtoolu_c",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TextEditorCodeExecutionToolResultBlock>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        TextEditorCodeExecutionToolResultBlockContent expectedContent =
            new TextEditorCodeExecutionViewResultBlock()
            {
                Content = "{\n  \"setting\": \"value\",\n  \"debug\": true\n}",
                FileType = FileType.Text,
                NumLines = 4,
                StartLine = 1,
                TotalLines = 4,
            };
        string expectedToolUseID = "srvtoolu_c";
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "text_editor_code_execution_tool_result"
        );

        Assert.Equal(expectedContent, deserialized.Content);
        Assert.Equal(expectedToolUseID, deserialized.ToolUseID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TextEditorCodeExecutionToolResultBlock
        {
            Content = new TextEditorCodeExecutionViewResultBlock()
            {
                Content = "{\n  \"setting\": \"value\",\n  \"debug\": true\n}",
                FileType = FileType.Text,
                NumLines = 4,
                StartLine = 1,
                TotalLines = 4,
            },
            ToolUseID = "srvtoolu_c",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TextEditorCodeExecutionToolResultBlock
        {
            Content = new TextEditorCodeExecutionViewResultBlock()
            {
                Content = "{\n  \"setting\": \"value\",\n  \"debug\": true\n}",
                FileType = FileType.Text,
                NumLines = 4,
                StartLine = 1,
                TotalLines = 4,
            },
            ToolUseID = "srvtoolu_c",
        };

        TextEditorCodeExecutionToolResultBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TextEditorCodeExecutionToolResultBlockContentTest : TestBase
{
    [Fact]
    public void TextEditorCodeExecutionToolResultErrorValidationWorks()
    {
        TextEditorCodeExecutionToolResultBlockContent value =
            new TextEditorCodeExecutionToolResultError()
            {
                ErrorCode = TextEditorCodeExecutionToolResultErrorCode.InvalidToolInput,
                ErrorMessage = "error_message",
            };
        value.Validate();
    }

    [Fact]
    public void TextEditorCodeExecutionViewResultBlockValidationWorks()
    {
        TextEditorCodeExecutionToolResultBlockContent value =
            new TextEditorCodeExecutionViewResultBlock()
            {
                Content = "{\n  \"setting\": \"value\",\n  \"debug\": true\n}",
                FileType = FileType.Text,
                NumLines = 4,
                StartLine = 1,
                TotalLines = 4,
            };
        value.Validate();
    }

    [Fact]
    public void TextEditorCodeExecutionCreateResultBlockValidationWorks()
    {
        TextEditorCodeExecutionToolResultBlockContent value =
            new TextEditorCodeExecutionCreateResultBlock(false);
        value.Validate();
    }

    [Fact]
    public void TextEditorCodeExecutionStrReplaceResultBlockValidationWorks()
    {
        TextEditorCodeExecutionToolResultBlockContent value =
            new TextEditorCodeExecutionStrReplaceResultBlock()
            {
                Lines = ["-  \"debug\": true", "+  \"debug\": false"],
                NewLines = 1,
                NewStart = 3,
                OldLines = 1,
                OldStart = 3,
            };
        value.Validate();
    }

    [Fact]
    public void TextEditorCodeExecutionToolResultErrorSerializationRoundtripWorks()
    {
        TextEditorCodeExecutionToolResultBlockContent value =
            new TextEditorCodeExecutionToolResultError()
            {
                ErrorCode = TextEditorCodeExecutionToolResultErrorCode.InvalidToolInput,
                ErrorMessage = "error_message",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<TextEditorCodeExecutionToolResultBlockContent>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TextEditorCodeExecutionViewResultBlockSerializationRoundtripWorks()
    {
        TextEditorCodeExecutionToolResultBlockContent value =
            new TextEditorCodeExecutionViewResultBlock()
            {
                Content = "{\n  \"setting\": \"value\",\n  \"debug\": true\n}",
                FileType = FileType.Text,
                NumLines = 4,
                StartLine = 1,
                TotalLines = 4,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<TextEditorCodeExecutionToolResultBlockContent>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TextEditorCodeExecutionCreateResultBlockSerializationRoundtripWorks()
    {
        TextEditorCodeExecutionToolResultBlockContent value =
            new TextEditorCodeExecutionCreateResultBlock(false);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<TextEditorCodeExecutionToolResultBlockContent>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TextEditorCodeExecutionStrReplaceResultBlockSerializationRoundtripWorks()
    {
        TextEditorCodeExecutionToolResultBlockContent value =
            new TextEditorCodeExecutionStrReplaceResultBlock()
            {
                Lines = ["-  \"debug\": true", "+  \"debug\": false"],
                NewLines = 1,
                NewStart = 3,
                OldLines = 1,
                OldStart = 3,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<TextEditorCodeExecutionToolResultBlockContent>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        TextEditorCodeExecutionToolResultBlockContent value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "text_editor_code_execution_tool_result_error"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "text_editor_code_execution_tool_result_error"
        );

        Assert.True(JsonElement.DeepEquals(expectedType, value.Type));

        TextEditorCodeExecutionToolResultBlockContent emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}
