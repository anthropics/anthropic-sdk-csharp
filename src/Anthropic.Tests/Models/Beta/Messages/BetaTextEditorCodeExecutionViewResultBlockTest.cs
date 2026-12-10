using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaTextEditorCodeExecutionViewResultBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaTextEditorCodeExecutionViewResultBlock
        {
            Content = "{\n  \"setting\": \"value\",\n  \"debug\": true\n}",
            FileType = FileType.Text,
            NumLines = 4,
            StartLine = 1,
            TotalLines = 4,
        };

        string expectedContent = "{\n  \"setting\": \"value\",\n  \"debug\": true\n}";
        ApiEnum<string, FileType> expectedFileType = FileType.Text;
        long expectedNumLines = 4;
        long expectedStartLine = 1;
        long expectedTotalLines = 4;
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "text_editor_code_execution_view_result"
        );

        Assert.Equal(expectedContent, model.Content);
        Assert.Equal(expectedFileType, model.FileType);
        Assert.Equal(expectedNumLines, model.NumLines);
        Assert.Equal(expectedStartLine, model.StartLine);
        Assert.Equal(expectedTotalLines, model.TotalLines);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaTextEditorCodeExecutionViewResultBlock
        {
            Content = "{\n  \"setting\": \"value\",\n  \"debug\": true\n}",
            FileType = FileType.Text,
            NumLines = 4,
            StartLine = 1,
            TotalLines = 4,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaTextEditorCodeExecutionViewResultBlock>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaTextEditorCodeExecutionViewResultBlock
        {
            Content = "{\n  \"setting\": \"value\",\n  \"debug\": true\n}",
            FileType = FileType.Text,
            NumLines = 4,
            StartLine = 1,
            TotalLines = 4,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaTextEditorCodeExecutionViewResultBlock>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedContent = "{\n  \"setting\": \"value\",\n  \"debug\": true\n}";
        ApiEnum<string, FileType> expectedFileType = FileType.Text;
        long expectedNumLines = 4;
        long expectedStartLine = 1;
        long expectedTotalLines = 4;
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "text_editor_code_execution_view_result"
        );

        Assert.Equal(expectedContent, deserialized.Content);
        Assert.Equal(expectedFileType, deserialized.FileType);
        Assert.Equal(expectedNumLines, deserialized.NumLines);
        Assert.Equal(expectedStartLine, deserialized.StartLine);
        Assert.Equal(expectedTotalLines, deserialized.TotalLines);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaTextEditorCodeExecutionViewResultBlock
        {
            Content = "{\n  \"setting\": \"value\",\n  \"debug\": true\n}",
            FileType = FileType.Text,
            NumLines = 4,
            StartLine = 1,
            TotalLines = 4,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaTextEditorCodeExecutionViewResultBlock
        {
            Content = "{\n  \"setting\": \"value\",\n  \"debug\": true\n}",
            FileType = FileType.Text,
            NumLines = 4,
            StartLine = 1,
            TotalLines = 4,
        };

        BetaTextEditorCodeExecutionViewResultBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class FileTypeTest : TestBase
{
    [Theory]
    [InlineData(FileType.Text)]
    [InlineData(FileType.Image)]
    [InlineData(FileType.Pdf)]
    public void Validation_Works(FileType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, FileType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, FileType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(FileType.Text, 0, "text")]
    [InlineData(FileType.Image, 1, "image")]
    [InlineData(FileType.Pdf, 2, "pdf")]
    public void EnumMemberSerializationRoundtrip_Works(
        FileType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, FileType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, FileType>>(
            apiJson,
            ModelBase.SerializerOptions
        );

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, FileType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, FileType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
