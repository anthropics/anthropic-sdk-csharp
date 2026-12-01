using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Analytics;

namespace Anthropic.Tests.Models.Beta.Organization.Analytics;

public class BetaAnalyticsSessionProjectActivityTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaAnalyticsSessionProjectActivity
        {
            AttributedListPrice = "attributed_list_price",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedBy = new() { EmailAddress = "email_address", UserID = "user_id" },
            Currency = "currency",
            DistinctSessionCount = 0,
            DistinctUserCount = 0,
            EstimatedOverageSpend = "estimated_overage_spend",
            MessageCount = 0,
            ProjectID = "project_id",
            ProjectName = "project_name",
            ProjectStatus = BetaAnalyticsSessionProjectStatus.Active,
            Product = "product",
            RbacGroupID = "rbac_group_id",
            RbacGroupName = "rbac_group_name",
            UserID = "user_id",
        };

        string expectedAttributedListPrice = "attributed_list_price";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        BetaAnalyticsProjectCreatorActor expectedCreatedBy = new()
        {
            EmailAddress = "email_address",
            UserID = "user_id",
        };
        string expectedCurrency = "currency";
        long expectedDistinctSessionCount = 0;
        long expectedDistinctUserCount = 0;
        string expectedEstimatedOverageSpend = "estimated_overage_spend";
        long expectedMessageCount = 0;
        string expectedProjectID = "project_id";
        string expectedProjectName = "project_name";
        ApiEnum<string, BetaAnalyticsSessionProjectStatus> expectedProjectStatus =
            BetaAnalyticsSessionProjectStatus.Active;
        string expectedProduct = "product";
        string expectedRbacGroupID = "rbac_group_id";
        string expectedRbacGroupName = "rbac_group_name";
        string expectedUserID = "user_id";

        Assert.Equal(expectedAttributedListPrice, model.AttributedListPrice);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCreatedBy, model.CreatedBy);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedDistinctSessionCount, model.DistinctSessionCount);
        Assert.Equal(expectedDistinctUserCount, model.DistinctUserCount);
        Assert.Equal(expectedEstimatedOverageSpend, model.EstimatedOverageSpend);
        Assert.Equal(expectedMessageCount, model.MessageCount);
        Assert.Equal(expectedProjectID, model.ProjectID);
        Assert.Equal(expectedProjectName, model.ProjectName);
        Assert.Equal(expectedProjectStatus, model.ProjectStatus);
        Assert.Equal(expectedProduct, model.Product);
        Assert.Equal(expectedRbacGroupID, model.RbacGroupID);
        Assert.Equal(expectedRbacGroupName, model.RbacGroupName);
        Assert.Equal(expectedUserID, model.UserID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaAnalyticsSessionProjectActivity
        {
            AttributedListPrice = "attributed_list_price",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedBy = new() { EmailAddress = "email_address", UserID = "user_id" },
            Currency = "currency",
            DistinctSessionCount = 0,
            DistinctUserCount = 0,
            EstimatedOverageSpend = "estimated_overage_spend",
            MessageCount = 0,
            ProjectID = "project_id",
            ProjectName = "project_name",
            ProjectStatus = BetaAnalyticsSessionProjectStatus.Active,
            Product = "product",
            RbacGroupID = "rbac_group_id",
            RbacGroupName = "rbac_group_name",
            UserID = "user_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaAnalyticsSessionProjectActivity>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaAnalyticsSessionProjectActivity
        {
            AttributedListPrice = "attributed_list_price",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedBy = new() { EmailAddress = "email_address", UserID = "user_id" },
            Currency = "currency",
            DistinctSessionCount = 0,
            DistinctUserCount = 0,
            EstimatedOverageSpend = "estimated_overage_spend",
            MessageCount = 0,
            ProjectID = "project_id",
            ProjectName = "project_name",
            ProjectStatus = BetaAnalyticsSessionProjectStatus.Active,
            Product = "product",
            RbacGroupID = "rbac_group_id",
            RbacGroupName = "rbac_group_name",
            UserID = "user_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaAnalyticsSessionProjectActivity>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedAttributedListPrice = "attributed_list_price";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        BetaAnalyticsProjectCreatorActor expectedCreatedBy = new()
        {
            EmailAddress = "email_address",
            UserID = "user_id",
        };
        string expectedCurrency = "currency";
        long expectedDistinctSessionCount = 0;
        long expectedDistinctUserCount = 0;
        string expectedEstimatedOverageSpend = "estimated_overage_spend";
        long expectedMessageCount = 0;
        string expectedProjectID = "project_id";
        string expectedProjectName = "project_name";
        ApiEnum<string, BetaAnalyticsSessionProjectStatus> expectedProjectStatus =
            BetaAnalyticsSessionProjectStatus.Active;
        string expectedProduct = "product";
        string expectedRbacGroupID = "rbac_group_id";
        string expectedRbacGroupName = "rbac_group_name";
        string expectedUserID = "user_id";

        Assert.Equal(expectedAttributedListPrice, deserialized.AttributedListPrice);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCreatedBy, deserialized.CreatedBy);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedDistinctSessionCount, deserialized.DistinctSessionCount);
        Assert.Equal(expectedDistinctUserCount, deserialized.DistinctUserCount);
        Assert.Equal(expectedEstimatedOverageSpend, deserialized.EstimatedOverageSpend);
        Assert.Equal(expectedMessageCount, deserialized.MessageCount);
        Assert.Equal(expectedProjectID, deserialized.ProjectID);
        Assert.Equal(expectedProjectName, deserialized.ProjectName);
        Assert.Equal(expectedProjectStatus, deserialized.ProjectStatus);
        Assert.Equal(expectedProduct, deserialized.Product);
        Assert.Equal(expectedRbacGroupID, deserialized.RbacGroupID);
        Assert.Equal(expectedRbacGroupName, deserialized.RbacGroupName);
        Assert.Equal(expectedUserID, deserialized.UserID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaAnalyticsSessionProjectActivity
        {
            AttributedListPrice = "attributed_list_price",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedBy = new() { EmailAddress = "email_address", UserID = "user_id" },
            Currency = "currency",
            DistinctSessionCount = 0,
            DistinctUserCount = 0,
            EstimatedOverageSpend = "estimated_overage_spend",
            MessageCount = 0,
            ProjectID = "project_id",
            ProjectName = "project_name",
            ProjectStatus = BetaAnalyticsSessionProjectStatus.Active,
            Product = "product",
            RbacGroupID = "rbac_group_id",
            RbacGroupName = "rbac_group_name",
            UserID = "user_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaAnalyticsSessionProjectActivity
        {
            AttributedListPrice = "attributed_list_price",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedBy = new() { EmailAddress = "email_address", UserID = "user_id" },
            Currency = "currency",
            DistinctSessionCount = 0,
            DistinctUserCount = 0,
            EstimatedOverageSpend = "estimated_overage_spend",
            MessageCount = 0,
            ProjectID = "project_id",
            ProjectName = "project_name",
            ProjectStatus = BetaAnalyticsSessionProjectStatus.Active,
        };

        Assert.Null(model.Product);
        Assert.False(model.RawData.ContainsKey("product"));
        Assert.Null(model.RbacGroupID);
        Assert.False(model.RawData.ContainsKey("rbac_group_id"));
        Assert.Null(model.RbacGroupName);
        Assert.False(model.RawData.ContainsKey("rbac_group_name"));
        Assert.Null(model.UserID);
        Assert.False(model.RawData.ContainsKey("user_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaAnalyticsSessionProjectActivity
        {
            AttributedListPrice = "attributed_list_price",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedBy = new() { EmailAddress = "email_address", UserID = "user_id" },
            Currency = "currency",
            DistinctSessionCount = 0,
            DistinctUserCount = 0,
            EstimatedOverageSpend = "estimated_overage_spend",
            MessageCount = 0,
            ProjectID = "project_id",
            ProjectName = "project_name",
            ProjectStatus = BetaAnalyticsSessionProjectStatus.Active,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BetaAnalyticsSessionProjectActivity
        {
            AttributedListPrice = "attributed_list_price",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedBy = new() { EmailAddress = "email_address", UserID = "user_id" },
            Currency = "currency",
            DistinctSessionCount = 0,
            DistinctUserCount = 0,
            EstimatedOverageSpend = "estimated_overage_spend",
            MessageCount = 0,
            ProjectID = "project_id",
            ProjectName = "project_name",
            ProjectStatus = BetaAnalyticsSessionProjectStatus.Active,

            Product = null,
            RbacGroupID = null,
            RbacGroupName = null,
            UserID = null,
        };

        Assert.Null(model.Product);
        Assert.True(model.RawData.ContainsKey("product"));
        Assert.Null(model.RbacGroupID);
        Assert.True(model.RawData.ContainsKey("rbac_group_id"));
        Assert.Null(model.RbacGroupName);
        Assert.True(model.RawData.ContainsKey("rbac_group_name"));
        Assert.Null(model.UserID);
        Assert.True(model.RawData.ContainsKey("user_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaAnalyticsSessionProjectActivity
        {
            AttributedListPrice = "attributed_list_price",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedBy = new() { EmailAddress = "email_address", UserID = "user_id" },
            Currency = "currency",
            DistinctSessionCount = 0,
            DistinctUserCount = 0,
            EstimatedOverageSpend = "estimated_overage_spend",
            MessageCount = 0,
            ProjectID = "project_id",
            ProjectName = "project_name",
            ProjectStatus = BetaAnalyticsSessionProjectStatus.Active,

            Product = null,
            RbacGroupID = null,
            RbacGroupName = null,
            UserID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaAnalyticsSessionProjectActivity
        {
            AttributedListPrice = "attributed_list_price",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedBy = new() { EmailAddress = "email_address", UserID = "user_id" },
            Currency = "currency",
            DistinctSessionCount = 0,
            DistinctUserCount = 0,
            EstimatedOverageSpend = "estimated_overage_spend",
            MessageCount = 0,
            ProjectID = "project_id",
            ProjectName = "project_name",
            ProjectStatus = BetaAnalyticsSessionProjectStatus.Active,
            Product = "product",
            RbacGroupID = "rbac_group_id",
            RbacGroupName = "rbac_group_name",
            UserID = "user_id",
        };

        BetaAnalyticsSessionProjectActivity copied = new(model);

        Assert.Equal(model, copied);
    }
}
