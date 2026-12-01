using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Messages;

namespace Anthropic.Tests.Models.Messages;

public class SystemMessageParamTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SystemMessageParam { Content = "string" };

        SystemMessageParamContent expectedContent = "string";
        JsonElement expectedRole = JsonSerializer.SerializeToElement("system");

        Assert.Equal(expectedContent, model.Content);
        Assert.True(JsonElement.DeepEquals(expectedRole, model.Role));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SystemMessageParam { Content = "string" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SystemMessageParam>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SystemMessageParam { Content = "string" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SystemMessageParam>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        SystemMessageParamContent expectedContent = "string";
        JsonElement expectedRole = JsonSerializer.SerializeToElement("system");

        Assert.Equal(expectedContent, deserialized.Content);
        Assert.True(JsonElement.DeepEquals(expectedRole, deserialized.Role));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SystemMessageParam { Content = "string" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SystemMessageParam { Content = "string" };

        SystemMessageParam copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SystemMessageParamContentTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        SystemMessageParamContent value = "string";
        value.Validate();
    }

    [Fact]
    public void BlocksValidationWorks()
    {
        SystemMessageParamContent value = new(
            [
                new TextBlockParam()
                {
                    Text = "x",
                    CacheControl = new() { Ttl = Ttl.Ttl5m },
                    Citations =
                    [
                        new CitationCharLocationParam()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "x",
                            EndCharIndex = 0,
                            StartCharIndex = 0,
                        },
                    ],
                },
            ]
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        SystemMessageParamContent value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SystemMessageParamContent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BlocksSerializationRoundtripWorks()
    {
        SystemMessageParamContent value = new(
            [
                new TextBlockParam()
                {
                    Text = "x",
                    CacheControl = new() { Ttl = Ttl.Ttl5m },
                    Citations =
                    [
                        new CitationCharLocationParam()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "x",
                            EndCharIndex = 0,
                            StartCharIndex = 0,
                        },
                    ],
                },
            ]
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SystemMessageParamContent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

#if NET
    [Fact]
    public void BlocksSerializationWithoutCopyWorks()
    {
        string text = new('a', 1_000_000);
        using var writer = new Utf8JsonWriter(Stream.Null);
        // Grows the writer's buffer, so that its growth isn't counted below.
        JsonSerializer.Serialize(
            writer,
            new SystemMessageParamContent(
                new List<TextBlockParam>
                {
                    new TextBlockParam()
                    {
                        Text = "x",
                        CacheControl = new() { Ttl = Ttl.Ttl5m },
                        Citations =
                        [
                            new CitationCharLocationParam()
                            {
                                CitedText = "The grass is green. The sky is blue.",
                                DocumentIndex = 0,
                                DocumentTitle = "x",
                                EndCharIndex = 0,
                                StartCharIndex = 0,
                            },
                        ],
                    } with
                    {
                        Text = text,
                    },
                }
            ),
            ModelBase.SerializerOptions
        );
        writer.Reset();
        SystemMessageParamContent value = new(
            new List<TextBlockParam>
            {
                new TextBlockParam()
                {
                    Text = "x",
                    CacheControl = new() { Ttl = Ttl.Ttl5m },
                    Citations =
                    [
                        new CitationCharLocationParam()
                        {
                            CitedText = "The grass is green. The sky is blue.",
                            DocumentIndex = 0,
                            DocumentTitle = "x",
                            EndCharIndex = 0,
                            StartCharIndex = 0,
                        },
                    ],
                } with
                {
                    Text = text,
                },
            }
        );
        long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();

        JsonSerializer.Serialize(writer, value, ModelBase.SerializerOptions);

        Assert.InRange(
            GC.GetAllocatedBytesForCurrentThread() - allocatedBefore,
            0,
            text.Length - 1
        );
    }
#endif

    [Fact]
    public void BlocksSerializationAfterDocumentDisposalWorks()
    {
        var document = JsonDocument.Parse("true");
        SystemMessageParamContent value = new(
            new List<TextBlockParam>
            {
                TextBlockParam.FromRawUnchecked(
                    new Dictionary<string, JsonElement> { { "property", document.RootElement } }
                ) with
                { },
            }
        );
        string expected = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);

        document.Dispose();

        Assert.Equal(expected, JsonSerializer.Serialize(value, ModelBase.SerializerOptions));
    }
}
