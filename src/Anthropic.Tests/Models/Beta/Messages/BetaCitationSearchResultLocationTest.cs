using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaCitationSearchResultLocationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaCitationSearchResultLocation
        {
            CitedText = "The grass is green. The sky is blue.",
            EndBlockIndex = 1,
            SearchResultIndex = 0,
            Source = "https://example.com/colors-of-nature",
            StartBlockIndex = 0,
            Title = "Colors of nature",
        };

        string expectedCitedText = "The grass is green. The sky is blue.";
        long expectedEndBlockIndex = 1;
        long expectedSearchResultIndex = 0;
        string expectedSource = "https://example.com/colors-of-nature";
        long expectedStartBlockIndex = 0;
        string expectedTitle = "Colors of nature";
        JsonElement expectedType = JsonSerializer.SerializeToElement("search_result_location");

        Assert.Equal(expectedCitedText, model.CitedText);
        Assert.Equal(expectedEndBlockIndex, model.EndBlockIndex);
        Assert.Equal(expectedSearchResultIndex, model.SearchResultIndex);
        Assert.Equal(expectedSource, model.Source);
        Assert.Equal(expectedStartBlockIndex, model.StartBlockIndex);
        Assert.Equal(expectedTitle, model.Title);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaCitationSearchResultLocation
        {
            CitedText = "The grass is green. The sky is blue.",
            EndBlockIndex = 1,
            SearchResultIndex = 0,
            Source = "https://example.com/colors-of-nature",
            StartBlockIndex = 0,
            Title = "Colors of nature",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaCitationSearchResultLocation>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaCitationSearchResultLocation
        {
            CitedText = "The grass is green. The sky is blue.",
            EndBlockIndex = 1,
            SearchResultIndex = 0,
            Source = "https://example.com/colors-of-nature",
            StartBlockIndex = 0,
            Title = "Colors of nature",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaCitationSearchResultLocation>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCitedText = "The grass is green. The sky is blue.";
        long expectedEndBlockIndex = 1;
        long expectedSearchResultIndex = 0;
        string expectedSource = "https://example.com/colors-of-nature";
        long expectedStartBlockIndex = 0;
        string expectedTitle = "Colors of nature";
        JsonElement expectedType = JsonSerializer.SerializeToElement("search_result_location");

        Assert.Equal(expectedCitedText, deserialized.CitedText);
        Assert.Equal(expectedEndBlockIndex, deserialized.EndBlockIndex);
        Assert.Equal(expectedSearchResultIndex, deserialized.SearchResultIndex);
        Assert.Equal(expectedSource, deserialized.Source);
        Assert.Equal(expectedStartBlockIndex, deserialized.StartBlockIndex);
        Assert.Equal(expectedTitle, deserialized.Title);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaCitationSearchResultLocation
        {
            CitedText = "The grass is green. The sky is blue.",
            EndBlockIndex = 1,
            SearchResultIndex = 0,
            Source = "https://example.com/colors-of-nature",
            StartBlockIndex = 0,
            Title = "Colors of nature",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaCitationSearchResultLocation
        {
            CitedText = "The grass is green. The sky is blue.",
            EndBlockIndex = 1,
            SearchResultIndex = 0,
            Source = "https://example.com/colors-of-nature",
            StartBlockIndex = 0,
            Title = "Colors of nature",
        };

        BetaCitationSearchResultLocation copied = new(model);

        Assert.Equal(model, copied);
    }
}
