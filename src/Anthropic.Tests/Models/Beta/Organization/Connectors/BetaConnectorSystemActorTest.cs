using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Connectors;

namespace Anthropic.Tests.Models.Beta.Organization.Connectors;

public class BetaConnectorSystemActorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaConnectorSystemActor { Service = "default-connectors" };

        string expectedService = "default-connectors";
        JsonElement expectedType = JsonSerializer.SerializeToElement("system_actor");

        Assert.Equal(expectedService, model.Service);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaConnectorSystemActor { Service = "default-connectors" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnectorSystemActor>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaConnectorSystemActor { Service = "default-connectors" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnectorSystemActor>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedService = "default-connectors";
        JsonElement expectedType = JsonSerializer.SerializeToElement("system_actor");

        Assert.Equal(expectedService, deserialized.Service);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaConnectorSystemActor { Service = "default-connectors" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaConnectorSystemActor { Service = "default-connectors" };

        BetaConnectorSystemActor copied = new(model);

        Assert.Equal(model, copied);
    }
}
