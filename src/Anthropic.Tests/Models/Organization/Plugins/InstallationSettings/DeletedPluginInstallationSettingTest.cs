using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Organization.Plugins;
using Anthropic.Models.Organization.Plugins.InstallationSettings;

namespace Anthropic.Tests.Models.Organization.Plugins.InstallationSettings;

public class DeletedPluginInstallationSettingTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new DeletedPluginInstallationSetting
        {
            PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
            Target = new PluginTargetOrganization(),
        };

        string expectedPluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne";
        PluginInstallationTarget expectedTarget = new PluginTargetOrganization();
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "plugin_installation_setting_deleted"
        );

        Assert.Equal(expectedPluginID, model.PluginID);
        Assert.Equal(expectedTarget, model.Target);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new DeletedPluginInstallationSetting
        {
            PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
            Target = new PluginTargetOrganization(),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DeletedPluginInstallationSetting>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new DeletedPluginInstallationSetting
        {
            PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
            Target = new PluginTargetOrganization(),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DeletedPluginInstallationSetting>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedPluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne";
        PluginInstallationTarget expectedTarget = new PluginTargetOrganization();
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "plugin_installation_setting_deleted"
        );

        Assert.Equal(expectedPluginID, deserialized.PluginID);
        Assert.Equal(expectedTarget, deserialized.Target);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new DeletedPluginInstallationSetting
        {
            PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
            Target = new PluginTargetOrganization(),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new DeletedPluginInstallationSetting
        {
            PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
            Target = new PluginTargetOrganization(),
        };

        DeletedPluginInstallationSetting copied = new(model);

        Assert.Equal(model, copied);
    }
}
