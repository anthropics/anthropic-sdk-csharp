using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Messages;

namespace Anthropic.Tests.Models.Messages;

public class WebFetchBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new WebFetchBlock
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

        DocumentBlock expectedContent = new()
        {
            Citations = new(true),
            Source = new PlainTextSource(
                "Claude Shannon was an American mathematician, electrical engineer, and cryptographer known as the father of information theory."
            ),
            Title = "Claude Shannon - Wikipedia",
        };
        string expectedRetrievedAt = "2025-08-25T10:30:00Z";
        JsonElement expectedType = JsonSerializer.SerializeToElement("web_fetch_result");
        string expectedUrl = "https://en.wikipedia.org/wiki/Claude_Shannon";

        Assert.Equal(expectedContent, model.Content);
        Assert.Equal(expectedRetrievedAt, model.RetrievedAt);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUrl, model.Url);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new WebFetchBlock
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

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebFetchBlock>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new WebFetchBlock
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

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebFetchBlock>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        DocumentBlock expectedContent = new()
        {
            Citations = new(true),
            Source = new PlainTextSource(
                "Claude Shannon was an American mathematician, electrical engineer, and cryptographer known as the father of information theory."
            ),
            Title = "Claude Shannon - Wikipedia",
        };
        string expectedRetrievedAt = "2025-08-25T10:30:00Z";
        JsonElement expectedType = JsonSerializer.SerializeToElement("web_fetch_result");
        string expectedUrl = "https://en.wikipedia.org/wiki/Claude_Shannon";

        Assert.Equal(expectedContent, deserialized.Content);
        Assert.Equal(expectedRetrievedAt, deserialized.RetrievedAt);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUrl, deserialized.Url);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new WebFetchBlock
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

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new WebFetchBlock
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

        WebFetchBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}
