using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsGatewayMcpServerParamsTest : TestBase
{
    [Fact]
    public void AwsAgentCoreValidationWorks()
    {
        BetaManagedAgentsGatewayMcpServerParams value =
            new BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
            {
                GatewayArn =
                    "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                Name = "example-mcp",
            };
        value.Validate();
    }

    [Fact]
    public void AwsAgentCoreSerializationRoundtripWorks()
    {
        BetaManagedAgentsGatewayMcpServerParams value =
            new BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
            {
                GatewayArn =
                    "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                Name = "example-mcp",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsGatewayMcpServerParams>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AwsAgentCoreTypeWorks()
    {
        BetaManagedAgentsGatewayMcpServerParams value =
            new BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams()
            {
                GatewayArn =
                    "arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5",
                Name = "example-mcp",
            };
        Assert.Equal(
            BetaManagedAgentsGatewayMcpServerParamsType.AwsAgentcoreGateway,
            value.Type.Value()
        );
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsGatewayMcpServerParams value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "aws_agentcore_gateway"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsGatewayMcpServerParamsType> expectedType =
            BetaManagedAgentsGatewayMcpServerParamsType.AwsAgentcoreGateway;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsGatewayMcpServerParams emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsGatewayMcpServerParamsTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsGatewayMcpServerParamsType.AwsAgentcoreGateway)]
    public void Validation_Works(BetaManagedAgentsGatewayMcpServerParamsType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsGatewayMcpServerParamsType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsGatewayMcpServerParamsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        BetaManagedAgentsGatewayMcpServerParamsType.AwsAgentcoreGateway,
        520167895,
        "aws_agentcore_gateway"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsGatewayMcpServerParamsType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsGatewayMcpServerParamsType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsGatewayMcpServerParamsType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsGatewayMcpServerParamsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsGatewayMcpServerParamsType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
