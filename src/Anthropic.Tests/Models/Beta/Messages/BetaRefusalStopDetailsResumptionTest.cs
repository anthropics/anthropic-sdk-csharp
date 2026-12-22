using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaRefusalStopDetailsResumptionTest : TestBase
{
    [Fact]
    public void ResumptionAvailableOnOtherModelValidationWorks()
    {
        BetaRefusalStopDetailsResumption value = new BetaResumptionAvailableOnOtherModel("token");
        value.Validate();
    }

    [Fact]
    public void ResumptionUnavailableValidationWorks()
    {
        BetaRefusalStopDetailsResumption value = new BetaResumptionUnavailable();
        value.Validate();
    }

    [Fact]
    public void ResumptionAvailableOnOtherModelSerializationRoundtripWorks()
    {
        BetaRefusalStopDetailsResumption value = new BetaResumptionAvailableOnOtherModel("token");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaRefusalStopDetailsResumption>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ResumptionUnavailableSerializationRoundtripWorks()
    {
        BetaRefusalStopDetailsResumption value = new BetaResumptionUnavailable();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaRefusalStopDetailsResumption>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ResumptionAvailableOnOtherModelTypeWorks()
    {
        BetaRefusalStopDetailsResumption value = new BetaResumptionAvailableOnOtherModel("token");
        Assert.Equal(
            BetaRefusalStopDetailsResumptionType.AvailableOnOtherModel,
            value.Type.Value()
        );
    }

    [Fact]
    public void ResumptionUnavailableTypeWorks()
    {
        BetaRefusalStopDetailsResumption value = new BetaResumptionUnavailable();
        Assert.Equal(BetaRefusalStopDetailsResumptionType.Unavailable, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaRefusalStopDetailsResumption value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "available_on_other_model"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaRefusalStopDetailsResumptionType> expectedType =
            BetaRefusalStopDetailsResumptionType.AvailableOnOtherModel;

        Assert.Equal(expectedType, value.Type);

        BetaRefusalStopDetailsResumption emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaRefusalStopDetailsResumptionTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaRefusalStopDetailsResumptionType.AvailableOnOtherModel)]
    [InlineData(BetaRefusalStopDetailsResumptionType.Unavailable)]
    public void Validation_Works(BetaRefusalStopDetailsResumptionType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaRefusalStopDetailsResumptionType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaRefusalStopDetailsResumptionType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        BetaRefusalStopDetailsResumptionType.AvailableOnOtherModel,
        1189712724,
        "available_on_other_model"
    )]
    [InlineData(BetaRefusalStopDetailsResumptionType.Unavailable, 1984011660, "unavailable")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaRefusalStopDetailsResumptionType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaRefusalStopDetailsResumptionType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaRefusalStopDetailsResumptionType>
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
            ApiEnum<string, BetaRefusalStopDetailsResumptionType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaRefusalStopDetailsResumptionType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
