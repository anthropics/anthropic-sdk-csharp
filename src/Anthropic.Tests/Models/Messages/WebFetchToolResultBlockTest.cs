using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Messages;

namespace Anthropic.Tests.Models.Messages;

public class WebFetchToolResultBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new WebFetchToolResultBlock
        {
            Caller = new DirectCaller(),
            Content = new WebFetchBlock()
            {
                Content = new()
                {
                    Citations = new(true),
                    Source = new PlainTextSource(
                        "Claude Shannon was an American mathematician, electrical engineer, and cryptographer known as the father of information theory."
                    ),
                    Title = "Claude Shannon - Wikipedia",
                },
                RetrievedAt = "2025-08-25T10:30:00Z",
                Url = "https://en.wikipedia.org/wiki/Claude_Shannon",
            },
            ToolUseID = "srvtoolu_c",
        };

        WebFetchToolResultBlockCaller expectedCaller = new DirectCaller();
        WebFetchToolResultBlockContent expectedContent = new WebFetchBlock()
        {
            Content = new()
            {
                Citations = new(true),
                Source = new PlainTextSource(
                    "Claude Shannon was an American mathematician, electrical engineer, and cryptographer known as the father of information theory."
                ),
                Title = "Claude Shannon - Wikipedia",
            },
            RetrievedAt = "2025-08-25T10:30:00Z",
            Url = "https://en.wikipedia.org/wiki/Claude_Shannon",
        };
        string expectedToolUseID = "srvtoolu_c";
        JsonElement expectedType = JsonSerializer.SerializeToElement("web_fetch_tool_result");

        Assert.Equal(expectedCaller, model.Caller);
        Assert.Equal(expectedContent, model.Content);
        Assert.Equal(expectedToolUseID, model.ToolUseID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new WebFetchToolResultBlock
        {
            Caller = new DirectCaller(),
            Content = new WebFetchBlock()
            {
                Content = new()
                {
                    Citations = new(true),
                    Source = new PlainTextSource(
                        "Claude Shannon was an American mathematician, electrical engineer, and cryptographer known as the father of information theory."
                    ),
                    Title = "Claude Shannon - Wikipedia",
                },
                RetrievedAt = "2025-08-25T10:30:00Z",
                Url = "https://en.wikipedia.org/wiki/Claude_Shannon",
            },
            ToolUseID = "srvtoolu_c",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebFetchToolResultBlock>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new WebFetchToolResultBlock
        {
            Caller = new DirectCaller(),
            Content = new WebFetchBlock()
            {
                Content = new()
                {
                    Citations = new(true),
                    Source = new PlainTextSource(
                        "Claude Shannon was an American mathematician, electrical engineer, and cryptographer known as the father of information theory."
                    ),
                    Title = "Claude Shannon - Wikipedia",
                },
                RetrievedAt = "2025-08-25T10:30:00Z",
                Url = "https://en.wikipedia.org/wiki/Claude_Shannon",
            },
            ToolUseID = "srvtoolu_c",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebFetchToolResultBlock>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        WebFetchToolResultBlockCaller expectedCaller = new DirectCaller();
        WebFetchToolResultBlockContent expectedContent = new WebFetchBlock()
        {
            Content = new()
            {
                Citations = new(true),
                Source = new PlainTextSource(
                    "Claude Shannon was an American mathematician, electrical engineer, and cryptographer known as the father of information theory."
                ),
                Title = "Claude Shannon - Wikipedia",
            },
            RetrievedAt = "2025-08-25T10:30:00Z",
            Url = "https://en.wikipedia.org/wiki/Claude_Shannon",
        };
        string expectedToolUseID = "srvtoolu_c";
        JsonElement expectedType = JsonSerializer.SerializeToElement("web_fetch_tool_result");

        Assert.Equal(expectedCaller, deserialized.Caller);
        Assert.Equal(expectedContent, deserialized.Content);
        Assert.Equal(expectedToolUseID, deserialized.ToolUseID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new WebFetchToolResultBlock
        {
            Caller = new DirectCaller(),
            Content = new WebFetchBlock()
            {
                Content = new()
                {
                    Citations = new(true),
                    Source = new PlainTextSource(
                        "Claude Shannon was an American mathematician, electrical engineer, and cryptographer known as the father of information theory."
                    ),
                    Title = "Claude Shannon - Wikipedia",
                },
                RetrievedAt = "2025-08-25T10:30:00Z",
                Url = "https://en.wikipedia.org/wiki/Claude_Shannon",
            },
            ToolUseID = "srvtoolu_c",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new WebFetchToolResultBlock
        {
            Caller = new DirectCaller(),
            Content = new WebFetchBlock()
            {
                Content = new()
                {
                    Citations = new(true),
                    Source = new PlainTextSource(
                        "Claude Shannon was an American mathematician, electrical engineer, and cryptographer known as the father of information theory."
                    ),
                    Title = "Claude Shannon - Wikipedia",
                },
                RetrievedAt = "2025-08-25T10:30:00Z",
                Url = "https://en.wikipedia.org/wiki/Claude_Shannon",
            },
            ToolUseID = "srvtoolu_c",
        };

        WebFetchToolResultBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class WebFetchToolResultBlockCallerTest : TestBase
{
    [Fact]
    public void DirectValidationWorks()
    {
        WebFetchToolResultBlockCaller value = new DirectCaller();
        value.Validate();
    }

    [Fact]
    public void ServerToolValidationWorks()
    {
        WebFetchToolResultBlockCaller value = new ServerToolCaller("srvtoolu_c");
        value.Validate();
    }

    [Fact]
    public void ServerToolCaller20260120ValidationWorks()
    {
        WebFetchToolResultBlockCaller value = new ServerToolCaller20260120("srvtoolu_c");
        value.Validate();
    }

    [Fact]
    public void DirectSerializationRoundtripWorks()
    {
        WebFetchToolResultBlockCaller value = new DirectCaller();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebFetchToolResultBlockCaller>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ServerToolSerializationRoundtripWorks()
    {
        WebFetchToolResultBlockCaller value = new ServerToolCaller("srvtoolu_c");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebFetchToolResultBlockCaller>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ServerToolCaller20260120SerializationRoundtripWorks()
    {
        WebFetchToolResultBlockCaller value = new ServerToolCaller20260120("srvtoolu_c");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebFetchToolResultBlockCaller>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DirectTypeWorks()
    {
        WebFetchToolResultBlockCaller value = new DirectCaller();
        Assert.Equal(WebFetchToolResultBlockCallerType.Direct, value.Type.Value());
    }

    [Fact]
    public void ServerToolTypeWorks()
    {
        WebFetchToolResultBlockCaller value = new ServerToolCaller("srvtoolu_c");
        Assert.Equal(WebFetchToolResultBlockCallerType.CodeExecution20250825, value.Type.Value());
    }

    [Fact]
    public void ServerToolCaller20260120TypeWorks()
    {
        WebFetchToolResultBlockCaller value = new ServerToolCaller20260120("srvtoolu_c");
        Assert.Equal(WebFetchToolResultBlockCallerType.CodeExecution20260120, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        WebFetchToolResultBlockCaller value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "direct",
                  "tool_id": "srvtoolu_c"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, WebFetchToolResultBlockCallerType> expectedType =
            WebFetchToolResultBlockCallerType.Direct;
        string expectedToolID = "srvtoolu_c";

        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedToolID, value.ToolID);

        WebFetchToolResultBlockCaller emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.ToolID);

        WebFetchToolResultBlockCaller mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "tool_id": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Null(mismatchedValue.ToolID);
    }
}

public class WebFetchToolResultBlockCallerTypeTest : TestBase
{
    [Theory]
    [InlineData(WebFetchToolResultBlockCallerType.Direct)]
    [InlineData(WebFetchToolResultBlockCallerType.CodeExecution20250825)]
    [InlineData(WebFetchToolResultBlockCallerType.CodeExecution20260120)]
    public void Validation_Works(WebFetchToolResultBlockCallerType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, WebFetchToolResultBlockCallerType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, WebFetchToolResultBlockCallerType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(WebFetchToolResultBlockCallerType.Direct, 0, "direct")]
    [InlineData(
        WebFetchToolResultBlockCallerType.CodeExecution20250825,
        1,
        "code_execution_20250825"
    )]
    [InlineData(
        WebFetchToolResultBlockCallerType.CodeExecution20260120,
        2,
        "code_execution_20260120"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        WebFetchToolResultBlockCallerType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, WebFetchToolResultBlockCallerType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, WebFetchToolResultBlockCallerType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, WebFetchToolResultBlockCallerType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, WebFetchToolResultBlockCallerType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class WebFetchToolResultBlockContentTest : TestBase
{
    [Fact]
    public void WebFetchToolResultErrorBlockValidationWorks()
    {
        WebFetchToolResultBlockContent value = new WebFetchToolResultErrorBlock(
            WebFetchToolResultErrorCode.InvalidToolInput
        );
        value.Validate();
    }

    [Fact]
    public void WebFetchBlockValidationWorks()
    {
        WebFetchToolResultBlockContent value = new WebFetchBlock()
        {
            Content = new()
            {
                Citations = new(true),
                Source = new PlainTextSource(
                    "Claude Shannon was an American mathematician, electrical engineer, and cryptographer known as the father of information theory."
                ),
                Title = "Claude Shannon - Wikipedia",
            },
            RetrievedAt = "2025-08-25T10:30:00Z",
            Url = "https://en.wikipedia.org/wiki/Claude_Shannon",
        };
        value.Validate();
    }

    [Fact]
    public void WebFetchToolResultErrorBlockSerializationRoundtripWorks()
    {
        WebFetchToolResultBlockContent value = new WebFetchToolResultErrorBlock(
            WebFetchToolResultErrorCode.InvalidToolInput
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebFetchToolResultBlockContent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WebFetchBlockSerializationRoundtripWorks()
    {
        WebFetchToolResultBlockContent value = new WebFetchBlock()
        {
            Content = new()
            {
                Citations = new(true),
                Source = new PlainTextSource(
                    "Claude Shannon was an American mathematician, electrical engineer, and cryptographer known as the father of information theory."
                ),
                Title = "Claude Shannon - Wikipedia",
            },
            RetrievedAt = "2025-08-25T10:30:00Z",
            Url = "https://en.wikipedia.org/wiki/Claude_Shannon",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebFetchToolResultBlockContent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        WebFetchToolResultBlockContent value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "web_fetch_tool_result_error"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        JsonElement expectedType = JsonSerializer.SerializeToElement("web_fetch_tool_result_error");

        Assert.True(JsonElement.DeepEquals(expectedType, value.Type));

        WebFetchToolResultBlockContent emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}
