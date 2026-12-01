using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Agents;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsMemoryToolset20261030ParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsMemoryToolset20261030Params
        {
            Configs =
            [
                new()
                {
                    Name = BetaManagedAgentsMemoryToolName.MemoryList,
                    Enabled = true,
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

        JsonElement expectedType = JsonSerializer.SerializeToElement("memory_toolset_20261030");
        List<BetaManagedAgentsMemoryToolConfigParams> expectedConfigs =
        [
            new()
            {
                Name = BetaManagedAgentsMemoryToolName.MemoryList,
                Enabled = true,
                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                Type = BetaManagedAgentsMemoryToolName.MemoryList,
            },
        ];
        BetaManagedAgentsAgentToolsetDefaultConfigParams expectedDefaultConfig = new()
        {
            Enabled = true,
            PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
        };

        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.NotNull(model.Configs);
        Assert.Equal(expectedConfigs.Count, model.Configs.Count);
        for (int i = 0; i < expectedConfigs.Count; i++)
        {
            Assert.Equal(expectedConfigs[i], model.Configs[i]);
        }
        Assert.Equal(expectedDefaultConfig, model.DefaultConfig);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsMemoryToolset20261030Params
        {
            Configs =
            [
                new()
                {
                    Name = BetaManagedAgentsMemoryToolName.MemoryList,
                    Enabled = true,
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMemoryToolset20261030Params>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsMemoryToolset20261030Params
        {
            Configs =
            [
                new()
                {
                    Name = BetaManagedAgentsMemoryToolName.MemoryList,
                    Enabled = true,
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMemoryToolset20261030Params>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedType = JsonSerializer.SerializeToElement("memory_toolset_20261030");
        List<BetaManagedAgentsMemoryToolConfigParams> expectedConfigs =
        [
            new()
            {
                Name = BetaManagedAgentsMemoryToolName.MemoryList,
                Enabled = true,
                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                Type = BetaManagedAgentsMemoryToolName.MemoryList,
            },
        ];
        BetaManagedAgentsAgentToolsetDefaultConfigParams expectedDefaultConfig = new()
        {
            Enabled = true,
            PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
        };

        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.NotNull(deserialized.Configs);
        Assert.Equal(expectedConfigs.Count, deserialized.Configs.Count);
        for (int i = 0; i < expectedConfigs.Count; i++)
        {
            Assert.Equal(expectedConfigs[i], deserialized.Configs[i]);
        }
        Assert.Equal(expectedDefaultConfig, deserialized.DefaultConfig);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsMemoryToolset20261030Params
        {
            Configs =
            [
                new()
                {
                    Name = BetaManagedAgentsMemoryToolName.MemoryList,
                    Enabled = true,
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
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaManagedAgentsMemoryToolset20261030Params { };

        Assert.Null(model.Configs);
        Assert.False(model.RawData.ContainsKey("configs"));
        Assert.Null(model.DefaultConfig);
        Assert.False(model.RawData.ContainsKey("default_config"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaManagedAgentsMemoryToolset20261030Params { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BetaManagedAgentsMemoryToolset20261030Params
        {
            Configs = null,
            DefaultConfig = null,
        };

        Assert.Null(model.Configs);
        Assert.True(model.RawData.ContainsKey("configs"));
        Assert.Null(model.DefaultConfig);
        Assert.True(model.RawData.ContainsKey("default_config"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaManagedAgentsMemoryToolset20261030Params
        {
            Configs = null,
            DefaultConfig = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsMemoryToolset20261030Params
        {
            Configs =
            [
                new()
                {
                    Name = BetaManagedAgentsMemoryToolName.MemoryList,
                    Enabled = true,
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

        BetaManagedAgentsMemoryToolset20261030Params copied = new(model);

        Assert.Equal(model, copied);
    }
}
