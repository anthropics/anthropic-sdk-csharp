using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Organization.Plugins;

namespace Anthropic.Tests.Models.Organization.Plugins;

public class PluginTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Plugin
        {
            ID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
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
            LatestVersionID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8",
            ManifestVersion = "1.2.0",
            MarketplaceID = "marketplace_01HxQ3v9KpZ2mTn8RwLc4Ys7",
            Name = "code-review-helper",
            OrganizationInstallationPreference = PluginInstallationPreference.AutoInstall,
            OrganizationInstallationPreferenceInherited = true,
            Owner = new PluginOwnerOrganization(),
            Reach = PluginReach.Contained,
            ServedVersionID = "pluginver_01K9wPcHd4Rm2Tx8Vq6Ln3Sb",
            ServedVersionPinned = true,
            UpdatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
        };

        string expectedID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne";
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
        string expectedLatestVersionID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8";
        string expectedManifestVersion = "1.2.0";
        string expectedMarketplaceID = "marketplace_01HxQ3v9KpZ2mTn8RwLc4Ys7";
        string expectedName = "code-review-helper";
        ApiEnum<string, PluginInstallationPreference> expectedOrganizationInstallationPreference =
            PluginInstallationPreference.AutoInstall;
        bool expectedOrganizationInstallationPreferenceInherited = true;
        PluginOwner expectedOwner = new PluginOwnerOrganization();
        ApiEnum<string, PluginReach> expectedReach = PluginReach.Contained;
        string expectedServedVersionID = "pluginver_01K9wPcHd4Rm2Tx8Vq6Ln3Sb";
        bool expectedServedVersionPinned = true;
        JsonElement expectedType = JsonSerializer.SerializeToElement("plugin");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z");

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
        Assert.Equal(expectedLatestVersionID, model.LatestVersionID);
        Assert.Equal(expectedManifestVersion, model.ManifestVersion);
        Assert.Equal(expectedMarketplaceID, model.MarketplaceID);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(
            expectedOrganizationInstallationPreference,
            model.OrganizationInstallationPreference
        );
        Assert.Equal(
            expectedOrganizationInstallationPreferenceInherited,
            model.OrganizationInstallationPreferenceInherited
        );
        Assert.Equal(expectedOwner, model.Owner);
        Assert.Equal(expectedReach, model.Reach);
        Assert.Equal(expectedServedVersionID, model.ServedVersionID);
        Assert.Equal(expectedServedVersionPinned, model.ServedVersionPinned);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Plugin
        {
            ID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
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
            LatestVersionID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8",
            ManifestVersion = "1.2.0",
            MarketplaceID = "marketplace_01HxQ3v9KpZ2mTn8RwLc4Ys7",
            Name = "code-review-helper",
            OrganizationInstallationPreference = PluginInstallationPreference.AutoInstall,
            OrganizationInstallationPreferenceInherited = true,
            Owner = new PluginOwnerOrganization(),
            Reach = PluginReach.Contained,
            ServedVersionID = "pluginver_01K9wPcHd4Rm2Tx8Vq6Ln3Sb",
            ServedVersionPinned = true,
            UpdatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Plugin>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Plugin
        {
            ID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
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
            LatestVersionID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8",
            ManifestVersion = "1.2.0",
            MarketplaceID = "marketplace_01HxQ3v9KpZ2mTn8RwLc4Ys7",
            Name = "code-review-helper",
            OrganizationInstallationPreference = PluginInstallationPreference.AutoInstall,
            OrganizationInstallationPreferenceInherited = true,
            Owner = new PluginOwnerOrganization(),
            Reach = PluginReach.Contained,
            ServedVersionID = "pluginver_01K9wPcHd4Rm2Tx8Vq6Ln3Sb",
            ServedVersionPinned = true,
            UpdatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Plugin>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne";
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
        string expectedLatestVersionID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8";
        string expectedManifestVersion = "1.2.0";
        string expectedMarketplaceID = "marketplace_01HxQ3v9KpZ2mTn8RwLc4Ys7";
        string expectedName = "code-review-helper";
        ApiEnum<string, PluginInstallationPreference> expectedOrganizationInstallationPreference =
            PluginInstallationPreference.AutoInstall;
        bool expectedOrganizationInstallationPreferenceInherited = true;
        PluginOwner expectedOwner = new PluginOwnerOrganization();
        ApiEnum<string, PluginReach> expectedReach = PluginReach.Contained;
        string expectedServedVersionID = "pluginver_01K9wPcHd4Rm2Tx8Vq6Ln3Sb";
        bool expectedServedVersionPinned = true;
        JsonElement expectedType = JsonSerializer.SerializeToElement("plugin");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z");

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
        Assert.Equal(expectedLatestVersionID, deserialized.LatestVersionID);
        Assert.Equal(expectedManifestVersion, deserialized.ManifestVersion);
        Assert.Equal(expectedMarketplaceID, deserialized.MarketplaceID);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(
            expectedOrganizationInstallationPreference,
            deserialized.OrganizationInstallationPreference
        );
        Assert.Equal(
            expectedOrganizationInstallationPreferenceInherited,
            deserialized.OrganizationInstallationPreferenceInherited
        );
        Assert.Equal(expectedOwner, deserialized.Owner);
        Assert.Equal(expectedReach, deserialized.Reach);
        Assert.Equal(expectedServedVersionID, deserialized.ServedVersionID);
        Assert.Equal(expectedServedVersionPinned, deserialized.ServedVersionPinned);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Plugin
        {
            ID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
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
            LatestVersionID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8",
            ManifestVersion = "1.2.0",
            MarketplaceID = "marketplace_01HxQ3v9KpZ2mTn8RwLc4Ys7",
            Name = "code-review-helper",
            OrganizationInstallationPreference = PluginInstallationPreference.AutoInstall,
            OrganizationInstallationPreferenceInherited = true,
            Owner = new PluginOwnerOrganization(),
            Reach = PluginReach.Contained,
            ServedVersionID = "pluginver_01K9wPcHd4Rm2Tx8Vq6Ln3Sb",
            ServedVersionPinned = true,
            UpdatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Plugin
        {
            ID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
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
            LatestVersionID = "pluginver_01KaZmQpRsTuVwXyZ2b4c6d8",
            ManifestVersion = "1.2.0",
            MarketplaceID = "marketplace_01HxQ3v9KpZ2mTn8RwLc4Ys7",
            Name = "code-review-helper",
            OrganizationInstallationPreference = PluginInstallationPreference.AutoInstall,
            OrganizationInstallationPreferenceInherited = true,
            Owner = new PluginOwnerOrganization(),
            Reach = PluginReach.Contained,
            ServedVersionID = "pluginver_01K9wPcHd4Rm2Tx8Vq6Ln3Sb",
            ServedVersionPinned = true,
            UpdatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
        };

        Plugin copied = new(model);

        Assert.Equal(model, copied);
    }
}
