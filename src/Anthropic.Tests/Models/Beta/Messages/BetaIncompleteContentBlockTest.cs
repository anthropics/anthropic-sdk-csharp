using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaIncompleteContentBlockTest : TestBase
{
    [Fact]
    public void TextValidationWorks()
    {
        BetaIncompleteContentBlock value = new BetaIncompleteTextBlock()
        {
            Citations =
            [
                new BetaCitationCharLocation()
                {
                    CitedText = "The grass is green. The sky is blue.",
                    DocumentIndex = 0,
                    DocumentTitle = "My Document",
                    EndCharIndex = 36,
                    FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                    StartCharIndex = 0,
                },
            ],
            Text = "text",
        };
        value.Validate();
    }

    [Fact]
    public void ThinkingValidationWorks()
    {
        BetaIncompleteContentBlock value = new BetaIncompleteThinkingBlock("thinking");
        value.Validate();
    }

    [Fact]
    public void ToolUseValidationWorks()
    {
        BetaIncompleteContentBlock value = new BetaIncompleteToolUseBlock()
        {
            Name = "name",
            PartialJson = "partial_json",
            ToolUseID = "tool_use_id",
            ToolsetName = "toolset_name",
            Caller = new BetaDirectCaller(),
        };
        value.Validate();
    }

    [Fact]
    public void ServerToolUseValidationWorks()
    {
        BetaIncompleteContentBlock value = new BetaIncompleteServerToolUseBlock()
        {
            Name = "name",
            PartialJson = "partial_json",
            ToolUseID = "tool_use_id",
            Caller = new BetaDirectCaller(),
        };
        value.Validate();
    }

    [Fact]
    public void McpToolUseValidationWorks()
    {
        BetaIncompleteContentBlock value = new BetaIncompleteMcpToolUseBlock()
        {
            Name = "name",
            PartialJson = "partial_json",
            ServerName = "server_name",
            ToolUseID = "tool_use_id",
        };
        value.Validate();
    }

    [Fact]
    public void TextSerializationRoundtripWorks()
    {
        BetaIncompleteContentBlock value = new BetaIncompleteTextBlock()
        {
            Citations =
            [
                new BetaCitationCharLocation()
                {
                    CitedText = "The grass is green. The sky is blue.",
                    DocumentIndex = 0,
                    DocumentTitle = "My Document",
                    EndCharIndex = 36,
                    FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                    StartCharIndex = 0,
                },
            ],
            Text = "text",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIncompleteContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ThinkingSerializationRoundtripWorks()
    {
        BetaIncompleteContentBlock value = new BetaIncompleteThinkingBlock("thinking");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIncompleteContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ToolUseSerializationRoundtripWorks()
    {
        BetaIncompleteContentBlock value = new BetaIncompleteToolUseBlock()
        {
            Name = "name",
            PartialJson = "partial_json",
            ToolUseID = "tool_use_id",
            ToolsetName = "toolset_name",
            Caller = new BetaDirectCaller(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIncompleteContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ServerToolUseSerializationRoundtripWorks()
    {
        BetaIncompleteContentBlock value = new BetaIncompleteServerToolUseBlock()
        {
            Name = "name",
            PartialJson = "partial_json",
            ToolUseID = "tool_use_id",
            Caller = new BetaDirectCaller(),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIncompleteContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void McpToolUseSerializationRoundtripWorks()
    {
        BetaIncompleteContentBlock value = new BetaIncompleteMcpToolUseBlock()
        {
            Name = "name",
            PartialJson = "partial_json",
            ServerName = "server_name",
            ToolUseID = "tool_use_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIncompleteContentBlock>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TextTypeWorks()
    {
        BetaIncompleteContentBlock value = new BetaIncompleteTextBlock()
        {
            Citations =
            [
                new BetaCitationCharLocation()
                {
                    CitedText = "The grass is green. The sky is blue.",
                    DocumentIndex = 0,
                    DocumentTitle = "My Document",
                    EndCharIndex = 36,
                    FileID = "file_011CNha8iCJcU1wXNR6q4V8w",
                    StartCharIndex = 0,
                },
            ],
            Text = "text",
        };
        Assert.Equal(BetaIncompleteContentBlockType.IncompleteText, value.Type.Value());
    }

    [Fact]
    public void ThinkingTypeWorks()
    {
        BetaIncompleteContentBlock value = new BetaIncompleteThinkingBlock("thinking");
        Assert.Equal(BetaIncompleteContentBlockType.IncompleteThinking, value.Type.Value());
    }

    [Fact]
    public void ToolUseTypeWorks()
    {
        BetaIncompleteContentBlock value = new BetaIncompleteToolUseBlock()
        {
            Name = "name",
            PartialJson = "partial_json",
            ToolUseID = "tool_use_id",
            ToolsetName = "toolset_name",
            Caller = new BetaDirectCaller(),
        };
        Assert.Equal(BetaIncompleteContentBlockType.IncompleteToolUse, value.Type.Value());
    }

    [Fact]
    public void ServerToolUseTypeWorks()
    {
        BetaIncompleteContentBlock value = new BetaIncompleteServerToolUseBlock()
        {
            Name = "name",
            PartialJson = "partial_json",
            ToolUseID = "tool_use_id",
            Caller = new BetaDirectCaller(),
        };
        Assert.Equal(BetaIncompleteContentBlockType.IncompleteServerToolUse, value.Type.Value());
    }

    [Fact]
    public void McpToolUseTypeWorks()
    {
        BetaIncompleteContentBlock value = new BetaIncompleteMcpToolUseBlock()
        {
            Name = "name",
            PartialJson = "partial_json",
            ServerName = "server_name",
            ToolUseID = "tool_use_id",
        };
        Assert.Equal(BetaIncompleteContentBlockType.IncompleteMcpToolUse, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaIncompleteContentBlock value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "incomplete_text",
                  "name": "name",
                  "partial_json": "partial_json",
                  "tool_use_id": "tool_use_id",
                  "caller": {
                    "type": "direct"
                  }
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaIncompleteContentBlockType> expectedType =
            BetaIncompleteContentBlockType.IncompleteText;
        string expectedName = "name";
        string expectedPartialJson = "partial_json";
        string expectedToolUseID = "tool_use_id";
        BetaToolUseCaller expectedCaller = new BetaDirectCaller();

        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedName, value.Name);
        Assert.Equal(expectedPartialJson, value.PartialJson);
        Assert.Equal(expectedToolUseID, value.ToolUseID);
        Assert.Equal(expectedCaller, value.Caller);

        BetaIncompleteContentBlock emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.Name);
        Assert.Null(emptyValue.PartialJson);
        Assert.Null(emptyValue.ToolUseID);
        Assert.Null(emptyValue.Caller);

        BetaIncompleteContentBlock mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "name": [
                    "invalid"
                  ],
                  "partial_json": [
                    "invalid"
                  ],
                  "tool_use_id": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Null(mismatchedValue.Name);
        Assert.Null(mismatchedValue.PartialJson);
        Assert.Null(mismatchedValue.ToolUseID);
    }
}

public class BetaIncompleteContentBlockTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaIncompleteContentBlockType.IncompleteText)]
    [InlineData(BetaIncompleteContentBlockType.IncompleteThinking)]
    [InlineData(BetaIncompleteContentBlockType.IncompleteToolUse)]
    [InlineData(BetaIncompleteContentBlockType.IncompleteServerToolUse)]
    [InlineData(BetaIncompleteContentBlockType.IncompleteMcpToolUse)]
    public void Validation_Works(BetaIncompleteContentBlockType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaIncompleteContentBlockType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaIncompleteContentBlockType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaIncompleteContentBlockType.IncompleteText, 1247530472, "incomplete_text")]
    [InlineData(
        BetaIncompleteContentBlockType.IncompleteThinking,
        1255959632,
        "incomplete_thinking"
    )]
    [InlineData(
        BetaIncompleteContentBlockType.IncompleteToolUse,
        1925160938,
        "incomplete_tool_use"
    )]
    [InlineData(
        BetaIncompleteContentBlockType.IncompleteServerToolUse,
        1907621792,
        "incomplete_server_tool_use"
    )]
    [InlineData(
        BetaIncompleteContentBlockType.IncompleteMcpToolUse,
        1268991728,
        "incomplete_mcp_tool_use"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaIncompleteContentBlockType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaIncompleteContentBlockType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaIncompleteContentBlockType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaIncompleteContentBlockType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaIncompleteContentBlockType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
