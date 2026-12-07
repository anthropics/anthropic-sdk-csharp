using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.UserProfiles;

namespace Anthropic.Tests.Models.Beta.UserProfiles;

public class BetaUserProfilePolicyAttestationParamsTest : TestBase
{
    [Fact]
    public void ListMatchValidationWorks()
    {
        BetaUserProfilePolicyAttestationParams value =
            new BetaUserProfilePolicyAttestationListMatch("eligibility_list_id");
        value.Validate();
    }

    [Fact]
    public void DefinitionValidationWorks()
    {
        BetaUserProfilePolicyAttestationParams value =
            new BetaUserProfilePolicyAttestationDefinition();
        value.Validate();
    }

    [Fact]
    public void ListMatchSerializationRoundtripWorks()
    {
        BetaUserProfilePolicyAttestationParams value =
            new BetaUserProfilePolicyAttestationListMatch("eligibility_list_id");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaUserProfilePolicyAttestationParams>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DefinitionSerializationRoundtripWorks()
    {
        BetaUserProfilePolicyAttestationParams value =
            new BetaUserProfilePolicyAttestationDefinition();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaUserProfilePolicyAttestationParams>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ListMatchTypeWorks()
    {
        BetaUserProfilePolicyAttestationParams value =
            new BetaUserProfilePolicyAttestationListMatch("eligibility_list_id");
        Assert.Equal(BetaUserProfilePolicyAttestationParamsType.List, value.Type.Value());
    }

    [Fact]
    public void DefinitionTypeWorks()
    {
        BetaUserProfilePolicyAttestationParams value =
            new BetaUserProfilePolicyAttestationDefinition();
        Assert.Equal(BetaUserProfilePolicyAttestationParamsType.Policy, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaUserProfilePolicyAttestationParams value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "list"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaUserProfilePolicyAttestationParamsType> expectedType =
            BetaUserProfilePolicyAttestationParamsType.List;

        Assert.Equal(expectedType, value.Type);

        BetaUserProfilePolicyAttestationParams emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaUserProfilePolicyAttestationParamsTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaUserProfilePolicyAttestationParamsType.List)]
    [InlineData(BetaUserProfilePolicyAttestationParamsType.Policy)]
    public void Validation_Works(BetaUserProfilePolicyAttestationParamsType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaUserProfilePolicyAttestationParamsType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaUserProfilePolicyAttestationParamsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaUserProfilePolicyAttestationParamsType.List, 1851402580, "list")]
    [InlineData(BetaUserProfilePolicyAttestationParamsType.Policy, 198625651, "policy")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaUserProfilePolicyAttestationParamsType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaUserProfilePolicyAttestationParamsType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaUserProfilePolicyAttestationParamsType>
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
            ApiEnum<string, BetaUserProfilePolicyAttestationParamsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaUserProfilePolicyAttestationParamsType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
