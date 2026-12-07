using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaBashCodeExecutionResultBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaBashCodeExecutionResultBlock
        {
            Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
            ReturnCode = 0,
            Stderr = "",
            Stdout = "Wrote 120 rows to report.csv\n",
        };

        List<BetaBashCodeExecutionOutputBlock> expectedContent =
        [
            new("file_011CNha8iCJcU1wXNR6q4V8w"),
        ];
        long expectedReturnCode = 0;
        string expectedStderr = "";
        string expectedStdout = "Wrote 120 rows to report.csv\n";
        JsonElement expectedType = JsonSerializer.SerializeToElement("bash_code_execution_result");

        Assert.Equal(expectedContent.Count, model.Content.Count);
        for (int i = 0; i < expectedContent.Count; i++)
        {
            Assert.Equal(expectedContent[i], model.Content[i]);
        }
        Assert.Equal(expectedReturnCode, model.ReturnCode);
        Assert.Equal(expectedStderr, model.Stderr);
        Assert.Equal(expectedStdout, model.Stdout);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaBashCodeExecutionResultBlock
        {
            Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
            ReturnCode = 0,
            Stderr = "",
            Stdout = "Wrote 120 rows to report.csv\n",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaBashCodeExecutionResultBlock>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaBashCodeExecutionResultBlock
        {
            Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
            ReturnCode = 0,
            Stderr = "",
            Stdout = "Wrote 120 rows to report.csv\n",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaBashCodeExecutionResultBlock>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<BetaBashCodeExecutionOutputBlock> expectedContent =
        [
            new("file_011CNha8iCJcU1wXNR6q4V8w"),
        ];
        long expectedReturnCode = 0;
        string expectedStderr = "";
        string expectedStdout = "Wrote 120 rows to report.csv\n";
        JsonElement expectedType = JsonSerializer.SerializeToElement("bash_code_execution_result");

        Assert.Equal(expectedContent.Count, deserialized.Content.Count);
        for (int i = 0; i < expectedContent.Count; i++)
        {
            Assert.Equal(expectedContent[i], deserialized.Content[i]);
        }
        Assert.Equal(expectedReturnCode, deserialized.ReturnCode);
        Assert.Equal(expectedStderr, deserialized.Stderr);
        Assert.Equal(expectedStdout, deserialized.Stdout);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaBashCodeExecutionResultBlock
        {
            Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
            ReturnCode = 0,
            Stderr = "",
            Stdout = "Wrote 120 rows to report.csv\n",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaBashCodeExecutionResultBlock
        {
            Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
            ReturnCode = 0,
            Stderr = "",
            Stdout = "Wrote 120 rows to report.csv\n",
        };

        BetaBashCodeExecutionResultBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}
