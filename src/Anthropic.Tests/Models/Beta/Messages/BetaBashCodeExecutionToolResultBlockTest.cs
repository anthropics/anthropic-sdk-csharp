using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaBashCodeExecutionToolResultBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaBashCodeExecutionToolResultBlock
        {
            Content = new BetaBashCodeExecutionResultBlock()
            {
                Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
                ReturnCode = 0,
                Stderr = "",
                Stdout = "Wrote 120 rows to report.csv\n",
            },
            ToolUseID = "srvtoolu_c",
        };

        BetaBashCodeExecutionToolResultBlockContent expectedContent =
            new BetaBashCodeExecutionResultBlock()
            {
                Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
                ReturnCode = 0,
                Stderr = "",
                Stdout = "Wrote 120 rows to report.csv\n",
            };
        string expectedToolUseID = "srvtoolu_c";
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "bash_code_execution_tool_result"
        );

        Assert.Equal(expectedContent, model.Content);
        Assert.Equal(expectedToolUseID, model.ToolUseID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaBashCodeExecutionToolResultBlock
        {
            Content = new BetaBashCodeExecutionResultBlock()
            {
                Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
                ReturnCode = 0,
                Stderr = "",
                Stdout = "Wrote 120 rows to report.csv\n",
            },
            ToolUseID = "srvtoolu_c",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaBashCodeExecutionToolResultBlock>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaBashCodeExecutionToolResultBlock
        {
            Content = new BetaBashCodeExecutionResultBlock()
            {
                Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
                ReturnCode = 0,
                Stderr = "",
                Stdout = "Wrote 120 rows to report.csv\n",
            },
            ToolUseID = "srvtoolu_c",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaBashCodeExecutionToolResultBlock>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        BetaBashCodeExecutionToolResultBlockContent expectedContent =
            new BetaBashCodeExecutionResultBlock()
            {
                Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
                ReturnCode = 0,
                Stderr = "",
                Stdout = "Wrote 120 rows to report.csv\n",
            };
        string expectedToolUseID = "srvtoolu_c";
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "bash_code_execution_tool_result"
        );

        Assert.Equal(expectedContent, deserialized.Content);
        Assert.Equal(expectedToolUseID, deserialized.ToolUseID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaBashCodeExecutionToolResultBlock
        {
            Content = new BetaBashCodeExecutionResultBlock()
            {
                Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
                ReturnCode = 0,
                Stderr = "",
                Stdout = "Wrote 120 rows to report.csv\n",
            },
            ToolUseID = "srvtoolu_c",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaBashCodeExecutionToolResultBlock
        {
            Content = new BetaBashCodeExecutionResultBlock()
            {
                Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
                ReturnCode = 0,
                Stderr = "",
                Stdout = "Wrote 120 rows to report.csv\n",
            },
            ToolUseID = "srvtoolu_c",
        };

        BetaBashCodeExecutionToolResultBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BetaBashCodeExecutionToolResultBlockContentTest : TestBase
{
    [Fact]
    public void BetaBashCodeExecutionToolResultErrorValidationWorks()
    {
        BetaBashCodeExecutionToolResultBlockContent value =
            new BetaBashCodeExecutionToolResultError(
                BetaBashCodeExecutionToolResultErrorErrorCode.InvalidToolInput
            );
        value.Validate();
    }

    [Fact]
    public void BetaBashCodeExecutionResultBlockValidationWorks()
    {
        BetaBashCodeExecutionToolResultBlockContent value = new BetaBashCodeExecutionResultBlock()
        {
            Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
            ReturnCode = 0,
            Stderr = "",
            Stdout = "Wrote 120 rows to report.csv\n",
        };
        value.Validate();
    }

    [Fact]
    public void BetaBashCodeExecutionToolResultErrorSerializationRoundtripWorks()
    {
        BetaBashCodeExecutionToolResultBlockContent value =
            new BetaBashCodeExecutionToolResultError(
                BetaBashCodeExecutionToolResultErrorErrorCode.InvalidToolInput
            );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaBashCodeExecutionToolResultBlockContent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaBashCodeExecutionResultBlockSerializationRoundtripWorks()
    {
        BetaBashCodeExecutionToolResultBlockContent value = new BetaBashCodeExecutionResultBlock()
        {
            Content = [new("file_011CNha8iCJcU1wXNR6q4V8w")],
            ReturnCode = 0,
            Stderr = "",
            Stdout = "Wrote 120 rows to report.csv\n",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaBashCodeExecutionToolResultBlockContent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaBashCodeExecutionToolResultBlockContent value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "bash_code_execution_tool_result_error"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "bash_code_execution_tool_result_error"
        );

        Assert.True(JsonElement.DeepEquals(expectedType, value.Type));

        BetaBashCodeExecutionToolResultBlockContent emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}
