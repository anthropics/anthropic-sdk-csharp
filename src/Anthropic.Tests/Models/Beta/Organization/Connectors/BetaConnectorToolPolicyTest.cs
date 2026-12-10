using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Connectors;

namespace Anthropic.Tests.Models.Beta.Organization.Connectors;

public class BetaConnectorToolPolicyTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaConnectorToolPolicy
        {
            MaxPermission = MaxPermission.Allow,
            ToolName = "tool_name",
        };

        ApiEnum<string, MaxPermission> expectedMaxPermission = MaxPermission.Allow;
        string expectedToolName = "tool_name";

        Assert.Equal(expectedMaxPermission, model.MaxPermission);
        Assert.Equal(expectedToolName, model.ToolName);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaConnectorToolPolicy
        {
            MaxPermission = MaxPermission.Allow,
            ToolName = "tool_name",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnectorToolPolicy>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaConnectorToolPolicy
        {
            MaxPermission = MaxPermission.Allow,
            ToolName = "tool_name",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnectorToolPolicy>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, MaxPermission> expectedMaxPermission = MaxPermission.Allow;
        string expectedToolName = "tool_name";

        Assert.Equal(expectedMaxPermission, deserialized.MaxPermission);
        Assert.Equal(expectedToolName, deserialized.ToolName);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaConnectorToolPolicy
        {
            MaxPermission = MaxPermission.Allow,
            ToolName = "tool_name",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaConnectorToolPolicy
        {
            MaxPermission = MaxPermission.Allow,
            ToolName = "tool_name",
        };

        BetaConnectorToolPolicy copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MaxPermissionTest : TestBase
{
    [Theory]
    [InlineData(MaxPermission.Allow)]
    [InlineData(MaxPermission.Ask)]
    [InlineData(MaxPermission.Blocked)]
    public void Validation_Works(MaxPermission rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MaxPermission> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MaxPermission>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(MaxPermission.Allow, 745158065, "allow")]
    [InlineData(MaxPermission.Ask, 1914513993, "ask")]
    [InlineData(MaxPermission.Blocked, 1036611390, "blocked")]
    public void EnumMemberSerializationRoundtrip_Works(
        MaxPermission rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MaxPermission> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MaxPermission>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, MaxPermission>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MaxPermission>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
