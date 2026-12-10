using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsAwsAgentCoreGatewayMcpServerParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams
        {
            GatewayArn =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
            Name = "example-mcp",
        };

        string expectedGatewayArn =
            "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5";
        string expectedName = "example-mcp";
        JsonElement expectedType = JsonSerializer.SerializeToElement("aws_agentcore_gateway");

        Assert.Equal(expectedGatewayArn, model.GatewayArn);
        Assert.Equal(expectedName, model.Name);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams
        {
            GatewayArn =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
            Name = "example-mcp",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams
        {
            GatewayArn =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
            Name = "example-mcp",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedGatewayArn =
            "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5";
        string expectedName = "example-mcp";
        JsonElement expectedType = JsonSerializer.SerializeToElement("aws_agentcore_gateway");

        Assert.Equal(expectedGatewayArn, deserialized.GatewayArn);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams
        {
            GatewayArn =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
            Name = "example-mcp",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams
        {
            GatewayArn =
                "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
            Name = "example-mcp",
        };

        BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams copied = new(model);

        Assert.Equal(model, copied);
    }
}
