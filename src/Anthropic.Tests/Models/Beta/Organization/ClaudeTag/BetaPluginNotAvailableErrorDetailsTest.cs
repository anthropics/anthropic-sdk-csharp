using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag;

public class BetaPluginNotAvailableErrorDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaPluginNotAvailableErrorDetails { PluginIds = ["string"] };

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement("plugin_not_available");
        List<string> expectedPluginIds = ["string"];

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, model.ErrorCode));
        Assert.Equal(expectedPluginIds.Count, model.PluginIds.Count);
        for (int i = 0; i < expectedPluginIds.Count; i++)
        {
            Assert.Equal(expectedPluginIds[i], model.PluginIds[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaPluginNotAvailableErrorDetails { PluginIds = ["string"] };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaPluginNotAvailableErrorDetails>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaPluginNotAvailableErrorDetails { PluginIds = ["string"] };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaPluginNotAvailableErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement("plugin_not_available");
        List<string> expectedPluginIds = ["string"];

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, deserialized.ErrorCode));
        Assert.Equal(expectedPluginIds.Count, deserialized.PluginIds.Count);
        for (int i = 0; i < expectedPluginIds.Count; i++)
        {
            Assert.Equal(expectedPluginIds[i], deserialized.PluginIds[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaPluginNotAvailableErrorDetails { PluginIds = ["string"] };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaPluginNotAvailableErrorDetails { PluginIds = ["string"] };

        BetaPluginNotAvailableErrorDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}
