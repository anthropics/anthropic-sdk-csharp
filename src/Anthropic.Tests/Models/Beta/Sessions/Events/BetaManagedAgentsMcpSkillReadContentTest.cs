using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Sessions.Events;

public class BetaManagedAgentsMcpSkillReadContentTest : TestBase
{
    [Fact]
    public void TextBlockValidationWorks()
    {
        BetaManagedAgentsMcpSkillReadContent value = new BetaManagedAgentsTextBlock(
            "Where is my order #1234?"
        );
        value.Validate();
    }

    [Fact]
    public void ImageBlockValidationWorks()
    {
        BetaManagedAgentsMcpSkillReadContent value = new BetaManagedAgentsImageBlock(
            new BetaManagedAgentsBase64ImageSource() { Data = "x", MediaType = "x" }
        );
        value.Validate();
    }

    [Fact]
    public void DocumentBlockValidationWorks()
    {
        BetaManagedAgentsMcpSkillReadContent value = new BetaManagedAgentsDocumentBlock()
        {
            Source = new BetaManagedAgentsBase64DocumentSource() { Data = "x", MediaType = "x" },
            Context = "context",
            Title = "title",
        };
        value.Validate();
    }

    [Fact]
    public void SearchResultBlockValidationWorks()
    {
        BetaManagedAgentsMcpSkillReadContent value = new BetaManagedAgentsSearchResultBlock()
        {
            Citations = new(true),
            Content = [new("x")],
            Source = "x",
            Title = "x",
        };
        value.Validate();
    }

    [Fact]
    public void TextBlockSerializationRoundtripWorks()
    {
        BetaManagedAgentsMcpSkillReadContent value = new BetaManagedAgentsTextBlock(
            "Where is my order #1234?"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillReadContent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ImageBlockSerializationRoundtripWorks()
    {
        BetaManagedAgentsMcpSkillReadContent value = new BetaManagedAgentsImageBlock(
            new BetaManagedAgentsBase64ImageSource() { Data = "x", MediaType = "x" }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillReadContent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DocumentBlockSerializationRoundtripWorks()
    {
        BetaManagedAgentsMcpSkillReadContent value = new BetaManagedAgentsDocumentBlock()
        {
            Source = new BetaManagedAgentsBase64DocumentSource() { Data = "x", MediaType = "x" },
            Context = "context",
            Title = "title",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillReadContent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SearchResultBlockSerializationRoundtripWorks()
    {
        BetaManagedAgentsMcpSkillReadContent value = new BetaManagedAgentsSearchResultBlock()
        {
            Citations = new(true),
            Content = [new("x")],
            Source = "x",
            Title = "x",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillReadContent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TextBlockTypeWorks()
    {
        BetaManagedAgentsMcpSkillReadContent value = new BetaManagedAgentsTextBlock(
            "Where is my order #1234?"
        );
        Assert.Equal(BetaManagedAgentsMcpSkillReadContentType.Text, value.Type.Value());
    }

    [Fact]
    public void ImageBlockTypeWorks()
    {
        BetaManagedAgentsMcpSkillReadContent value = new BetaManagedAgentsImageBlock(
            new BetaManagedAgentsBase64ImageSource() { Data = "x", MediaType = "x" }
        );
        Assert.Equal(BetaManagedAgentsMcpSkillReadContentType.Image, value.Type.Value());
    }

    [Fact]
    public void DocumentBlockTypeWorks()
    {
        BetaManagedAgentsMcpSkillReadContent value = new BetaManagedAgentsDocumentBlock()
        {
            Source = new BetaManagedAgentsBase64DocumentSource() { Data = "x", MediaType = "x" },
            Context = "context",
            Title = "title",
        };
        Assert.Equal(BetaManagedAgentsMcpSkillReadContentType.Document, value.Type.Value());
    }

    [Fact]
    public void SearchResultBlockTypeWorks()
    {
        BetaManagedAgentsMcpSkillReadContent value = new BetaManagedAgentsSearchResultBlock()
        {
            Citations = new(true),
            Content = [new("x")],
            Source = "x",
            Title = "x",
        };
        Assert.Equal(BetaManagedAgentsMcpSkillReadContentType.SearchResult, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsMcpSkillReadContent value = new(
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

        ApiEnum<string, BetaManagedAgentsMcpSkillReadContentType> expectedType =
            BetaManagedAgentsMcpSkillReadContentType.Text;
        string expectedTitle = "title";

        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedTitle, value.Title);

        BetaManagedAgentsMcpSkillReadContent emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.Title);

        BetaManagedAgentsMcpSkillReadContent mismatchedValue = new(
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

public class BetaManagedAgentsMcpSkillReadContentTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsMcpSkillReadContentType.Text)]
    [InlineData(BetaManagedAgentsMcpSkillReadContentType.Image)]
    [InlineData(BetaManagedAgentsMcpSkillReadContentType.Document)]
    [InlineData(BetaManagedAgentsMcpSkillReadContentType.SearchResult)]
    public void Validation_Works(BetaManagedAgentsMcpSkillReadContentType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsMcpSkillReadContentType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsMcpSkillReadContentType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsMcpSkillReadContentType.Text, 252610450, "text")]
    [InlineData(BetaManagedAgentsMcpSkillReadContentType.Image, 1476211389, "image")]
    [InlineData(BetaManagedAgentsMcpSkillReadContentType.Document, 844515120, "document")]
    [InlineData(BetaManagedAgentsMcpSkillReadContentType.SearchResult, 44596033, "search_result")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsMcpSkillReadContentType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsMcpSkillReadContentType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsMcpSkillReadContentType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsMcpSkillReadContentType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsMcpSkillReadContentType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
