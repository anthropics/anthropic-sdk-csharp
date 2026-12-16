using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Models.Organization.TelemetryDestinations;

public class TelemetryDestinationTestResultTest : TestBase
{
    [Fact]
    public void SuccessValidationWorks()
    {
        TelemetryDestinationTestResult value = new TelemetryDestinationTestSuccess();
        value.Validate();
    }

    [Fact]
    public void FailureValidationWorks()
    {
        TelemetryDestinationTestResult value = new TelemetryDestinationTestFailure(
            "HTTP error (status 403)"
        );
        value.Validate();
    }

    [Fact]
    public void SuccessSerializationRoundtripWorks()
    {
        TelemetryDestinationTestResult value = new TelemetryDestinationTestSuccess();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationTestResult>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void FailureSerializationRoundtripWorks()
    {
        TelemetryDestinationTestResult value = new TelemetryDestinationTestFailure(
            "HTTP error (status 403)"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationTestResult>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SuccessTypeWorks()
    {
        TelemetryDestinationTestResult value = new TelemetryDestinationTestSuccess();
        Assert.Equal(TelemetryDestinationTestResultType.Success, value.Type.Value());
    }

    [Fact]
    public void FailureTypeWorks()
    {
        TelemetryDestinationTestResult value = new TelemetryDestinationTestFailure(
            "HTTP error (status 403)"
        );
        Assert.Equal(TelemetryDestinationTestResultType.Failure, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        TelemetryDestinationTestResult value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "success"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, TelemetryDestinationTestResultType> expectedType =
            TelemetryDestinationTestResultType.Success;

        Assert.Equal(expectedType, value.Type);

        TelemetryDestinationTestResult emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class TelemetryDestinationTestResultTypeTest : TestBase
{
    [Theory]
    [InlineData(TelemetryDestinationTestResultType.Success)]
    [InlineData(TelemetryDestinationTestResultType.Failure)]
    public void Validation_Works(TelemetryDestinationTestResultType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TelemetryDestinationTestResultType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TelemetryDestinationTestResultType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(TelemetryDestinationTestResultType.Success, 880005964, "success")]
    [InlineData(TelemetryDestinationTestResultType.Failure, 404937444, "failure")]
    public void EnumMemberSerializationRoundtrip_Works(
        TelemetryDestinationTestResultType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TelemetryDestinationTestResultType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, TelemetryDestinationTestResultType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TelemetryDestinationTestResultType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, TelemetryDestinationTestResultType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
