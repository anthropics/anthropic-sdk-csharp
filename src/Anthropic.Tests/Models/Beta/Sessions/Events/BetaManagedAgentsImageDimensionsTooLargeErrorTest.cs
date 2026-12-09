using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Sessions.Events;

public class BetaManagedAgentsImageDimensionsTooLargeErrorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsImageDimensionsTooLargeError
        {
            ContentIndex = 1,
            EventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU",
            Message =
                "The agent went on without an image that is over the limit on its width or height.",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };

        int expectedContentIndex = 1;
        string expectedEventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU";
        string expectedMessage =
            "The agent went on without an image that is over the limit on its width or height.";
        BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatus expectedRetryStatus =
            new BetaManagedAgentsRetryStatusRetrying();
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "image_dimensions_too_large_error"
        );

        Assert.Equal(expectedContentIndex, model.ContentIndex);
        Assert.Equal(expectedEventID, model.EventID);
        Assert.Equal(expectedMessage, model.Message);
        Assert.Equal(expectedRetryStatus, model.RetryStatus);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsImageDimensionsTooLargeError
        {
            ContentIndex = 1,
            EventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU",
            Message =
                "The agent went on without an image that is over the limit on its width or height.",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsImageDimensionsTooLargeError>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsImageDimensionsTooLargeError
        {
            ContentIndex = 1,
            EventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU",
            Message =
                "The agent went on without an image that is over the limit on its width or height.",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsImageDimensionsTooLargeError>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        int expectedContentIndex = 1;
        string expectedEventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU";
        string expectedMessage =
            "The agent went on without an image that is over the limit on its width or height.";
        BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatus expectedRetryStatus =
            new BetaManagedAgentsRetryStatusRetrying();
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "image_dimensions_too_large_error"
        );

        Assert.Equal(expectedContentIndex, deserialized.ContentIndex);
        Assert.Equal(expectedEventID, deserialized.EventID);
        Assert.Equal(expectedMessage, deserialized.Message);
        Assert.Equal(expectedRetryStatus, deserialized.RetryStatus);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsImageDimensionsTooLargeError
        {
            ContentIndex = 1,
            EventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU",
            Message =
                "The agent went on without an image that is over the limit on its width or height.",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsImageDimensionsTooLargeError
        {
            ContentIndex = 1,
            EventID = "sevt_011CZkZXy8kGbPEW7fRoP1vU",
            Message =
                "The agent went on without an image that is over the limit on its width or height.",
            RetryStatus = new BetaManagedAgentsRetryStatusRetrying(),
        };

        BetaManagedAgentsImageDimensionsTooLargeError copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatusTest : TestBase
{
    [Fact]
    public void BetaManagedAgentsRetryStatusRetryingValidationWorks()
    {
        BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatus value =
            new BetaManagedAgentsRetryStatusRetrying();
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsRetryStatusExhaustedValidationWorks()
    {
        BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatus value =
            new BetaManagedAgentsRetryStatusExhausted();
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsRetryStatusTerminalValidationWorks()
    {
        BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatus value =
            new BetaManagedAgentsRetryStatusTerminal();
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsRetryStatusRetryingSerializationRoundtripWorks()
    {
        BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatus value =
            new BetaManagedAgentsRetryStatusRetrying();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatus>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsRetryStatusExhaustedSerializationRoundtripWorks()
    {
        BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatus value =
            new BetaManagedAgentsRetryStatusExhausted();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatus>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsRetryStatusTerminalSerializationRoundtripWorks()
    {
        BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatus value =
            new BetaManagedAgentsRetryStatusTerminal();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatus>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsRetryStatusRetryingTypeWorks()
    {
        BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatus value =
            new BetaManagedAgentsRetryStatusRetrying();
        Assert.Equal(
            BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatusType.Retrying,
            value.Type.Value()
        );
    }

    [Fact]
    public void BetaManagedAgentsRetryStatusExhaustedTypeWorks()
    {
        BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatus value =
            new BetaManagedAgentsRetryStatusExhausted();
        Assert.Equal(
            BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatusType.Exhausted,
            value.Type.Value()
        );
    }

    [Fact]
    public void BetaManagedAgentsRetryStatusTerminalTypeWorks()
    {
        BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatus value =
            new BetaManagedAgentsRetryStatusTerminal();
        Assert.Equal(
            BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatusType.Terminal,
            value.Type.Value()
        );
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatus value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "retrying"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatusType> expectedType =
            BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatusType.Retrying;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatus emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatusTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatusType.Retrying)]
    [InlineData(BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatusType.Exhausted)]
    [InlineData(BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatusType.Terminal)]
    public void Validation_Works(
        BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatusType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatusType> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatusType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatusType.Retrying,
        171257648,
        "retrying"
    )]
    [InlineData(
        BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatusType.Exhausted,
        1396503737,
        "exhausted"
    )]
    [InlineData(
        BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatusType.Terminal,
        1638338658,
        "terminal"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatusType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatusType> value =
            rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatusType>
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
            ApiEnum<string, BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatusType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsImageDimensionsTooLargeErrorRetryStatusType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
