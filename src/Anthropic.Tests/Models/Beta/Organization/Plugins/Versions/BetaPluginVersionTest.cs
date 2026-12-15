using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Plugins.Versions;
using Plugins = Anthropic.Models.Beta.Organization.Plugins;

namespace Anthropic.Tests.Models.Beta.Organization.Plugins.Versions;

public class BetaPluginVersionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaPluginVersion
        {
            ID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8",
            Components =
            [
                new()
                {
                    Description = "description",
                    Name = "review-pr",
                    Type = Plugins::Type.Skill,
                },
            ],
            ContentScan = new()
            {
                Assessment = Plugins::Assessment.Warn,
                Reason = Plugins::BetaPluginContentScanReason.CredentialExposure,
                Status = Plugins::Status.Completed,
            },
            CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            CreatedBy = new Plugins::BetaPluginUserActor()
            {
                EmailAddress = "user@example.com",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            Description = "Reviews pull requests against your team's conventions.",
            DisplayName = "Code Review Helper",
            ManifestVersion = "1.2.0",
            PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
            Reach = Plugins::BetaPluginReach.Contained,
            ReleaseNotes = "Adds a review checklist for database migrations.",
        };

        string expectedID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8";
        List<Plugins::BetaPluginComponent> expectedComponents =
        [
            new()
            {
                Description = "description",
                Name = "review-pr",
                Type = Plugins::Type.Skill,
            },
        ];
        Plugins::BetaPluginContentScan expectedContentScan = new()
        {
            Assessment = Plugins::Assessment.Warn,
            Reason = Plugins::BetaPluginContentScanReason.CredentialExposure,
            Status = Plugins::Status.Completed,
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z");
        Plugins::BetaPluginActor expectedCreatedBy = new Plugins::BetaPluginUserActor()
        {
            EmailAddress = "user@example.com",
            UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
        };
        string expectedDescription = "Reviews pull requests against your team's conventions.";
        string expectedDisplayName = "Code Review Helper";
        string expectedManifestVersion = "1.2.0";
        string expectedPluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne";
        ApiEnum<string, Plugins::BetaPluginReach> expectedReach =
            Plugins::BetaPluginReach.Contained;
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
        var model = new BetaPluginVersion
        {
            ID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8",
            Components =
            [
                new()
                {
                    Description = "description",
                    Name = "review-pr",
                    Type = Plugins::Type.Skill,
                },
            ],
            ContentScan = new()
            {
                Assessment = Plugins::Assessment.Warn,
                Reason = Plugins::BetaPluginContentScanReason.CredentialExposure,
                Status = Plugins::Status.Completed,
            },
            CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            CreatedBy = new Plugins::BetaPluginUserActor()
            {
                EmailAddress = "user@example.com",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            Description = "Reviews pull requests against your team's conventions.",
            DisplayName = "Code Review Helper",
            ManifestVersion = "1.2.0",
            PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
            Reach = Plugins::BetaPluginReach.Contained,
            ReleaseNotes = "Adds a review checklist for database migrations.",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaPluginVersion>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaPluginVersion
        {
            ID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8",
            Components =
            [
                new()
                {
                    Description = "description",
                    Name = "review-pr",
                    Type = Plugins::Type.Skill,
                },
            ],
            ContentScan = new()
            {
                Assessment = Plugins::Assessment.Warn,
                Reason = Plugins::BetaPluginContentScanReason.CredentialExposure,
                Status = Plugins::Status.Completed,
            },
            CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            CreatedBy = new Plugins::BetaPluginUserActor()
            {
                EmailAddress = "user@example.com",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            Description = "Reviews pull requests against your team's conventions.",
            DisplayName = "Code Review Helper",
            ManifestVersion = "1.2.0",
            PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
            Reach = Plugins::BetaPluginReach.Contained,
            ReleaseNotes = "Adds a review checklist for database migrations.",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaPluginVersion>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8";
        List<Plugins::BetaPluginComponent> expectedComponents =
        [
            new()
            {
                Description = "description",
                Name = "review-pr",
                Type = Plugins::Type.Skill,
            },
        ];
        Plugins::BetaPluginContentScan expectedContentScan = new()
        {
            Assessment = Plugins::Assessment.Warn,
            Reason = Plugins::BetaPluginContentScanReason.CredentialExposure,
            Status = Plugins::Status.Completed,
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z");
        Plugins::BetaPluginActor expectedCreatedBy = new Plugins::BetaPluginUserActor()
        {
            EmailAddress = "user@example.com",
            UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
        };
        string expectedDescription = "Reviews pull requests against your team's conventions.";
        string expectedDisplayName = "Code Review Helper";
        string expectedManifestVersion = "1.2.0";
        string expectedPluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne";
        ApiEnum<string, Plugins::BetaPluginReach> expectedReach =
            Plugins::BetaPluginReach.Contained;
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
        var model = new BetaPluginVersion
        {
            ID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8",
            Components =
            [
                new()
                {
                    Description = "description",
                    Name = "review-pr",
                    Type = Plugins::Type.Skill,
                },
            ],
            ContentScan = new()
            {
                Assessment = Plugins::Assessment.Warn,
                Reason = Plugins::BetaPluginContentScanReason.CredentialExposure,
                Status = Plugins::Status.Completed,
            },
            CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            CreatedBy = new Plugins::BetaPluginUserActor()
            {
                EmailAddress = "user@example.com",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            Description = "Reviews pull requests against your team's conventions.",
            DisplayName = "Code Review Helper",
            ManifestVersion = "1.2.0",
            PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
            Reach = Plugins::BetaPluginReach.Contained,
            ReleaseNotes = "Adds a review checklist for database migrations.",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaPluginVersion
        {
            ID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8",
            Components =
            [
                new()
                {
                    Description = "description",
                    Name = "review-pr",
                    Type = Plugins::Type.Skill,
                },
            ],
            ContentScan = new()
            {
                Assessment = Plugins::Assessment.Warn,
                Reason = Plugins::BetaPluginContentScanReason.CredentialExposure,
                Status = Plugins::Status.Completed,
            },
            CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            CreatedBy = new Plugins::BetaPluginUserActor()
            {
                EmailAddress = "user@example.com",
                UserID = "user_01WxYzAbCdEfGhJkMnPqRsTu",
            },
            Description = "Reviews pull requests against your team's conventions.",
            DisplayName = "Code Review Helper",
            ManifestVersion = "1.2.0",
            PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
            Reach = Plugins::BetaPluginReach.Contained,
            ReleaseNotes = "Adds a review checklist for database migrations.",
        };

        BetaPluginVersion copied = new(model);

        Assert.Equal(model, copied);
    }
}
