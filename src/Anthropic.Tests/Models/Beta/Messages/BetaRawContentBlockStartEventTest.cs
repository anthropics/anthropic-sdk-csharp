using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;
using Messages = Anthropic.Models.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaRawContentBlockStartEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaRawContentBlockStartEvent
        {
            ContentBlock = new BetaTextBlock()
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
            },
            Index = 0,
        };

        ContentBlock expectedContentBlock = new BetaTextBlock()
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
        };
        long expectedIndex = 0;
        JsonElement expectedType = JsonSerializer.SerializeToElement("content_block_start");

        Assert.Equal(expectedContentBlock, model.ContentBlock);
        Assert.Equal(expectedIndex, model.Index);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaRawContentBlockStartEvent
        {
            ContentBlock = new BetaTextBlock()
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
            },
            Index = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaRawContentBlockStartEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaRawContentBlockStartEvent
        {
            ContentBlock = new BetaTextBlock()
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
            },
            Index = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaRawContentBlockStartEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ContentBlock expectedContentBlock = new BetaTextBlock()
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
        };
        long expectedIndex = 0;
        JsonElement expectedType = JsonSerializer.SerializeToElement("content_block_start");

        Assert.Equal(expectedContentBlock, deserialized.ContentBlock);
        Assert.Equal(expectedIndex, deserialized.Index);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaRawContentBlockStartEvent
        {
            ContentBlock = new BetaTextBlock()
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
            },
            Index = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaRawContentBlockStartEvent
        {
            ContentBlock = new BetaTextBlock()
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
            },
            Index = 0,
        };

        BetaRawContentBlockStartEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ContentBlockTest : TestBase
{
    [Fact]
    public void BetaTextValidationWorks()
    {
        ContentBlock value = new BetaTextBlock()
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
        };
        value.Validate();
    }

    [Fact]
    public void BetaThinkingValidationWorks()
    {
        ContentBlock value = new BetaThinkingBlock()
        {
            Signature = "signature",
            Thinking = "thinking",
        };
        value.Validate();
    }

    [Fact]
    public void BetaRedactedThinkingValidationWorks()
    {
        ContentBlock value = new BetaRedactedThinkingBlock("data");
        value.Validate();
    }

    [Fact]
    public void BetaToolUseValidationWorks()
    {
        ContentBlock value = new BetaToolUseBlock()
        {
            ID = "id",
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = "x",
            Caller = new BetaDirectCaller(),
            ToolsetName = "toolset_name",
        };
        value.Validate();
    }

    [Fact]
    public void BetaServerToolUseValidationWorks()
    {
        ContentBlock value = new BetaServerToolUseBlock()
        {
            ID = "srvtoolu_c",
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = Name.Advisor,
            Caller = new BetaDirectCaller(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaWebSearchToolResultValidationWorks()
    {
        ContentBlock value = new BetaWebSearchToolResultBlock()
        {
            Content = new(
                [
                    new BetaWebSearchResultBlock()
                    {
                        EncryptedContent =
                            "EqgfCioIARgBIiQ3YTAwMjY1Mi1mZjM5LTQ1NGUtODgxNC1kNjNjNTk1ZWI3Y2M",
                        PageAge = "April 30, 2025",
                        Title = "Claude Shannon - Wikipedia",
                        Url = "https://en.wikipedia.org/wiki/Claude_Shannon",
                    },
                ]
            ),
            ToolUseID = "srvtoolu_c",
            Caller = new BetaDirectCaller(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaWebFetchToolResultValidationWorks()
    {
        ContentBlock value = new BetaWebFetchToolResultBlock()
        {
            Content = new BetaWebFetchBlock()
            {
                Content = new()
                {
                    Citations = new(true),
                    Source = new BetaPlainTextSource(
                        "Claude Shannon was an American mathematician, electrical engineer, and cryptographer known as the father of information theory."
                    ),
                    Title = "Claude Shannon - Wikipedia",
                },
                RetrievedAt = "2025-08-25T10:30:00Z",
                Url = "https://en.wikipedia.org/wiki/Claude_Shannon",
            },
            ToolUseID = "srvtoolu_c",
            Caller = new BetaDirectCaller(),
        };
        value.Validate();
    }

    [Fact]
    public void BetaAdvisorToolResultValidationWorks()
    {
        ContentBlock value = new BetaAdvisorToolResultBlock()
        {
            Content = new BetaAdvisorResultBlock()
            {
                StopReason = "end_turn",
                Text =
                    "Use a channel-based coordination pattern. Close the input channel first, then wait on a WaitGroup so that in-flight work drains before shutdown.",
            },
            ToolUseID = "srvtoolu_c",
        };
        value.Validate();
    }

    [Fact]
    public void BetaCodeExecutionToolResultValidationWorks()
    {
        ContentBlock value = new BetaCodeExecutionToolResultBlock()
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
        value.Validate();
    }

    [Fact]
    public void BetaBashCodeExecutionToolResultValidationWorks()
    {
        ContentBlock value = new BetaBashCodeExecutionToolResultBlock()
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
        value.Validate();
    }

    [Fact]
    public void BetaTextEditorCodeExecutionToolResultValidationWorks()
    {
        ContentBlock value = new BetaTextEditorCodeExecutionToolResultBlock()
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
        value.Validate();
    }

    [Fact]
    public void BetaToolSearchToolResultValidationWorks()
    {
        ContentBlock value = new BetaToolSearchToolResultBlock()
        {
            Content = new BetaToolSearchToolSearchResultBlock([new("get_weather")]),
            ToolUseID = "srvtoolu_c",
        };
        value.Validate();
    }

    [Fact]
    public void BetaMcpToolUseValidationWorks()
    {
        ContentBlock value = new BetaMcpToolUseBlock()
        {
            ID = "id",
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = "name",
            ServerName = "server_name",
        };
        value.Validate();
    }

    [Fact]
    public void BetaMcpToolResultValidationWorks()
    {
        ContentBlock value = new BetaMcpToolResultBlock()
        {
            Content = "string",
            IsError = true,
            ToolUseID = "tool_use_id",
        };
        value.Validate();
    }

    [Fact]
    public void BetaContainerUploadValidationWorks()
    {
        ContentBlock value = new BetaContainerUploadBlock("file_id");
        value.Validate();
    }

    [Fact]
    public void BetaCompactionValidationWorks()
    {
        ContentBlock value = new BetaCompactionBlock()
        {
            Content = "content",
            EncryptedContent = "encrypted_content",
            Signature = "signature",
            ToolChanges =
            [
                new BetaResponseToolAdditionBlock(new BetaResponseToolChangeToolReference("name")),
            ],
        };
        value.Validate();
    }

    [Fact]
    public void BetaFallbackValidationWorks()
    {
        ContentBlock value = new BetaFallbackBlock()
        {
            From = new(Messages::Model.ClaudeFable5_2),
            To = new(Messages::Model.ClaudeFable5_2),
            Trigger = new(BetaFallbackRefusalTriggerCategory.Cyber),
        };
        value.Validate();
    }

    [Fact]
    public void BetaMcpToolListingValidationWorks()
    {
        ContentBlock value = new BetaMcpToolListingBlock()
        {
            McpServerName = "mcp_server_name",
            Tools =
            [
                new()
                {
                    InputSchema = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Name = "name",
                    Description = "description",
                },
            ],
        };
        value.Validate();
    }

    [Fact]
    public void BetaTextSerializationRoundtripWorks()
    {
        ContentBlock value = new BetaTextBlock()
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
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaThinkingSerializationRoundtripWorks()
    {
        ContentBlock value = new BetaThinkingBlock()
        {
            Signature = "signature",
            Thinking = "thinking",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaRedactedThinkingSerializationRoundtripWorks()
    {
        ContentBlock value = new BetaRedactedThinkingBlock("data");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaToolUseSerializationRoundtripWorks()
    {
        ContentBlock value = new BetaToolUseBlock()
        {
            ID = "id",
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = "x",
            Caller = new BetaDirectCaller(),
            ToolsetName = "toolset_name",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaServerToolUseSerializationRoundtripWorks()
    {
        ContentBlock value = new BetaServerToolUseBlock()
        {
            ID = "srvtoolu_c",
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = Name.Advisor,
            Caller = new BetaDirectCaller(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaWebSearchToolResultSerializationRoundtripWorks()
    {
        ContentBlock value = new BetaWebSearchToolResultBlock()
        {
            Content = new(
                [
                    new BetaWebSearchResultBlock()
                    {
                        EncryptedContent =
                            "EqgfCioIARgBIiQ3YTAwMjY1Mi1mZjM5LTQ1NGUtODgxNC1kNjNjNTk1ZWI3Y2M",
                        PageAge = "April 30, 2025",
                        Title = "Claude Shannon - Wikipedia",
                        Url = "https://en.wikipedia.org/wiki/Claude_Shannon",
                    },
                ]
            ),
            ToolUseID = "srvtoolu_c",
            Caller = new BetaDirectCaller(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaWebFetchToolResultSerializationRoundtripWorks()
    {
        ContentBlock value = new BetaWebFetchToolResultBlock()
        {
            Content = new BetaWebFetchBlock()
            {
                Content = new()
                {
                    Citations = new(true),
                    Source = new BetaPlainTextSource(
                        "Claude Shannon was an American mathematician, electrical engineer, and cryptographer known as the father of information theory."
                    ),
                    Title = "Claude Shannon - Wikipedia",
                },
                RetrievedAt = "2025-08-25T10:30:00Z",
                Url = "https://en.wikipedia.org/wiki/Claude_Shannon",
            },
            ToolUseID = "srvtoolu_c",
            Caller = new BetaDirectCaller(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaAdvisorToolResultSerializationRoundtripWorks()
    {
        ContentBlock value = new BetaAdvisorToolResultBlock()
        {
            Content = new BetaAdvisorResultBlock()
            {
                StopReason = "end_turn",
                Text =
                    "Use a channel-based coordination pattern. Close the input channel first, then wait on a WaitGroup so that in-flight work drains before shutdown.",
            },
            ToolUseID = "srvtoolu_c",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCodeExecutionToolResultSerializationRoundtripWorks()
    {
        ContentBlock value = new BetaCodeExecutionToolResultBlock()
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
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaBashCodeExecutionToolResultSerializationRoundtripWorks()
    {
        ContentBlock value = new BetaBashCodeExecutionToolResultBlock()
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
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaTextEditorCodeExecutionToolResultSerializationRoundtripWorks()
    {
        ContentBlock value = new BetaTextEditorCodeExecutionToolResultBlock()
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
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaToolSearchToolResultSerializationRoundtripWorks()
    {
        ContentBlock value = new BetaToolSearchToolResultBlock()
        {
            Content = new BetaToolSearchToolSearchResultBlock([new("get_weather")]),
            ToolUseID = "srvtoolu_c",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaMcpToolUseSerializationRoundtripWorks()
    {
        ContentBlock value = new BetaMcpToolUseBlock()
        {
            ID = "id",
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = "name",
            ServerName = "server_name",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaMcpToolResultSerializationRoundtripWorks()
    {
        ContentBlock value = new BetaMcpToolResultBlock()
        {
            Content = "string",
            IsError = true,
            ToolUseID = "tool_use_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaContainerUploadSerializationRoundtripWorks()
    {
        ContentBlock value = new BetaContainerUploadBlock("file_id");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCompactionSerializationRoundtripWorks()
    {
        ContentBlock value = new BetaCompactionBlock()
        {
            Content = "content",
            EncryptedContent = "encrypted_content",
            Signature = "signature",
            ToolChanges =
            [
                new BetaResponseToolAdditionBlock(new BetaResponseToolChangeToolReference("name")),
            ],
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaFallbackSerializationRoundtripWorks()
    {
        ContentBlock value = new BetaFallbackBlock()
        {
            From = new(Messages::Model.ClaudeFable5_2),
            To = new(Messages::Model.ClaudeFable5_2),
            Trigger = new(BetaFallbackRefusalTriggerCategory.Cyber),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaMcpToolListingSerializationRoundtripWorks()
    {
        ContentBlock value = new BetaMcpToolListingBlock()
        {
            McpServerName = "mcp_server_name",
            Tools =
            [
                new()
                {
                    InputSchema = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Name = "name",
                    Description = "description",
                },
            ],
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaTextTypeWorks()
    {
        ContentBlock value = new BetaTextBlock()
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
        };
        Assert.Equal(ContentBlockType.Text, value.Type.Value());
    }

    [Fact]
    public void BetaThinkingTypeWorks()
    {
        ContentBlock value = new BetaThinkingBlock()
        {
            Signature = "signature",
            Thinking = "thinking",
        };
        Assert.Equal(ContentBlockType.Thinking, value.Type.Value());
    }

    [Fact]
    public void BetaRedactedThinkingTypeWorks()
    {
        ContentBlock value = new BetaRedactedThinkingBlock("data");
        Assert.Equal(ContentBlockType.RedactedThinking, value.Type.Value());
    }

    [Fact]
    public void BetaToolUseTypeWorks()
    {
        ContentBlock value = new BetaToolUseBlock()
        {
            ID = "id",
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = "x",
            Caller = new BetaDirectCaller(),
            ToolsetName = "toolset_name",
        };
        Assert.Equal(ContentBlockType.ToolUse, value.Type.Value());
    }

    [Fact]
    public void BetaServerToolUseTypeWorks()
    {
        ContentBlock value = new BetaServerToolUseBlock()
        {
            ID = "srvtoolu_c",
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = Name.Advisor,
            Caller = new BetaDirectCaller(),
        };
        Assert.Equal(ContentBlockType.ServerToolUse, value.Type.Value());
    }

    [Fact]
    public void BetaWebSearchToolResultTypeWorks()
    {
        ContentBlock value = new BetaWebSearchToolResultBlock()
        {
            Content = new(
                [
                    new BetaWebSearchResultBlock()
                    {
                        EncryptedContent =
                            "EqgfCioIARgBIiQ3YTAwMjY1Mi1mZjM5LTQ1NGUtODgxNC1kNjNjNTk1ZWI3Y2M",
                        PageAge = "April 30, 2025",
                        Title = "Claude Shannon - Wikipedia",
                        Url = "https://en.wikipedia.org/wiki/Claude_Shannon",
                    },
                ]
            ),
            ToolUseID = "srvtoolu_c",
            Caller = new BetaDirectCaller(),
        };
        Assert.Equal(ContentBlockType.WebSearchToolResult, value.Type.Value());
    }

    [Fact]
    public void BetaWebFetchToolResultTypeWorks()
    {
        ContentBlock value = new BetaWebFetchToolResultBlock()
        {
            Content = new BetaWebFetchBlock()
            {
                Content = new()
                {
                    Citations = new(true),
                    Source = new BetaPlainTextSource(
                        "Claude Shannon was an American mathematician, electrical engineer, and cryptographer known as the father of information theory."
                    ),
                    Title = "Claude Shannon - Wikipedia",
                },
                RetrievedAt = "2025-08-25T10:30:00Z",
                Url = "https://en.wikipedia.org/wiki/Claude_Shannon",
            },
            ToolUseID = "srvtoolu_c",
            Caller = new BetaDirectCaller(),
        };
        Assert.Equal(ContentBlockType.WebFetchToolResult, value.Type.Value());
    }

    [Fact]
    public void BetaAdvisorToolResultTypeWorks()
    {
        ContentBlock value = new BetaAdvisorToolResultBlock()
        {
            Content = new BetaAdvisorResultBlock()
            {
                StopReason = "end_turn",
                Text =
                    "Use a channel-based coordination pattern. Close the input channel first, then wait on a WaitGroup so that in-flight work drains before shutdown.",
            },
            ToolUseID = "srvtoolu_c",
        };
        Assert.Equal(ContentBlockType.AdvisorToolResult, value.Type.Value());
    }

    [Fact]
    public void BetaCodeExecutionToolResultTypeWorks()
    {
        ContentBlock value = new BetaCodeExecutionToolResultBlock()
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
        Assert.Equal(ContentBlockType.CodeExecutionToolResult, value.Type.Value());
    }

    [Fact]
    public void BetaBashCodeExecutionToolResultTypeWorks()
    {
        ContentBlock value = new BetaBashCodeExecutionToolResultBlock()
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
        Assert.Equal(ContentBlockType.BashCodeExecutionToolResult, value.Type.Value());
    }

    [Fact]
    public void BetaTextEditorCodeExecutionToolResultTypeWorks()
    {
        ContentBlock value = new BetaTextEditorCodeExecutionToolResultBlock()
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
        Assert.Equal(ContentBlockType.TextEditorCodeExecutionToolResult, value.Type.Value());
    }

    [Fact]
    public void BetaToolSearchToolResultTypeWorks()
    {
        ContentBlock value = new BetaToolSearchToolResultBlock()
        {
            Content = new BetaToolSearchToolSearchResultBlock([new("get_weather")]),
            ToolUseID = "srvtoolu_c",
        };
        Assert.Equal(ContentBlockType.ToolSearchToolResult, value.Type.Value());
    }

    [Fact]
    public void BetaMcpToolUseTypeWorks()
    {
        ContentBlock value = new BetaMcpToolUseBlock()
        {
            ID = "id",
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = "name",
            ServerName = "server_name",
        };
        Assert.Equal(ContentBlockType.McpToolUse, value.Type.Value());
    }

    [Fact]
    public void BetaMcpToolResultTypeWorks()
    {
        ContentBlock value = new BetaMcpToolResultBlock()
        {
            Content = "string",
            IsError = true,
            ToolUseID = "tool_use_id",
        };
        Assert.Equal(ContentBlockType.McpToolResult, value.Type.Value());
    }

    [Fact]
    public void BetaContainerUploadTypeWorks()
    {
        ContentBlock value = new BetaContainerUploadBlock("file_id");
        Assert.Equal(ContentBlockType.ContainerUpload, value.Type.Value());
    }

    [Fact]
    public void BetaCompactionTypeWorks()
    {
        ContentBlock value = new BetaCompactionBlock()
        {
            Content = "content",
            EncryptedContent = "encrypted_content",
            Signature = "signature",
            ToolChanges =
            [
                new BetaResponseToolAdditionBlock(new BetaResponseToolChangeToolReference("name")),
            ],
        };
        Assert.Equal(ContentBlockType.Compaction, value.Type.Value());
    }

    [Fact]
    public void BetaFallbackTypeWorks()
    {
        ContentBlock value = new BetaFallbackBlock()
        {
            From = new(Messages::Model.ClaudeFable5_2),
            To = new(Messages::Model.ClaudeFable5_2),
            Trigger = new(BetaFallbackRefusalTriggerCategory.Cyber),
        };
        Assert.Equal(ContentBlockType.Fallback, value.Type.Value());
    }

    [Fact]
    public void BetaMcpToolListingTypeWorks()
    {
        ContentBlock value = new BetaMcpToolListingBlock()
        {
            McpServerName = "mcp_server_name",
            Tools =
            [
                new()
                {
                    InputSchema = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Name = "name",
                    Description = "description",
                },
            ],
        };
        Assert.Equal(ContentBlockType.McpToolListing, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        ContentBlock value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "text",
                  "signature": "signature",
                  "id": "id",
                  "tool_use_id": "srvtoolu_c"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, ContentBlockType> expectedType = ContentBlockType.Text;
        string expectedSignature = "signature";
        string expectedID = "id";
        string expectedToolUseID = "srvtoolu_c";

        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedSignature, value.Signature);
        Assert.Equal(expectedID, value.ID);
        Assert.Equal(expectedToolUseID, value.ToolUseID);

        ContentBlock emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.Signature);
        Assert.Null(emptyValue.ID);
        Assert.Null(emptyValue.ToolUseID);

        ContentBlock mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "signature": [
                    "invalid"
                  ],
                  "id": [
                    "invalid"
                  ],
                  "tool_use_id": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Null(mismatchedValue.Signature);
        Assert.Null(mismatchedValue.ID);
        Assert.Null(mismatchedValue.ToolUseID);
    }
}

public class ContentBlockTypeTest : TestBase
{
    [Theory]
    [InlineData(ContentBlockType.Text)]
    [InlineData(ContentBlockType.Thinking)]
    [InlineData(ContentBlockType.RedactedThinking)]
    [InlineData(ContentBlockType.ToolUse)]
    [InlineData(ContentBlockType.ServerToolUse)]
    [InlineData(ContentBlockType.WebSearchToolResult)]
    [InlineData(ContentBlockType.WebFetchToolResult)]
    [InlineData(ContentBlockType.AdvisorToolResult)]
    [InlineData(ContentBlockType.CodeExecutionToolResult)]
    [InlineData(ContentBlockType.BashCodeExecutionToolResult)]
    [InlineData(ContentBlockType.TextEditorCodeExecutionToolResult)]
    [InlineData(ContentBlockType.ToolSearchToolResult)]
    [InlineData(ContentBlockType.McpToolUse)]
    [InlineData(ContentBlockType.McpToolResult)]
    [InlineData(ContentBlockType.ContainerUpload)]
    [InlineData(ContentBlockType.Compaction)]
    [InlineData(ContentBlockType.Fallback)]
    [InlineData(ContentBlockType.McpToolListing)]
    public void Validation_Works(ContentBlockType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ContentBlockType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ContentBlockType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ContentBlockType.Text, 0, "text")]
    [InlineData(ContentBlockType.Thinking, 1, "thinking")]
    [InlineData(ContentBlockType.RedactedThinking, 2, "redacted_thinking")]
    [InlineData(ContentBlockType.ToolUse, 3, "tool_use")]
    [InlineData(ContentBlockType.ServerToolUse, 4, "server_tool_use")]
    [InlineData(ContentBlockType.WebSearchToolResult, 5, "web_search_tool_result")]
    [InlineData(ContentBlockType.WebFetchToolResult, 6, "web_fetch_tool_result")]
    [InlineData(ContentBlockType.AdvisorToolResult, 7, "advisor_tool_result")]
    [InlineData(ContentBlockType.CodeExecutionToolResult, 8, "code_execution_tool_result")]
    [InlineData(ContentBlockType.BashCodeExecutionToolResult, 9, "bash_code_execution_tool_result")]
    [InlineData(
        ContentBlockType.TextEditorCodeExecutionToolResult,
        10,
        "text_editor_code_execution_tool_result"
    )]
    [InlineData(ContentBlockType.ToolSearchToolResult, 11, "tool_search_tool_result")]
    [InlineData(ContentBlockType.McpToolUse, 12, "mcp_tool_use")]
    [InlineData(ContentBlockType.McpToolResult, 13, "mcp_tool_result")]
    [InlineData(ContentBlockType.ContainerUpload, 14, "container_upload")]
    [InlineData(ContentBlockType.Compaction, 15, "compaction")]
    [InlineData(ContentBlockType.Fallback, 16, "fallback")]
    [InlineData(ContentBlockType.McpToolListing, 17, "mcp_tool_listing")]
    public void EnumMemberSerializationRoundtrip_Works(
        ContentBlockType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ContentBlockType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ContentBlockType>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, ContentBlockType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ContentBlockType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
