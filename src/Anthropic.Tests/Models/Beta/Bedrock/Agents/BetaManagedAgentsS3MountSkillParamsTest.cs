using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsS3MountSkillParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsS3MountSkillParams
        {
            MountPath = "/mnt/team-skills",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/skills/claims/",
        };

        string expectedMountPath = "/mnt/team-skills";
        string expectedRegion = "us-east-1";
        string expectedS3Uri = "s3://acme-agents/skills/claims/";
        JsonElement expectedType = JsonSerializer.SerializeToElement("s3_mount");

        Assert.Equal(expectedMountPath, model.MountPath);
        Assert.Equal(expectedRegion, model.Region);
        Assert.Equal(expectedS3Uri, model.S3Uri);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsS3MountSkillParams
        {
            MountPath = "/mnt/team-skills",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/skills/claims/",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsS3MountSkillParams>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsS3MountSkillParams
        {
            MountPath = "/mnt/team-skills",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/skills/claims/",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsS3MountSkillParams>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedMountPath = "/mnt/team-skills";
        string expectedRegion = "us-east-1";
        string expectedS3Uri = "s3://acme-agents/skills/claims/";
        JsonElement expectedType = JsonSerializer.SerializeToElement("s3_mount");

        Assert.Equal(expectedMountPath, deserialized.MountPath);
        Assert.Equal(expectedRegion, deserialized.Region);
        Assert.Equal(expectedS3Uri, deserialized.S3Uri);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsS3MountSkillParams
        {
            MountPath = "/mnt/team-skills",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/skills/claims/",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsS3MountSkillParams
        {
            MountPath = "/mnt/team-skills",
            Region = "us-east-1",
            S3Uri = "s3://acme-agents/skills/claims/",
        };

        BetaManagedAgentsS3MountSkillParams copied = new(model);

        Assert.Equal(model, copied);
    }
}
