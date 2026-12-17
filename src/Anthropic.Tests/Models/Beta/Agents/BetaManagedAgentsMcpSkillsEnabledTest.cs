using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Agents;

namespace Anthropic.Tests.Models.Beta.Agents;

public class BetaManagedAgentsMcpSkillsEnabledTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsMcpSkillsEnabled
        {
            DefaultConfig = new(new BetaManagedAgentsAlwaysAllowPolicy()),
        };

        BetaManagedAgentsMcpSkillsDefaultConfig expectedDefaultConfig = new(
            new BetaManagedAgentsAlwaysAllowPolicy()
        );
        JsonElement expectedType = JsonSerializer.SerializeToElement("enabled");

        Assert.Equal(expectedDefaultConfig, model.DefaultConfig);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsMcpSkillsEnabled
        {
            DefaultConfig = new(new BetaManagedAgentsAlwaysAllowPolicy()),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillsEnabled>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsMcpSkillsEnabled
        {
            DefaultConfig = new(new BetaManagedAgentsAlwaysAllowPolicy()),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillsEnabled>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        BetaManagedAgentsMcpSkillsDefaultConfig expectedDefaultConfig = new(
            new BetaManagedAgentsAlwaysAllowPolicy()
        );
        JsonElement expectedType = JsonSerializer.SerializeToElement("enabled");

        Assert.Equal(expectedDefaultConfig, deserialized.DefaultConfig);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsMcpSkillsEnabled
        {
            DefaultConfig = new(new BetaManagedAgentsAlwaysAllowPolicy()),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsMcpSkillsEnabled
        {
            DefaultConfig = new(new BetaManagedAgentsAlwaysAllowPolicy()),
        };

        BetaManagedAgentsMcpSkillsEnabled copied = new(model);

        Assert.Equal(model, copied);
    }
}
