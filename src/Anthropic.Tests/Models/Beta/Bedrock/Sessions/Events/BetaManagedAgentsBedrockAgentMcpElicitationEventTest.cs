using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BetaManagedAgentsBedrockAgentMcpElicitationEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentMcpElicitationEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            McpServerName = "mcp_server_name",
            McpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Request = new BetaManagedAgentsBedrockMcpElicitationUrlRequest()
            {
                Message = "message",
                Url = "url",
            },
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };

        string expectedID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        string expectedMcpServerName = "mcp_server_name";
        string expectedMcpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        BetaManagedAgentsBedrockMcpElicitationRequest expectedRequest =
            new BetaManagedAgentsBedrockMcpElicitationUrlRequest()
            {
                Message = "message",
                Url = "url",
            };
        string expectedSessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh";
        JsonElement expectedType = JsonSerializer.SerializeToElement("agent.mcp_elicitation");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedMcpServerName, model.McpServerName);
        Assert.Equal(expectedMcpToolUseID, model.McpToolUseID);
        Assert.Equal(expectedProcessedAt, model.ProcessedAt);
        Assert.Equal(expectedRequest, model.Request);
        Assert.Equal(expectedSessionThreadID, model.SessionThreadID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentMcpElicitationEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            McpServerName = "mcp_server_name",
            McpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Request = new BetaManagedAgentsBedrockMcpElicitationUrlRequest()
            {
                Message = "message",
                Url = "url",
            },
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgentMcpElicitationEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentMcpElicitationEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            McpServerName = "mcp_server_name",
            McpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Request = new BetaManagedAgentsBedrockMcpElicitationUrlRequest()
            {
                Message = "message",
                Url = "url",
            },
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgentMcpElicitationEvent>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        string expectedMcpServerName = "mcp_server_name";
        string expectedMcpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        BetaManagedAgentsBedrockMcpElicitationRequest expectedRequest =
            new BetaManagedAgentsBedrockMcpElicitationUrlRequest()
            {
                Message = "message",
                Url = "url",
            };
        string expectedSessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh";
        JsonElement expectedType = JsonSerializer.SerializeToElement("agent.mcp_elicitation");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedMcpServerName, deserialized.McpServerName);
        Assert.Equal(expectedMcpToolUseID, deserialized.McpToolUseID);
        Assert.Equal(expectedProcessedAt, deserialized.ProcessedAt);
        Assert.Equal(expectedRequest, deserialized.Request);
        Assert.Equal(expectedSessionThreadID, deserialized.SessionThreadID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentMcpElicitationEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            McpServerName = "mcp_server_name",
            McpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Request = new BetaManagedAgentsBedrockMcpElicitationUrlRequest()
            {
                Message = "message",
                Url = "url",
            },
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockAgentMcpElicitationEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            McpServerName = "mcp_server_name",
            McpToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Request = new BetaManagedAgentsBedrockMcpElicitationUrlRequest()
            {
                Message = "message",
                Url = "url",
            },
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };

        BetaManagedAgentsBedrockAgentMcpElicitationEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}
