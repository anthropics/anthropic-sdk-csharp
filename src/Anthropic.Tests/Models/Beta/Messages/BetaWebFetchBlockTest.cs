using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaWebFetchBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaWebFetchBlock
        {
            Content = new()
            {
                Citations = new(true),
                Source = new BetaPlainTextSource(
                    "Claude Shannon was an American mathematician, electrical engineer, and cryptographer known as the father of information theory."
                ),
                Title = "Claude Shannon - Wikipedia",
            },
            RetrievedAt = "2025-08-25T10:30:00Z",
            Url = "https://en.wikipedia.org/wiki/Claude_Shannon",
        };

        BetaDocumentBlock expectedContent = new()
        {
            Citations = new(true),
            Source = new BetaPlainTextSource(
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
        var model = new BetaWebFetchBlock
        {
            Content = new()
            {
                Citations = new(true),
                Source = new BetaPlainTextSource(
                    "Claude Shannon was an American mathematician, electrical engineer, and cryptographer known as the father of information theory."
                ),
                Title = "Claude Shannon - Wikipedia",
            },
            RetrievedAt = "2025-08-25T10:30:00Z",
            Url = "https://en.wikipedia.org/wiki/Claude_Shannon",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebFetchBlock>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaWebFetchBlock
        {
            Content = new()
            {
                Citations = new(true),
                Source = new BetaPlainTextSource(
                    "Claude Shannon was an American mathematician, electrical engineer, and cryptographer known as the father of information theory."
                ),
                Title = "Claude Shannon - Wikipedia",
            },
            RetrievedAt = "2025-08-25T10:30:00Z",
            Url = "https://en.wikipedia.org/wiki/Claude_Shannon",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebFetchBlock>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        BetaDocumentBlock expectedContent = new()
        {
            Citations = new(true),
            Source = new BetaPlainTextSource(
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
        var model = new BetaWebFetchBlock
        {
            Content = new()
            {
                Citations = new(true),
                Source = new BetaPlainTextSource(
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
        var model = new BetaWebFetchBlock
        {
            Content = new()
            {
                Citations = new(true),
                Source = new BetaPlainTextSource(
                    "Claude Shannon was an American mathematician, electrical engineer, and cryptographer known as the father of information theory."
                ),
                Title = "Claude Shannon - Wikipedia",
            },
            RetrievedAt = "2025-08-25T10:30:00Z",
            Url = "https://en.wikipedia.org/wiki/Claude_Shannon",
        };

        BetaWebFetchBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}
