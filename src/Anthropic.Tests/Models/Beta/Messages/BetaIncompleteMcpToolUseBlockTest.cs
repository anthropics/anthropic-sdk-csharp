using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaIncompleteMcpToolUseBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaIncompleteMcpToolUseBlock
        {
            Name = "name",
            PartialJson = "partial_json",
            ServerName = "server_name",
            ToolUseID = "tool_use_id",
        };

        string expectedName = "name";
        string expectedPartialJson = "partial_json";
        string expectedServerName = "server_name";
        string expectedToolUseID = "tool_use_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("incomplete_mcp_tool_use");

        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedPartialJson, model.PartialJson);
        Assert.Equal(expectedServerName, model.ServerName);
        Assert.Equal(expectedToolUseID, model.ToolUseID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaIncompleteMcpToolUseBlock
        {
            Name = "name",
            PartialJson = "partial_json",
            ServerName = "server_name",
            ToolUseID = "tool_use_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIncompleteMcpToolUseBlock>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaIncompleteMcpToolUseBlock
        {
            Name = "name",
            PartialJson = "partial_json",
            ServerName = "server_name",
            ToolUseID = "tool_use_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIncompleteMcpToolUseBlock>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedName = "name";
        string expectedPartialJson = "partial_json";
        string expectedServerName = "server_name";
        string expectedToolUseID = "tool_use_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("incomplete_mcp_tool_use");

        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedPartialJson, deserialized.PartialJson);
        Assert.Equal(expectedServerName, deserialized.ServerName);
        Assert.Equal(expectedToolUseID, deserialized.ToolUseID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaIncompleteMcpToolUseBlock
        {
            Name = "name",
            PartialJson = "partial_json",
            ServerName = "server_name",
            ToolUseID = "tool_use_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaIncompleteMcpToolUseBlock
        {
            Name = "name",
            PartialJson = "partial_json",
            ServerName = "server_name",
            ToolUseID = "tool_use_id",
        };

        BetaIncompleteMcpToolUseBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}
