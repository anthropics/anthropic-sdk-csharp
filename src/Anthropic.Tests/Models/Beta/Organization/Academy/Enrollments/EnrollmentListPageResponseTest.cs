using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Academy.Enrollments;

namespace Anthropic.Tests.Models.Beta.Organization.Academy.Enrollments;

public class EnrollmentListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new EnrollmentListPageResponse
        {
            Data =
            [
                new()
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
                },
            ],
            NextPage = "next_page",
        };

        List<BetaAcademyEnrollment> expectedData =
        [
            new()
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
            },
        ];
        string expectedNextPage = "next_page";

        Assert.Equal(expectedData.Count, model.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], model.Data[i]);
        }
        Assert.Equal(expectedNextPage, model.NextPage);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new EnrollmentListPageResponse
        {
            Data =
            [
                new()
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
                },
            ],
            NextPage = "next_page",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EnrollmentListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new EnrollmentListPageResponse
        {
            Data =
            [
                new()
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
                },
            ],
            NextPage = "next_page",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EnrollmentListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<BetaAcademyEnrollment> expectedData =
        [
            new()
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
            },
        ];
        string expectedNextPage = "next_page";

        Assert.Equal(expectedData.Count, deserialized.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], deserialized.Data[i]);
        }
        Assert.Equal(expectedNextPage, deserialized.NextPage);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new EnrollmentListPageResponse
        {
            Data =
            [
                new()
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
                },
            ],
            NextPage = "next_page",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new EnrollmentListPageResponse
        {
            Data =
            [
                new()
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
                },
            ],
            NextPage = "next_page",
        };

        EnrollmentListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
