using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Organization.Plugins;
using Anthropic.Models.Organization.Plugins.InstallationSettings;

namespace Anthropic.Tests.Models.Organization.Plugins.InstallationSettings;

public class PluginInstallationSettingTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PluginInstallationSetting
        {
            CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            InstallationPreference = PluginInstallationPreference.AutoInstall,
            PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
            Target = new PluginTargetOrganization(),
            UpdatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
        };

        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z");
        ApiEnum<string, PluginInstallationPreference> expectedInstallationPreference =
            PluginInstallationPreference.AutoInstall;
        string expectedPluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne";
        PluginInstallationTarget expectedTarget = new PluginTargetOrganization();
        JsonElement expectedType = JsonSerializer.SerializeToElement("plugin_installation_setting");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z");

        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedInstallationPreference, model.InstallationPreference);
        Assert.Equal(expectedPluginID, model.PluginID);
        Assert.Equal(expectedTarget, model.Target);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PluginInstallationSetting
        {
            CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            InstallationPreference = PluginInstallationPreference.AutoInstall,
            PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
            Target = new PluginTargetOrganization(),
            UpdatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginInstallationSetting>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PluginInstallationSetting
        {
            CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            InstallationPreference = PluginInstallationPreference.AutoInstall,
            PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
            Target = new PluginTargetOrganization(),
            UpdatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginInstallationSetting>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z");
        ApiEnum<string, PluginInstallationPreference> expectedInstallationPreference =
            PluginInstallationPreference.AutoInstall;
        string expectedPluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne";
        PluginInstallationTarget expectedTarget = new PluginTargetOrganization();
        JsonElement expectedType = JsonSerializer.SerializeToElement("plugin_installation_setting");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z");

        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedInstallationPreference, deserialized.InstallationPreference);
        Assert.Equal(expectedPluginID, deserialized.PluginID);
        Assert.Equal(expectedTarget, deserialized.Target);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PluginInstallationSetting
        {
            CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            InstallationPreference = PluginInstallationPreference.AutoInstall,
            PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
            Target = new PluginTargetOrganization(),
            UpdatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PluginInstallationSetting
        {
            CreatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            InstallationPreference = PluginInstallationPreference.AutoInstall,
            PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
            Target = new PluginTargetOrganization(),
            UpdatedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
        };

        PluginInstallationSetting copied = new(model);

        Assert.Equal(model, copied);
    }
}
