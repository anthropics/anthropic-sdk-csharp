using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Agents;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsBedrockAgentToolParamsTest : TestBase
{
    [Fact]
    public void AgentToolset20260401ValidationWorks()
    {
        BetaManagedAgentsBedrockAgentToolParams value =
            new BetaManagedAgentsAgentToolset20260401Params()
            {
                Configs =
                [
                    new BetaManagedAgentsBashToolConfigParams()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                        Type = Type.Bash,
                    },
                ],
                DefaultConfig = new()
                {
                    Enabled = true,
                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                },
            };
        value.Validate();
    }

    [Fact]
    public void McpToolsetValidationWorks()
    {
        BetaManagedAgentsBedrockAgentToolParams value = new BetaManagedAgentsMcpToolsetParams()
        {
            McpServerName = "x",
            Configs =
            [
                new()
                {
                    Name = "x",
                    Enabled = true,
                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                },
            ],
            DefaultConfig = new()
            {
                Enabled = true,
                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
            },
        };
        value.Validate();
    }

    [Fact]
    public void CustomValidationWorks()
    {
        BetaManagedAgentsBedrockAgentToolParams value = new BetaManagedAgentsCustomToolParams()
        {
            Description = "x",
            InputSchema = new()
            {
                Properties = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Required = ["string"],
            },
            Name = "name",
            PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
        };
        value.Validate();
    }

    [Fact]
    public void MemoryToolset20261030ValidationWorks()
    {
        BetaManagedAgentsBedrockAgentToolParams value =
            new BetaManagedAgentsMemoryToolset20261030Params()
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
        value.Validate();
    }

    [Fact]
    public void AgentToolset20260401SerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockAgentToolParams value =
            new BetaManagedAgentsAgentToolset20260401Params()
            {
                Configs =
                [
                    new BetaManagedAgentsBashToolConfigParams()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                        Type = Type.Bash,
                    },
                ],
                DefaultConfig = new()
                {
                    Enabled = true,
                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                },
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgentToolParams>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void McpToolsetSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockAgentToolParams value = new BetaManagedAgentsMcpToolsetParams()
        {
            McpServerName = "x",
            Configs =
            [
                new()
                {
                    Name = "x",
                    Enabled = true,
                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                },
            ],
            DefaultConfig = new()
            {
                Enabled = true,
                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
            },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgentToolParams>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CustomSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockAgentToolParams value = new BetaManagedAgentsCustomToolParams()
        {
            Description = "x",
            InputSchema = new()
            {
                Properties = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Required = ["string"],
            },
            Name = "name",
            PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgentToolParams>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void MemoryToolset20261030SerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockAgentToolParams value =
            new BetaManagedAgentsMemoryToolset20261030Params()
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
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgentToolParams>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentToolset20260401TypeWorks()
    {
        BetaManagedAgentsBedrockAgentToolParams value =
            new BetaManagedAgentsAgentToolset20260401Params()
            {
                Configs =
                [
                    new BetaManagedAgentsBashToolConfigParams()
                    {
                        Enabled = true,
                        PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                        Type = Type.Bash,
                    },
                ],
                DefaultConfig = new()
                {
                    Enabled = true,
                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                },
            };
        Assert.Equal(
            BetaManagedAgentsBedrockAgentToolParamsType.AgentToolset20260401,
            value.Type.Value()
        );
    }

    [Fact]
    public void McpToolsetTypeWorks()
    {
        BetaManagedAgentsBedrockAgentToolParams value = new BetaManagedAgentsMcpToolsetParams()
        {
            McpServerName = "x",
            Configs =
            [
                new()
                {
                    Name = "x",
                    Enabled = true,
                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                },
            ],
            DefaultConfig = new()
            {
                Enabled = true,
                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
            },
        };
        Assert.Equal(BetaManagedAgentsBedrockAgentToolParamsType.McpToolset, value.Type.Value());
    }

    [Fact]
    public void CustomTypeWorks()
    {
        BetaManagedAgentsBedrockAgentToolParams value = new BetaManagedAgentsCustomToolParams()
        {
            Description = "x",
            InputSchema = new()
            {
                Properties = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Required = ["string"],
            },
            Name = "name",
            PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
        };
        Assert.Equal(BetaManagedAgentsBedrockAgentToolParamsType.Custom, value.Type.Value());
    }

    [Fact]
    public void MemoryToolset20261030TypeWorks()
    {
        BetaManagedAgentsBedrockAgentToolParams value =
            new BetaManagedAgentsMemoryToolset20261030Params()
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
        Assert.Equal(
            BetaManagedAgentsBedrockAgentToolParamsType.MemoryToolset20261030,
            value.Type.Value()
        );
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsBedrockAgentToolParams value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "agent_toolset_20260401"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsBedrockAgentToolParamsType> expectedType =
            BetaManagedAgentsBedrockAgentToolParamsType.AgentToolset20260401;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsBedrockAgentToolParams emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsBedrockAgentToolParamsTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockAgentToolParamsType.AgentToolset20260401)]
    [InlineData(BetaManagedAgentsBedrockAgentToolParamsType.McpToolset)]
    [InlineData(BetaManagedAgentsBedrockAgentToolParamsType.Custom)]
    [InlineData(BetaManagedAgentsBedrockAgentToolParamsType.MemoryToolset20261030)]
    public void Validation_Works(BetaManagedAgentsBedrockAgentToolParamsType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockAgentToolParamsType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockAgentToolParamsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        BetaManagedAgentsBedrockAgentToolParamsType.AgentToolset20260401,
        1856841940,
        "agent_toolset_20260401"
    )]
    [InlineData(BetaManagedAgentsBedrockAgentToolParamsType.McpToolset, 1798358468, "mcp_toolset")]
    [InlineData(BetaManagedAgentsBedrockAgentToolParamsType.Custom, 201725516, "custom")]
    [InlineData(
        BetaManagedAgentsBedrockAgentToolParamsType.MemoryToolset20261030,
        122014188,
        "memory_toolset_20261030"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockAgentToolParamsType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockAgentToolParamsType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockAgentToolParamsType>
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
            ApiEnum<string, BetaManagedAgentsBedrockAgentToolParamsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockAgentToolParamsType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
