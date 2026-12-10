using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.UserProfiles;

namespace Anthropic.Tests.Models.Beta.UserProfiles;

public class BetaUserProfilePolicyAttestationTest : TestBase
{
    [Fact]
    public void ListMatchValidationWorks()
    {
        BetaUserProfilePolicyAttestation value = new BetaUserProfilePolicyAttestationListMatch(
            "eligibility_list_id"
        );
        value.Validate();
    }

    [Fact]
    public void DefinitionValidationWorks()
    {
        BetaUserProfilePolicyAttestation value = new BetaUserProfilePolicyAttestationDefinition();
        value.Validate();
    }

    [Fact]
    public void UnspecifiedValidationWorks()
    {
        BetaUserProfilePolicyAttestation value = new BetaUserProfilePolicyAttestationUnspecified();
        value.Validate();
    }

    [Fact]
    public void ListMatchSerializationRoundtripWorks()
    {
        BetaUserProfilePolicyAttestation value = new BetaUserProfilePolicyAttestationListMatch(
            "eligibility_list_id"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaUserProfilePolicyAttestation>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DefinitionSerializationRoundtripWorks()
    {
        BetaUserProfilePolicyAttestation value = new BetaUserProfilePolicyAttestationDefinition();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaUserProfilePolicyAttestation>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnspecifiedSerializationRoundtripWorks()
    {
        BetaUserProfilePolicyAttestation value = new BetaUserProfilePolicyAttestationUnspecified();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaUserProfilePolicyAttestation>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ListMatchTypeWorks()
    {
        BetaUserProfilePolicyAttestation value = new BetaUserProfilePolicyAttestationListMatch(
            "eligibility_list_id"
        );
        Assert.Equal(BetaUserProfilePolicyAttestationType.List, value.Type.Value());
    }

    [Fact]
    public void DefinitionTypeWorks()
    {
        BetaUserProfilePolicyAttestation value = new BetaUserProfilePolicyAttestationDefinition();
        Assert.Equal(BetaUserProfilePolicyAttestationType.Policy, value.Type.Value());
    }

    [Fact]
    public void UnspecifiedTypeWorks()
    {
        BetaUserProfilePolicyAttestation value = new BetaUserProfilePolicyAttestationUnspecified();
        Assert.Equal(BetaUserProfilePolicyAttestationType.Unspecified, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaUserProfilePolicyAttestation value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "list"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaUserProfilePolicyAttestationType> expectedType =
            BetaUserProfilePolicyAttestationType.List;

        Assert.Equal(expectedType, value.Type);

        BetaUserProfilePolicyAttestation emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaUserProfilePolicyAttestationTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaUserProfilePolicyAttestationType.List)]
    [InlineData(BetaUserProfilePolicyAttestationType.Policy)]
    [InlineData(BetaUserProfilePolicyAttestationType.Unspecified)]
    public void Validation_Works(BetaUserProfilePolicyAttestationType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaUserProfilePolicyAttestationType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaUserProfilePolicyAttestationType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaUserProfilePolicyAttestationType.List, 1851402580, "list")]
    [InlineData(BetaUserProfilePolicyAttestationType.Policy, 198625651, "policy")]
    [InlineData(BetaUserProfilePolicyAttestationType.Unspecified, 12629444, "unspecified")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaUserProfilePolicyAttestationType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaUserProfilePolicyAttestationType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaUserProfilePolicyAttestationType>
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
            ApiEnum<string, BetaUserProfilePolicyAttestationType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaUserProfilePolicyAttestationType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
