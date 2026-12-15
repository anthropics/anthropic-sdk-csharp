using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.SpendLimits;
using Anthropic.Models.Beta.Organization.SpendLimits.IncreaseRequests;

namespace Anthropic.Tests.Models.Beta.Organization.SpendLimits.IncreaseRequests;

public class IncreaseRequestApproveResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new IncreaseRequestApproveResponse
        {
            ID = "id",
            Actor = new BetaSpendLimitUserActor()
            {
                Deleted = true,
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Period = BetaSpendLimitPeriod.Daily,
            Resolution = new BetaSpendLimitIncreaseRequestDecisionResolution(),
            ResolvedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ResolvedBy = new BetaSpendLimitUserActor()
            {
                Deleted = true,
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            SpendLimit = new()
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
            },
            SpendSummary = new()
            {
                Actor = new BetaSpendLimitUserActor()
                {
                    Deleted = true,
                    EmailAddress = "email_address",
                    Name = "name",
                    UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
                },
                Amount = "50000",
                AutoRaise = new()
                {
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    RevertsTo = new BetaSpendLimitAutoRaiseRevertsToAmount("50000"),
                    SpendLimitIncreaseRequestID = "spend_limit_increase_request_id",
                },
                Currency = "USD",
                Period = BetaSpendLimitPeriod.Daily,
                PeriodToDateSpend = "12050.5",
                Scope = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu"),
                Source = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu"),
                SpendLimitID = "spend_limit_id",
            },
            Status = BetaSpendLimitIncreaseRequestStatus.Approved,
        };

        string expectedID = "id";
        BetaSpendLimitIncreaseRequestActor expectedActor = new BetaSpendLimitUserActor()
        {
            Deleted = true,
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, BetaSpendLimitPeriod> expectedPeriod = BetaSpendLimitPeriod.Daily;
        BetaSpendLimitIncreaseRequestResolution expectedResolution =
            new BetaSpendLimitIncreaseRequestDecisionResolution();
        DateTimeOffset expectedResolvedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        BetaSpendLimitIncreaseRequestResolvedBy expectedResolvedBy = new BetaSpendLimitUserActor()
        {
            Deleted = true,
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
        };
        BetaSpendLimit expectedSpendLimit = new()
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
        BetaSpendSummary expectedSpendSummary = new()
        {
            Actor = new BetaSpendLimitUserActor()
            {
                Deleted = true,
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            Amount = "50000",
            AutoRaise = new()
            {
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                RevertsTo = new BetaSpendLimitAutoRaiseRevertsToAmount("50000"),
                SpendLimitIncreaseRequestID = "spend_limit_increase_request_id",
            },
            Currency = "USD",
            Period = BetaSpendLimitPeriod.Daily,
            PeriodToDateSpend = "12050.5",
            Scope = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu"),
            Source = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu"),
            SpendLimitID = "spend_limit_id",
        };
        ApiEnum<string, BetaSpendLimitIncreaseRequestStatus> expectedStatus =
            BetaSpendLimitIncreaseRequestStatus.Approved;
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "spend_limit_increase_request"
        );

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedActor, model.Actor);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedPeriod, model.Period);
        Assert.Equal(expectedResolution, model.Resolution);
        Assert.Equal(expectedResolvedAt, model.ResolvedAt);
        Assert.Equal(expectedResolvedBy, model.ResolvedBy);
        Assert.Equal(expectedSpendLimit, model.SpendLimit);
        Assert.Equal(expectedSpendSummary, model.SpendSummary);
        Assert.Equal(expectedStatus, model.Status);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new IncreaseRequestApproveResponse
        {
            ID = "id",
            Actor = new BetaSpendLimitUserActor()
            {
                Deleted = true,
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Period = BetaSpendLimitPeriod.Daily,
            Resolution = new BetaSpendLimitIncreaseRequestDecisionResolution(),
            ResolvedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ResolvedBy = new BetaSpendLimitUserActor()
            {
                Deleted = true,
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            SpendLimit = new()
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
            },
            SpendSummary = new()
            {
                Actor = new BetaSpendLimitUserActor()
                {
                    Deleted = true,
                    EmailAddress = "email_address",
                    Name = "name",
                    UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
                },
                Amount = "50000",
                AutoRaise = new()
                {
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    RevertsTo = new BetaSpendLimitAutoRaiseRevertsToAmount("50000"),
                    SpendLimitIncreaseRequestID = "spend_limit_increase_request_id",
                },
                Currency = "USD",
                Period = BetaSpendLimitPeriod.Daily,
                PeriodToDateSpend = "12050.5",
                Scope = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu"),
                Source = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu"),
                SpendLimitID = "spend_limit_id",
            },
            Status = BetaSpendLimitIncreaseRequestStatus.Approved,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IncreaseRequestApproveResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new IncreaseRequestApproveResponse
        {
            ID = "id",
            Actor = new BetaSpendLimitUserActor()
            {
                Deleted = true,
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Period = BetaSpendLimitPeriod.Daily,
            Resolution = new BetaSpendLimitIncreaseRequestDecisionResolution(),
            ResolvedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ResolvedBy = new BetaSpendLimitUserActor()
            {
                Deleted = true,
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            SpendLimit = new()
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
            },
            SpendSummary = new()
            {
                Actor = new BetaSpendLimitUserActor()
                {
                    Deleted = true,
                    EmailAddress = "email_address",
                    Name = "name",
                    UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
                },
                Amount = "50000",
                AutoRaise = new()
                {
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    RevertsTo = new BetaSpendLimitAutoRaiseRevertsToAmount("50000"),
                    SpendLimitIncreaseRequestID = "spend_limit_increase_request_id",
                },
                Currency = "USD",
                Period = BetaSpendLimitPeriod.Daily,
                PeriodToDateSpend = "12050.5",
                Scope = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu"),
                Source = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu"),
                SpendLimitID = "spend_limit_id",
            },
            Status = BetaSpendLimitIncreaseRequestStatus.Approved,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IncreaseRequestApproveResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        BetaSpendLimitIncreaseRequestActor expectedActor = new BetaSpendLimitUserActor()
        {
            Deleted = true,
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, BetaSpendLimitPeriod> expectedPeriod = BetaSpendLimitPeriod.Daily;
        BetaSpendLimitIncreaseRequestResolution expectedResolution =
            new BetaSpendLimitIncreaseRequestDecisionResolution();
        DateTimeOffset expectedResolvedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        BetaSpendLimitIncreaseRequestResolvedBy expectedResolvedBy = new BetaSpendLimitUserActor()
        {
            Deleted = true,
            EmailAddress = "email_address",
            Name = "name",
            UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
        };
        BetaSpendLimit expectedSpendLimit = new()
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
        BetaSpendSummary expectedSpendSummary = new()
        {
            Actor = new BetaSpendLimitUserActor()
            {
                Deleted = true,
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            Amount = "50000",
            AutoRaise = new()
            {
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                RevertsTo = new BetaSpendLimitAutoRaiseRevertsToAmount("50000"),
                SpendLimitIncreaseRequestID = "spend_limit_increase_request_id",
            },
            Currency = "USD",
            Period = BetaSpendLimitPeriod.Daily,
            PeriodToDateSpend = "12050.5",
            Scope = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu"),
            Source = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu"),
            SpendLimitID = "spend_limit_id",
        };
        ApiEnum<string, BetaSpendLimitIncreaseRequestStatus> expectedStatus =
            BetaSpendLimitIncreaseRequestStatus.Approved;
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "spend_limit_increase_request"
        );

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedActor, deserialized.Actor);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedPeriod, deserialized.Period);
        Assert.Equal(expectedResolution, deserialized.Resolution);
        Assert.Equal(expectedResolvedAt, deserialized.ResolvedAt);
        Assert.Equal(expectedResolvedBy, deserialized.ResolvedBy);
        Assert.Equal(expectedSpendLimit, deserialized.SpendLimit);
        Assert.Equal(expectedSpendSummary, deserialized.SpendSummary);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new IncreaseRequestApproveResponse
        {
            ID = "id",
            Actor = new BetaSpendLimitUserActor()
            {
                Deleted = true,
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Period = BetaSpendLimitPeriod.Daily,
            Resolution = new BetaSpendLimitIncreaseRequestDecisionResolution(),
            ResolvedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ResolvedBy = new BetaSpendLimitUserActor()
            {
                Deleted = true,
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            SpendLimit = new()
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
            },
            SpendSummary = new()
            {
                Actor = new BetaSpendLimitUserActor()
                {
                    Deleted = true,
                    EmailAddress = "email_address",
                    Name = "name",
                    UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
                },
                Amount = "50000",
                AutoRaise = new()
                {
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    RevertsTo = new BetaSpendLimitAutoRaiseRevertsToAmount("50000"),
                    SpendLimitIncreaseRequestID = "spend_limit_increase_request_id",
                },
                Currency = "USD",
                Period = BetaSpendLimitPeriod.Daily,
                PeriodToDateSpend = "12050.5",
                Scope = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu"),
                Source = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu"),
                SpendLimitID = "spend_limit_id",
            },
            Status = BetaSpendLimitIncreaseRequestStatus.Approved,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new IncreaseRequestApproveResponse
        {
            ID = "id",
            Actor = new BetaSpendLimitUserActor()
            {
                Deleted = true,
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Period = BetaSpendLimitPeriod.Daily,
            Resolution = new BetaSpendLimitIncreaseRequestDecisionResolution(),
            ResolvedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ResolvedBy = new BetaSpendLimitUserActor()
            {
                Deleted = true,
                EmailAddress = "email_address",
                Name = "name",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            SpendLimit = new()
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
            },
            SpendSummary = new()
            {
                Actor = new BetaSpendLimitUserActor()
                {
                    Deleted = true,
                    EmailAddress = "email_address",
                    Name = "name",
                    UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
                },
                Amount = "50000",
                AutoRaise = new()
                {
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    RevertsTo = new BetaSpendLimitAutoRaiseRevertsToAmount("50000"),
                    SpendLimitIncreaseRequestID = "spend_limit_increase_request_id",
                },
                Currency = "USD",
                Period = BetaSpendLimitPeriod.Daily,
                PeriodToDateSpend = "12050.5",
                Scope = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu"),
                Source = new BetaSpendLimitUserScope("user_01WxYzAbCdEfGhJkMnPqRsTu"),
                SpendLimitID = "spend_limit_id",
            },
            Status = BetaSpendLimitIncreaseRequestStatus.Approved,
        };

        IncreaseRequestApproveResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
