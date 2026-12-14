using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Organization.Plugins;
using Anthropic.Models.Organization.Plugins.Shares;

namespace Anthropic.Tests.Models.Organization.Plugins.Shares;

public class PluginShareTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PluginShare
        {
            GrantedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
            Target = new PluginTargetOrganization(),
        };

        DateTimeOffset expectedGrantedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z");
        string expectedPluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne";
        PluginShareTarget expectedTarget = new PluginTargetOrganization();
        JsonElement expectedType = JsonSerializer.SerializeToElement("plugin_share");

        Assert.Equal(expectedGrantedAt, model.GrantedAt);
        Assert.Equal(expectedPluginID, model.PluginID);
        Assert.Equal(expectedTarget, model.Target);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PluginShare
        {
            GrantedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
            Target = new PluginTargetOrganization(),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginShare>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PluginShare
        {
            GrantedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
            Target = new PluginTargetOrganization(),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginShare>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedGrantedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z");
        string expectedPluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne";
        PluginShareTarget expectedTarget = new PluginTargetOrganization();
        JsonElement expectedType = JsonSerializer.SerializeToElement("plugin_share");

        Assert.Equal(expectedGrantedAt, deserialized.GrantedAt);
        Assert.Equal(expectedPluginID, deserialized.PluginID);
        Assert.Equal(expectedTarget, deserialized.Target);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PluginShare
        {
            GrantedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
            Target = new PluginTargetOrganization(),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PluginShare
        {
            GrantedAt = DateTimeOffset.Parse("2026-03-14T09:26:53.589793Z"),
            PluginID = "plugin_01JyHfbRkZvD1gW7oTqXc3Ne",
            Target = new PluginTargetOrganization(),
        };

        PluginShare copied = new(model);

        Assert.Equal(model, copied);
    }
}
