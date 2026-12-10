using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.UserProfiles;

namespace Anthropic.Tests.Models.Beta.UserProfiles;

public class BetaUserProfileEnforcementActionTest : TestBase
{
    [Fact]
    public void RestrictionValidationWorks()
    {
        BetaUserProfileEnforcementAction value = new BetaUserProfileEnforcementActionRestriction()
        {
            ID = "enac_011CZkZCu8hGbp5mYRQgUmz9",
            Action = BetaUserProfileEnforcementActionNextStep.Verify,
            ExpiresAt = null,
            OpenedAt = DateTimeOffset.Parse("2026-10-02T19:30:00Z"),
            Reason = BetaUserProfileEnforcementActionReason.FraudOrAbuse,
        };
        value.Validate();
    }

    [Fact]
    public void BanValidationWorks()
    {
        BetaUserProfileEnforcementAction value = new BetaUserProfileEnforcementActionBan()
        {
            ID = "enac_011CZkZCu8hGbp5mYRQgUmz9",
            Action = null,
            ExpiresAt = null,
            OpenedAt = DateTimeOffset.Parse("2026-10-02T19:30:00Z"),
            Reason = BetaUserProfileEnforcementActionReason.UsagePolicyViolation,
        };
        value.Validate();
    }

    [Fact]
    public void RestrictionSerializationRoundtripWorks()
    {
        BetaUserProfileEnforcementAction value = new BetaUserProfileEnforcementActionRestriction()
        {
            ID = "enac_011CZkZCu8hGbp5mYRQgUmz9",
            Action = BetaUserProfileEnforcementActionNextStep.Verify,
            ExpiresAt = null,
            OpenedAt = DateTimeOffset.Parse("2026-10-02T19:30:00Z"),
            Reason = BetaUserProfileEnforcementActionReason.FraudOrAbuse,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaUserProfileEnforcementAction>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BanSerializationRoundtripWorks()
    {
        BetaUserProfileEnforcementAction value = new BetaUserProfileEnforcementActionBan()
        {
            ID = "enac_011CZkZCu8hGbp5mYRQgUmz9",
            Action = null,
            ExpiresAt = null,
            OpenedAt = DateTimeOffset.Parse("2026-10-02T19:30:00Z"),
            Reason = BetaUserProfileEnforcementActionReason.UsagePolicyViolation,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaUserProfileEnforcementAction>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RestrictionTypeWorks()
    {
        BetaUserProfileEnforcementAction value = new BetaUserProfileEnforcementActionRestriction()
        {
            ID = "enac_011CZkZCu8hGbp5mYRQgUmz9",
            Action = BetaUserProfileEnforcementActionNextStep.Verify,
            ExpiresAt = null,
            OpenedAt = DateTimeOffset.Parse("2026-10-02T19:30:00Z"),
            Reason = BetaUserProfileEnforcementActionReason.FraudOrAbuse,
        };
        Assert.Equal(BetaUserProfileEnforcementActionType.Restriction, value.Type.Value());
    }

    [Fact]
    public void BanTypeWorks()
    {
        BetaUserProfileEnforcementAction value = new BetaUserProfileEnforcementActionBan()
        {
            ID = "enac_011CZkZCu8hGbp5mYRQgUmz9",
            Action = null,
            ExpiresAt = null,
            OpenedAt = DateTimeOffset.Parse("2026-10-02T19:30:00Z"),
            Reason = BetaUserProfileEnforcementActionReason.UsagePolicyViolation,
        };
        Assert.Equal(BetaUserProfileEnforcementActionType.Ban, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaUserProfileEnforcementAction value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "id": "enac_011CZkZCu8hGbp5mYRQgUmz9",
                  "action": "verify",
                  "expires_at": null,
                  "opened_at": "2026-10-02T19:30:00+00:00",
                  "reason": "fraud_or_abuse",
                  "type": "restriction"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        string expectedID = "enac_011CZkZCu8hGbp5mYRQgUmz9";
        ApiEnum<string, BetaUserProfileEnforcementActionNextStep> expectedAction =
            BetaUserProfileEnforcementActionNextStep.Verify;
        DateTimeOffset expectedOpenedAt = DateTimeOffset.Parse("2026-10-02T19:30:00+00:00");
        ApiEnum<string, BetaUserProfileEnforcementActionReason> expectedReason =
            BetaUserProfileEnforcementActionReason.FraudOrAbuse;
        ApiEnum<string, BetaUserProfileEnforcementActionType> expectedType =
            BetaUserProfileEnforcementActionType.Restriction;

        Assert.Equal(expectedID, value.ID);
        Assert.Equal(expectedAction, value.Action);
        Assert.Null(value.ExpiresAt);
        Assert.Equal(expectedOpenedAt, value.OpenedAt);
        Assert.Equal(expectedReason, value.Reason);
        Assert.Equal(expectedType, value.Type);

        BetaUserProfileEnforcementAction emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.ID);
        Assert.Null(emptyValue.Action);
        Assert.Null(emptyValue.ExpiresAt);
        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.OpenedAt);
        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Reason);
        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);

        BetaUserProfileEnforcementAction mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "id": [
                    "invalid"
                  ],
                  "expires_at": [
                    "invalid"
                  ],
                  "opened_at": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Throws<AnthropicInvalidDataException>(() => mismatchedValue.ID);
        Assert.Null(mismatchedValue.ExpiresAt);
        Assert.Throws<AnthropicInvalidDataException>(() => mismatchedValue.OpenedAt);
    }
}

public class BetaUserProfileEnforcementActionTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaUserProfileEnforcementActionType.Restriction)]
    [InlineData(BetaUserProfileEnforcementActionType.Ban)]
    public void Validation_Works(BetaUserProfileEnforcementActionType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaUserProfileEnforcementActionType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaUserProfileEnforcementActionType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaUserProfileEnforcementActionType.Restriction, 2080594601, "restriction")]
    [InlineData(BetaUserProfileEnforcementActionType.Ban, 146851812, "ban")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaUserProfileEnforcementActionType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaUserProfileEnforcementActionType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaUserProfileEnforcementActionType>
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
            ApiEnum<string, BetaUserProfileEnforcementActionType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaUserProfileEnforcementActionType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
