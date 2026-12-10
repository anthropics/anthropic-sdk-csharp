using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BetaManagedAgentsBedrockImageBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockImageBlock
        {
            Source = new BetaManagedAgentsBase64ImageSource() { Data = "x", MediaType = "x" },
        };

        BetaManagedAgentsBedrockImageSource expectedSource =
            new BetaManagedAgentsBase64ImageSource() { Data = "x", MediaType = "x" };
        JsonElement expectedType = JsonSerializer.SerializeToElement("image");

        Assert.Equal(expectedSource, model.Source);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockImageBlock
        {
            Source = new BetaManagedAgentsBase64ImageSource() { Data = "x", MediaType = "x" },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockImageBlock>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockImageBlock
        {
            Source = new BetaManagedAgentsBase64ImageSource() { Data = "x", MediaType = "x" },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockImageBlock>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        BetaManagedAgentsBedrockImageSource expectedSource =
            new BetaManagedAgentsBase64ImageSource() { Data = "x", MediaType = "x" };
        JsonElement expectedType = JsonSerializer.SerializeToElement("image");

        Assert.Equal(expectedSource, deserialized.Source);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockImageBlock
        {
            Source = new BetaManagedAgentsBase64ImageSource() { Data = "x", MediaType = "x" },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockImageBlock
        {
            Source = new BetaManagedAgentsBase64ImageSource() { Data = "x", MediaType = "x" },
        };

        BetaManagedAgentsBedrockImageBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}
