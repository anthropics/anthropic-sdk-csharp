using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.SpendLimits;

namespace Anthropic.Tests.Models.Beta.Organization.SpendLimits;

public class BetaSpendLimitTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaSpendLimit
        {
            ID = "id",
            Amount = "50000",
            AutoRaise = new()
            {
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                RevertsTo = new BetaSpendLimitAutoRaiseRevertsToAmount("50000"),
                SpendLimitIncreaseRequestID = "spend_limit_increase_request_id",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "USD",
            IsEnabled = true,
            Period = BetaSpendLimitPeriod.Daily,
            Scope = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu"),
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedID = "id";
        string expectedAmount = "50000";
        BetaSpendLimitAutoRaise expectedAutoRaise = new()
        {
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            RevertsTo = new BetaSpendLimitAutoRaiseRevertsToAmount("50000"),
            SpendLimitIncreaseRequestID = "spend_limit_increase_request_id",
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCurrency = "USD";
        bool expectedIsEnabled = true;
        ApiEnum<string, BetaSpendLimitPeriod> expectedPeriod = BetaSpendLimitPeriod.Daily;
        BetaSpendLimitScope expectedScope = new BetaSpendLimitUserScope(
            "user_01WxYzAbCdEfGhJkMnPqRsTu"
        );
        JsonElement expectedType = JsonSerializer.SerializeToElement("spend_limit");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAmount, model.Amount);
        Assert.Equal(expectedAutoRaise, model.AutoRaise);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedIsEnabled, model.IsEnabled);
        Assert.Equal(expectedPeriod, model.Period);
        Assert.Equal(expectedScope, model.Scope);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaSpendLimit
        {
            ID = "id",
            Amount = "50000",
            AutoRaise = new()
            {
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                RevertsTo = new BetaSpendLimitAutoRaiseRevertsToAmount("50000"),
                SpendLimitIncreaseRequestID = "spend_limit_increase_request_id",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "USD",
            IsEnabled = true,
            Period = BetaSpendLimitPeriod.Daily,
            Scope = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu"),
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaSpendLimit>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaSpendLimit
        {
            ID = "id",
            Amount = "50000",
            AutoRaise = new()
            {
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                RevertsTo = new BetaSpendLimitAutoRaiseRevertsToAmount("50000"),
                SpendLimitIncreaseRequestID = "spend_limit_increase_request_id",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "USD",
            IsEnabled = true,
            Period = BetaSpendLimitPeriod.Daily,
            Scope = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu"),
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaSpendLimit>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedAmount = "50000";
        BetaSpendLimitAutoRaise expectedAutoRaise = new()
        {
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            RevertsTo = new BetaSpendLimitAutoRaiseRevertsToAmount("50000"),
            SpendLimitIncreaseRequestID = "spend_limit_increase_request_id",
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCurrency = "USD";
        bool expectedIsEnabled = true;
        ApiEnum<string, BetaSpendLimitPeriod> expectedPeriod = BetaSpendLimitPeriod.Daily;
        BetaSpendLimitScope expectedScope = new BetaSpendLimitUserScope(
            "user_01WxYzAbCdEfGhJkMnPqRsTu"
        );
        JsonElement expectedType = JsonSerializer.SerializeToElement("spend_limit");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAmount, deserialized.Amount);
        Assert.Equal(expectedAutoRaise, deserialized.AutoRaise);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedIsEnabled, deserialized.IsEnabled);
        Assert.Equal(expectedPeriod, deserialized.Period);
        Assert.Equal(expectedScope, deserialized.Scope);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaSpendLimit
        {
            ID = "id",
            Amount = "50000",
            AutoRaise = new()
            {
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                RevertsTo = new BetaSpendLimitAutoRaiseRevertsToAmount("50000"),
                SpendLimitIncreaseRequestID = "spend_limit_increase_request_id",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "USD",
            IsEnabled = true,
            Period = BetaSpendLimitPeriod.Daily,
            Scope = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu"),
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaSpendLimit
        {
            ID = "id",
            Amount = "50000",
            AutoRaise = new()
            {
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                RevertsTo = new BetaSpendLimitAutoRaiseRevertsToAmount("50000"),
                SpendLimitIncreaseRequestID = "spend_limit_increase_request_id",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "USD",
            IsEnabled = true,
            Period = BetaSpendLimitPeriod.Daily,
            Scope = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu"),
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        BetaSpendLimit copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BetaSpendLimitScopeTest : TestBase
{
    [Fact]
    public void BetaSpendLimitUserValidationWorks()
    {
        BetaSpendLimitScope value = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu");
        value.Validate();
    }

    [Fact]
    public void BetaSpendLimitSeatTierValidationWorks()
    {
        BetaSpendLimitScope value = new BetaSpendLimitSeatTierScope("seat_tier");
        value.Validate();
    }

    [Fact]
    public void BetaSpendLimitRbacGroupValidationWorks()
    {
        BetaSpendLimitScope value = new BetaSpendLimitRbacGroupScope("rbac_group_id");
        value.Validate();
    }

    [Fact]
    public void BetaSpendLimitOrganizationServiceValidationWorks()
    {
        BetaSpendLimitScope value = new BetaSpendLimitOrganizationServiceScope("service");
        value.Validate();
    }

    [Fact]
    public void BetaSpendLimitOrganizationValidationWorks()
    {
        BetaSpendLimitScope value = new BetaSpendLimitOrganizationScope();
        value.Validate();
    }

    [Fact]
    public void BetaSpendLimitWorkspaceValidationWorks()
    {
        BetaSpendLimitScope value = new BetaSpendLimitWorkspaceScope(
            "wrkspc_01AbCdEfGhJkLmNpQrStUvWx"
        );
        value.Validate();
    }

    [Fact]
    public void BetaSpendLimitUsageTierValidationWorks()
    {
        BetaSpendLimitScope value = new BetaSpendLimitUsageTierScope();
        value.Validate();
    }

    [Fact]
    public void BetaSpendLimitUserSerializationRoundtripWorks()
    {
        BetaSpendLimitScope value = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaSpendLimitScope>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaSpendLimitSeatTierSerializationRoundtripWorks()
    {
        BetaSpendLimitScope value = new BetaSpendLimitSeatTierScope("seat_tier");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaSpendLimitScope>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaSpendLimitRbacGroupSerializationRoundtripWorks()
    {
        BetaSpendLimitScope value = new BetaSpendLimitRbacGroupScope("rbac_group_id");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaSpendLimitScope>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaSpendLimitOrganizationServiceSerializationRoundtripWorks()
    {
        BetaSpendLimitScope value = new BetaSpendLimitOrganizationServiceScope("service");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaSpendLimitScope>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaSpendLimitOrganizationSerializationRoundtripWorks()
    {
        BetaSpendLimitScope value = new BetaSpendLimitOrganizationScope();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaSpendLimitScope>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaSpendLimitWorkspaceSerializationRoundtripWorks()
    {
        BetaSpendLimitScope value = new BetaSpendLimitWorkspaceScope(
            "wrkspc_01AbCdEfGhJkLmNpQrStUvWx"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaSpendLimitScope>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaSpendLimitUsageTierSerializationRoundtripWorks()
    {
        BetaSpendLimitScope value = new BetaSpendLimitUsageTierScope();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaSpendLimitScope>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaSpendLimitUserTypeWorks()
    {
        BetaSpendLimitScope value = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu");
        Assert.Equal(BetaSpendLimitScopeType.User, value.Type.Value());
    }

    [Fact]
    public void BetaSpendLimitSeatTierTypeWorks()
    {
        BetaSpendLimitScope value = new BetaSpendLimitSeatTierScope("seat_tier");
        Assert.Equal(BetaSpendLimitScopeType.SeatTier, value.Type.Value());
    }

    [Fact]
    public void BetaSpendLimitRbacGroupTypeWorks()
    {
        BetaSpendLimitScope value = new BetaSpendLimitRbacGroupScope("rbac_group_id");
        Assert.Equal(BetaSpendLimitScopeType.RbacGroup, value.Type.Value());
    }

    [Fact]
    public void BetaSpendLimitOrganizationServiceTypeWorks()
    {
        BetaSpendLimitScope value = new BetaSpendLimitOrganizationServiceScope("service");
        Assert.Equal(BetaSpendLimitScopeType.OrganizationService, value.Type.Value());
    }

    [Fact]
    public void BetaSpendLimitOrganizationTypeWorks()
    {
        BetaSpendLimitScope value = new BetaSpendLimitOrganizationScope();
        Assert.Equal(BetaSpendLimitScopeType.Organization, value.Type.Value());
    }

    [Fact]
    public void BetaSpendLimitWorkspaceTypeWorks()
    {
        BetaSpendLimitScope value = new BetaSpendLimitWorkspaceScope(
            "wrkspc_01AbCdEfGhJkLmNpQrStUvWx"
        );
        Assert.Equal(BetaSpendLimitScopeType.Workspace, value.Type.Value());
    }

    [Fact]
    public void BetaSpendLimitUsageTierTypeWorks()
    {
        BetaSpendLimitScope value = new BetaSpendLimitUsageTierScope();
        Assert.Equal(BetaSpendLimitScopeType.UsageTier, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaSpendLimitScope value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "user"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaSpendLimitScopeType> expectedType = BetaSpendLimitScopeType.User;

        Assert.Equal(expectedType, value.Type);

        BetaSpendLimitScope emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaSpendLimitScopeTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaSpendLimitScopeType.User)]
    [InlineData(BetaSpendLimitScopeType.SeatTier)]
    [InlineData(BetaSpendLimitScopeType.RbacGroup)]
    [InlineData(BetaSpendLimitScopeType.OrganizationService)]
    [InlineData(BetaSpendLimitScopeType.Organization)]
    [InlineData(BetaSpendLimitScopeType.Workspace)]
    [InlineData(BetaSpendLimitScopeType.UsageTier)]
    public void Validation_Works(BetaSpendLimitScopeType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaSpendLimitScopeType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaSpendLimitScopeType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaSpendLimitScopeType.User, 0, "user")]
    [InlineData(BetaSpendLimitScopeType.SeatTier, 1, "seat_tier")]
    [InlineData(BetaSpendLimitScopeType.RbacGroup, 2, "rbac_group")]
    [InlineData(BetaSpendLimitScopeType.OrganizationService, 3, "organization_service")]
    [InlineData(BetaSpendLimitScopeType.Organization, 4, "organization")]
    [InlineData(BetaSpendLimitScopeType.Workspace, 5, "workspace")]
    [InlineData(BetaSpendLimitScopeType.UsageTier, 6, "usage_tier")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaSpendLimitScopeType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaSpendLimitScopeType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BetaSpendLimitScopeType>>(
            apiJson,
            ModelBase.SerializerOptions
        );

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaSpendLimitScopeType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BetaSpendLimitScopeType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
