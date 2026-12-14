using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.Plugins;

namespace Anthropic.Tests.Models.Organization.Plugins;

public class PluginComponentTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PluginComponent
        {
            Description = "description",
            Name = "review-pr",
            Type = PluginComponentType.Skill,
        };

        string expectedDescription = "description";
        string expectedName = "review-pr";
        ApiEnum<string, PluginComponentType> expectedType = PluginComponentType.Skill;

        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PluginComponent
        {
            Description = "description",
            Name = "review-pr",
            Type = PluginComponentType.Skill,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginComponent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PluginComponent
        {
            Description = "description",
            Name = "review-pr",
            Type = PluginComponentType.Skill,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginComponent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedDescription = "description";
        string expectedName = "review-pr";
        ApiEnum<string, PluginComponentType> expectedType = PluginComponentType.Skill;

        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PluginComponent
        {
            Description = "description",
            Name = "review-pr",
            Type = PluginComponentType.Skill,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PluginComponent
        {
            Description = "description",
            Name = "review-pr",
            Type = PluginComponentType.Skill,
        };

        PluginComponent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PluginComponentTypeTest : TestBase
{
    [Theory]
    [InlineData(PluginComponentType.Agent)]
    [InlineData(PluginComponentType.Cli)]
    [InlineData(PluginComponentType.Command)]
    [InlineData(PluginComponentType.Hook)]
    [InlineData(PluginComponentType.McpServer)]
    [InlineData(PluginComponentType.Skill)]
    public void Validation_Works(PluginComponentType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PluginComponentType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PluginComponentType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PluginComponentType.Agent, 992270882, "agent")]
    [InlineData(PluginComponentType.Cli, 1351160739, "cli")]
    [InlineData(PluginComponentType.Command, 11078522, "command")]
    [InlineData(PluginComponentType.Hook, 967024272, "hook")]
    [InlineData(PluginComponentType.McpServer, 2080662923, "mcp_server")]
    [InlineData(PluginComponentType.Skill, 24007882, "skill")]
    public void EnumMemberSerializationRoundtrip_Works(
        PluginComponentType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PluginComponentType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PluginComponentType>>(
            apiJson,
            ModelBase.SerializerOptions
        );

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PluginComponentType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PluginComponentType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
