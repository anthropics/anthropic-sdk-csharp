using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Models.Organization.TelemetryDestinations;

public class TelemetryDestinationDisabledReasonTest : TestBase
{
    [Fact]
    public void CallerValidationWorks()
    {
        TelemetryDestinationDisabledReason value = new TelemetryDestinationDisabledReasonCaller();
        value.Validate();
    }

    [Fact]
    public void SustainedFailureValidationWorks()
    {
        TelemetryDestinationDisabledReason value =
            new TelemetryDestinationDisabledReasonSustainedFailure();
        value.Validate();
    }

    [Fact]
    public void InvalidAddressValidationWorks()
    {
        TelemetryDestinationDisabledReason value =
            new TelemetryDestinationDisabledReasonInvalidAddress();
        value.Validate();
    }

    [Fact]
    public void RedirectValidationWorks()
    {
        TelemetryDestinationDisabledReason value = new TelemetryDestinationDisabledReasonRedirect();
        value.Validate();
    }

    [Fact]
    public void CallerSerializationRoundtripWorks()
    {
        TelemetryDestinationDisabledReason value = new TelemetryDestinationDisabledReasonCaller();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationDisabledReason>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SustainedFailureSerializationRoundtripWorks()
    {
        TelemetryDestinationDisabledReason value =
            new TelemetryDestinationDisabledReasonSustainedFailure();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationDisabledReason>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidAddressSerializationRoundtripWorks()
    {
        TelemetryDestinationDisabledReason value =
            new TelemetryDestinationDisabledReasonInvalidAddress();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationDisabledReason>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RedirectSerializationRoundtripWorks()
    {
        TelemetryDestinationDisabledReason value = new TelemetryDestinationDisabledReasonRedirect();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationDisabledReason>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CallerTypeWorks()
    {
        TelemetryDestinationDisabledReason value = new TelemetryDestinationDisabledReasonCaller();
        Assert.Equal(TelemetryDestinationDisabledReasonType.Caller, value.Type.Value());
    }

    [Fact]
    public void SustainedFailureTypeWorks()
    {
        TelemetryDestinationDisabledReason value =
            new TelemetryDestinationDisabledReasonSustainedFailure();
        Assert.Equal(TelemetryDestinationDisabledReasonType.SustainedFailure, value.Type.Value());
    }

    [Fact]
    public void InvalidAddressTypeWorks()
    {
        TelemetryDestinationDisabledReason value =
            new TelemetryDestinationDisabledReasonInvalidAddress();
        Assert.Equal(TelemetryDestinationDisabledReasonType.InvalidAddress, value.Type.Value());
    }

    [Fact]
    public void RedirectTypeWorks()
    {
        TelemetryDestinationDisabledReason value = new TelemetryDestinationDisabledReasonRedirect();
        Assert.Equal(TelemetryDestinationDisabledReasonType.Redirect, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        TelemetryDestinationDisabledReason value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "caller"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, TelemetryDestinationDisabledReasonType> expectedType =
            TelemetryDestinationDisabledReasonType.Caller;

        Assert.Equal(expectedType, value.Type);

        TelemetryDestinationDisabledReason emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class TelemetryDestinationDisabledReasonTypeTest : TestBase
{
    [Theory]
    [InlineData(TelemetryDestinationDisabledReasonType.Caller)]
    [InlineData(TelemetryDestinationDisabledReasonType.SustainedFailure)]
    [InlineData(TelemetryDestinationDisabledReasonType.InvalidAddress)]
    [InlineData(TelemetryDestinationDisabledReasonType.Redirect)]
    public void Validation_Works(TelemetryDestinationDisabledReasonType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TelemetryDestinationDisabledReasonType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, TelemetryDestinationDisabledReasonType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(TelemetryDestinationDisabledReasonType.Caller, 419254065, "caller")]
    [InlineData(
        TelemetryDestinationDisabledReasonType.SustainedFailure,
        444904973,
        "sustained_failure"
    )]
    [InlineData(
        TelemetryDestinationDisabledReasonType.InvalidAddress,
        197566292,
        "invalid_address"
    )]
    [InlineData(TelemetryDestinationDisabledReasonType.Redirect, 385520185, "redirect")]
    public void EnumMemberSerializationRoundtrip_Works(
        TelemetryDestinationDisabledReasonType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TelemetryDestinationDisabledReasonType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, TelemetryDestinationDisabledReasonType>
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
            ApiEnum<string, TelemetryDestinationDisabledReasonType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, TelemetryDestinationDisabledReasonType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
