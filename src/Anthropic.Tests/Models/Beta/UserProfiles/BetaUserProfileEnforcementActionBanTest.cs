using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.UserProfiles;

namespace Anthropic.Tests.Models.Beta.UserProfiles;

public class BetaUserProfileEnforcementActionBanTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaUserProfileEnforcementActionBan
        {
            ID = "enac_011CZkZCu8hGbp5mYRQgUmz9",
            Action = null,
            ExpiresAt = null,
            OpenedAt = DateTimeOffset.Parse("2026-10-02T19:30:00Z"),
            Reason = BetaUserProfileEnforcementActionReason.UsagePolicyViolation,
        };

        string expectedID = "enac_011CZkZCu8hGbp5mYRQgUmz9";
        DateTimeOffset expectedOpenedAt = DateTimeOffset.Parse("2026-10-02T19:30:00Z");
        ApiEnum<string, BetaUserProfileEnforcementActionReason> expectedReason =
            BetaUserProfileEnforcementActionReason.UsagePolicyViolation;
        JsonElement expectedType = JsonSerializer.SerializeToElement("ban");

        Assert.Equal(expectedID, model.ID);
        Assert.Null(model.Action);
        Assert.Null(model.ExpiresAt);
        Assert.Equal(expectedOpenedAt, model.OpenedAt);
        Assert.Equal(expectedReason, model.Reason);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaUserProfileEnforcementActionBan
        {
            ID = "enac_011CZkZCu8hGbp5mYRQgUmz9",
            Action = null,
            ExpiresAt = null,
            OpenedAt = DateTimeOffset.Parse("2026-10-02T19:30:00Z"),
            Reason = BetaUserProfileEnforcementActionReason.UsagePolicyViolation,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaUserProfileEnforcementActionBan>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaUserProfileEnforcementActionBan
        {
            ID = "enac_011CZkZCu8hGbp5mYRQgUmz9",
            Action = null,
            ExpiresAt = null,
            OpenedAt = DateTimeOffset.Parse("2026-10-02T19:30:00Z"),
            Reason = BetaUserProfileEnforcementActionReason.UsagePolicyViolation,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaUserProfileEnforcementActionBan>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "enac_011CZkZCu8hGbp5mYRQgUmz9";
        DateTimeOffset expectedOpenedAt = DateTimeOffset.Parse("2026-10-02T19:30:00Z");
        ApiEnum<string, BetaUserProfileEnforcementActionReason> expectedReason =
            BetaUserProfileEnforcementActionReason.UsagePolicyViolation;
        JsonElement expectedType = JsonSerializer.SerializeToElement("ban");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Null(deserialized.Action);
        Assert.Null(deserialized.ExpiresAt);
        Assert.Equal(expectedOpenedAt, deserialized.OpenedAt);
        Assert.Equal(expectedReason, deserialized.Reason);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaUserProfileEnforcementActionBan
        {
            ID = "enac_011CZkZCu8hGbp5mYRQgUmz9",
            Action = null,
            ExpiresAt = null,
            OpenedAt = DateTimeOffset.Parse("2026-10-02T19:30:00Z"),
            Reason = BetaUserProfileEnforcementActionReason.UsagePolicyViolation,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaUserProfileEnforcementActionBan
        {
            ID = "enac_011CZkZCu8hGbp5mYRQgUmz9",
            Action = null,
            ExpiresAt = null,
            OpenedAt = DateTimeOffset.Parse("2026-10-02T19:30:00Z"),
            Reason = BetaUserProfileEnforcementActionReason.UsagePolicyViolation,
        };

        BetaUserProfileEnforcementActionBan copied = new(model);

        Assert.Equal(model, copied);
    }
}
