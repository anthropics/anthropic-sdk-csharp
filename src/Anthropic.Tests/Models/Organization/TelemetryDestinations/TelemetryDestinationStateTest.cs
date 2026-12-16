using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Models.Organization.TelemetryDestinations;

public class TelemetryDestinationStateTest : TestBase
{
    [Fact]
    public void EnabledValidationWorks()
    {
        TelemetryDestinationState value = new TelemetryDestinationStateEnabled();
        value.Validate();
    }

    [Fact]
    public void DisabledValidationWorks()
    {
        TelemetryDestinationState value = new TelemetryDestinationStateDisabled(
            new TelemetryDestinationDisabledReasonCaller()
        );
        value.Validate();
    }

    [Fact]
    public void EnabledSerializationRoundtripWorks()
    {
        TelemetryDestinationState value = new TelemetryDestinationStateEnabled();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationState>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DisabledSerializationRoundtripWorks()
    {
        TelemetryDestinationState value = new TelemetryDestinationStateDisabled(
            new TelemetryDestinationDisabledReasonCaller()
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationState>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EnabledTypeWorks()
    {
        TelemetryDestinationState value = new TelemetryDestinationStateEnabled();
        Assert.Equal(TelemetryDestinationStateType.Enabled, value.Type.Value());
    }

    [Fact]
    public void DisabledTypeWorks()
    {
        TelemetryDestinationState value = new TelemetryDestinationStateDisabled(
            new TelemetryDestinationDisabledReasonCaller()
        );
        Assert.Equal(TelemetryDestinationStateType.Disabled, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        TelemetryDestinationState value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "enabled"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, TelemetryDestinationStateType> expectedType =
            TelemetryDestinationStateType.Enabled;

        Assert.Equal(expectedType, value.Type);

        TelemetryDestinationState emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class TelemetryDestinationStateTypeTest : TestBase
{
    [Theory]
    [InlineData(TelemetryDestinationStateType.Enabled)]
    [InlineData(TelemetryDestinationStateType.Disabled)]
    public void Validation_Works(TelemetryDestinationStateType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TelemetryDestinationStateType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TelemetryDestinationStateType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(TelemetryDestinationStateType.Enabled, 924343854, "enabled")]
    [InlineData(TelemetryDestinationStateType.Disabled, 2068438255, "disabled")]
    public void EnumMemberSerializationRoundtrip_Works(
        TelemetryDestinationStateType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TelemetryDestinationStateType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, TelemetryDestinationStateType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TelemetryDestinationStateType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, TelemetryDestinationStateType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
