using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BetaManagedAgentsBedrockDocumentSourceTest : TestBase
{
    [Fact]
    public void Base64ValidationWorks()
    {
        BetaManagedAgentsBedrockDocumentSource value = new BetaManagedAgentsBase64DocumentSource()
        {
            Data = "x",
            MediaType = "x",
        };
        value.Validate();
    }

    [Fact]
    public void PlainTextValidationWorks()
    {
        BetaManagedAgentsBedrockDocumentSource value = new BetaManagedAgentsPlainTextDocumentSource(
            "x"
        );
        value.Validate();
    }

    [Fact]
    public void Base64SerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockDocumentSource value = new BetaManagedAgentsBase64DocumentSource()
        {
            Data = "x",
            MediaType = "x",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockDocumentSource>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PlainTextSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockDocumentSource value = new BetaManagedAgentsPlainTextDocumentSource(
            "x"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockDocumentSource>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void Base64TypeWorks()
    {
        BetaManagedAgentsBedrockDocumentSource value = new BetaManagedAgentsBase64DocumentSource()
        {
            Data = "x",
            MediaType = "x",
        };
        Assert.Equal(BetaManagedAgentsBedrockDocumentSourceType.Base64, value.Type.Value());
    }

    [Fact]
    public void PlainTextTypeWorks()
    {
        BetaManagedAgentsBedrockDocumentSource value = new BetaManagedAgentsPlainTextDocumentSource(
            "x"
        );
        Assert.Equal(BetaManagedAgentsBedrockDocumentSourceType.Text, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsBedrockDocumentSource value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "data": "x",
                  "type": "base64"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        string expectedData = "x";
        ApiEnum<string, BetaManagedAgentsBedrockDocumentSourceType> expectedType =
            BetaManagedAgentsBedrockDocumentSourceType.Base64;

        Assert.Equal(expectedData, value.Data);
        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsBedrockDocumentSource emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Data);
        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);

        BetaManagedAgentsBedrockDocumentSource mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "data": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Throws<AnthropicInvalidDataException>(() => mismatchedValue.Data);
    }
}

public class BetaManagedAgentsBedrockDocumentSourceTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockDocumentSourceType.Base64)]
    [InlineData(BetaManagedAgentsBedrockDocumentSourceType.Text)]
    public void Validation_Works(BetaManagedAgentsBedrockDocumentSourceType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockDocumentSourceType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockDocumentSourceType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsBedrockDocumentSourceType.Base64, 1706223616, "base64")]
    [InlineData(BetaManagedAgentsBedrockDocumentSourceType.Text, 252610450, "text")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockDocumentSourceType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockDocumentSourceType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockDocumentSourceType>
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
            ApiEnum<string, BetaManagedAgentsBedrockDocumentSourceType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockDocumentSourceType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
