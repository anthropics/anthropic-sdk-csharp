using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BetaManagedAgentsBedrockUserCustomToolResultEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockUserCustomToolResultEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            CustomToolUseID = "custom_tool_use_id",
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
            IsError = true,
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };

        string expectedID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        string expectedCustomToolUseID = "custom_tool_use_id";
        BetaManagedAgentsCallerIdentity expectedSentBy = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn:aws:iam::111122223333:role/ExampleRole",
            RoleID = "AROAEXAMPLEID",
        };
        JsonElement expectedType = JsonSerializer.SerializeToElement("user.custom_tool_result");
        List<BetaManagedAgentsBedrockUserCustomToolResultEventContent> expectedContent =
        [
            new BetaManagedAgentsTextBlock("Where is my order #1234?"),
        ];
        bool expectedIsError = true;
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedSessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCustomToolUseID, model.CustomToolUseID);
        Assert.Equal(expectedSentBy, model.SentBy);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.NotNull(model.Content);
        Assert.Equal(expectedContent.Count, model.Content.Count);
        for (int i = 0; i < expectedContent.Count; i++)
        {
            Assert.Equal(expectedContent[i], model.Content[i]);
        }
        Assert.Equal(expectedIsError, model.IsError);
        Assert.Equal(expectedProcessedAt, model.ProcessedAt);
        Assert.Equal(expectedSessionThreadID, model.SessionThreadID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockUserCustomToolResultEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            CustomToolUseID = "custom_tool_use_id",
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
            IsError = true,
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserCustomToolResultEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockUserCustomToolResultEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            CustomToolUseID = "custom_tool_use_id",
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
            IsError = true,
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserCustomToolResultEvent>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        string expectedCustomToolUseID = "custom_tool_use_id";
        BetaManagedAgentsCallerIdentity expectedSentBy = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn:aws:iam::111122223333:role/ExampleRole",
            RoleID = "AROAEXAMPLEID",
        };
        JsonElement expectedType = JsonSerializer.SerializeToElement("user.custom_tool_result");
        List<BetaManagedAgentsBedrockUserCustomToolResultEventContent> expectedContent =
        [
            new BetaManagedAgentsTextBlock("Where is my order #1234?"),
        ];
        bool expectedIsError = true;
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedSessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCustomToolUseID, deserialized.CustomToolUseID);
        Assert.Equal(expectedSentBy, deserialized.SentBy);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.NotNull(deserialized.Content);
        Assert.Equal(expectedContent.Count, deserialized.Content.Count);
        for (int i = 0; i < expectedContent.Count; i++)
        {
            Assert.Equal(expectedContent[i], deserialized.Content[i]);
        }
        Assert.Equal(expectedIsError, deserialized.IsError);
        Assert.Equal(expectedProcessedAt, deserialized.ProcessedAt);
        Assert.Equal(expectedSessionThreadID, deserialized.SessionThreadID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockUserCustomToolResultEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            CustomToolUseID = "custom_tool_use_id",
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
            IsError = true,
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaManagedAgentsBedrockUserCustomToolResultEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            CustomToolUseID = "custom_tool_use_id",
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
        };

        Assert.Null(model.Content);
        Assert.False(model.RawData.ContainsKey("content"));
        Assert.Null(model.IsError);
        Assert.False(model.RawData.ContainsKey("is_error"));
        Assert.Null(model.ProcessedAt);
        Assert.False(model.RawData.ContainsKey("processed_at"));
        Assert.Null(model.SessionThreadID);
        Assert.False(model.RawData.ContainsKey("session_thread_id"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockUserCustomToolResultEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            CustomToolUseID = "custom_tool_use_id",
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new BetaManagedAgentsBedrockUserCustomToolResultEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            CustomToolUseID = "custom_tool_use_id",
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },

            // Null should be interpreted as omitted for these properties
            Content = null,
            IsError = null,
            ProcessedAt = null,
            SessionThreadID = null,
        };

        Assert.Null(model.Content);
        Assert.False(model.RawData.ContainsKey("content"));
        Assert.Null(model.IsError);
        Assert.False(model.RawData.ContainsKey("is_error"));
        Assert.Null(model.ProcessedAt);
        Assert.False(model.RawData.ContainsKey("processed_at"));
        Assert.Null(model.SessionThreadID);
        Assert.False(model.RawData.ContainsKey("session_thread_id"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullInWithAreUnset_Works()
    {
        var model = new BetaManagedAgentsBedrockUserCustomToolResultEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            CustomToolUseID = "custom_tool_use_id",
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
            IsError = true,
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        } with
        {
            // Null should be interpreted as omitted for these properties
            Content = null,
            IsError = null,
            ProcessedAt = null,
            SessionThreadID = null,
        };

        Assert.Null(model.Content);
        Assert.False(model.RawData.ContainsKey("content"));
        Assert.Null(model.IsError);
        Assert.False(model.RawData.ContainsKey("is_error"));
        Assert.Null(model.ProcessedAt);
        Assert.False(model.RawData.ContainsKey("processed_at"));
        Assert.Null(model.SessionThreadID);
        Assert.False(model.RawData.ContainsKey("session_thread_id"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockUserCustomToolResultEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            CustomToolUseID = "custom_tool_use_id",
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },

            // Null should be interpreted as omitted for these properties
            Content = null,
            IsError = null,
            ProcessedAt = null,
            SessionThreadID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockUserCustomToolResultEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            CustomToolUseID = "custom_tool_use_id",
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
            IsError = true,
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };

        BetaManagedAgentsBedrockUserCustomToolResultEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BetaManagedAgentsBedrockUserCustomToolResultEventContentTest : TestBase
{
    [Fact]
    public void BetaManagedAgentsTextBlockValidationWorks()
    {
        BetaManagedAgentsBedrockUserCustomToolResultEventContent value =
            new BetaManagedAgentsTextBlock("Where is my order #1234?");
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsImageBlockValidationWorks()
    {
        BetaManagedAgentsBedrockUserCustomToolResultEventContent value =
            new BetaManagedAgentsImageBlock(
                new BetaManagedAgentsBase64ImageSource() { Data = "x", MediaType = "x" }
            );
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsDocumentBlockValidationWorks()
    {
        BetaManagedAgentsBedrockUserCustomToolResultEventContent value =
            new BetaManagedAgentsDocumentBlock()
            {
                Source = new BetaManagedAgentsBase64DocumentSource()
                {
                    Data = "x",
                    MediaType = "x",
                },
                Context = "context",
                Title = "title",
            };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsSearchResultBlockValidationWorks()
    {
        BetaManagedAgentsBedrockUserCustomToolResultEventContent value =
            new BetaManagedAgentsSearchResultBlock()
            {
                Citations = new(true),
                Content = [new("x")],
                Source = "x",
                Title = "x",
            };
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsTextBlockSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockUserCustomToolResultEventContent value =
            new BetaManagedAgentsTextBlock("Where is my order #1234?");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserCustomToolResultEventContent>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsImageBlockSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockUserCustomToolResultEventContent value =
            new BetaManagedAgentsImageBlock(
                new BetaManagedAgentsBase64ImageSource() { Data = "x", MediaType = "x" }
            );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserCustomToolResultEventContent>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsDocumentBlockSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockUserCustomToolResultEventContent value =
            new BetaManagedAgentsDocumentBlock()
            {
                Source = new BetaManagedAgentsBase64DocumentSource()
                {
                    Data = "x",
                    MediaType = "x",
                },
                Context = "context",
                Title = "title",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserCustomToolResultEventContent>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsSearchResultBlockSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockUserCustomToolResultEventContent value =
            new BetaManagedAgentsSearchResultBlock()
            {
                Citations = new(true),
                Content = [new("x")],
                Source = "x",
                Title = "x",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserCustomToolResultEventContent>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsTextBlockTypeWorks()
    {
        BetaManagedAgentsBedrockUserCustomToolResultEventContent value =
            new BetaManagedAgentsTextBlock("Where is my order #1234?");
        Assert.Equal(
            BetaManagedAgentsBedrockUserCustomToolResultEventContentType.Text,
            value.Type.Value()
        );
    }

    [Fact]
    public void BetaManagedAgentsImageBlockTypeWorks()
    {
        BetaManagedAgentsBedrockUserCustomToolResultEventContent value =
            new BetaManagedAgentsImageBlock(
                new BetaManagedAgentsBase64ImageSource() { Data = "x", MediaType = "x" }
            );
        Assert.Equal(
            BetaManagedAgentsBedrockUserCustomToolResultEventContentType.Image,
            value.Type.Value()
        );
    }

    [Fact]
    public void BetaManagedAgentsDocumentBlockTypeWorks()
    {
        BetaManagedAgentsBedrockUserCustomToolResultEventContent value =
            new BetaManagedAgentsDocumentBlock()
            {
                Source = new BetaManagedAgentsBase64DocumentSource()
                {
                    Data = "x",
                    MediaType = "x",
                },
                Context = "context",
                Title = "title",
            };
        Assert.Equal(
            BetaManagedAgentsBedrockUserCustomToolResultEventContentType.Document,
            value.Type.Value()
        );
    }

    [Fact]
    public void BetaManagedAgentsSearchResultBlockTypeWorks()
    {
        BetaManagedAgentsBedrockUserCustomToolResultEventContent value =
            new BetaManagedAgentsSearchResultBlock()
            {
                Citations = new(true),
                Content = [new("x")],
                Source = "x",
                Title = "x",
            };
        Assert.Equal(
            BetaManagedAgentsBedrockUserCustomToolResultEventContentType.SearchResult,
            value.Type.Value()
        );
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsBedrockUserCustomToolResultEventContent value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "text",
                  "title": "title"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsBedrockUserCustomToolResultEventContentType> expectedType =
            BetaManagedAgentsBedrockUserCustomToolResultEventContentType.Text;
        string expectedTitle = "title";

        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedTitle, value.Title);

        BetaManagedAgentsBedrockUserCustomToolResultEventContent emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.Title);

        BetaManagedAgentsBedrockUserCustomToolResultEventContent mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "title": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Null(mismatchedValue.Title);
    }
}

public class BetaManagedAgentsBedrockUserCustomToolResultEventContentTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockUserCustomToolResultEventContentType.Text)]
    [InlineData(BetaManagedAgentsBedrockUserCustomToolResultEventContentType.Image)]
    [InlineData(BetaManagedAgentsBedrockUserCustomToolResultEventContentType.Document)]
    [InlineData(BetaManagedAgentsBedrockUserCustomToolResultEventContentType.SearchResult)]
    public void Validation_Works(
        BetaManagedAgentsBedrockUserCustomToolResultEventContentType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockUserCustomToolResultEventContentType> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockUserCustomToolResultEventContentType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        BetaManagedAgentsBedrockUserCustomToolResultEventContentType.Text,
        252610450,
        "text"
    )]
    [InlineData(
        BetaManagedAgentsBedrockUserCustomToolResultEventContentType.Image,
        1476211389,
        "image"
    )]
    [InlineData(
        BetaManagedAgentsBedrockUserCustomToolResultEventContentType.Document,
        844515120,
        "document"
    )]
    [InlineData(
        BetaManagedAgentsBedrockUserCustomToolResultEventContentType.SearchResult,
        44596033,
        "search_result"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockUserCustomToolResultEventContentType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockUserCustomToolResultEventContentType> value =
            rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockUserCustomToolResultEventContentType>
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
            ApiEnum<string, BetaManagedAgentsBedrockUserCustomToolResultEventContentType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockUserCustomToolResultEventContentType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
