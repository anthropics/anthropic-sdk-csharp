using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsSandboxPathSkillTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsSandboxPathSkill { Path = "/workspace/skills" };

        string expectedPath = "/workspace/skills";
        JsonElement expectedType = JsonSerializer.SerializeToElement("sandbox_path");

        Assert.Equal(expectedPath, model.Path);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsSandboxPathSkill { Path = "/workspace/skills" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsSandboxPathSkill>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsSandboxPathSkill { Path = "/workspace/skills" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsSandboxPathSkill>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedPath = "/workspace/skills";
        JsonElement expectedType = JsonSerializer.SerializeToElement("sandbox_path");

        Assert.Equal(expectedPath, deserialized.Path);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsSandboxPathSkill { Path = "/workspace/skills" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsSandboxPathSkill { Path = "/workspace/skills" };

        BetaManagedAgentsSandboxPathSkill copied = new(model);

        Assert.Equal(model, copied);
    }
}
