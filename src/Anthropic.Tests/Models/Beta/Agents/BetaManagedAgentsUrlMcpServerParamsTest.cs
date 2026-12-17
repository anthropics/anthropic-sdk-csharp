using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Agents;

namespace Anthropic.Tests.Models.Beta.Agents;

public class BetaManagedAgentsUrlMcpServerParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsUrlMcpServerParams
        {
            Name = "example-mcp",
            Url = "https://example-server.modelcontextprotocol.io/sse",
            Skills = new BetaManagedAgentsMcpSkillsEnabledParams()
            {
                DefaultConfig = new()
                {
                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                },
            },
        };

        string expectedName = "example-mcp";
        JsonElement expectedType = JsonSerializer.SerializeToElement("url");
        string expectedUrl = "https://example-server.modelcontextprotocol.io/sse";
        BetaManagedAgentsMcpSkillsParams expectedSkills =
            new BetaManagedAgentsMcpSkillsEnabledParams()
            {
                DefaultConfig = new()
                {
                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                },
            };

        Assert.Equal(expectedName, model.Name);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUrl, model.Url);
        Assert.Equal(expectedSkills, model.Skills);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsUrlMcpServerParams
        {
            Name = "example-mcp",
            Url = "https://example-server.modelcontextprotocol.io/sse",
            Skills = new BetaManagedAgentsMcpSkillsEnabledParams()
            {
                DefaultConfig = new()
                {
                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                },
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsUrlMcpServerParams>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsUrlMcpServerParams
        {
            Name = "example-mcp",
            Url = "https://example-server.modelcontextprotocol.io/sse",
            Skills = new BetaManagedAgentsMcpSkillsEnabledParams()
            {
                DefaultConfig = new()
                {
                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                },
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsUrlMcpServerParams>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedName = "example-mcp";
        JsonElement expectedType = JsonSerializer.SerializeToElement("url");
        string expectedUrl = "https://example-server.modelcontextprotocol.io/sse";
        BetaManagedAgentsMcpSkillsParams expectedSkills =
            new BetaManagedAgentsMcpSkillsEnabledParams()
            {
                DefaultConfig = new()
                {
                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                },
            };

        Assert.Equal(expectedName, deserialized.Name);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUrl, deserialized.Url);
        Assert.Equal(expectedSkills, deserialized.Skills);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsUrlMcpServerParams
        {
            Name = "example-mcp",
            Url = "https://example-server.modelcontextprotocol.io/sse",
            Skills = new BetaManagedAgentsMcpSkillsEnabledParams()
            {
                DefaultConfig = new()
                {
                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                },
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaManagedAgentsUrlMcpServerParams
        {
            Name = "example-mcp",
            Url = "https://example-server.modelcontextprotocol.io/sse",
        };

        Assert.Null(model.Skills);
        Assert.False(model.RawData.ContainsKey("skills"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaManagedAgentsUrlMcpServerParams
        {
            Name = "example-mcp",
            Url = "https://example-server.modelcontextprotocol.io/sse",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BetaManagedAgentsUrlMcpServerParams
        {
            Name = "example-mcp",
            Url = "https://example-server.modelcontextprotocol.io/sse",

            Skills = null,
        };

        Assert.Null(model.Skills);
        Assert.True(model.RawData.ContainsKey("skills"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaManagedAgentsUrlMcpServerParams
        {
            Name = "example-mcp",
            Url = "https://example-server.modelcontextprotocol.io/sse",

            Skills = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsUrlMcpServerParams
        {
            Name = "example-mcp",
            Url = "https://example-server.modelcontextprotocol.io/sse",
            Skills = new BetaManagedAgentsMcpSkillsEnabledParams()
            {
                DefaultConfig = new()
                {
                    PermissionPolicy = new BetaManagedAgentsAlwaysAllowPolicy(),
                },
            },
        };

        BetaManagedAgentsUrlMcpServerParams copied = new(model);

        Assert.Equal(model, copied);
    }
}
