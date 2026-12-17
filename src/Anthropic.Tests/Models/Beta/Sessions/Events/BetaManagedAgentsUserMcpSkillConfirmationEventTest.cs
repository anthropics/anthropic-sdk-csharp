using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Sessions.Events;

public class BetaManagedAgentsUserMcpSkillConfirmationEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsUserMcpSkillConfirmationEvent
        {
            ID = "id",
            Decision = new BetaManagedAgentsMcpSkillDecisionAllow(),
            McpSkillReadID = "mcp_skill_read_id",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "session_thread_id",
        };

        string expectedID = "id";
        BetaManagedAgentsMcpSkillDecision expectedDecision =
            new BetaManagedAgentsMcpSkillDecisionAllow();
        string expectedMcpSkillReadID = "mcp_skill_read_id";
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedSessionThreadID = "session_thread_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("user.mcp_skill_confirmation");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedDecision, model.Decision);
        Assert.Equal(expectedMcpSkillReadID, model.McpSkillReadID);
        Assert.Equal(expectedProcessedAt, model.ProcessedAt);
        Assert.Equal(expectedSessionThreadID, model.SessionThreadID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsUserMcpSkillConfirmationEvent
        {
            ID = "id",
            Decision = new BetaManagedAgentsMcpSkillDecisionAllow(),
            McpSkillReadID = "mcp_skill_read_id",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "session_thread_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsUserMcpSkillConfirmationEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsUserMcpSkillConfirmationEvent
        {
            ID = "id",
            Decision = new BetaManagedAgentsMcpSkillDecisionAllow(),
            McpSkillReadID = "mcp_skill_read_id",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "session_thread_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsUserMcpSkillConfirmationEvent>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        BetaManagedAgentsMcpSkillDecision expectedDecision =
            new BetaManagedAgentsMcpSkillDecisionAllow();
        string expectedMcpSkillReadID = "mcp_skill_read_id";
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedSessionThreadID = "session_thread_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("user.mcp_skill_confirmation");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedDecision, deserialized.Decision);
        Assert.Equal(expectedMcpSkillReadID, deserialized.McpSkillReadID);
        Assert.Equal(expectedProcessedAt, deserialized.ProcessedAt);
        Assert.Equal(expectedSessionThreadID, deserialized.SessionThreadID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsUserMcpSkillConfirmationEvent
        {
            ID = "id",
            Decision = new BetaManagedAgentsMcpSkillDecisionAllow(),
            McpSkillReadID = "mcp_skill_read_id",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "session_thread_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsUserMcpSkillConfirmationEvent
        {
            ID = "id",
            Decision = new BetaManagedAgentsMcpSkillDecisionAllow(),
            McpSkillReadID = "mcp_skill_read_id",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "session_thread_id",
        };

        BetaManagedAgentsUserMcpSkillConfirmationEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}
