using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Plugins;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Plugins;

public class BetaClaudeTagBundlePluginsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundlePlugins
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            PluginIds = ["plugin_01JyHfbRkZvD1gW7oTqXc3Ne"],
        };

        string expectedBundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq";
        List<string> expectedPluginIds = ["plugin_01JyHfbRkZvD1gW7oTqXc3Ne"];
        JsonElement expectedType = JsonSerializer.SerializeToElement("bundle_plugins");

        Assert.Equal(expectedBundleID, model.BundleID);
        Assert.Equal(expectedPluginIds.Count, model.PluginIds.Count);
        for (int i = 0; i < expectedPluginIds.Count; i++)
        {
            Assert.Equal(expectedPluginIds[i], model.PluginIds[i]);
        }
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundlePlugins
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            PluginIds = ["plugin_01JyHfbRkZvD1gW7oTqXc3Ne"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundlePlugins>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaClaudeTagBundlePlugins
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            PluginIds = ["plugin_01JyHfbRkZvD1gW7oTqXc3Ne"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundlePlugins>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq";
        List<string> expectedPluginIds = ["plugin_01JyHfbRkZvD1gW7oTqXc3Ne"];
        JsonElement expectedType = JsonSerializer.SerializeToElement("bundle_plugins");

        Assert.Equal(expectedBundleID, deserialized.BundleID);
        Assert.Equal(expectedPluginIds.Count, deserialized.PluginIds.Count);
        for (int i = 0; i < expectedPluginIds.Count; i++)
        {
            Assert.Equal(expectedPluginIds[i], deserialized.PluginIds[i]);
        }
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaClaudeTagBundlePlugins
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            PluginIds = ["plugin_01JyHfbRkZvD1gW7oTqXc3Ne"],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaClaudeTagBundlePlugins
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            PluginIds = ["plugin_01JyHfbRkZvD1gW7oTqXc3Ne"],
        };

        BetaClaudeTagBundlePlugins copied = new(model);

        Assert.Equal(model, copied);
    }
}
