using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaStopDetailsResumptionTest : TestBase
{
    [Fact]
    public void ResumptionAvailableValidationWorks()
    {
        BetaStopDetailsResumption value = new BetaResumptionAvailable("token");
        value.Validate();
    }

    [Fact]
    public void ResumptionUnavailableValidationWorks()
    {
        BetaStopDetailsResumption value = new BetaResumptionUnavailable();
        value.Validate();
    }

    [Fact]
    public void ResumptionAvailableSerializationRoundtripWorks()
    {
        BetaStopDetailsResumption value = new BetaResumptionAvailable("token");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaStopDetailsResumption>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ResumptionUnavailableSerializationRoundtripWorks()
    {
        BetaStopDetailsResumption value = new BetaResumptionUnavailable();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaStopDetailsResumption>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ResumptionAvailableTypeWorks()
    {
        BetaStopDetailsResumption value = new BetaResumptionAvailable("token");
        Assert.Equal(BetaStopDetailsResumptionType.Available, value.Type.Value());
    }

    [Fact]
    public void ResumptionUnavailableTypeWorks()
    {
        BetaStopDetailsResumption value = new BetaResumptionUnavailable();
        Assert.Equal(BetaStopDetailsResumptionType.Unavailable, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaStopDetailsResumption value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "available"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaStopDetailsResumptionType> expectedType =
            BetaStopDetailsResumptionType.Available;

        Assert.Equal(expectedType, value.Type);

        BetaStopDetailsResumption emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaStopDetailsResumptionTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaStopDetailsResumptionType.Available)]
    [InlineData(BetaStopDetailsResumptionType.Unavailable)]
    public void Validation_Works(BetaStopDetailsResumptionType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaStopDetailsResumptionType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaStopDetailsResumptionType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaStopDetailsResumptionType.Available, 1169705318, "available")]
    [InlineData(BetaStopDetailsResumptionType.Unavailable, 1984011660, "unavailable")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaStopDetailsResumptionType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaStopDetailsResumptionType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaStopDetailsResumptionType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaStopDetailsResumptionType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaStopDetailsResumptionType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
