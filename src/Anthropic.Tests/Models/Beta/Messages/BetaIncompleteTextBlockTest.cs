using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaIncompleteTextBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaIncompleteTextBlock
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

        List<BetaTextCitation> expectedCitations =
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
        ];
        string expectedText = "text";
        JsonElement expectedType = JsonSerializer.SerializeToElement("incomplete_text");

        Assert.NotNull(model.Citations);
        Assert.Equal(expectedCitations.Count, model.Citations.Count);
        for (int i = 0; i < expectedCitations.Count; i++)
        {
            Assert.Equal(expectedCitations[i], model.Citations[i]);
        }
        Assert.Equal(expectedText, model.Text);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaIncompleteTextBlock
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

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIncompleteTextBlock>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaIncompleteTextBlock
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

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIncompleteTextBlock>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<BetaTextCitation> expectedCitations =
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
        ];
        string expectedText = "text";
        JsonElement expectedType = JsonSerializer.SerializeToElement("incomplete_text");

        Assert.NotNull(deserialized.Citations);
        Assert.Equal(expectedCitations.Count, deserialized.Citations.Count);
        for (int i = 0; i < expectedCitations.Count; i++)
        {
            Assert.Equal(expectedCitations[i], deserialized.Citations[i]);
        }
        Assert.Equal(expectedText, deserialized.Text);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaIncompleteTextBlock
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

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaIncompleteTextBlock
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

        BetaIncompleteTextBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}
