using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BetaManagedAgentsS3AccessDeniedErrorObjectTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsS3AccessDeniedErrorObject
        {
            Message = "S3 refused the execution role of the sandbox.",
            Path = "/mnt/claim",
            RetryStatus = new BetaManagedAgentsRetryStatusExhausted(),
        };

        string expectedMessage = "S3 refused the execution role of the sandbox.";
        string expectedPath = "/mnt/claim";
        BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatus expectedRetryStatus =
            new BetaManagedAgentsRetryStatusExhausted();
        JsonElement expectedType = JsonSerializer.SerializeToElement("s3_access_denied_error");

        Assert.Equal(expectedMessage, model.Message);
        Assert.Equal(expectedPath, model.Path);
        Assert.Equal(expectedRetryStatus, model.RetryStatus);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsS3AccessDeniedErrorObject
        {
            Message = "S3 refused the execution role of the sandbox.",
            Path = "/mnt/claim",
            RetryStatus = new BetaManagedAgentsRetryStatusExhausted(),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsS3AccessDeniedErrorObject>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsS3AccessDeniedErrorObject
        {
            Message = "S3 refused the execution role of the sandbox.",
            Path = "/mnt/claim",
            RetryStatus = new BetaManagedAgentsRetryStatusExhausted(),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsS3AccessDeniedErrorObject>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedMessage = "S3 refused the execution role of the sandbox.";
        string expectedPath = "/mnt/claim";
        BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatus expectedRetryStatus =
            new BetaManagedAgentsRetryStatusExhausted();
        JsonElement expectedType = JsonSerializer.SerializeToElement("s3_access_denied_error");

        Assert.Equal(expectedMessage, deserialized.Message);
        Assert.Equal(expectedPath, deserialized.Path);
        Assert.Equal(expectedRetryStatus, deserialized.RetryStatus);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsS3AccessDeniedErrorObject
        {
            Message = "S3 refused the execution role of the sandbox.",
            Path = "/mnt/claim",
            RetryStatus = new BetaManagedAgentsRetryStatusExhausted(),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsS3AccessDeniedErrorObject
        {
            Message = "S3 refused the execution role of the sandbox.",
            Path = "/mnt/claim",
            RetryStatus = new BetaManagedAgentsRetryStatusExhausted(),
        };

        BetaManagedAgentsS3AccessDeniedErrorObject copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatusTest : TestBase
{
    [Fact]
    public void BetaManagedAgentsRetryStatusRetryingValidationWorks()
    {
        BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatus value =
            new BetaManagedAgentsRetryStatusRetrying();
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsRetryStatusExhaustedValidationWorks()
    {
        BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatus value =
            new BetaManagedAgentsRetryStatusExhausted();
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsRetryStatusTerminalValidationWorks()
    {
        BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatus value =
            new BetaManagedAgentsRetryStatusTerminal();
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsRetryStatusRetryingSerializationRoundtripWorks()
    {
        BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatus value =
            new BetaManagedAgentsRetryStatusRetrying();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatus>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsRetryStatusExhaustedSerializationRoundtripWorks()
    {
        BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatus value =
            new BetaManagedAgentsRetryStatusExhausted();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatus>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsRetryStatusTerminalSerializationRoundtripWorks()
    {
        BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatus value =
            new BetaManagedAgentsRetryStatusTerminal();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatus>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsRetryStatusRetryingTypeWorks()
    {
        BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatus value =
            new BetaManagedAgentsRetryStatusRetrying();
        Assert.Equal(
            BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatusType.Retrying,
            value.Type.Value()
        );
    }

    [Fact]
    public void BetaManagedAgentsRetryStatusExhaustedTypeWorks()
    {
        BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatus value =
            new BetaManagedAgentsRetryStatusExhausted();
        Assert.Equal(
            BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatusType.Exhausted,
            value.Type.Value()
        );
    }

    [Fact]
    public void BetaManagedAgentsRetryStatusTerminalTypeWorks()
    {
        BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatus value =
            new BetaManagedAgentsRetryStatusTerminal();
        Assert.Equal(
            BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatusType.Terminal,
            value.Type.Value()
        );
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatus value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "exhausted"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatusType> expectedType =
            BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatusType.Exhausted;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatus emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatusTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatusType.Retrying)]
    [InlineData(BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatusType.Exhausted)]
    [InlineData(BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatusType.Terminal)]
    public void Validation_Works(BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatusType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatusType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatusType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatusType.Retrying,
        171257648,
        "retrying"
    )]
    [InlineData(
        BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatusType.Exhausted,
        1396503737,
        "exhausted"
    )]
    [InlineData(
        BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatusType.Terminal,
        1638338658,
        "terminal"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatusType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatusType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatusType>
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
            ApiEnum<string, BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatusType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsS3AccessDeniedErrorObjectRetryStatusType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
