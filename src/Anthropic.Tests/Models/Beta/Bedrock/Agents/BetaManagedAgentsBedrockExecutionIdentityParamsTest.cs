using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Agents;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsBedrockExecutionIdentityParamsTest : TestBase
{
    [Fact]
    public void AwsRoleValidationWorks()
    {
        BetaManagedAgentsBedrockExecutionIdentityParams value =
            new BetaManagedAgentsAwsRoleExecutionIdentityParams("arn:aws:iam::228601553692:role/T");
        value.Validate();
    }

    [Fact]
    public void AwsRoleSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockExecutionIdentityParams value =
            new BetaManagedAgentsAwsRoleExecutionIdentityParams("arn:aws:iam::228601553692:role/T");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockExecutionIdentityParams>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AwsRoleTypeWorks()
    {
        BetaManagedAgentsBedrockExecutionIdentityParams value =
            new BetaManagedAgentsAwsRoleExecutionIdentityParams("arn:aws:iam::228601553692:role/T");
        Assert.Equal(
            BetaManagedAgentsBedrockExecutionIdentityParamsType.AwsRole,
            value.Type.Value()
        );
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsBedrockExecutionIdentityParams value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "aws_role"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsBedrockExecutionIdentityParamsType> expectedType =
            BetaManagedAgentsBedrockExecutionIdentityParamsType.AwsRole;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsBedrockExecutionIdentityParams emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsBedrockExecutionIdentityParamsTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockExecutionIdentityParamsType.AwsRole)]
    public void Validation_Works(BetaManagedAgentsBedrockExecutionIdentityParamsType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockExecutionIdentityParamsType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockExecutionIdentityParamsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        BetaManagedAgentsBedrockExecutionIdentityParamsType.AwsRole,
        2068985274,
        "aws_role"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockExecutionIdentityParamsType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockExecutionIdentityParamsType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockExecutionIdentityParamsType>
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
            ApiEnum<string, BetaManagedAgentsBedrockExecutionIdentityParamsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockExecutionIdentityParamsType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
