using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Agents;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsBedrockAgentToolTest : TestBase
{
    [Fact]
    public void AgentToolset20260401ValidationWorks()
    {
        BetaManagedAgentsBedrockAgentTool value = new BetaManagedAgentsAgentToolset20260401()
        {
            Configs =
            [
                new BetaManagedAgentsBashToolConfig()
                {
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
    public void McpToolsetValidationWorks()
    {
        BetaManagedAgentsBedrockAgentTool value = new BetaManagedAgentsMcpToolset()
        {
            Configs =
            [
                new()
                {
                    Enabled = true,
                    Name = "name",
                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                },
            ],
            DefaultConfig = new()
            {
                Enabled = true,
                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
            },
            McpServerName = "mcp_server_name",
        };
        value.Validate();
    }

    [Fact]
    public void CustomValidationWorks()
    {
        BetaManagedAgentsBedrockAgentTool value = new BetaManagedAgentsCustomTool()
        {
            Description = "description",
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
        BetaManagedAgentsBedrockAgentTool value = new BetaManagedAgentsMemoryToolset20261030()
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
        value.Validate();
    }

    [Fact]
    public void AgentToolset20260401SerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockAgentTool value = new BetaManagedAgentsAgentToolset20260401()
        {
            Configs =
            [
                new BetaManagedAgentsBashToolConfig()
                {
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgentTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void McpToolsetSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockAgentTool value = new BetaManagedAgentsMcpToolset()
        {
            Configs =
            [
                new()
                {
                    Enabled = true,
                    Name = "name",
                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                },
            ],
            DefaultConfig = new()
            {
                Enabled = true,
                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
            },
            McpServerName = "mcp_server_name",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgentTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CustomSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockAgentTool value = new BetaManagedAgentsCustomTool()
        {
            Description = "description",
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
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgentTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void MemoryToolset20261030SerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockAgentTool value = new BetaManagedAgentsMemoryToolset20261030()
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
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgentTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentToolset20260401TypeWorks()
    {
        BetaManagedAgentsBedrockAgentTool value = new BetaManagedAgentsAgentToolset20260401()
        {
            Configs =
            [
                new BetaManagedAgentsBashToolConfig()
                {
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
        Assert.Equal(
            BetaManagedAgentsBedrockAgentToolType.AgentToolset20260401,
            value.Type.Value()
        );
    }

    [Fact]
    public void McpToolsetTypeWorks()
    {
        BetaManagedAgentsBedrockAgentTool value = new BetaManagedAgentsMcpToolset()
        {
            Configs =
            [
                new()
                {
                    Enabled = true,
                    Name = "name",
                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                },
            ],
            DefaultConfig = new()
            {
                Enabled = true,
                PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
            },
            McpServerName = "mcp_server_name",
        };
        Assert.Equal(BetaManagedAgentsBedrockAgentToolType.McpToolset, value.Type.Value());
    }

    [Fact]
    public void CustomTypeWorks()
    {
        BetaManagedAgentsBedrockAgentTool value = new BetaManagedAgentsCustomTool()
        {
            Description = "description",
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
        Assert.Equal(BetaManagedAgentsBedrockAgentToolType.Custom, value.Type.Value());
    }

    [Fact]
    public void MemoryToolset20261030TypeWorks()
    {
        BetaManagedAgentsBedrockAgentTool value = new BetaManagedAgentsMemoryToolset20261030()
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
        Assert.Equal(
            BetaManagedAgentsBedrockAgentToolType.MemoryToolset20261030,
            value.Type.Value()
        );
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsBedrockAgentTool value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "agent_toolset_20260401"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsBedrockAgentToolType> expectedType =
            BetaManagedAgentsBedrockAgentToolType.AgentToolset20260401;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsBedrockAgentTool emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsBedrockAgentToolTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockAgentToolType.AgentToolset20260401)]
    [InlineData(BetaManagedAgentsBedrockAgentToolType.McpToolset)]
    [InlineData(BetaManagedAgentsBedrockAgentToolType.Custom)]
    [InlineData(BetaManagedAgentsBedrockAgentToolType.MemoryToolset20261030)]
    public void Validation_Works(BetaManagedAgentsBedrockAgentToolType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockAgentToolType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockAgentToolType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        BetaManagedAgentsBedrockAgentToolType.AgentToolset20260401,
        1856841940,
        "agent_toolset_20260401"
    )]
    [InlineData(BetaManagedAgentsBedrockAgentToolType.McpToolset, 1798358468, "mcp_toolset")]
    [InlineData(BetaManagedAgentsBedrockAgentToolType.Custom, 201725516, "custom")]
    [InlineData(
        BetaManagedAgentsBedrockAgentToolType.MemoryToolset20261030,
        122014188,
        "memory_toolset_20261030"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockAgentToolType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockAgentToolType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockAgentToolType>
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
            ApiEnum<string, BetaManagedAgentsBedrockAgentToolType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockAgentToolType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
