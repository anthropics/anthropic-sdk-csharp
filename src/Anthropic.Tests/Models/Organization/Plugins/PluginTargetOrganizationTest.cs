using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Organization.Plugins;

namespace Anthropic.Tests.Models.Organization.Plugins;

public class PluginTargetOrganizationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PluginTargetOrganization { };

        JsonElement expectedType = JsonSerializer.SerializeToElement("organization");

        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PluginTargetOrganization { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginTargetOrganization>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PluginTargetOrganization { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginTargetOrganization>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedType = JsonSerializer.SerializeToElement("organization");

        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PluginTargetOrganization { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PluginTargetOrganization { };

        PluginTargetOrganization copied = new(model);

        Assert.Equal(model, copied);
    }
}
