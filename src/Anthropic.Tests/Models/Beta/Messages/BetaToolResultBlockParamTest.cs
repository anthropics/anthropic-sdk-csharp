using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaToolResultBlockParamTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaToolResultBlockParam
        {
            ToolUseID = "tool_use_id",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Content = "string",
            IsError = true,
            Status = BetaToolResultBlockParamStatus.Running,
            ToolsetName = "toolset_name",
        };

        string expectedToolUseID = "tool_use_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("tool_result");
        BetaCacheControlEphemeral expectedCacheControl = new() { Ttl = Ttl.Ttl5m };
        BetaToolResultBlockParamContent expectedContent = "string";
        bool expectedIsError = true;
        ApiEnum<string, BetaToolResultBlockParamStatus> expectedStatus =
            BetaToolResultBlockParamStatus.Running;
        string expectedToolsetName = "toolset_name";

        Assert.Equal(expectedToolUseID, model.ToolUseID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedCacheControl, model.CacheControl);
        Assert.Equal(expectedContent, model.Content);
        Assert.Equal(expectedIsError, model.IsError);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedToolsetName, model.ToolsetName);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaToolResultBlockParam
        {
            ToolUseID = "tool_use_id",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Content = "string",
            IsError = true,
            Status = BetaToolResultBlockParamStatus.Running,
            ToolsetName = "toolset_name",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaToolResultBlockParam>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaToolResultBlockParam
        {
            ToolUseID = "tool_use_id",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Content = "string",
            IsError = true,
            Status = BetaToolResultBlockParamStatus.Running,
            ToolsetName = "toolset_name",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaToolResultBlockParam>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedToolUseID = "tool_use_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("tool_result");
        BetaCacheControlEphemeral expectedCacheControl = new() { Ttl = Ttl.Ttl5m };
        BetaToolResultBlockParamContent expectedContent = "string";
        bool expectedIsError = true;
        ApiEnum<string, BetaToolResultBlockParamStatus> expectedStatus =
            BetaToolResultBlockParamStatus.Running;
        string expectedToolsetName = "toolset_name";

        Assert.Equal(expectedToolUseID, deserialized.ToolUseID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedCacheControl, deserialized.CacheControl);
        Assert.Equal(expectedContent, deserialized.Content);
        Assert.Equal(expectedIsError, deserialized.IsError);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedToolsetName, deserialized.ToolsetName);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaToolResultBlockParam
        {
            ToolUseID = "tool_use_id",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Content = "string",
            IsError = true,
            Status = BetaToolResultBlockParamStatus.Running,
            ToolsetName = "toolset_name",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaToolResultBlockParam
        {
            ToolUseID = "tool_use_id",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            ToolsetName = "toolset_name",
        };

        Assert.Null(model.Content);
        Assert.False(model.RawData.ContainsKey("content"));
        Assert.Null(model.IsError);
        Assert.False(model.RawData.ContainsKey("is_error"));
        Assert.Null(model.Status);
        Assert.False(model.RawData.ContainsKey("status"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaToolResultBlockParam
        {
            ToolUseID = "tool_use_id",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            ToolsetName = "toolset_name",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new BetaToolResultBlockParam
        {
            ToolUseID = "tool_use_id",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            ToolsetName = "toolset_name",

            // Null should be interpreted as omitted for these properties
            Content = null,
            IsError = null,
            Status = null,
        };

        Assert.Null(model.Content);
        Assert.False(model.RawData.ContainsKey("content"));
        Assert.Null(model.IsError);
        Assert.False(model.RawData.ContainsKey("is_error"));
        Assert.Null(model.Status);
        Assert.False(model.RawData.ContainsKey("status"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullInWithAreUnset_Works()
    {
        var model = new BetaToolResultBlockParam
        {
            ToolUseID = "tool_use_id",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Content = "string",
            IsError = true,
            Status = BetaToolResultBlockParamStatus.Running,
            ToolsetName = "toolset_name",
        } with
        {
            // Null should be interpreted as omitted for these properties
            Content = null,
            IsError = null,
            Status = null,
        };

        Assert.Null(model.Content);
        Assert.False(model.RawData.ContainsKey("content"));
        Assert.Null(model.IsError);
        Assert.False(model.RawData.ContainsKey("is_error"));
        Assert.Null(model.Status);
        Assert.False(model.RawData.ContainsKey("status"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaToolResultBlockParam
        {
            ToolUseID = "tool_use_id",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            ToolsetName = "toolset_name",

            // Null should be interpreted as omitted for these properties
            Content = null,
            IsError = null,
            Status = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaToolResultBlockParam
        {
            ToolUseID = "tool_use_id",
            Content = "string",
            IsError = true,
            Status = BetaToolResultBlockParamStatus.Running,
        };

        Assert.Null(model.CacheControl);
        Assert.False(model.RawData.ContainsKey("cache_control"));
        Assert.Null(model.ToolsetName);
        Assert.False(model.RawData.ContainsKey("toolset_name"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaToolResultBlockParam
        {
            ToolUseID = "tool_use_id",
            Content = "string",
            IsError = true,
            Status = BetaToolResultBlockParamStatus.Running,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BetaToolResultBlockParam
        {
            ToolUseID = "tool_use_id",
            Content = "string",
            IsError = true,
            Status = BetaToolResultBlockParamStatus.Running,

            CacheControl = null,
            ToolsetName = null,
        };

        Assert.Null(model.CacheControl);
        Assert.True(model.RawData.ContainsKey("cache_control"));
        Assert.Null(model.ToolsetName);
        Assert.True(model.RawData.ContainsKey("toolset_name"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaToolResultBlockParam
        {
            ToolUseID = "tool_use_id",
            Content = "string",
            IsError = true,
            Status = BetaToolResultBlockParamStatus.Running,

            CacheControl = null,
            ToolsetName = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaToolResultBlockParam
        {
            ToolUseID = "tool_use_id",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Content = "string",
            IsError = true,
            Status = BetaToolResultBlockParamStatus.Running,
            ToolsetName = "toolset_name",
        };

        BetaToolResultBlockParam copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BetaToolResultBlockParamContentTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        BetaToolResultBlockParamContent value = "string";
        value.Validate();
    }

    [Fact]
    public void BlocksValidationWorks()
    {
        BetaToolResultBlockParamContent value = new(
            [
                new Block(
                    new BetaTextBlockParam()
                    {
                        Text = "x",
                        CacheControl = new() { Ttl = Ttl.Ttl5m },
                        Citations =
                        [
                            new BetaCitationCharLocationParam()
                            {
                                CitedText = "The grass is green. The sky is blue.",
                                DocumentIndex = 0,
                                DocumentTitle = "x",
                                EndCharIndex = 0,
                                StartCharIndex = 0,
                            },
                        ],
                    }
                ),
            ]
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        BetaToolResultBlockParamContent value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaToolResultBlockParamContent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BlocksSerializationRoundtripWorks()
    {
        BetaToolResultBlockParamContent value = new(
            [
                new Block(
                    new BetaTextBlockParam()
                    {
                        Text = "x",
                        CacheControl = new() { Ttl = Ttl.Ttl5m },
                        Citations =
                        [
                            new BetaCitationCharLocationParam()
                            {
                                CitedText = "The grass is green. The sky is blue.",
                                DocumentIndex = 0,
                                DocumentTitle = "x",
                                EndCharIndex = 0,
                                StartCharIndex = 0,
                            },
                        ],
                    }
                ),
            ]
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaToolResultBlockParamContent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class BlockTest : TestBase
{
    [Fact]
    public void BetaTextBlockParamValidationWorks()
    {
        Block value = new BetaTextBlockParam()
        {
            Text = "x",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations =
            [
                new BetaCitationCharLocationParam()
                {
                    CitedText = "The grass is green. The sky is blue.",
                    DocumentIndex = 0,
                    DocumentTitle = "x",
                    EndCharIndex = 0,
                    StartCharIndex = 0,
                },
            ],
        };
        value.Validate();
    }

    [Fact]
    public void BetaImageBlockParamValidationWorks()
    {
        Block value = new BetaImageBlockParam()
        {
            Source = new BetaBase64ImageSource()
            {
                Data = "U3RhaW5sZXNzIHJvY2tz",
                MediaType = MediaType.ImageJpeg,
            },
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Transformations = new() { OversizedImage = OversizedImage.Downsize },
        };
        value.Validate();
    }

    [Fact]
    public void BetaSearchResultBlockParamValidationWorks()
    {
        Block value = new BetaSearchResultBlockParam()
        {
            Content =
            [
                new()
                {
                    Text = "x",
                    CacheControl = new() { Ttl = Ttl.Ttl5m },
                    Citations =
                    [
                        new BetaCitationCharLocationParam()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "x",
                            EndCharIndex = 0,
                            StartCharIndex = 0,
                        },
                    ],
                },
            ],
            Source = "source",
            Title = "title",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
        };
        value.Validate();
    }

    [Fact]
    public void BetaRequestDocumentValidationWorks()
    {
        Block value = new BetaRequestDocumentBlock()
        {
            Source = new BetaBase64PdfSource("U3RhaW5sZXNzIHJvY2tz"),
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            Context = "x",
            Title = "x",
        };
        value.Validate();
    }

    [Fact]
    public void BetaToolReferenceBlockParamValidationWorks()
    {
        Block value = new BetaToolReferenceBlockParam()
        {
            ToolName = "tool_name",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        value.Validate();
    }

    [Fact]
    public void BetaBrowserStateBlockParamValidationWorks()
    {
        Block value = new BetaBrowserStateBlockParam()
        {
            Tabs =
            [
                new()
                {
                    TabID = "tab_id",
                    Title = "title",
                    Url = "url",
                    Active = true,
                },
            ],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            StateChanges = [new BetaBrowserStateChangeTabOpened("tab_id")],
        };
        value.Validate();
    }

    [Fact]
    public void BetaTextBlockParamSerializationRoundtripWorks()
    {
        Block value = new BetaTextBlockParam()
        {
            Text = "x",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations =
            [
                new BetaCitationCharLocationParam()
                {
                    CitedText = "The grass is green. The sky is blue.",
                    DocumentIndex = 0,
                    DocumentTitle = "x",
                    EndCharIndex = 0,
                    StartCharIndex = 0,
                },
            ],
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Block>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaImageBlockParamSerializationRoundtripWorks()
    {
        Block value = new BetaImageBlockParam()
        {
            Source = new BetaBase64ImageSource()
            {
                Data = "U3RhaW5sZXNzIHJvY2tz",
                MediaType = MediaType.ImageJpeg,
            },
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Transformations = new() { OversizedImage = OversizedImage.Downsize },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Block>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaSearchResultBlockParamSerializationRoundtripWorks()
    {
        Block value = new BetaSearchResultBlockParam()
        {
            Content =
            [
                new()
                {
                    Text = "x",
                    CacheControl = new() { Ttl = Ttl.Ttl5m },
                    Citations =
                    [
                        new BetaCitationCharLocationParam()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "x",
                            EndCharIndex = 0,
                            StartCharIndex = 0,
                        },
                    ],
                },
            ],
            Source = "source",
            Title = "title",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Block>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaRequestDocumentSerializationRoundtripWorks()
    {
        Block value = new BetaRequestDocumentBlock()
        {
            Source = new BetaBase64PdfSource("U3RhaW5sZXNzIHJvY2tz"),
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            Context = "x",
            Title = "x",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Block>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaToolReferenceBlockParamSerializationRoundtripWorks()
    {
        Block value = new BetaToolReferenceBlockParam()
        {
            ToolName = "tool_name",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Block>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaBrowserStateBlockParamSerializationRoundtripWorks()
    {
        Block value = new BetaBrowserStateBlockParam()
        {
            Tabs =
            [
                new()
                {
                    TabID = "tab_id",
                    Title = "title",
                    Url = "url",
                    Active = true,
                },
            ],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            StateChanges = [new BetaBrowserStateChangeTabOpened("tab_id")],
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Block>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaTextBlockParamTypeWorks()
    {
        Block value = new BetaTextBlockParam()
        {
            Text = "x",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations =
            [
                new BetaCitationCharLocationParam()
                {
                    CitedText = "The grass is green. The sky is blue.",
                    DocumentIndex = 0,
                    DocumentTitle = "x",
                    EndCharIndex = 0,
                    StartCharIndex = 0,
                },
            ],
        };
        Assert.Equal(BlockType.Text, value.Type.Value());
    }

    [Fact]
    public void BetaImageBlockParamTypeWorks()
    {
        Block value = new BetaImageBlockParam()
        {
            Source = new BetaBase64ImageSource()
            {
                Data = "U3RhaW5sZXNzIHJvY2tz",
                MediaType = MediaType.ImageJpeg,
            },
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Transformations = new() { OversizedImage = OversizedImage.Downsize },
        };
        Assert.Equal(BlockType.Image, value.Type.Value());
    }

    [Fact]
    public void BetaSearchResultBlockParamTypeWorks()
    {
        Block value = new BetaSearchResultBlockParam()
        {
            Content =
            [
                new()
                {
                    Text = "x",
                    CacheControl = new() { Ttl = Ttl.Ttl5m },
                    Citations =
                    [
                        new BetaCitationCharLocationParam()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "x",
                            EndCharIndex = 0,
                            StartCharIndex = 0,
                        },
                    ],
                },
            ],
            Source = "source",
            Title = "title",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
        };
        Assert.Equal(BlockType.SearchResult, value.Type.Value());
    }

    [Fact]
    public void BetaRequestDocumentTypeWorks()
    {
        Block value = new BetaRequestDocumentBlock()
        {
            Source = new BetaBase64PdfSource("U3RhaW5sZXNzIHJvY2tz"),
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            Context = "x",
            Title = "x",
        };
        Assert.Equal(BlockType.Document, value.Type.Value());
    }

    [Fact]
    public void BetaToolReferenceBlockParamTypeWorks()
    {
        Block value = new BetaToolReferenceBlockParam()
        {
            ToolName = "tool_name",
            CacheControl = new() { Ttl = Ttl.Ttl5m },
        };
        Assert.Equal(BlockType.ToolReference, value.Type.Value());
    }

    [Fact]
    public void BetaBrowserStateBlockParamTypeWorks()
    {
        Block value = new BetaBrowserStateBlockParam()
        {
            Tabs =
            [
                new()
                {
                    TabID = "tab_id",
                    Title = "title",
                    Url = "url",
                    Active = true,
                },
            ],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            StateChanges = [new BetaBrowserStateChangeTabOpened("tab_id")],
        };
        Assert.Equal(BlockType.BrowserState, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        Block value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "text",
                  "cache_control": {
                    "type": "ephemeral",
                    "ttl": "5m"
                  },
                  "title": "title"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BlockType> expectedType = BlockType.Text;
        BetaCacheControlEphemeral expectedCacheControl = new() { Ttl = Ttl.Ttl5m };
        string expectedTitle = "title";

        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedCacheControl, value.CacheControl);
        Assert.Equal(expectedTitle, value.Title);

        Block emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.CacheControl);
        Assert.Null(emptyValue.Title);

        Block mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "cache_control": [
                    "invalid"
                  ],
                  "title": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Null(mismatchedValue.CacheControl);
        Assert.Null(mismatchedValue.Title);
    }
}

public class BlockTypeTest : TestBase
{
    [Theory]
    [InlineData(BlockType.Text)]
    [InlineData(BlockType.Image)]
    [InlineData(BlockType.SearchResult)]
    [InlineData(BlockType.Document)]
    [InlineData(BlockType.ToolReference)]
    [InlineData(BlockType.BrowserState)]
    public void Validation_Works(BlockType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BlockType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BlockType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BlockType.Text, 0, "text")]
    [InlineData(BlockType.Image, 1, "image")]
    [InlineData(BlockType.SearchResult, 2, "search_result")]
    [InlineData(BlockType.Document, 3, "document")]
    [InlineData(BlockType.ToolReference, 4, "tool_reference")]
    [InlineData(BlockType.BrowserState, 5, "browser_state")]
    public void EnumMemberSerializationRoundtrip_Works(
        BlockType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BlockType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BlockType>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, BlockType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BlockType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class BetaToolResultBlockParamStatusTest : TestBase
{
    [Theory]
    [InlineData(BetaToolResultBlockParamStatus.Running)]
    [InlineData(BetaToolResultBlockParamStatus.Completed)]
    [InlineData(BetaToolResultBlockParamStatus.Failed)]
    public void Validation_Works(BetaToolResultBlockParamStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaToolResultBlockParamStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaToolResultBlockParamStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaToolResultBlockParamStatus.Running, 1021872976, "running")]
    [InlineData(BetaToolResultBlockParamStatus.Completed, 944373460, "completed")]
    [InlineData(BetaToolResultBlockParamStatus.Failed, 434644459, "failed")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaToolResultBlockParamStatus rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaToolResultBlockParamStatus> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaToolResultBlockParamStatus>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaToolResultBlockParamStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaToolResultBlockParamStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
