using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BetaManagedAgentsBedrockMcpElicitationUrlRequestTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockMcpElicitationUrlRequest
        {
            Message = "message",
            Url = "url",
        };

        string expectedMessage = "message";
        JsonElement expectedType = JsonSerializer.SerializeToElement("url");
        string expectedUrl = "url";

        Assert.Equal(expectedMessage, model.Message);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUrl, model.Url);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockMcpElicitationUrlRequest
        {
            Message = "message",
            Url = "url",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockMcpElicitationUrlRequest>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockMcpElicitationUrlRequest
        {
            Message = "message",
            Url = "url",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockMcpElicitationUrlRequest>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedMessage = "message";
        JsonElement expectedType = JsonSerializer.SerializeToElement("url");
        string expectedUrl = "url";

        Assert.Equal(expectedMessage, deserialized.Message);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUrl, deserialized.Url);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockMcpElicitationUrlRequest
        {
            Message = "message",
            Url = "url",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockMcpElicitationUrlRequest
        {
            Message = "message",
            Url = "url",
        };

        BetaManagedAgentsBedrockMcpElicitationUrlRequest copied = new(model);

        Assert.Equal(model, copied);
    }
}
