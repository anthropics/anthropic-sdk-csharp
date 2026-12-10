using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Messages;

namespace Anthropic.Tests.Models.Messages;

public class CodeExecutionToolResultBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CodeExecutionToolResultBlock
        {
            Content = new CodeExecutionResultBlock()
            {
                Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
                ReturnCode = 0,
                Stderr = "",
                Stdout = "Mean: 5.5\nStandard deviation: 2.87\nSaved histogram.png\n",
            },
            ToolUseID = "srvtoolu_c",
        };

        CodeExecutionToolResultBlockContent expectedContent = new CodeExecutionResultBlock()
        {
            Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
            ReturnCode = 0,
            Stderr = "",
            Stdout = "Mean: 5.5\nStandard deviation: 2.87\nSaved histogram.png\n",
        };
        string expectedToolUseID = "srvtoolu_c";
        JsonElement expectedType = JsonSerializer.SerializeToElement("code_execution_tool_result");

        Assert.Equal(expectedContent, model.Content);
        Assert.Equal(expectedToolUseID, model.ToolUseID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CodeExecutionToolResultBlock
        {
            Content = new CodeExecutionResultBlock()
            {
                Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
                ReturnCode = 0,
                Stderr = "",
                Stdout = "Mean: 5.5\nStandard deviation: 2.87\nSaved histogram.png\n",
            },
            ToolUseID = "srvtoolu_c",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CodeExecutionToolResultBlock>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CodeExecutionToolResultBlock
        {
            Content = new CodeExecutionResultBlock()
            {
                Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
                ReturnCode = 0,
                Stderr = "",
                Stdout = "Mean: 5.5\nStandard deviation: 2.87\nSaved histogram.png\n",
            },
            ToolUseID = "srvtoolu_c",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CodeExecutionToolResultBlock>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        CodeExecutionToolResultBlockContent expectedContent = new CodeExecutionResultBlock()
        {
            Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
            ReturnCode = 0,
            Stderr = "",
            Stdout = "Mean: 5.5\nStandard deviation: 2.87\nSaved histogram.png\n",
        };
        string expectedToolUseID = "srvtoolu_c";
        JsonElement expectedType = JsonSerializer.SerializeToElement("code_execution_tool_result");

        Assert.Equal(expectedContent, deserialized.Content);
        Assert.Equal(expectedToolUseID, deserialized.ToolUseID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CodeExecutionToolResultBlock
        {
            Content = new CodeExecutionResultBlock()
            {
                Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
                ReturnCode = 0,
                Stderr = "",
                Stdout = "Mean: 5.5\nStandard deviation: 2.87\nSaved histogram.png\n",
            },
            ToolUseID = "srvtoolu_c",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CodeExecutionToolResultBlock
        {
            Content = new CodeExecutionResultBlock()
            {
                Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
                ReturnCode = 0,
                Stderr = "",
                Stdout = "Mean: 5.5\nStandard deviation: 2.87\nSaved histogram.png\n",
            },
            ToolUseID = "srvtoolu_c",
        };

        CodeExecutionToolResultBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}
