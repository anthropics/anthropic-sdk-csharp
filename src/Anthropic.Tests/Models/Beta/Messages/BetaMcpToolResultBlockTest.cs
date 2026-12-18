using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaMcpToolResultBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaMcpToolResultBlock
        {
            Content = "string",
            IsError = true,
            ToolUseID = "tool_use_id",
        };

        BetaMcpToolResultBlockContent expectedContent = "string";
        bool expectedIsError = true;
        string expectedToolUseID = "tool_use_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("mcp_tool_result");

        Assert.Equal(expectedContent, model.Content);
        Assert.Equal(expectedIsError, model.IsError);
        Assert.Equal(expectedToolUseID, model.ToolUseID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaMcpToolResultBlock
        {
            Content = "string",
            IsError = true,
            ToolUseID = "tool_use_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaMcpToolResultBlock>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaMcpToolResultBlock
        {
            Content = "string",
            IsError = true,
            ToolUseID = "tool_use_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaMcpToolResultBlock>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        BetaMcpToolResultBlockContent expectedContent = "string";
        bool expectedIsError = true;
        string expectedToolUseID = "tool_use_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("mcp_tool_result");

        Assert.Equal(expectedContent, deserialized.Content);
        Assert.Equal(expectedIsError, deserialized.IsError);
        Assert.Equal(expectedToolUseID, deserialized.ToolUseID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaMcpToolResultBlock
        {
            Content = "string",
            IsError = true,
            ToolUseID = "tool_use_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaMcpToolResultBlock
        {
            Content = "string",
            IsError = true,
            ToolUseID = "tool_use_id",
        };

        BetaMcpToolResultBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BetaMcpToolResultBlockContentTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        BetaMcpToolResultBlockContent value = "string";
        value.Validate();
    }

    [Fact]
    public void BetaMcpToolResultBlockValidationWorks()
    {
        BetaMcpToolResultBlockContent value = new(
            [
                new BetaMcpToolResultContent(
                    new BetaTextBlock()
                    {
                        Citations =
                        [
                            new BetaCitationCharLocation()
                            {
                                CitedText = "The grass is green. The sky is blue.",
                                DocumentIndex = 0,
                                DocumentTitle = "My Document",
                                EndCharIndex = 36,
                                FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                                StartCharIndex = 0,
                            },
                        ],
                        Text = "text",
                    }
                ),
            ]
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        BetaMcpToolResultBlockContent value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaMcpToolResultBlockContent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaMcpToolResultBlockSerializationRoundtripWorks()
    {
        BetaMcpToolResultBlockContent value = new(
            [
                new BetaMcpToolResultContent(
                    new BetaTextBlock()
                    {
                        Citations =
                        [
                            new BetaCitationCharLocation()
                            {
                                CitedText = "The grass is green. The sky is blue.",
                                DocumentIndex = 0,
                                DocumentTitle = "My Document",
                                EndCharIndex = 36,
                                FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                                StartCharIndex = 0,
                            },
                        ],
                        Text = "text",
                    }
                ),
            ]
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaMcpToolResultBlockContent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
