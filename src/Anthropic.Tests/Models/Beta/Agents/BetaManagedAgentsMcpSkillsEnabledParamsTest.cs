using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Agents;

namespace Anthropic.Tests.Models.Beta.Agents;

public class BetaManagedAgentsMcpSkillsEnabledParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsMcpSkillsEnabledParams
        {
            DefaultConfig = new() { PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy() },
        };

        JsonElement expectedType = JsonSerializer.SerializeToElement("enabled");
        BetaManagedAgentsMcpSkillsDefaultConfigParams expectedDefaultConfig = new()
        {
            PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
        };

        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedDefaultConfig, model.DefaultConfig);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsMcpSkillsEnabledParams
        {
            DefaultConfig = new() { PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy() },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillsEnabledParams>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsMcpSkillsEnabledParams
        {
            DefaultConfig = new() { PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy() },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillsEnabledParams>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedType = JsonSerializer.SerializeToElement("enabled");
        BetaManagedAgentsMcpSkillsDefaultConfigParams expectedDefaultConfig = new()
        {
            PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
        };

        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedDefaultConfig, deserialized.DefaultConfig);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsMcpSkillsEnabledParams
        {
            DefaultConfig = new() { PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy() },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaManagedAgentsMcpSkillsEnabledParams { };

        Assert.Null(model.DefaultConfig);
        Assert.False(model.RawData.ContainsKey("default_config"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaManagedAgentsMcpSkillsEnabledParams { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BetaManagedAgentsMcpSkillsEnabledParams { DefaultConfig = null };

        Assert.Null(model.DefaultConfig);
        Assert.True(model.RawData.ContainsKey("default_config"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaManagedAgentsMcpSkillsEnabledParams { DefaultConfig = null };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsMcpSkillsEnabledParams
        {
            DefaultConfig = new() { PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy() },
        };

        BetaManagedAgentsMcpSkillsEnabledParams copied = new(model);

        Assert.Equal(model, copied);
    }
}
