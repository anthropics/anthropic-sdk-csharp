using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BetaManagedAgentsBedrockMcpElicitationResponseTest : TestBase
{
    [Fact]
    public void AcceptValidationWorks()
    {
        BetaManagedAgentsBedrockMcpElicitationResponse value =
            new BetaManagedAgentsBedrockMcpElicitationAccept();
        value.Validate();
    }

    [Fact]
    public void DeclineValidationWorks()
    {
        BetaManagedAgentsBedrockMcpElicitationResponse value =
            new BetaManagedAgentsBedrockMcpElicitationDecline();
        value.Validate();
    }

    [Fact]
    public void CancelValidationWorks()
    {
        BetaManagedAgentsBedrockMcpElicitationResponse value =
            new BetaManagedAgentsBedrockMcpElicitationCancel();
        value.Validate();
    }

    [Fact]
    public void AcceptSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockMcpElicitationResponse value =
            new BetaManagedAgentsBedrockMcpElicitationAccept();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockMcpElicitationResponse>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DeclineSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockMcpElicitationResponse value =
            new BetaManagedAgentsBedrockMcpElicitationDecline();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockMcpElicitationResponse>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CancelSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockMcpElicitationResponse value =
            new BetaManagedAgentsBedrockMcpElicitationCancel();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockMcpElicitationResponse>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AcceptTypeWorks()
    {
        BetaManagedAgentsBedrockMcpElicitationResponse value =
            new BetaManagedAgentsBedrockMcpElicitationAccept();
        Assert.Equal(BetaManagedAgentsBedrockMcpElicitationResponseType.Accept, value.Type.Value());
    }

    [Fact]
    public void DeclineTypeWorks()
    {
        BetaManagedAgentsBedrockMcpElicitationResponse value =
            new BetaManagedAgentsBedrockMcpElicitationDecline();
        Assert.Equal(
            BetaManagedAgentsBedrockMcpElicitationResponseType.Decline,
            value.Type.Value()
        );
    }

    [Fact]
    public void CancelTypeWorks()
    {
        BetaManagedAgentsBedrockMcpElicitationResponse value =
            new BetaManagedAgentsBedrockMcpElicitationCancel();
        Assert.Equal(BetaManagedAgentsBedrockMcpElicitationResponseType.Cancel, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsBedrockMcpElicitationResponse value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "accept"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsBedrockMcpElicitationResponseType> expectedType =
            BetaManagedAgentsBedrockMcpElicitationResponseType.Accept;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsBedrockMcpElicitationResponse emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsBedrockMcpElicitationResponseTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockMcpElicitationResponseType.Accept)]
    [InlineData(BetaManagedAgentsBedrockMcpElicitationResponseType.Decline)]
    [InlineData(BetaManagedAgentsBedrockMcpElicitationResponseType.Cancel)]
    public void Validation_Works(BetaManagedAgentsBedrockMcpElicitationResponseType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockMcpElicitationResponseType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockMcpElicitationResponseType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsBedrockMcpElicitationResponseType.Accept, 399992992, "accept")]
    [InlineData(BetaManagedAgentsBedrockMcpElicitationResponseType.Decline, 1742441574, "decline")]
    [InlineData(BetaManagedAgentsBedrockMcpElicitationResponseType.Cancel, 759269519, "cancel")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockMcpElicitationResponseType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockMcpElicitationResponseType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockMcpElicitationResponseType>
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
            ApiEnum<string, BetaManagedAgentsBedrockMcpElicitationResponseType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockMcpElicitationResponseType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
