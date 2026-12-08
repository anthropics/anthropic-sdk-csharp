using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Compliance.Review.Cases;

namespace Anthropic.Tests.Models.Beta.Compliance.Review.Cases;

public class BetaComplianceReviewEnforcementActionTest : TestBase
{
    [Fact]
    public void RefusalValidationWorks()
    {
        BetaComplianceReviewEnforcementAction value = new BetaComplianceReviewRefusalAction();
        value.Validate();
    }

    [Fact]
    public void RefusalSerializationRoundtripWorks()
    {
        BetaComplianceReviewEnforcementAction value = new BetaComplianceReviewRefusalAction();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaComplianceReviewEnforcementAction>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RefusalTypeWorks()
    {
        BetaComplianceReviewEnforcementAction value = new BetaComplianceReviewRefusalAction();
        Assert.Equal(BetaComplianceReviewEnforcementActionType.Refusal, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaComplianceReviewEnforcementAction value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "refusal"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaComplianceReviewEnforcementActionType> expectedType =
            BetaComplianceReviewEnforcementActionType.Refusal;

        Assert.Equal(expectedType, value.Type);

        BetaComplianceReviewEnforcementAction emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaComplianceReviewEnforcementActionTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaComplianceReviewEnforcementActionType.Refusal)]
    public void Validation_Works(BetaComplianceReviewEnforcementActionType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaComplianceReviewEnforcementActionType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaComplianceReviewEnforcementActionType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaComplianceReviewEnforcementActionType.Refusal, 117811672, "refusal")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaComplianceReviewEnforcementActionType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaComplianceReviewEnforcementActionType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaComplianceReviewEnforcementActionType>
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
            ApiEnum<string, BetaComplianceReviewEnforcementActionType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaComplianceReviewEnforcementActionType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
