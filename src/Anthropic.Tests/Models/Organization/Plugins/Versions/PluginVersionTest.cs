using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Organization.Plugins;
using Anthropic.Models.Organization.Plugins.Versions;

namespace Anthropic.Tests.Models.Organization.Plugins.Versions;

public class PluginVersionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PluginVersion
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
        };

        string expectedID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8";
        List<PluginComponent> expectedComponents =
        [
            new()
            {
                Description = "description",
                Name = "review-pr",
                Type = PluginComponentType.Skill,
            },
        ];
        PluginContentScan expectedContentScan = new()
        {
            Assessment = PluginContentScanAssessment.Warn,
            Reason = PluginContentScanReason.CredentialExposure,
            Status = PluginContentScanStatus.Completed,
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z");
        PluginActor expectedCreatedBy = new PluginUserActor()
        {
            EmailAddress = "user@example.com",
            UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
        };
        string expectedDescription = "Reviews pull requests against your team's conventions.";
        string expectedDisplayName = "Code Review Helper";
        string expectedManifestVersion = "1.2.0";
        string expectedPluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne";
        ApiEnum<string, PluginReach> expectedReach = PluginReach.Contained;
        string expectedReleaseNotes = "Adds a review checklist for database migrations.";
        JsonElement expectedType = JsonSerializer.SerializeToElement("plugin_version");

        Assert.Equal(expectedID, model.ID);
        Assert.NotNull(model.Components);
        Assert.Equal(expectedComponents.Count, model.Components.Count);
        for (int i = 0; i < expectedComponents.Count; i++)
        {
            Assert.Equal(expectedComponents[i], model.Components[i]);
        }
        Assert.Equal(expectedContentScan, model.ContentScan);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCreatedBy, model.CreatedBy);
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedDisplayName, model.DisplayName);
        Assert.Equal(expectedManifestVersion, model.ManifestVersion);
        Assert.Equal(expectedPluginID, model.PluginID);
        Assert.Equal(expectedReach, model.Reach);
        Assert.Equal(expectedReleaseNotes, model.ReleaseNotes);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PluginVersion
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
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginVersion>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PluginVersion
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
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginVersion>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8";
        List<PluginComponent> expectedComponents =
        [
            new()
            {
                Description = "description",
                Name = "review-pr",
                Type = PluginComponentType.Skill,
            },
        ];
        PluginContentScan expectedContentScan = new()
        {
            Assessment = PluginContentScanAssessment.Warn,
            Reason = PluginContentScanReason.CredentialExposure,
            Status = PluginContentScanStatus.Completed,
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z");
        PluginActor expectedCreatedBy = new PluginUserActor()
        {
            EmailAddress = "user@example.com",
            UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
        };
        string expectedDescription = "Reviews pull requests against your team's conventions.";
        string expectedDisplayName = "Code Review Helper";
        string expectedManifestVersion = "1.2.0";
        string expectedPluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne";
        ApiEnum<string, PluginReach> expectedReach = PluginReach.Contained;
        string expectedReleaseNotes = "Adds a review checklist for database migrations.";
        JsonElement expectedType = JsonSerializer.SerializeToElement("plugin_version");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.NotNull(deserialized.Components);
        Assert.Equal(expectedComponents.Count, deserialized.Components.Count);
        for (int i = 0; i < expectedComponents.Count; i++)
        {
            Assert.Equal(expectedComponents[i], deserialized.Components[i]);
        }
        Assert.Equal(expectedContentScan, deserialized.ContentScan);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCreatedBy, deserialized.CreatedBy);
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedDisplayName, deserialized.DisplayName);
        Assert.Equal(expectedManifestVersion, deserialized.ManifestVersion);
        Assert.Equal(expectedPluginID, deserialized.PluginID);
        Assert.Equal(expectedReach, deserialized.Reach);
        Assert.Equal(expectedReleaseNotes, deserialized.ReleaseNotes);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PluginVersion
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
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PluginVersion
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
        };

        PluginVersion copied = new(model);

        Assert.Equal(model, copied);
    }
}
