using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Academy.Enrollments;

namespace Anthropic.Tests.Models.Beta.Organization.Academy.Enrollments;

public class BetaAcademyEnrollmentTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaAcademyEnrollment
        {
            ID = "acen_01HXYZABCDEFGH",
            Actor = new BetaAcademyEnrollmentUserActor()
            {
                EmailAddress = "user@example.com",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            BadgeIssuedAt = DateTimeOffset.Parse("2026-12-08T18:04:10Z"),
            CourseID = "acco_tk9do23ky8ac",
            CourseTitle = "Claude Code 101",
            CreatedAt = DateTimeOffset.Parse("2026-12-03T16:20:00Z"),
            Status = new BetaAcademyEnrollmentEnrolledStatus(),
            UpdatedAt = DateTimeOffset.Parse("2026-12-08T18:04:10Z"),
        };

        string expectedID = "acen_01HXYZABCDEFGH";
        BetaAcademyEnrollmentActor expectedActor = new BetaAcademyEnrollmentUserActor()
        {
            EmailAddress = "user@example.com",
            UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
        };
        DateTimeOffset expectedBadgeIssuedAt = DateTimeOffset.Parse("2026-12-08T18:04:10Z");
        string expectedCourseID = "acco_tk9do23ky8ac";
        string expectedCourseTitle = "Claude Code 101";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-12-03T16:20:00Z");
        BetaAcademyEnrollmentStatus expectedStatus = new BetaAcademyEnrollmentEnrolledStatus();
        JsonElement expectedType = JsonSerializer.SerializeToElement("academy_enrollment");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-12-08T18:04:10Z");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedActor, model.Actor);
        Assert.Equal(expectedBadgeIssuedAt, model.BadgeIssuedAt);
        Assert.Equal(expectedCourseID, model.CourseID);
        Assert.Equal(expectedCourseTitle, model.CourseTitle);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedStatus, model.Status);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaAcademyEnrollment
        {
            ID = "acen_01HXYZABCDEFGH",
            Actor = new BetaAcademyEnrollmentUserActor()
            {
                EmailAddress = "user@example.com",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            BadgeIssuedAt = DateTimeOffset.Parse("2026-12-08T18:04:10Z"),
            CourseID = "acco_tk9do23ky8ac",
            CourseTitle = "Claude Code 101",
            CreatedAt = DateTimeOffset.Parse("2026-12-03T16:20:00Z"),
            Status = new BetaAcademyEnrollmentEnrolledStatus(),
            UpdatedAt = DateTimeOffset.Parse("2026-12-08T18:04:10Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaAcademyEnrollment>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaAcademyEnrollment
        {
            ID = "acen_01HXYZABCDEFGH",
            Actor = new BetaAcademyEnrollmentUserActor()
            {
                EmailAddress = "user@example.com",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            BadgeIssuedAt = DateTimeOffset.Parse("2026-12-08T18:04:10Z"),
            CourseID = "acco_tk9do23ky8ac",
            CourseTitle = "Claude Code 101",
            CreatedAt = DateTimeOffset.Parse("2026-12-03T16:20:00Z"),
            Status = new BetaAcademyEnrollmentEnrolledStatus(),
            UpdatedAt = DateTimeOffset.Parse("2026-12-08T18:04:10Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaAcademyEnrollment>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "acen_01HXYZABCDEFGH";
        BetaAcademyEnrollmentActor expectedActor = new BetaAcademyEnrollmentUserActor()
        {
            EmailAddress = "user@example.com",
            UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
        };
        DateTimeOffset expectedBadgeIssuedAt = DateTimeOffset.Parse("2026-12-08T18:04:10Z");
        string expectedCourseID = "acco_tk9do23ky8ac";
        string expectedCourseTitle = "Claude Code 101";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-12-03T16:20:00Z");
        BetaAcademyEnrollmentStatus expectedStatus = new BetaAcademyEnrollmentEnrolledStatus();
        JsonElement expectedType = JsonSerializer.SerializeToElement("academy_enrollment");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-12-08T18:04:10Z");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedActor, deserialized.Actor);
        Assert.Equal(expectedBadgeIssuedAt, deserialized.BadgeIssuedAt);
        Assert.Equal(expectedCourseID, deserialized.CourseID);
        Assert.Equal(expectedCourseTitle, deserialized.CourseTitle);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaAcademyEnrollment
        {
            ID = "acen_01HXYZABCDEFGH",
            Actor = new BetaAcademyEnrollmentUserActor()
            {
                EmailAddress = "user@example.com",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            BadgeIssuedAt = DateTimeOffset.Parse("2026-12-08T18:04:10Z"),
            CourseID = "acco_tk9do23ky8ac",
            CourseTitle = "Claude Code 101",
            CreatedAt = DateTimeOffset.Parse("2026-12-03T16:20:00Z"),
            Status = new BetaAcademyEnrollmentEnrolledStatus(),
            UpdatedAt = DateTimeOffset.Parse("2026-12-08T18:04:10Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaAcademyEnrollment
        {
            ID = "acen_01HXYZABCDEFGH",
            Actor = new BetaAcademyEnrollmentUserActor()
            {
                EmailAddress = "user@example.com",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            BadgeIssuedAt = DateTimeOffset.Parse("2026-12-08T18:04:10Z"),
            CourseID = "acco_tk9do23ky8ac",
            CourseTitle = "Claude Code 101",
            CreatedAt = DateTimeOffset.Parse("2026-12-03T16:20:00Z"),
            Status = new BetaAcademyEnrollmentEnrolledStatus(),
            UpdatedAt = DateTimeOffset.Parse("2026-12-08T18:04:10Z"),
        };

        BetaAcademyEnrollment copied = new(model);

        Assert.Equal(model, copied);
    }
}
