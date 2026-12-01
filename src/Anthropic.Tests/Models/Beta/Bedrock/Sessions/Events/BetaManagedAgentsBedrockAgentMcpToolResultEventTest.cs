using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;
using Events = Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BetaManagedAgentsBedrockAgentMcpToolResultEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentMcpToolResultEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
            IsError = true,
            McpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        List<Content> expectedContent =
        [
            new Events::BetaManagedAgentsTextBlock("Where is my order #1234?"),
        ];
        bool expectedIsError = true;
        string expectedMcpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement("agent.mcp_tool_result");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedContent.Count, model.Content.Count);
        for (int i = 0; i < expectedContent.Count; i++)
        {
            Assert.Equal(expectedContent[i], model.Content[i]);
        }
        Assert.Equal(expectedIsError, model.IsError);
        Assert.Equal(expectedMcpToolUseID, model.McpToolUseID);
        Assert.Equal(expectedProcessedAt, model.ProcessedAt);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentMcpToolResultEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
            IsError = true,
            McpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgentMcpToolResultEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentMcpToolResultEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
            IsError = true,
            McpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgentMcpToolResultEvent>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        List<Content> expectedContent =
        [
            new Events::BetaManagedAgentsTextBlock("Where is my order #1234?"),
        ];
        bool expectedIsError = true;
        string expectedMcpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement("agent.mcp_tool_result");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedContent.Count, deserialized.Content.Count);
        for (int i = 0; i < expectedContent.Count; i++)
        {
            Assert.Equal(expectedContent[i], deserialized.Content[i]);
        }
        Assert.Equal(expectedIsError, deserialized.IsError);
        Assert.Equal(expectedMcpToolUseID, deserialized.McpToolUseID);
        Assert.Equal(expectedProcessedAt, deserialized.ProcessedAt);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentMcpToolResultEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
            IsError = true,
            McpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentMcpToolResultEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Content = [new Events::BetaManagedAgentsTextBlock("Where is my order #1234?")],
            IsError = true,
            McpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        BetaManagedAgentsBedrockAgentMcpToolResultEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ContentTest : TestBase
{
    [Fact]
    public void BetaManagedAgentsTextBlockValidationWorks()
    {
        Content value = new Events::BetaManagedAgentsTextBlock("Where is my order #1234?");
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsImageBlockValidationWorks()
    {
        Content value = new Events::BetaManagedAgentsImageBlock(
            new Events::BetaManagedAgentsBase64ImageSource() { Data = "x", MediaType = "x" }
        );
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsDocumentBlockValidationWorks()
    {
        Content value = new Events::BetaManagedAgentsDocumentBlock()
        {
            Source = new Events::BetaManagedAgentsBase64DocumentSource()
            {
                Data = "x",
                MediaType = "x",
            },
            Context = "context",
            Title = "title",
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsSearchResultBlockValidationWorks()
    {
        Content value = new Events::BetaManagedAgentsSearchResultBlock()
        {
            Citations = new(true),
            Content = [new("x")],
            Source = "x",
            Title = "x",
        };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsTextBlockSerializationRoundtripWorks()
    {
        Content value = new Events::BetaManagedAgentsTextBlock("Where is my order #1234?");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Content>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsImageBlockSerializationRoundtripWorks()
    {
        Content value = new Events::BetaManagedAgentsImageBlock(
            new Events::BetaManagedAgentsBase64ImageSource() { Data = "x", MediaType = "x" }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Content>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsDocumentBlockSerializationRoundtripWorks()
    {
        Content value = new Events::BetaManagedAgentsDocumentBlock()
        {
            Source = new Events::BetaManagedAgentsBase64DocumentSource()
            {
                Data = "x",
                MediaType = "x",
            },
            Context = "context",
            Title = "title",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Content>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsSearchResultBlockSerializationRoundtripWorks()
    {
        Content value = new Events::BetaManagedAgentsSearchResultBlock()
        {
            Citations = new(true),
            Content = [new("x")],
            Source = "x",
            Title = "x",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Content>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsTextBlockTypeWorks()
    {
        Content value = new Events::BetaManagedAgentsTextBlock("Where is my order #1234?");
        Assert.Equal(ContentType.Text, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsImageBlockTypeWorks()
    {
        Content value = new Events::BetaManagedAgentsImageBlock(
            new Events::BetaManagedAgentsBase64ImageSource() { Data = "x", MediaType = "x" }
        );
        Assert.Equal(ContentType.Image, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsDocumentBlockTypeWorks()
    {
        Content value = new Events::BetaManagedAgentsDocumentBlock()
        {
            Source = new Events::BetaManagedAgentsBase64DocumentSource()
            {
                Data = "x",
                MediaType = "x",
            },
            Context = "context",
            Title = "title",
        };
        Assert.Equal(ContentType.Document, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsSearchResultBlockTypeWorks()
    {
        Content value = new Events::BetaManagedAgentsSearchResultBlock()
        {
            Citations = new(true),
            Content = [new("x")],
            Source = "x",
            Title = "x",
        };
        Assert.Equal(ContentType.SearchResult, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        Content value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "text",
                  "title": "title"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, ContentType> expectedType = ContentType.Text;
        string expectedTitle = "title";

        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedTitle, value.Title);

        Content emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.Title);

        Content mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "title": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Null(mismatchedValue.Title);
    }
}

public class ContentTypeTest : TestBase
{
    [Theory]
    [InlineData(ContentType.Text)]
    [InlineData(ContentType.Image)]
    [InlineData(ContentType.Document)]
    [InlineData(ContentType.SearchResult)]
    public void Validation_Works(ContentType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ContentType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ContentType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ContentType.Text, 252610450, "text")]
    [InlineData(ContentType.Image, 1476211389, "image")]
    [InlineData(ContentType.Document, 844515120, "document")]
    [InlineData(ContentType.SearchResult, 44596033, "search_result")]
    public void EnumMemberSerializationRoundtrip_Works(
        ContentType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ContentType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ContentType>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, ContentType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ContentType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
