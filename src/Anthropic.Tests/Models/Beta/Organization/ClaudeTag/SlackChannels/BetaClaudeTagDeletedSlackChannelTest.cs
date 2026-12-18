using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag.SlackChannels;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.SlackChannels;

public class BetaClaudeTagDeletedSlackChannelTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaClaudeTagDeletedSlackChannel
        {
            ID = "id",
            SlackChannelID = "slack_channel_id",
        };

        string expectedID = "id";
        string expectedSlackChannelID = "slack_channel_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("slack_channel_deleted");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedSlackChannelID, model.SlackChannelID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaClaudeTagDeletedSlackChannel
        {
            ID = "id",
            SlackChannelID = "slack_channel_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagDeletedSlackChannel>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaClaudeTagDeletedSlackChannel
        {
            ID = "id",
            SlackChannelID = "slack_channel_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagDeletedSlackChannel>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedSlackChannelID = "slack_channel_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("slack_channel_deleted");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedSlackChannelID, deserialized.SlackChannelID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaClaudeTagDeletedSlackChannel
        {
            ID = "id",
            SlackChannelID = "slack_channel_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaClaudeTagDeletedSlackChannel
        {
            ID = "id",
            SlackChannelID = "slack_channel_id",
        };

        BetaClaudeTagDeletedSlackChannel copied = new(model);

        Assert.Equal(model, copied);
    }
}
