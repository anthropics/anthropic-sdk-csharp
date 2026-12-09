using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaTextEditorCodeExecutionToolResultBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaTextEditorCodeExecutionToolResultBlock
        {
            Content = new BetaTextEditorCodeExecutionViewResultBlock()
            {
                Content = "{\n  \"setting\": \"value\",\n  \"debug\": true\n}",
                FileType = FileType.Text,
                NumLines = 4,
                StartLine = 1,
                TotalLines = 4,
            },
            ToolUseID = "srvtoolu_c",
        };

        BetaTextEditorCodeExecutionToolResultBlockContent expectedContent =
            new BetaTextEditorCodeExecutionViewResultBlock()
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
        var model = new BetaTextEditorCodeExecutionToolResultBlock
        {
            Content = new BetaTextEditorCodeExecutionViewResultBlock()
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
        var deserialized = JsonSerializer.Deserialize<BetaTextEditorCodeExecutionToolResultBlock>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaTextEditorCodeExecutionToolResultBlock
        {
            Content = new BetaTextEditorCodeExecutionViewResultBlock()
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
        var deserialized = JsonSerializer.Deserialize<BetaTextEditorCodeExecutionToolResultBlock>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        BetaTextEditorCodeExecutionToolResultBlockContent expectedContent =
            new BetaTextEditorCodeExecutionViewResultBlock()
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
        var model = new BetaTextEditorCodeExecutionToolResultBlock
        {
            Content = new BetaTextEditorCodeExecutionViewResultBlock()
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
        var model = new BetaTextEditorCodeExecutionToolResultBlock
        {
            Content = new BetaTextEditorCodeExecutionViewResultBlock()
            {
                Content = "{\n  \"setting\": \"value\",\n  \"debug\": true\n}",
                FileType = FileType.Text,
                NumLines = 4,
                StartLine = 1,
                TotalLines = 4,
            },
            ToolUseID = "srvtoolu_c",
        };

        BetaTextEditorCodeExecutionToolResultBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BetaTextEditorCodeExecutionToolResultBlockContentTest : TestBase
{
    [Fact]
    public void BetaTextEditorCodeExecutionToolResultErrorValidationWorks()
    {
        BetaTextEditorCodeExecutionToolResultBlockContent value =
            new BetaTextEditorCodeExecutionToolResultError()
            {
                ErrorCode = BetaTextEditorCodeExecutionToolResultErrorErrorCode.InvalidToolInput,
                ErrorMessage = "error_message",
            };
        value.Validate();
    }

    [Fact]
    public void BetaTextEditorCodeExecutionViewResultBlockValidationWorks()
    {
        BetaTextEditorCodeExecutionToolResultBlockContent value =
            new BetaTextEditorCodeExecutionViewResultBlock()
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
    public void BetaTextEditorCodeExecutionCreateResultBlockValidationWorks()
    {
        BetaTextEditorCodeExecutionToolResultBlockContent value =
            new BetaTextEditorCodeExecutionCreateResultBlock(false);
        value.Validate();
    }

    [Fact]
    public void BetaTextEditorCodeExecutionStrReplaceResultBlockValidationWorks()
    {
        BetaTextEditorCodeExecutionToolResultBlockContent value =
            new BetaTextEditorCodeExecutionStrReplaceResultBlock()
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
    public void BetaTextEditorCodeExecutionToolResultErrorSerializationRoundtripWorks()
    {
        BetaTextEditorCodeExecutionToolResultBlockContent value =
            new BetaTextEditorCodeExecutionToolResultError()
            {
                ErrorCode = BetaTextEditorCodeExecutionToolResultErrorErrorCode.InvalidToolInput,
                ErrorMessage = "error_message",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaTextEditorCodeExecutionToolResultBlockContent>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaTextEditorCodeExecutionViewResultBlockSerializationRoundtripWorks()
    {
        BetaTextEditorCodeExecutionToolResultBlockContent value =
            new BetaTextEditorCodeExecutionViewResultBlock()
            {
                Content = "{\n  \"setting\": \"value\",\n  \"debug\": true\n}",
                FileType = FileType.Text,
                NumLines = 4,
                StartLine = 1,
                TotalLines = 4,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaTextEditorCodeExecutionToolResultBlockContent>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaTextEditorCodeExecutionCreateResultBlockSerializationRoundtripWorks()
    {
        BetaTextEditorCodeExecutionToolResultBlockContent value =
            new BetaTextEditorCodeExecutionCreateResultBlock(false);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaTextEditorCodeExecutionToolResultBlockContent>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaTextEditorCodeExecutionStrReplaceResultBlockSerializationRoundtripWorks()
    {
        BetaTextEditorCodeExecutionToolResultBlockContent value =
            new BetaTextEditorCodeExecutionStrReplaceResultBlock()
            {
                Lines = ["-  \"debug\": true", "+  \"debug\": false"],
                NewLines = 1,
                NewStart = 3,
                OldLines = 1,
                OldStart = 3,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaTextEditorCodeExecutionToolResultBlockContent>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaTextEditorCodeExecutionToolResultBlockContent value = new(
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

        BetaTextEditorCodeExecutionToolResultBlockContent emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}
