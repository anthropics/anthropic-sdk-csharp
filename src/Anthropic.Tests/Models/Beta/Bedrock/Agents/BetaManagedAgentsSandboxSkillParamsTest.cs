using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsSandboxSkillParamsTest : TestBase
{
    [Fact]
    public void PathValidationWorks()
    {
        BetaManagedAgentsSandboxSkillParams value = new BetaManagedAgentsSandboxPathSkillParams(
            "/workspace/skills"
        );
        value.Validate();
    }

    [Fact]
    public void S3MountValidationWorks()
    {
        BetaManagedAgentsSandboxSkillParams value = new BetaManagedAgentsS3MountSkillParams()
        {
            MountPath = "/mnt/team-skills",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/skills/claims/",
        };
        value.Validate();
    }

    [Fact]
    public void PathSerializationRoundtripWorks()
    {
        BetaManagedAgentsSandboxSkillParams value = new BetaManagedAgentsSandboxPathSkillParams(
            "/workspace/skills"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsSandboxSkillParams>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void S3MountSerializationRoundtripWorks()
    {
        BetaManagedAgentsSandboxSkillParams value = new BetaManagedAgentsS3MountSkillParams()
        {
            MountPath = "/mnt/team-skills",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/skills/claims/",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsSandboxSkillParams>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PathTypeWorks()
    {
        BetaManagedAgentsSandboxSkillParams value = new BetaManagedAgentsSandboxPathSkillParams(
            "/workspace/skills"
        );
        Assert.Equal(BetaManagedAgentsSandboxSkillParamsType.SandboxPath, value.Type.Value());
    }

    [Fact]
    public void S3MountTypeWorks()
    {
        BetaManagedAgentsSandboxSkillParams value = new BetaManagedAgentsS3MountSkillParams()
        {
            MountPath = "/mnt/team-skills",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/skills/claims/",
        };
        Assert.Equal(BetaManagedAgentsSandboxSkillParamsType.S3Mount, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsSandboxSkillParams value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "sandbox_path"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsSandboxSkillParamsType> expectedType =
            BetaManagedAgentsSandboxSkillParamsType.SandboxPath;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsSandboxSkillParams emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsSandboxSkillParamsTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsSandboxSkillParamsType.SandboxPath)]
    [InlineData(BetaManagedAgentsSandboxSkillParamsType.S3Mount)]
    public void Validation_Works(BetaManagedAgentsSandboxSkillParamsType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsSandboxSkillParamsType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsSandboxSkillParamsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsSandboxSkillParamsType.SandboxPath, 729255067, "sandbox_path")]
    [InlineData(BetaManagedAgentsSandboxSkillParamsType.S3Mount, 962974538, "s3_mount")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsSandboxSkillParamsType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsSandboxSkillParamsType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsSandboxSkillParamsType>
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
            ApiEnum<string, BetaManagedAgentsSandboxSkillParamsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsSandboxSkillParamsType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
