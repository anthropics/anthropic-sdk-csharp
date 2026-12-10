using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BetaManagedAgentsBedrockUserMcpElicitationResponseEventParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams
        {
            McpElicitationID = "sevt_",
            Response = new BetaManagedAgentsBedrockMcpElicitationAccept(),
        };

        string expectedMcpElicitationID = "sevt_";
        BetaManagedAgentsBedrockMcpElicitationResponse expectedResponse =
            new BetaManagedAgentsBedrockMcpElicitationAccept();
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "user.mcp_elicitation_response"
        );

        Assert.Equal(expectedMcpElicitationID, model.McpElicitationID);
        Assert.Equal(expectedResponse, model.Response);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams
        {
            McpElicitationID = "sevt_",
            Response = new BetaManagedAgentsBedrockMcpElicitationAccept(),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams
        {
            McpElicitationID = "sevt_",
            Response = new BetaManagedAgentsBedrockMcpElicitationAccept(),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedMcpElicitationID = "sevt_";
        BetaManagedAgentsBedrockMcpElicitationResponse expectedResponse =
            new BetaManagedAgentsBedrockMcpElicitationAccept();
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "user.mcp_elicitation_response"
        );

        Assert.Equal(expectedMcpElicitationID, deserialized.McpElicitationID);
        Assert.Equal(expectedResponse, deserialized.Response);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams
        {
            McpElicitationID = "sevt_",
            Response = new BetaManagedAgentsBedrockMcpElicitationAccept(),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams
        {
            McpElicitationID = "sevt_",
            Response = new BetaManagedAgentsBedrockMcpElicitationAccept(),
        };

        BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams copied = new(model);

        Assert.Equal(model, copied);
    }
}
