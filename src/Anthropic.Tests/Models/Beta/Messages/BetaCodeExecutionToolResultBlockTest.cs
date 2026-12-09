using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaCodeExecutionToolResultBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaCodeExecutionToolResultBlock
        {
            Content = new BetaCodeExecutionResultBlock()
            {
                Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
                ReturnCode = 0,
                Stderr = "",
                Stdout = "Mean: 5.5\nStandard deviation: 2.87\nSaved histogram.png\n",
            },
            ToolUseID = "srvtoolu_c",
        };

        BetaCodeExecutionToolResultBlockContent expectedContent = new BetaCodeExecutionResultBlock()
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
        var model = new BetaCodeExecutionToolResultBlock
        {
            Content = new BetaCodeExecutionResultBlock()
            {
                Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
                ReturnCode = 0,
                Stderr = "",
                Stdout = "Mean: 5.5\nStandard deviation: 2.87\nSaved histogram.png\n",
            },
            ToolUseID = "srvtoolu_c",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaCodeExecutionToolResultBlock>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaCodeExecutionToolResultBlock
        {
            Content = new BetaCodeExecutionResultBlock()
            {
                Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
                ReturnCode = 0,
                Stderr = "",
                Stdout = "Mean: 5.5\nStandard deviation: 2.87\nSaved histogram.png\n",
            },
            ToolUseID = "srvtoolu_c",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaCodeExecutionToolResultBlock>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        BetaCodeExecutionToolResultBlockContent expectedContent = new BetaCodeExecutionResultBlock()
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
        var model = new BetaCodeExecutionToolResultBlock
        {
            Content = new BetaCodeExecutionResultBlock()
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
        var model = new BetaCodeExecutionToolResultBlock
        {
            Content = new BetaCodeExecutionResultBlock()
            {
                Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
                ReturnCode = 0,
                Stderr = "",
                Stdout = "Mean: 5.5\nStandard deviation: 2.87\nSaved histogram.png\n",
            },
            ToolUseID = "srvtoolu_c",
        };

        BetaCodeExecutionToolResultBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}
