using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.UserProfiles;

namespace Anthropic.Tests.Models.Beta.UserProfiles;

public class BetaUserProfileEnforcementStatusTest : TestBase
{
    [Theory]
    [InlineData(BetaUserProfileEnforcementStatus.Unrestricted)]
    [InlineData(BetaUserProfileEnforcementStatus.Pending)]
    [InlineData(BetaUserProfileEnforcementStatus.Restricted)]
    [InlineData(BetaUserProfileEnforcementStatus.Banned)]
    public void Validation_Works(BetaUserProfileEnforcementStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaUserProfileEnforcementStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaUserProfileEnforcementStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaUserProfileEnforcementStatus.Unrestricted, 1944171415, "unrestricted")]
    [InlineData(BetaUserProfileEnforcementStatus.Pending, 156685866, "pending")]
    [InlineData(BetaUserProfileEnforcementStatus.Restricted, 1721003354, "restricted")]
    [InlineData(BetaUserProfileEnforcementStatus.Banned, 111269177, "banned")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaUserProfileEnforcementStatus rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaUserProfileEnforcementStatus> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaUserProfileEnforcementStatus>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaUserProfileEnforcementStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaUserProfileEnforcementStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
