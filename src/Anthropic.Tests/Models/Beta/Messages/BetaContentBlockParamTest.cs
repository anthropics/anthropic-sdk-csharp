using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;
using Messages = Anthropic.Models.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaContentBlockParamTest : TestBase
{
    [Fact]
    public void TextValidationWorks()
    {
        BetaContentBlockParam value = new BetaTextBlockParam()
        {
            Text = "x",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations =
            [
                new BetaCitationCharLocationParam()
                {
                    CitedText = "The grass is green. The sky is blue.",
                    DocumentIndex = 0,
                    DocumentTitle = "x",
                    EndCharIndex = 0,
                    StartCharIndex = 0,
                },
            ],
        };
        value.Validate();
    }

    [Fact]
    public void ImageValidationWorks()
    {
        BetaContentBlockParam value = new BetaImageBlockParam()
        {
            Source = new BetaBase64ImageSource()
            {
                Data = "U3RhaW5sZXNzIHJvY2tz",
                MediaType = MediaType.ImageJpeg,
            },
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Transformations = new() { OversizedImage = OversizedImage.Downsize },
        };
        value.Validate();
    }

    [Fact]
    public void RequestDocumentBlockValidationWorks()
    {
        BetaContentBlockParam value = new BetaRequestDocumentBlock()
        {
            Source = new BetaBase64PdfSource("U3RhaW5sZXNzIHJvY2tz"),
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            Context = "x",
            Title = "x",
        };
        value.Validate();
    }

    [Fact]
    public void SearchResultValidationWorks()
    {
        BetaContentBlockParam value = new BetaSearchResultBlockParam()
        {
            Content =
            [
                new()
                {
                    Text = "x",
                    CacheControl = new() { Ttl = Ttl.Ttl5m },
                    Citations =
                    [
                        new BetaCitationCharLocationParam()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "x",
                            EndCharIndex = 0,
                            StartCharIndex = 0,
                        },
                    ],
                },
            ],
            Source = "source",
            Title = "title",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
        };
        value.Validate();
    }

    [Fact]
    public void ThinkingValidationWorks()
    {
        BetaContentBlockParam value = new BetaThinkingBlockParam()
        {
            Signature = "signature",
            Thinking = "thinking",
        };
        value.Validate();
    }

    [Fact]
    public void RedactedThinkingValidationWorks()
    {
        BetaContentBlockParam value = new BetaRedactedThinkingBlockParam("data");
        value.Validate();
    }

    [Fact]
    public void ToolUseValidationWorks()
    {
        BetaContentBlockParam value = new BetaToolUseBlockParam()
        {
            ID = "id",
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = "x",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Caller = new BetaDirectCaller(),
            ToolsetName = "toolset_name",
        };
        value.Validate();
    }

    [Fact]
    public void ToolResultValidationWorks()
    {
        BetaContentBlockParam value = new BetaToolResultBlockParam()
        {
            ToolUseID = "tool_use_id",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Content = "string",
            IsError = true,
            Status = BetaToolResultBlockParamStatus.Running,
            ToolsetName = "toolset_name",
        };
        value.Validate();
    }

    [Fact]
    public void ServerToolUseValidationWorks()
    {
        BetaContentBlockParam value = new BetaServerToolUseBlockParam()
        {
            ID = "srvtoolu_c",
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = BetaServerToolUseBlockParamName.Advisor,
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Caller = new BetaDirectCaller(),
        };
        value.Validate();
    }

    [Fact]
    public void WebSearchToolResultValidationWorks()
    {
        BetaContentBlockParam value = new BetaWebSearchToolResultBlockParam()
        {
            Content = new(
                [
                    new BetaWebSearchResultBlockParam()
                    {
                        EncryptedContent = "encrypted_content",
                        Title = "title",
                        Url = "url",
                        PageAge = "page_age",
                    },
                ]
            ),
            ToolUseID = "srvtoolu_c",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Caller = new BetaDirectCaller(),
        };
        value.Validate();
    }

    [Fact]
    public void WebFetchToolResultValidationWorks()
    {
        BetaContentBlockParam value = new BetaWebFetchToolResultBlockParam()
        {
            Content = new BetaWebFetchToolResultErrorBlockParam(
                BetaWebFetchToolResultErrorCode.InvalidToolInput
            ),
            ToolUseID = "srvtoolu_c",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Caller = new BetaDirectCaller(),
        };
        value.Validate();
    }

    [Fact]
    public void AdvisorToolResultValidationWorks()
    {
        BetaContentBlockParam value = new BetaAdvisorToolResultBlockParam()
        {
            Content = new BetaAdvisorToolResultErrorParam(
                BetaAdvisorToolResultErrorParamErrorCode.MaxUsesExceeded
            ),
            ToolUseID = "srvtoolu_c",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        value.Validate();
    }

    [Fact]
    public void CodeExecutionToolResultValidationWorks()
    {
        BetaContentBlockParam value = new BetaCodeExecutionToolResultBlockParam()
        {
            Content = new BetaCodeExecutionToolResultErrorParam(
                BetaCodeExecutionToolResultErrorCode.InvalidToolInput
            ),
            ToolUseID = "srvtoolu_c",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        value.Validate();
    }

    [Fact]
    public void BashCodeExecutionToolResultValidationWorks()
    {
        BetaContentBlockParam value = new BetaBashCodeExecutionToolResultBlockParam()
        {
            Content = new BetaBashCodeExecutionToolResultErrorParam(
                BetaBashCodeExecutionToolResultErrorParamErrorCode.InvalidToolInput
            ),
            ToolUseID = "srvtoolu_c",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        value.Validate();
    }

    [Fact]
    public void TextEditorCodeExecutionToolResultValidationWorks()
    {
        BetaContentBlockParam value = new BetaTextEditorCodeExecutionToolResultBlockParam()
        {
            Content = new BetaTextEditorCodeExecutionToolResultErrorParam()
            {
                ErrorCode =
                    BetaTextEditorCodeExecutionToolResultErrorParamErrorCode.InvalidToolInput,
                ErrorMessage = "error_message",
            },
            ToolUseID = "srvtoolu_c",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        value.Validate();
    }

    [Fact]
    public void ToolSearchToolResultValidationWorks()
    {
        BetaContentBlockParam value = new BetaToolSearchToolResultBlockParam()
        {
            Content = new BetaToolSearchToolResultErrorParam()
            {
                ErrorCode = BetaToolSearchToolResultErrorParamErrorCode.InvalidToolInput,
                ErrorMessage = "error_message",
            },
            ToolUseID = "srvtoolu_c",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        value.Validate();
    }

    [Fact]
    public void McpToolUseValidationWorks()
    {
        BetaContentBlockParam value = new BetaMcpToolUseBlockParam()
        {
            ID = "id",
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = "name",
            ServerName = "server_name",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        value.Validate();
    }

    [Fact]
    public void RequestMcpToolResultValidationWorks()
    {
        BetaContentBlockParam value = new BetaRequestMcpToolResultBlockParam()
        {
            ToolUseID = "tool_use_id",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Content = "string",
            IsError = true,
        };
        value.Validate();
    }

    [Fact]
    public void ContainerUploadValidationWorks()
    {
        BetaContentBlockParam value = new BetaContainerUploadBlockParam()
        {
            FileID = "file_id",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        value.Validate();
    }

    [Fact]
    public void CompactionValidationWorks()
    {
        BetaContentBlockParam value = new BetaCompactionBlockParam()
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Content = "content",
            EncryptedContent = "encrypted_content",
            Signature = "signature",
            ToolChanges =
            [
                new BetaRequestToolAdditionBlock()
                {
                    Tool = new BetaToolChangeToolReference("name"),
                    CacheControl = new() { Ttl = Ttl.Ttl5m },
                },
            ],
        };
        value.Validate();
    }

    [Fact]
    public void RequestToolAdditionBlockValidationWorks()
    {
        BetaContentBlockParam value = new BetaRequestToolAdditionBlock()
        {
            Tool = new BetaToolChangeToolReference("name"),
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        value.Validate();
    }

    [Fact]
    public void RequestToolRemovalBlockValidationWorks()
    {
        BetaContentBlockParam value = new BetaRequestToolRemovalBlock()
        {
            Tool = new BetaToolChangeToolReference("name"),
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        value.Validate();
    }

    [Fact]
    public void McpToolListingValidationWorks()
    {
        BetaContentBlockParam value = new BetaMcpToolListingBlockParam()
        {
            McpServerName = "x",
            Tools =
            [
                new()
                {
                    InputSchema = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Name = "x",
                    Description = "description",
                },
            ],
        };
        value.Validate();
    }

    [Fact]
    public void FallbackValidationWorks()
    {
        BetaContentBlockParam value = new BetaFallbackBlockParam()
        {
            From = new(Messages::Model.ClaudeFable5_2),
            To = new(Messages::Model.ClaudeFable5_2),
            Trigger = JsonSerializer.Deserialize<JsonElement>("{}"),
        };
        value.Validate();
    }

    [Fact]
    public void TextSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaTextBlockParam()
        {
            Text = "x",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations =
            [
                new BetaCitationCharLocationParam()
                {
                    CitedText = "The grass is green. The sky is blue.",
                    DocumentIndex = 0,
                    DocumentTitle = "x",
                    EndCharIndex = 0,
                    StartCharIndex = 0,
                },
            ],
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ImageSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaImageBlockParam()
        {
            Source = new BetaBase64ImageSource()
            {
                Data = "U3RhaW5sZXNzIHJvY2tz",
                MediaType = MediaType.ImageJpeg,
            },
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Transformations = new() { OversizedImage = OversizedImage.Downsize },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RequestDocumentBlockSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaRequestDocumentBlock()
        {
            Source = new BetaBase64PdfSource("U3RhaW5sZXNzIHJvY2tz"),
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            Context = "x",
            Title = "x",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SearchResultSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaSearchResultBlockParam()
        {
            Content =
            [
                new()
                {
                    Text = "x",
                    CacheControl = new() { Ttl = Ttl.Ttl5m },
                    Citations =
                    [
                        new BetaCitationCharLocationParam()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "x",
                            EndCharIndex = 0,
                            StartCharIndex = 0,
                        },
                    ],
                },
            ],
            Source = "source",
            Title = "title",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ThinkingSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaThinkingBlockParam()
        {
            Signature = "signature",
            Thinking = "thinking",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RedactedThinkingSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaRedactedThinkingBlockParam("data");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ToolUseSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaToolUseBlockParam()
        {
            ID = "id",
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = "x",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Caller = new BetaDirectCaller(),
            ToolsetName = "toolset_name",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ToolResultSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaToolResultBlockParam()
        {
            ToolUseID = "tool_use_id",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Content = "string",
            IsError = true,
            Status = BetaToolResultBlockParamStatus.Running,
            ToolsetName = "toolset_name",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ServerToolUseSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaServerToolUseBlockParam()
        {
            ID = "srvtoolu_c",
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = BetaServerToolUseBlockParamName.Advisor,
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Caller = new BetaDirectCaller(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WebSearchToolResultSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaWebSearchToolResultBlockParam()
        {
            Content = new(
                [
                    new BetaWebSearchResultBlockParam()
                    {
                        EncryptedContent = "encrypted_content",
                        Title = "title",
                        Url = "url",
                        PageAge = "page_age",
                    },
                ]
            ),
            ToolUseID = "srvtoolu_c",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Caller = new BetaDirectCaller(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WebFetchToolResultSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaWebFetchToolResultBlockParam()
        {
            Content = new BetaWebFetchToolResultErrorBlockParam(
                BetaWebFetchToolResultErrorCode.InvalidToolInput
            ),
            ToolUseID = "srvtoolu_c",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Caller = new BetaDirectCaller(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AdvisorToolResultSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaAdvisorToolResultBlockParam()
        {
            Content = new BetaAdvisorToolResultErrorParam(
                BetaAdvisorToolResultErrorParamErrorCode.MaxUsesExceeded
            ),
            ToolUseID = "srvtoolu_c",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CodeExecutionToolResultSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaCodeExecutionToolResultBlockParam()
        {
            Content = new BetaCodeExecutionToolResultErrorParam(
                BetaCodeExecutionToolResultErrorCode.InvalidToolInput
            ),
            ToolUseID = "srvtoolu_c",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BashCodeExecutionToolResultSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaBashCodeExecutionToolResultBlockParam()
        {
            Content = new BetaBashCodeExecutionToolResultErrorParam(
                BetaBashCodeExecutionToolResultErrorParamErrorCode.InvalidToolInput
            ),
            ToolUseID = "srvtoolu_c",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TextEditorCodeExecutionToolResultSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaTextEditorCodeExecutionToolResultBlockParam()
        {
            Content = new BetaTextEditorCodeExecutionToolResultErrorParam()
            {
                ErrorCode =
                    BetaTextEditorCodeExecutionToolResultErrorParamErrorCode.InvalidToolInput,
                ErrorMessage = "error_message",
            },
            ToolUseID = "srvtoolu_c",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ToolSearchToolResultSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaToolSearchToolResultBlockParam()
        {
            Content = new BetaToolSearchToolResultErrorParam()
            {
                ErrorCode = BetaToolSearchToolResultErrorParamErrorCode.InvalidToolInput,
                ErrorMessage = "error_message",
            },
            ToolUseID = "srvtoolu_c",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void McpToolUseSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaMcpToolUseBlockParam()
        {
            ID = "id",
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = "name",
            ServerName = "server_name",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RequestMcpToolResultSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaRequestMcpToolResultBlockParam()
        {
            ToolUseID = "tool_use_id",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Content = "string",
            IsError = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ContainerUploadSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaContainerUploadBlockParam()
        {
            FileID = "file_id",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CompactionSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaCompactionBlockParam()
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Content = "content",
            EncryptedContent = "encrypted_content",
            Signature = "signature",
            ToolChanges =
            [
                new BetaRequestToolAdditionBlock()
                {
                    Tool = new BetaToolChangeToolReference("name"),
                    CacheControl = new() { Ttl = Ttl.Ttl5m },
                },
            ],
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RequestToolAdditionBlockSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaRequestToolAdditionBlock()
        {
            Tool = new BetaToolChangeToolReference("name"),
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RequestToolRemovalBlockSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaRequestToolRemovalBlock()
        {
            Tool = new BetaToolChangeToolReference("name"),
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void McpToolListingSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaMcpToolListingBlockParam()
        {
            McpServerName = "x",
            Tools =
            [
                new()
                {
                    InputSchema = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Name = "x",
                    Description = "description",
                },
            ],
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void FallbackSerializationRoundtripWorks()
    {
        BetaContentBlockParam value = new BetaFallbackBlockParam()
        {
            From = new(Messages::Model.ClaudeFable5_2),
            To = new(Messages::Model.ClaudeFable5_2),
            Trigger = JsonSerializer.Deserialize<JsonElement>("{}"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaContentBlockParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TextTypeWorks()
    {
        BetaContentBlockParam value = new BetaTextBlockParam()
        {
            Text = "x",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations =
            [
                new BetaCitationCharLocationParam()
                {
                    CitedText = "The grass is green. The sky is blue.",
                    DocumentIndex = 0,
                    DocumentTitle = "x",
                    EndCharIndex = 0,
                    StartCharIndex = 0,
                },
            ],
        };
        Assert.Equal(BetaContentBlockParamType.Text, value.Type.Value());
    }

    [Fact]
    public void ImageTypeWorks()
    {
        BetaContentBlockParam value = new BetaImageBlockParam()
        {
            Source = new BetaBase64ImageSource()
            {
                Data = "U3RhaW5sZXNzIHJvY2tz",
                MediaType = MediaType.ImageJpeg,
            },
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Transformations = new() { OversizedImage = OversizedImage.Downsize },
        };
        Assert.Equal(BetaContentBlockParamType.Image, value.Type.Value());
    }

    [Fact]
    public void RequestDocumentBlockTypeWorks()
    {
        BetaContentBlockParam value = new BetaRequestDocumentBlock()
        {
            Source = new BetaBase64PdfSource("U3RhaW5sZXNzIHJvY2tz"),
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            Context = "x",
            Title = "x",
        };
        Assert.Equal(BetaContentBlockParamType.Document, value.Type.Value());
    }

    [Fact]
    public void SearchResultTypeWorks()
    {
        BetaContentBlockParam value = new BetaSearchResultBlockParam()
        {
            Content =
            [
                new()
                {
                    Text = "x",
                    CacheControl = new() { Ttl = Ttl.Ttl5m },
                    Citations =
                    [
                        new BetaCitationCharLocationParam()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "x",
                            EndCharIndex = 0,
                            StartCharIndex = 0,
                        },
                    ],
                },
            ],
            Source = "source",
            Title = "title",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
        };
        Assert.Equal(BetaContentBlockParamType.SearchResult, value.Type.Value());
    }

    [Fact]
    public void ThinkingTypeWorks()
    {
        BetaContentBlockParam value = new BetaThinkingBlockParam()
        {
            Signature = "signature",
            Thinking = "thinking",
        };
        Assert.Equal(BetaContentBlockParamType.Thinking, value.Type.Value());
    }

    [Fact]
    public void RedactedThinkingTypeWorks()
    {
        BetaContentBlockParam value = new BetaRedactedThinkingBlockParam("data");
        Assert.Equal(BetaContentBlockParamType.RedactedThinking, value.Type.Value());
    }

    [Fact]
    public void ToolUseTypeWorks()
    {
        BetaContentBlockParam value = new BetaToolUseBlockParam()
        {
            ID = "id",
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = "x",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Caller = new BetaDirectCaller(),
            ToolsetName = "toolset_name",
        };
        Assert.Equal(BetaContentBlockParamType.ToolUse, value.Type.Value());
    }

    [Fact]
    public void ToolResultTypeWorks()
    {
        BetaContentBlockParam value = new BetaToolResultBlockParam()
        {
            ToolUseID = "tool_use_id",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Content = "string",
            IsError = true,
            Status = BetaToolResultBlockParamStatus.Running,
            ToolsetName = "toolset_name",
        };
        Assert.Equal(BetaContentBlockParamType.ToolResult, value.Type.Value());
    }

    [Fact]
    public void ServerToolUseTypeWorks()
    {
        BetaContentBlockParam value = new BetaServerToolUseBlockParam()
        {
            ID = "srvtoolu_c",
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = BetaServerToolUseBlockParamName.Advisor,
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Caller = new BetaDirectCaller(),
        };
        Assert.Equal(BetaContentBlockParamType.ServerToolUse, value.Type.Value());
    }

    [Fact]
    public void WebSearchToolResultTypeWorks()
    {
        BetaContentBlockParam value = new BetaWebSearchToolResultBlockParam()
        {
            Content = new(
                [
                    new BetaWebSearchResultBlockParam()
                    {
                        EncryptedContent = "encrypted_content",
                        Title = "title",
                        Url = "url",
                        PageAge = "page_age",
                    },
                ]
            ),
            ToolUseID = "srvtoolu_c",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Caller = new BetaDirectCaller(),
        };
        Assert.Equal(BetaContentBlockParamType.WebSearchToolResult, value.Type.Value());
    }

    [Fact]
    public void WebFetchToolResultTypeWorks()
    {
        BetaContentBlockParam value = new BetaWebFetchToolResultBlockParam()
        {
            Content = new BetaWebFetchToolResultErrorBlockParam(
                BetaWebFetchToolResultErrorCode.InvalidToolInput
            ),
            ToolUseID = "srvtoolu_c",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Caller = new BetaDirectCaller(),
        };
        Assert.Equal(BetaContentBlockParamType.WebFetchToolResult, value.Type.Value());
    }

    [Fact]
    public void AdvisorToolResultTypeWorks()
    {
        BetaContentBlockParam value = new BetaAdvisorToolResultBlockParam()
        {
            Content = new BetaAdvisorToolResultErrorParam(
                BetaAdvisorToolResultErrorParamErrorCode.MaxUsesExceeded
            ),
            ToolUseID = "srvtoolu_c",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        Assert.Equal(BetaContentBlockParamType.AdvisorToolResult, value.Type.Value());
    }

    [Fact]
    public void CodeExecutionToolResultTypeWorks()
    {
        BetaContentBlockParam value = new BetaCodeExecutionToolResultBlockParam()
        {
            Content = new BetaCodeExecutionToolResultErrorParam(
                BetaCodeExecutionToolResultErrorCode.InvalidToolInput
            ),
            ToolUseID = "srvtoolu_c",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        Assert.Equal(BetaContentBlockParamType.CodeExecutionToolResult, value.Type.Value());
    }

    [Fact]
    public void BashCodeExecutionToolResultTypeWorks()
    {
        BetaContentBlockParam value = new BetaBashCodeExecutionToolResultBlockParam()
        {
            Content = new BetaBashCodeExecutionToolResultErrorParam(
                BetaBashCodeExecutionToolResultErrorParamErrorCode.InvalidToolInput
            ),
            ToolUseID = "srvtoolu_c",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        Assert.Equal(BetaContentBlockParamType.BashCodeExecutionToolResult, value.Type.Value());
    }

    [Fact]
    public void TextEditorCodeExecutionToolResultTypeWorks()
    {
        BetaContentBlockParam value = new BetaTextEditorCodeExecutionToolResultBlockParam()
        {
            Content = new BetaTextEditorCodeExecutionToolResultErrorParam()
            {
                ErrorCode =
                    BetaTextEditorCodeExecutionToolResultErrorParamErrorCode.InvalidToolInput,
                ErrorMessage = "error_message",
            },
            ToolUseID = "srvtoolu_c",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        Assert.Equal(
            BetaContentBlockParamType.TextEditorCodeExecutionToolResult,
            value.Type.Value()
        );
    }

    [Fact]
    public void ToolSearchToolResultTypeWorks()
    {
        BetaContentBlockParam value = new BetaToolSearchToolResultBlockParam()
        {
            Content = new BetaToolSearchToolResultErrorParam()
            {
                ErrorCode = BetaToolSearchToolResultErrorParamErrorCode.InvalidToolInput,
                ErrorMessage = "error_message",
            },
            ToolUseID = "srvtoolu_c",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        Assert.Equal(BetaContentBlockParamType.ToolSearchToolResult, value.Type.Value());
    }

    [Fact]
    public void McpToolUseTypeWorks()
    {
        BetaContentBlockParam value = new BetaMcpToolUseBlockParam()
        {
            ID = "id",
            Input = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Name = "name",
            ServerName = "server_name",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        Assert.Equal(BetaContentBlockParamType.McpToolUse, value.Type.Value());
    }

    [Fact]
    public void RequestMcpToolResultTypeWorks()
    {
        BetaContentBlockParam value = new BetaRequestMcpToolResultBlockParam()
        {
            ToolUseID = "tool_use_id",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Content = "string",
            IsError = true,
        };
        Assert.Equal(BetaContentBlockParamType.McpToolResult, value.Type.Value());
    }

    [Fact]
    public void ContainerUploadTypeWorks()
    {
        BetaContentBlockParam value = new BetaContainerUploadBlockParam()
        {
            FileID = "file_id",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        Assert.Equal(BetaContentBlockParamType.ContainerUpload, value.Type.Value());
    }

    [Fact]
    public void CompactionTypeWorks()
    {
        BetaContentBlockParam value = new BetaCompactionBlockParam()
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Content = "content",
            EncryptedContent = "encrypted_content",
            Signature = "signature",
            ToolChanges =
            [
                new BetaRequestToolAdditionBlock()
                {
                    Tool = new BetaToolChangeToolReference("name"),
                    CacheControl = new() { Ttl = Ttl.Ttl5m },
                },
            ],
        };
        Assert.Equal(BetaContentBlockParamType.Compaction, value.Type.Value());
    }

    [Fact]
    public void RequestToolAdditionBlockTypeWorks()
    {
        BetaContentBlockParam value = new BetaRequestToolAdditionBlock()
        {
            Tool = new BetaToolChangeToolReference("name"),
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        Assert.Equal(BetaContentBlockParamType.ToolAddition, value.Type.Value());
    }

    [Fact]
    public void RequestToolRemovalBlockTypeWorks()
    {
        BetaContentBlockParam value = new BetaRequestToolRemovalBlock()
        {
            Tool = new BetaToolChangeToolReference("name"),
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        Assert.Equal(BetaContentBlockParamType.ToolRemoval, value.Type.Value());
    }

    [Fact]
    public void McpToolListingTypeWorks()
    {
        BetaContentBlockParam value = new BetaMcpToolListingBlockParam()
        {
            McpServerName = "x",
            Tools =
            [
                new()
                {
                    InputSchema = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Name = "x",
                    Description = "description",
                },
            ],
        };
        Assert.Equal(BetaContentBlockParamType.McpToolListing, value.Type.Value());
    }

    [Fact]
    public void FallbackTypeWorks()
    {
        BetaContentBlockParam value = new BetaFallbackBlockParam()
        {
            From = new(Messages::Model.ClaudeFable5_2),
            To = new(Messages::Model.ClaudeFable5_2),
            Trigger = JsonSerializer.Deserialize<JsonElement>("{}"),
        };
        Assert.Equal(BetaContentBlockParamType.Fallback, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaContentBlockParam value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "text",
                  "cache_control": {
                    "type": "ephemeral",
                    "ttl": "5m"
                  },
                  "title": "x",
                  "signature": "signature",
                  "id": "id",
                  "toolset_name": "toolset_name",
                  "tool_use_id": "tool_use_id",
                  "is_error": true
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaContentBlockParamType> expectedType = BetaContentBlockParamType.Text;
        BetaCacheControlEphemeral expectedCacheControl = new() { Ttl = Ttl.Ttl5m };
        string expectedTitle = "x";
        string expectedSignature = "signature";
        string expectedID = "id";
        string expectedToolsetName = "toolset_name";
        string expectedToolUseID = "tool_use_id";
        bool expectedIsError = true;

        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedCacheControl, value.CacheControl);
        Assert.Equal(expectedTitle, value.Title);
        Assert.Equal(expectedSignature, value.Signature);
        Assert.Equal(expectedID, value.ID);
        Assert.Equal(expectedToolsetName, value.ToolsetName);
        Assert.Equal(expectedToolUseID, value.ToolUseID);
        Assert.Equal(expectedIsError, value.IsError);

        BetaContentBlockParam emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.CacheControl);
        Assert.Null(emptyValue.Title);
        Assert.Null(emptyValue.Signature);
        Assert.Null(emptyValue.ID);
        Assert.Null(emptyValue.ToolsetName);
        Assert.Null(emptyValue.ToolUseID);
        Assert.Null(emptyValue.IsError);

        BetaContentBlockParam mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "cache_control": [
                    "invalid"
                  ],
                  "title": [
                    "invalid"
                  ],
                  "signature": [
                    "invalid"
                  ],
                  "id": [
                    "invalid"
                  ],
                  "toolset_name": [
                    "invalid"
                  ],
                  "tool_use_id": [
                    "invalid"
                  ],
                  "is_error": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Null(mismatchedValue.CacheControl);
        Assert.Null(mismatchedValue.Title);
        Assert.Null(mismatchedValue.Signature);
        Assert.Null(mismatchedValue.ID);
        Assert.Null(mismatchedValue.ToolsetName);
        Assert.Null(mismatchedValue.ToolUseID);
        Assert.Null(mismatchedValue.IsError);
    }
}

public class BetaContentBlockParamTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaContentBlockParamType.Text)]
    [InlineData(BetaContentBlockParamType.Image)]
    [InlineData(BetaContentBlockParamType.Document)]
    [InlineData(BetaContentBlockParamType.SearchResult)]
    [InlineData(BetaContentBlockParamType.Thinking)]
    [InlineData(BetaContentBlockParamType.RedactedThinking)]
    [InlineData(BetaContentBlockParamType.ToolUse)]
    [InlineData(BetaContentBlockParamType.ToolResult)]
    [InlineData(BetaContentBlockParamType.ServerToolUse)]
    [InlineData(BetaContentBlockParamType.WebSearchToolResult)]
    [InlineData(BetaContentBlockParamType.WebFetchToolResult)]
    [InlineData(BetaContentBlockParamType.AdvisorToolResult)]
    [InlineData(BetaContentBlockParamType.CodeExecutionToolResult)]
    [InlineData(BetaContentBlockParamType.BashCodeExecutionToolResult)]
    [InlineData(BetaContentBlockParamType.TextEditorCodeExecutionToolResult)]
    [InlineData(BetaContentBlockParamType.ToolSearchToolResult)]
    [InlineData(BetaContentBlockParamType.McpToolUse)]
    [InlineData(BetaContentBlockParamType.McpToolResult)]
    [InlineData(BetaContentBlockParamType.ContainerUpload)]
    [InlineData(BetaContentBlockParamType.Compaction)]
    [InlineData(BetaContentBlockParamType.ToolAddition)]
    [InlineData(BetaContentBlockParamType.ToolRemoval)]
    [InlineData(BetaContentBlockParamType.McpToolListing)]
    [InlineData(BetaContentBlockParamType.Fallback)]
    public void Validation_Works(BetaContentBlockParamType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaContentBlockParamType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaContentBlockParamType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaContentBlockParamType.Text, 0, "text")]
    [InlineData(BetaContentBlockParamType.Image, 1, "image")]
    [InlineData(BetaContentBlockParamType.Document, 2, "document")]
    [InlineData(BetaContentBlockParamType.SearchResult, 3, "search_result")]
    [InlineData(BetaContentBlockParamType.Thinking, 4, "thinking")]
    [InlineData(BetaContentBlockParamType.RedactedThinking, 5, "redacted_thinking")]
    [InlineData(BetaContentBlockParamType.ToolUse, 6, "tool_use")]
    [InlineData(BetaContentBlockParamType.ToolResult, 7, "tool_result")]
    [InlineData(BetaContentBlockParamType.ServerToolUse, 8, "server_tool_use")]
    [InlineData(BetaContentBlockParamType.WebSearchToolResult, 9, "web_search_tool_result")]
    [InlineData(BetaContentBlockParamType.WebFetchToolResult, 10, "web_fetch_tool_result")]
    [InlineData(BetaContentBlockParamType.AdvisorToolResult, 11, "advisor_tool_result")]
    [InlineData(
        BetaContentBlockParamType.CodeExecutionToolResult,
        12,
        "code_execution_tool_result"
    )]
    [InlineData(
        BetaContentBlockParamType.BashCodeExecutionToolResult,
        13,
        "bash_code_execution_tool_result"
    )]
    [InlineData(
        BetaContentBlockParamType.TextEditorCodeExecutionToolResult,
        14,
        "text_editor_code_execution_tool_result"
    )]
    [InlineData(BetaContentBlockParamType.ToolSearchToolResult, 15, "tool_search_tool_result")]
    [InlineData(BetaContentBlockParamType.McpToolUse, 16, "mcp_tool_use")]
    [InlineData(BetaContentBlockParamType.McpToolResult, 17, "mcp_tool_result")]
    [InlineData(BetaContentBlockParamType.ContainerUpload, 18, "container_upload")]
    [InlineData(BetaContentBlockParamType.Compaction, 19, "compaction")]
    [InlineData(BetaContentBlockParamType.ToolAddition, 20, "tool_addition")]
    [InlineData(BetaContentBlockParamType.ToolRemoval, 21, "tool_removal")]
    [InlineData(BetaContentBlockParamType.McpToolListing, 22, "mcp_tool_listing")]
    [InlineData(BetaContentBlockParamType.Fallback, 23, "fallback")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaContentBlockParamType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaContentBlockParamType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BetaContentBlockParamType>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaContentBlockParamType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BetaContentBlockParamType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
