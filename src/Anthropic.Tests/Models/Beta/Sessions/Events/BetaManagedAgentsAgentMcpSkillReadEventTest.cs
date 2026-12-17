using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Sessions.Events;

public class BetaManagedAgentsAgentMcpSkillReadEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsAgentMcpSkillReadEvent
        {
            ID = "id",
            EvaluatedPermission = BetaManagedAgentsAgentEvaluatedPermission.Allow,
            Evaluation = new BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
            McpServerName = "mcp_server_name",
            Path = "path",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "session_thread_id",
            SkillDescription = "skill_description",
            SkillName = "skill_name",
            SkillUri = "skill_uri",
            SkillVersion = "skill_version",
        };

        string expectedID = "id";
        ApiEnum<string, BetaManagedAgentsAgentEvaluatedPermission> expectedEvaluatedPermission =
            BetaManagedAgentsAgentEvaluatedPermission.Allow;
        BetaManagedAgentsAgentToolEvaluation expectedEvaluation =
            new BetaManagedAgentsAgentToolEvaluationAlwaysAllow();
        string expectedMcpServerName = "mcp_server_name";
        string expectedPath = "path";
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedSessionThreadID = "session_thread_id";
        string expectedSkillDescription = "skill_description";
        string expectedSkillName = "skill_name";
        string expectedSkillUri = "skill_uri";
        string expectedSkillVersion = "skill_version";
        JsonElement expectedType = JsonSerializer.SerializeToElement("agent.mcp_skill_read");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedEvaluatedPermission, model.EvaluatedPermission);
        Assert.Equal(expectedEvaluation, model.Evaluation);
        Assert.Equal(expectedMcpServerName, model.McpServerName);
        Assert.Equal(expectedPath, model.Path);
        Assert.Equal(expectedProcessedAt, model.ProcessedAt);
        Assert.Equal(expectedSessionThreadID, model.SessionThreadID);
        Assert.Equal(expectedSkillDescription, model.SkillDescription);
        Assert.Equal(expectedSkillName, model.SkillName);
        Assert.Equal(expectedSkillUri, model.SkillUri);
        Assert.Equal(expectedSkillVersion, model.SkillVersion);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsAgentMcpSkillReadEvent
        {
            ID = "id",
            EvaluatedPermission = BetaManagedAgentsAgentEvaluatedPermission.Allow,
            Evaluation = new BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
            McpServerName = "mcp_server_name",
            Path = "path",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "session_thread_id",
            SkillDescription = "skill_description",
            SkillName = "skill_name",
            SkillUri = "skill_uri",
            SkillVersion = "skill_version",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsAgentMcpSkillReadEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsAgentMcpSkillReadEvent
        {
            ID = "id",
            EvaluatedPermission = BetaManagedAgentsAgentEvaluatedPermission.Allow,
            Evaluation = new BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
            McpServerName = "mcp_server_name",
            Path = "path",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "session_thread_id",
            SkillDescription = "skill_description",
            SkillName = "skill_name",
            SkillUri = "skill_uri",
            SkillVersion = "skill_version",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsAgentMcpSkillReadEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        ApiEnum<string, BetaManagedAgentsAgentEvaluatedPermission> expectedEvaluatedPermission =
            BetaManagedAgentsAgentEvaluatedPermission.Allow;
        BetaManagedAgentsAgentToolEvaluation expectedEvaluation =
            new BetaManagedAgentsAgentToolEvaluationAlwaysAllow();
        string expectedMcpServerName = "mcp_server_name";
        string expectedPath = "path";
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedSessionThreadID = "session_thread_id";
        string expectedSkillDescription = "skill_description";
        string expectedSkillName = "skill_name";
        string expectedSkillUri = "skill_uri";
        string expectedSkillVersion = "skill_version";
        JsonElement expectedType = JsonSerializer.SerializeToElement("agent.mcp_skill_read");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedEvaluatedPermission, deserialized.EvaluatedPermission);
        Assert.Equal(expectedEvaluation, deserialized.Evaluation);
        Assert.Equal(expectedMcpServerName, deserialized.McpServerName);
        Assert.Equal(expectedPath, deserialized.Path);
        Assert.Equal(expectedProcessedAt, deserialized.ProcessedAt);
        Assert.Equal(expectedSessionThreadID, deserialized.SessionThreadID);
        Assert.Equal(expectedSkillDescription, deserialized.SkillDescription);
        Assert.Equal(expectedSkillName, deserialized.SkillName);
        Assert.Equal(expectedSkillUri, deserialized.SkillUri);
        Assert.Equal(expectedSkillVersion, deserialized.SkillVersion);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsAgentMcpSkillReadEvent
        {
            ID = "id",
            EvaluatedPermission = BetaManagedAgentsAgentEvaluatedPermission.Allow,
            Evaluation = new BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
            McpServerName = "mcp_server_name",
            Path = "path",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "session_thread_id",
            SkillDescription = "skill_description",
            SkillName = "skill_name",
            SkillUri = "skill_uri",
            SkillVersion = "skill_version",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsAgentMcpSkillReadEvent
        {
            ID = "id",
            EvaluatedPermission = BetaManagedAgentsAgentEvaluatedPermission.Allow,
            Evaluation = new BetaManagedAgentsAgentToolEvaluationAlwaysAllow(),
            McpServerName = "mcp_server_name",
            Path = "path",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "session_thread_id",
            SkillDescription = "skill_description",
            SkillName = "skill_name",
            SkillUri = "skill_uri",
            SkillVersion = "skill_version",
        };

        BetaManagedAgentsAgentMcpSkillReadEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}
