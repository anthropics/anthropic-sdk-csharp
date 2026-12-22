using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaIncompleteToolUseBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaIncompleteToolUseBlock
        {
            Name = "name",
            PartialJson = "partial_json",
            ToolUseID = "tool_use_id",
            ToolsetName = "toolset_name",
            Caller = new BetaDirectCaller(),
        };

        string expectedName = "name";
        string expectedPartialJson = "partial_json";
        string expectedToolUseID = "tool_use_id";
        string expectedToolsetName = "toolset_name";
        JsonElement expectedType = JsonSerializer.SerializeToElement("incomplete_tool_use");
        BetaToolUseCaller expectedCaller = new BetaDirectCaller();

        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedPartialJson, model.PartialJson);
        Assert.Equal(expectedToolUseID, model.ToolUseID);
        Assert.Equal(expectedToolsetName, model.ToolsetName);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedCaller, model.Caller);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaIncompleteToolUseBlock
        {
            Name = "name",
            PartialJson = "partial_json",
            ToolUseID = "tool_use_id",
            ToolsetName = "toolset_name",
            Caller = new BetaDirectCaller(),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIncompleteToolUseBlock>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaIncompleteToolUseBlock
        {
            Name = "name",
            PartialJson = "partial_json",
            ToolUseID = "tool_use_id",
            ToolsetName = "toolset_name",
            Caller = new BetaDirectCaller(),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIncompleteToolUseBlock>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedName = "name";
        string expectedPartialJson = "partial_json";
        string expectedToolUseID = "tool_use_id";
        string expectedToolsetName = "toolset_name";
        JsonElement expectedType = JsonSerializer.SerializeToElement("incomplete_tool_use");
        BetaToolUseCaller expectedCaller = new BetaDirectCaller();

        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedPartialJson, deserialized.PartialJson);
        Assert.Equal(expectedToolUseID, deserialized.ToolUseID);
        Assert.Equal(expectedToolsetName, deserialized.ToolsetName);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedCaller, deserialized.Caller);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaIncompleteToolUseBlock
        {
            Name = "name",
            PartialJson = "partial_json",
            ToolUseID = "tool_use_id",
            ToolsetName = "toolset_name",
            Caller = new BetaDirectCaller(),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaIncompleteToolUseBlock
        {
            Name = "name",
            PartialJson = "partial_json",
            ToolUseID = "tool_use_id",
            ToolsetName = "toolset_name",
        };

        Assert.Null(model.Caller);
        Assert.False(model.RawData.ContainsKey("caller"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaIncompleteToolUseBlock
        {
            Name = "name",
            PartialJson = "partial_json",
            ToolUseID = "tool_use_id",
            ToolsetName = "toolset_name",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new BetaIncompleteToolUseBlock
        {
            Name = "name",
            PartialJson = "partial_json",
            ToolUseID = "tool_use_id",
            ToolsetName = "toolset_name",

            // Null should be interpreted as omitted for these properties
            Caller = null,
        };

        Assert.Null(model.Caller);
        Assert.False(model.RawData.ContainsKey("caller"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullInWithAreUnset_Works()
    {
        var model = new BetaIncompleteToolUseBlock
        {
            Name = "name",
            PartialJson = "partial_json",
            ToolUseID = "tool_use_id",
            ToolsetName = "toolset_name",
            Caller = new BetaDirectCaller(),
        } with
        {
            // Null should be interpreted as omitted for these properties
            Caller = null,
        };

        Assert.Null(model.Caller);
        Assert.False(model.RawData.ContainsKey("caller"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaIncompleteToolUseBlock
        {
            Name = "name",
            PartialJson = "partial_json",
            ToolUseID = "tool_use_id",
            ToolsetName = "toolset_name",

            // Null should be interpreted as omitted for these properties
            Caller = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaIncompleteToolUseBlock
        {
            Name = "name",
            PartialJson = "partial_json",
            ToolUseID = "tool_use_id",
            ToolsetName = "toolset_name",
            Caller = new BetaDirectCaller(),
        };

        BetaIncompleteToolUseBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}
