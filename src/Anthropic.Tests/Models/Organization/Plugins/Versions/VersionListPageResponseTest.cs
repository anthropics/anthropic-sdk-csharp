using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Organization.Plugins;
using Anthropic.Models.Organization.Plugins.Versions;

namespace Anthropic.Tests.Models.Organization.Plugins.Versions;

public class VersionListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new VersionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8",
                    Components =
                    [
                        new()
                        {
                            Description = "description",
                            Name = "review-pr",
                            Type = PluginComponentType.Skill,
                        },
                    ],
                    ContentScan = new()
                    {
                        Assessment = PluginContentScanAssessment.Warn,
                        Reason = PluginContentScanReason.CredentialExposure,
                        Status = PluginContentScanStatus.Completed,
                    },
                    CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
                    CreatedBy = new PluginUserActor()
                    {
                        EmailAddress = "user@example.com",
                        UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
                    },
                    Description = "Reviews pull requests against your team's conventions.",
                    DisplayName = "Code Review Helper",
                    ManifestVersion = "1.2.0",
                    PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
                    Reach = PluginReach.Contained,
                    ReleaseNotes = "Adds a review checklist for database migrations.",
                },
            ],
            NextPage = "page_MjAyNi0wOS0xNlQxNDowNTowOVo",
        };

        List<PluginVersion> expectedData =
        [
            new()
            {
                ID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8",
                Components =
                [
                    new()
                    {
                        Description = "description",
                        Name = "review-pr",
                        Type = PluginComponentType.Skill,
                    },
                ],
                ContentScan = new()
                {
                    Assessment = PluginContentScanAssessment.Warn,
                    Reason = PluginContentScanReason.CredentialExposure,
                    Status = PluginContentScanStatus.Completed,
                },
                CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
                CreatedBy = new PluginUserActor()
                {
                    EmailAddress = "user@example.com",
                    UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
                },
                Description = "Reviews pull requests against your team's conventions.",
                DisplayName = "Code Review Helper",
                ManifestVersion = "1.2.0",
                PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
                Reach = PluginReach.Contained,
                ReleaseNotes = "Adds a review checklist for database migrations.",
            },
        ];
        string expectedNextPage = "page_MjAyNi0wOS0xNlQxNDowNTowOVo";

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
        var model = new VersionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8",
                    Components =
                    [
                        new()
                        {
                            Description = "description",
                            Name = "review-pr",
                            Type = PluginComponentType.Skill,
                        },
                    ],
                    ContentScan = new()
                    {
                        Assessment = PluginContentScanAssessment.Warn,
                        Reason = PluginContentScanReason.CredentialExposure,
                        Status = PluginContentScanStatus.Completed,
                    },
                    CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
                    CreatedBy = new PluginUserActor()
                    {
                        EmailAddress = "user@example.com",
                        UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
                    },
                    Description = "Reviews pull requests against your team's conventions.",
                    DisplayName = "Code Review Helper",
                    ManifestVersion = "1.2.0",
                    PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
                    Reach = PluginReach.Contained,
                    ReleaseNotes = "Adds a review checklist for database migrations.",
                },
            ],
            NextPage = "page_MjAyNi0wOS0xNlQxNDowNTowOVo",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<VersionListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new VersionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8",
                    Components =
                    [
                        new()
                        {
                            Description = "description",
                            Name = "review-pr",
                            Type = PluginComponentType.Skill,
                        },
                    ],
                    ContentScan = new()
                    {
                        Assessment = PluginContentScanAssessment.Warn,
                        Reason = PluginContentScanReason.CredentialExposure,
                        Status = PluginContentScanStatus.Completed,
                    },
                    CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
                    CreatedBy = new PluginUserActor()
                    {
                        EmailAddress = "user@example.com",
                        UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
                    },
                    Description = "Reviews pull requests against your team's conventions.",
                    DisplayName = "Code Review Helper",
                    ManifestVersion = "1.2.0",
                    PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
                    Reach = PluginReach.Contained,
                    ReleaseNotes = "Adds a review checklist for database migrations.",
                },
            ],
            NextPage = "page_MjAyNi0wOS0xNlQxNDowNTowOVo",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<VersionListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<PluginVersion> expectedData =
        [
            new()
            {
                ID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8",
                Components =
                [
                    new()
                    {
                        Description = "description",
                        Name = "review-pr",
                        Type = PluginComponentType.Skill,
                    },
                ],
                ContentScan = new()
                {
                    Assessment = PluginContentScanAssessment.Warn,
                    Reason = PluginContentScanReason.CredentialExposure,
                    Status = PluginContentScanStatus.Completed,
                },
                CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
                CreatedBy = new PluginUserActor()
                {
                    EmailAddress = "user@example.com",
                    UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
                },
                Description = "Reviews pull requests against your team's conventions.",
                DisplayName = "Code Review Helper",
                ManifestVersion = "1.2.0",
                PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
                Reach = PluginReach.Contained,
                ReleaseNotes = "Adds a review checklist for database migrations.",
            },
        ];
        string expectedNextPage = "page_MjAyNi0wOS0xNlQxNDowNTowOVo";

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
        var model = new VersionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8",
                    Components =
                    [
                        new()
                        {
                            Description = "description",
                            Name = "review-pr",
                            Type = PluginComponentType.Skill,
                        },
                    ],
                    ContentScan = new()
                    {
                        Assessment = PluginContentScanAssessment.Warn,
                        Reason = PluginContentScanReason.CredentialExposure,
                        Status = PluginContentScanStatus.Completed,
                    },
                    CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
                    CreatedBy = new PluginUserActor()
                    {
                        EmailAddress = "user@example.com",
                        UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
                    },
                    Description = "Reviews pull requests against your team's conventions.",
                    DisplayName = "Code Review Helper",
                    ManifestVersion = "1.2.0",
                    PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
                    Reach = PluginReach.Contained,
                    ReleaseNotes = "Adds a review checklist for database migrations.",
                },
            ],
            NextPage = "page_MjAyNi0wOS0xNlQxNDowNTowOVo",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new VersionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8",
                    Components =
                    [
                        new()
                        {
                            Description = "description",
                            Name = "review-pr",
                            Type = PluginComponentType.Skill,
                        },
                    ],
                    ContentScan = new()
                    {
                        Assessment = PluginContentScanAssessment.Warn,
                        Reason = PluginContentScanReason.CredentialExposure,
                        Status = PluginContentScanStatus.Completed,
                    },
                    CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
                    CreatedBy = new PluginUserActor()
                    {
                        EmailAddress = "user@example.com",
                        UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
                    },
                    Description = "Reviews pull requests against your team's conventions.",
                    DisplayName = "Code Review Helper",
                    ManifestVersion = "1.2.0",
                    PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
                    Reach = PluginReach.Contained,
                    ReleaseNotes = "Adds a review checklist for database migrations.",
                },
            ],
            NextPage = "page_MjAyNi0wOS0xNlQxNDowNTowOVo",
        };

        VersionListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
