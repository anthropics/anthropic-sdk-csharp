using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsSandboxSkillTest : TestBase
{
    [Fact]
    public void PathValidationWorks()
    {
        BetaManagedAgentsSandboxSkill value = new BetaManagedAgentsSandboxPathSkill(
            "/workspace/skills"
        );
        value.Validate();
    }

    [Fact]
    public void S3MountValidationWorks()
    {
        BetaManagedAgentsSandboxSkill value = new BetaManagedAgentsS3MountSkill()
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
        BetaManagedAgentsSandboxSkill value = new BetaManagedAgentsSandboxPathSkill(
            "/workspace/skills"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsSandboxSkill>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void S3MountSerializationRoundtripWorks()
    {
        BetaManagedAgentsSandboxSkill value = new BetaManagedAgentsS3MountSkill()
        {
            MountPath = "/mnt/team-skills",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/skills/claims/",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsSandboxSkill>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PathTypeWorks()
    {
        BetaManagedAgentsSandboxSkill value = new BetaManagedAgentsSandboxPathSkill(
            "/workspace/skills"
        );
        Assert.Equal(BetaManagedAgentsSandboxSkillType.SandboxPath, value.Type.Value());
    }

    [Fact]
    public void S3MountTypeWorks()
    {
        BetaManagedAgentsSandboxSkill value = new BetaManagedAgentsS3MountSkill()
        {
            MountPath = "/mnt/team-skills",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/skills/claims/",
        };
        Assert.Equal(BetaManagedAgentsSandboxSkillType.S3Mount, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsSandboxSkill value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "sandbox_path"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsSandboxSkillType> expectedType =
            BetaManagedAgentsSandboxSkillType.SandboxPath;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsSandboxSkill emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsSandboxSkillTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsSandboxSkillType.SandboxPath)]
    [InlineData(BetaManagedAgentsSandboxSkillType.S3Mount)]
    public void Validation_Works(BetaManagedAgentsSandboxSkillType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsSandboxSkillType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaManagedAgentsSandboxSkillType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsSandboxSkillType.SandboxPath, 729255067, "sandbox_path")]
    [InlineData(BetaManagedAgentsSandboxSkillType.S3Mount, 962974538, "s3_mount")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsSandboxSkillType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsSandboxSkillType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsSandboxSkillType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaManagedAgentsSandboxSkillType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsSandboxSkillType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
