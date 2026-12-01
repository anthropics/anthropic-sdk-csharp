using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BetaManagedAgentsBedrockUserMcpElicitationResponseEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockUserMcpElicitationResponseEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            McpElicitationID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Response = new BetaManagedAgentsBedrockMcpElicitationAccept(),
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };

        string expectedID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        string expectedMcpElicitationID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        BetaManagedAgentsBedrockMcpElicitationResponse expectedResponse =
            new BetaManagedAgentsBedrockMcpElicitationAccept();
        BetaManagedAgentsCallerIdentity expectedSentBy = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn:aws:iam::111122223333:role/ExampleRole",
            RoleID = "AROAEXAMPLEID",
        };
        string expectedSessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh";
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "user.mcp_elicitation_response"
        );

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedMcpElicitationID, model.McpElicitationID);
        Assert.Equal(expectedProcessedAt, model.ProcessedAt);
        Assert.Equal(expectedResponse, model.Response);
        Assert.Equal(expectedSentBy, model.SentBy);
        Assert.Equal(expectedSessionThreadID, model.SessionThreadID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockUserMcpElicitationResponseEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            McpElicitationID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Response = new BetaManagedAgentsBedrockMcpElicitationAccept(),
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserMcpElicitationResponseEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockUserMcpElicitationResponseEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            McpElicitationID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Response = new BetaManagedAgentsBedrockMcpElicitationAccept(),
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserMcpElicitationResponseEvent>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        string expectedMcpElicitationID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        BetaManagedAgentsBedrockMcpElicitationResponse expectedResponse =
            new BetaManagedAgentsBedrockMcpElicitationAccept();
        BetaManagedAgentsCallerIdentity expectedSentBy = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn:aws:iam::111122223333:role/ExampleRole",
            RoleID = "AROAEXAMPLEID",
        };
        string expectedSessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh";
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "user.mcp_elicitation_response"
        );

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedMcpElicitationID, deserialized.McpElicitationID);
        Assert.Equal(expectedProcessedAt, deserialized.ProcessedAt);
        Assert.Equal(expectedResponse, deserialized.Response);
        Assert.Equal(expectedSentBy, deserialized.SentBy);
        Assert.Equal(expectedSessionThreadID, deserialized.SessionThreadID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockUserMcpElicitationResponseEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            McpElicitationID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Response = new BetaManagedAgentsBedrockMcpElicitationAccept(),
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockUserMcpElicitationResponseEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            McpElicitationID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Response = new BetaManagedAgentsBedrockMcpElicitationAccept(),
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };

        BetaManagedAgentsBedrockUserMcpElicitationResponseEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}
