using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Sessions.Events;

public class BetaManagedAgentsAgentMcpSkillReadResultEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsAgentMcpSkillReadResultEvent
        {
            ID = "id",
            Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
            IsError = true,
            McpSkillReadID = "mcp_skill_read_id",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedID = "id";
        List<BetaManagedAgentsMcpSkillReadContent> expectedContent =
        [
            new BetaManagedAgentsTextBlock("Where is my order #1234?"),
        ];
        bool expectedIsError = true;
        string expectedMcpSkillReadID = "mcp_skill_read_id";
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement("agent.mcp_skill_read_result");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedContent.Count, model.Content.Count);
        for (int i = 0; i < expectedContent.Count; i++)
        {
            Assert.Equal(expectedContent[i], model.Content[i]);
        }
        Assert.Equal(expectedIsError, model.IsError);
        Assert.Equal(expectedMcpSkillReadID, model.McpSkillReadID);
        Assert.Equal(expectedProcessedAt, model.ProcessedAt);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsAgentMcpSkillReadResultEvent
        {
            ID = "id",
            Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
            IsError = true,
            McpSkillReadID = "mcp_skill_read_id",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsAgentMcpSkillReadResultEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsAgentMcpSkillReadResultEvent
        {
            ID = "id",
            Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
            IsError = true,
            McpSkillReadID = "mcp_skill_read_id",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsAgentMcpSkillReadResultEvent>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        List<BetaManagedAgentsMcpSkillReadContent> expectedContent =
        [
            new BetaManagedAgentsTextBlock("Where is my order #1234?"),
        ];
        bool expectedIsError = true;
        string expectedMcpSkillReadID = "mcp_skill_read_id";
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement("agent.mcp_skill_read_result");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedContent.Count, deserialized.Content.Count);
        for (int i = 0; i < expectedContent.Count; i++)
        {
            Assert.Equal(expectedContent[i], deserialized.Content[i]);
        }
        Assert.Equal(expectedIsError, deserialized.IsError);
        Assert.Equal(expectedMcpSkillReadID, deserialized.McpSkillReadID);
        Assert.Equal(expectedProcessedAt, deserialized.ProcessedAt);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsAgentMcpSkillReadResultEvent
        {
            ID = "id",
            Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
            IsError = true,
            McpSkillReadID = "mcp_skill_read_id",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsAgentMcpSkillReadResultEvent
        {
            ID = "id",
            Content = [new BetaManagedAgentsTextBlock("Where is my order #1234?")],
            IsError = true,
            McpSkillReadID = "mcp_skill_read_id",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        BetaManagedAgentsAgentMcpSkillReadResultEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}
