using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaAdvisorResultBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaAdvisorResultBlock
        {
            StopReason = "end_turn",
            Text =
                "Use a channel-based coordination pattern. Close the input channel first, then wait on a WaitGroup so that in-flight work drains before shutdown.",
        };

        string expectedStopReason = "end_turn";
        string expectedText =
            "Use a channel-based coordination pattern. Close the input channel first, then wait on a WaitGroup so that in-flight work drains before shutdown.";
        JsonElement expectedType = JsonSerializer.SerializeToElement("advisor_result");

        Assert.Equal(expectedStopReason, model.StopReason);
        Assert.Equal(expectedText, model.Text);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaAdvisorResultBlock
        {
            StopReason = "end_turn",
            Text =
                "Use a channel-based coordination pattern. Close the input channel first, then wait on a WaitGroup so that in-flight work drains before shutdown.",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaAdvisorResultBlock>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaAdvisorResultBlock
        {
            StopReason = "end_turn",
            Text =
                "Use a channel-based coordination pattern. Close the input channel first, then wait on a WaitGroup so that in-flight work drains before shutdown.",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaAdvisorResultBlock>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedStopReason = "end_turn";
        string expectedText =
            "Use a channel-based coordination pattern. Close the input channel first, then wait on a WaitGroup so that in-flight work drains before shutdown.";
        JsonElement expectedType = JsonSerializer.SerializeToElement("advisor_result");

        Assert.Equal(expectedStopReason, deserialized.StopReason);
        Assert.Equal(expectedText, deserialized.Text);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaAdvisorResultBlock
        {
            StopReason = "end_turn",
            Text =
                "Use a channel-based coordination pattern. Close the input channel first, then wait on a WaitGroup so that in-flight work drains before shutdown.",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaAdvisorResultBlock
        {
            StopReason = "end_turn",
            Text =
                "Use a channel-based coordination pattern. Close the input channel first, then wait on a WaitGroup so that in-flight work drains before shutdown.",
        };

        BetaAdvisorResultBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}
