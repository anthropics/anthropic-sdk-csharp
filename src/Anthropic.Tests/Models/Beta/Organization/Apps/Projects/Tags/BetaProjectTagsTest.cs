using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Apps.Projects.Tags;

namespace Anthropic.Tests.Models.Beta.Organization.Apps.Projects.Tags;

public class BetaProjectTagsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaProjectTags
        {
            ClaudeProjectID = "claude_project_id",
            Tags = new Dictionary<string, string>() { { "foo", "string" } },
        };

        string expectedClaudeProjectID = "claude_project_id";
        Dictionary<string, string> expectedTags = new() { { "foo", "string" } };
        JsonElement expectedType = JsonSerializer.SerializeToElement("project_tags");

        Assert.Equal(expectedClaudeProjectID, model.ClaudeProjectID);
        Assert.Equal(expectedTags.Count, model.Tags.Count);
        foreach (var item in expectedTags)
        {
            Assert.True(model.Tags.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Tags[item.Key]);
        }
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaProjectTags
        {
            ClaudeProjectID = "claude_project_id",
            Tags = new Dictionary<string, string>() { { "foo", "string" } },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaProjectTags>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaProjectTags
        {
            ClaudeProjectID = "claude_project_id",
            Tags = new Dictionary<string, string>() { { "foo", "string" } },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaProjectTags>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedClaudeProjectID = "claude_project_id";
        Dictionary<string, string> expectedTags = new() { { "foo", "string" } };
        JsonElement expectedType = JsonSerializer.SerializeToElement("project_tags");

        Assert.Equal(expectedClaudeProjectID, deserialized.ClaudeProjectID);
        Assert.Equal(expectedTags.Count, deserialized.Tags.Count);
        foreach (var item in expectedTags)
        {
            Assert.True(deserialized.Tags.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Tags[item.Key]);
        }
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaProjectTags
        {
            ClaudeProjectID = "claude_project_id",
            Tags = new Dictionary<string, string>() { { "foo", "string" } },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaProjectTags
        {
            ClaudeProjectID = "claude_project_id",
            Tags = new Dictionary<string, string>() { { "foo", "string" } },
        };

        BetaProjectTags copied = new(model);

        Assert.Equal(model, copied);
    }
}
