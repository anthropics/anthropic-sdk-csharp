using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BetaManagedAgentsBedrockImageSourceTest : TestBase
{
    [Fact]
    public void Base64ValidationWorks()
    {
        BetaManagedAgentsBedrockImageSource value = new BetaManagedAgentsBase64ImageSource()
        {
            Data = "x",
            MediaType = "x",
        };
        value.Validate();
    }

    [Fact]
    public void Base64SerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockImageSource value = new BetaManagedAgentsBase64ImageSource()
        {
            Data = "x",
            MediaType = "x",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockImageSource>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void Base64TypeWorks()
    {
        BetaManagedAgentsBedrockImageSource value = new BetaManagedAgentsBase64ImageSource()
        {
            Data = "x",
            MediaType = "x",
        };
        Assert.Equal(BetaManagedAgentsBedrockImageSourceType.Base64, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsBedrockImageSource value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "base64"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsBedrockImageSourceType> expectedType =
            BetaManagedAgentsBedrockImageSourceType.Base64;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsBedrockImageSource emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsBedrockImageSourceTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockImageSourceType.Base64)]
    public void Validation_Works(BetaManagedAgentsBedrockImageSourceType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockImageSourceType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockImageSourceType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsBedrockImageSourceType.Base64, 1706223616, "base64")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockImageSourceType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockImageSourceType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockImageSourceType>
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
            ApiEnum<string, BetaManagedAgentsBedrockImageSourceType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockImageSourceType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
