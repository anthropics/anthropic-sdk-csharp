using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BetaManagedAgentsBedrockMcpElicitationDeclineTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockMcpElicitationDecline { };

        JsonElement expectedType = JsonSerializer.SerializeToElement("decline");

        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockMcpElicitationDecline { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockMcpElicitationDecline>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockMcpElicitationDecline { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockMcpElicitationDecline>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        JsonElement expectedType = JsonSerializer.SerializeToElement("decline");

        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockMcpElicitationDecline { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockMcpElicitationDecline { };

        BetaManagedAgentsBedrockMcpElicitationDecline copied = new(model);

        Assert.Equal(model, copied);
    }
}
