using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Agents;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsMemoryToolset20261030Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsMemoryToolset20261030
        {
            Configs =
            [
                new()
                {
                    Enabled = true,
                    Name = BetaManagedAgentsMemoryToolName.MemoryList,
                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                    Type = BetaManagedAgentsMemoryToolName.MemoryList,
                },
            ],
            DefaultConfig = new()
            {
                Enabled = true,
                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
            },
        };

        List<BetaManagedAgentsMemoryToolConfig> expectedConfigs =
        [
            new()
            {
                Enabled = true,
                Name = BetaManagedAgentsMemoryToolName.MemoryList,
                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                Type = BetaManagedAgentsMemoryToolName.MemoryList,
            },
        ];
        BetaManagedAgentsAgentToolsetDefaultConfig expectedDefaultConfig = new()
        {
            Enabled = true,
            PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
        };
        JsonElement expectedType = JsonSerializer.SerializeToElement("memory_toolset_20261030");

        Assert.Equal(expectedConfigs.Count, model.Configs.Count);
        for (int i = 0; i < expectedConfigs.Count; i++)
        {
            Assert.Equal(expectedConfigs[i], model.Configs[i]);
        }
        Assert.Equal(expectedDefaultConfig, model.DefaultConfig);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsMemoryToolset20261030
        {
            Configs =
            [
                new()
                {
                    Enabled = true,
                    Name = BetaManagedAgentsMemoryToolName.MemoryList,
                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                    Type = BetaManagedAgentsMemoryToolName.MemoryList,
                },
            ],
            DefaultConfig = new()
            {
                Enabled = true,
                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMemoryToolset20261030>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsMemoryToolset20261030
        {
            Configs =
            [
                new()
                {
                    Enabled = true,
                    Name = BetaManagedAgentsMemoryToolName.MemoryList,
                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                    Type = BetaManagedAgentsMemoryToolName.MemoryList,
                },
            ],
            DefaultConfig = new()
            {
                Enabled = true,
                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMemoryToolset20261030>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<BetaManagedAgentsMemoryToolConfig> expectedConfigs =
        [
            new()
            {
                Enabled = true,
                Name = BetaManagedAgentsMemoryToolName.MemoryList,
                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                Type = BetaManagedAgentsMemoryToolName.MemoryList,
            },
        ];
        BetaManagedAgentsAgentToolsetDefaultConfig expectedDefaultConfig = new()
        {
            Enabled = true,
            PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
        };
        JsonElement expectedType = JsonSerializer.SerializeToElement("memory_toolset_20261030");

        Assert.Equal(expectedConfigs.Count, deserialized.Configs.Count);
        for (int i = 0; i < expectedConfigs.Count; i++)
        {
            Assert.Equal(expectedConfigs[i], deserialized.Configs[i]);
        }
        Assert.Equal(expectedDefaultConfig, deserialized.DefaultConfig);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsMemoryToolset20261030
        {
            Configs =
            [
                new()
                {
                    Enabled = true,
                    Name = BetaManagedAgentsMemoryToolName.MemoryList,
                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                    Type = BetaManagedAgentsMemoryToolName.MemoryList,
                },
            ],
            DefaultConfig = new()
            {
                Enabled = true,
                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
            },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsMemoryToolset20261030
        {
            Configs =
            [
                new()
                {
                    Enabled = true,
                    Name = BetaManagedAgentsMemoryToolName.MemoryList,
                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                    Type = BetaManagedAgentsMemoryToolName.MemoryList,
                },
            ],
            DefaultConfig = new()
            {
                Enabled = true,
                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
            },
        };

        BetaManagedAgentsMemoryToolset20261030 copied = new(model);

        Assert.Equal(model, copied);
    }
}
