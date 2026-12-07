using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.UserProfiles;

namespace Anthropic.Tests.Models.Beta.UserProfiles;

public class BetaUserProfileEnforcementActionReasonTest : TestBase
{
    [Theory]
    [InlineData(BetaUserProfileEnforcementActionReason.UnsupportedRegion)]
    [InlineData(BetaUserProfileEnforcementActionReason.FraudOrAbuse)]
    [InlineData(BetaUserProfileEnforcementActionReason.HighHarm)]
    [InlineData(BetaUserProfileEnforcementActionReason.UsagePolicyViolation)]
    [InlineData(BetaUserProfileEnforcementActionReason.AccountCompromise)]
    [InlineData(BetaUserProfileEnforcementActionReason.Unspecified)]
    public void Validation_Works(BetaUserProfileEnforcementActionReason rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaUserProfileEnforcementActionReason> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaUserProfileEnforcementActionReason>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        BetaUserProfileEnforcementActionReason.UnsupportedRegion,
        2119195443,
        "unsupported_region"
    )]
    [InlineData(BetaUserProfileEnforcementActionReason.FraudOrAbuse, 1463894367, "fraud_or_abuse")]
    [InlineData(BetaUserProfileEnforcementActionReason.HighHarm, 892570055, "high_harm")]
    [InlineData(
        BetaUserProfileEnforcementActionReason.UsagePolicyViolation,
        871290443,
        "usage_policy_violation"
    )]
    [InlineData(
        BetaUserProfileEnforcementActionReason.AccountCompromise,
        237098753,
        "account_compromise"
    )]
    [InlineData(BetaUserProfileEnforcementActionReason.Unspecified, 12629444, "unspecified")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaUserProfileEnforcementActionReason rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaUserProfileEnforcementActionReason> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaUserProfileEnforcementActionReason>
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
            ApiEnum<string, BetaUserProfileEnforcementActionReason>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaUserProfileEnforcementActionReason>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
