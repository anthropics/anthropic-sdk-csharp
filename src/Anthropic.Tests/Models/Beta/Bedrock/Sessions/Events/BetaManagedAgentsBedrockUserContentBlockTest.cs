using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BetaManagedAgentsBedrockUserContentBlockTest : TestBase
{
    [Fact]
    public void TextValidationWorks()
    {
        BetaManagedAgentsBedrockUserContentBlock value = new BetaManagedAgentsTextBlock(
            "Where is my order #1234?"
        );
        value.Validate();
    }

    [Fact]
    public void ImageValidationWorks()
    {
        BetaManagedAgentsBedrockUserContentBlock value = new BetaManagedAgentsBedrockImageBlock(
            new BetaManagedAgentsBase64ImageSource() { Data = "x", MediaType = "x" }
        );
        value.Validate();
    }

    [Fact]
    public void DocumentValidationWorks()
    {
        BetaManagedAgentsBedrockUserContentBlock value = new BetaManagedAgentsBedrockDocumentBlock()
        {
            Source = new BetaManagedAgentsBase64DocumentSource() { Data = "x", MediaType = "x" },
            Context = "context",
            Title = "title",
        };
        value.Validate();
    }

    [Fact]
    public void TextSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockUserContentBlock value = new BetaManagedAgentsTextBlock(
            "Where is my order #1234?"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ImageSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockUserContentBlock value = new BetaManagedAgentsBedrockImageBlock(
            new BetaManagedAgentsBase64ImageSource() { Data = "x", MediaType = "x" }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DocumentSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockUserContentBlock value = new BetaManagedAgentsBedrockDocumentBlock()
        {
            Source = new BetaManagedAgentsBase64DocumentSource() { Data = "x", MediaType = "x" },
            Context = "context",
            Title = "title",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TextTypeWorks()
    {
        BetaManagedAgentsBedrockUserContentBlock value = new BetaManagedAgentsTextBlock(
            "Where is my order #1234?"
        );
        Assert.Equal(BetaManagedAgentsBedrockUserContentBlockType.Text, value.Type.Value());
    }

    [Fact]
    public void ImageTypeWorks()
    {
        BetaManagedAgentsBedrockUserContentBlock value = new BetaManagedAgentsBedrockImageBlock(
            new BetaManagedAgentsBase64ImageSource() { Data = "x", MediaType = "x" }
        );
        Assert.Equal(BetaManagedAgentsBedrockUserContentBlockType.Image, value.Type.Value());
    }

    [Fact]
    public void DocumentTypeWorks()
    {
        BetaManagedAgentsBedrockUserContentBlock value = new BetaManagedAgentsBedrockDocumentBlock()
        {
            Source = new BetaManagedAgentsBase64DocumentSource() { Data = "x", MediaType = "x" },
            Context = "context",
            Title = "title",
        };
        Assert.Equal(BetaManagedAgentsBedrockUserContentBlockType.Document, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsBedrockUserContentBlock value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "text"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsBedrockUserContentBlockType> expectedType =
            BetaManagedAgentsBedrockUserContentBlockType.Text;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsBedrockUserContentBlock emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsBedrockUserContentBlockTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockUserContentBlockType.Text)]
    [InlineData(BetaManagedAgentsBedrockUserContentBlockType.Image)]
    [InlineData(BetaManagedAgentsBedrockUserContentBlockType.Document)]
    public void Validation_Works(BetaManagedAgentsBedrockUserContentBlockType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockUserContentBlockType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockUserContentBlockType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsBedrockUserContentBlockType.Text, 252610450, "text")]
    [InlineData(BetaManagedAgentsBedrockUserContentBlockType.Image, 1476211389, "image")]
    [InlineData(BetaManagedAgentsBedrockUserContentBlockType.Document, 844515120, "document")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockUserContentBlockType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockUserContentBlockType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockUserContentBlockType>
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
            ApiEnum<string, BetaManagedAgentsBedrockUserContentBlockType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockUserContentBlockType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
