using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BetaManagedAgentsBedrockMcpElicitationRequestTest : TestBase
{
    [Fact]
    public void UrlValidationWorks()
    {
        BetaManagedAgentsBedrockMcpElicitationRequest value =
            new BetaManagedAgentsBedrockMcpElicitationUrlRequest()
            {
                Message = "message",
                Url = "url",
            };
        value.Validate();
    }

    [Fact]
    public void UrlSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockMcpElicitationRequest value =
            new BetaManagedAgentsBedrockMcpElicitationUrlRequest()
            {
                Message = "message",
                Url = "url",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockMcpElicitationRequest>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UrlTypeWorks()
    {
        BetaManagedAgentsBedrockMcpElicitationRequest value =
            new BetaManagedAgentsBedrockMcpElicitationUrlRequest()
            {
                Message = "message",
                Url = "url",
            };
        Assert.Equal(BetaManagedAgentsBedrockMcpElicitationRequestType.Url, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsBedrockMcpElicitationRequest value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "url"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsBedrockMcpElicitationRequestType> expectedType =
            BetaManagedAgentsBedrockMcpElicitationRequestType.Url;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsBedrockMcpElicitationRequest emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsBedrockMcpElicitationRequestTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockMcpElicitationRequestType.Url)]
    public void Validation_Works(BetaManagedAgentsBedrockMcpElicitationRequestType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockMcpElicitationRequestType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockMcpElicitationRequestType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsBedrockMcpElicitationRequestType.Url, 1415020059, "url")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockMcpElicitationRequestType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockMcpElicitationRequestType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockMcpElicitationRequestType>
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
            ApiEnum<string, BetaManagedAgentsBedrockMcpElicitationRequestType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockMcpElicitationRequestType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
