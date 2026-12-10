using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.MemoryStores.MemoryVersions;

namespace Anthropic.Tests.Models.Beta.Bedrock.MemoryStores.MemoryVersions;

public class BetaManagedAgentsBedrockSessionActorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionActor
        {
            SessionID = "session_id",
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            ToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
        };

        string expectedSessionID = "session_id";
        string expectedSessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh";
        string expectedToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        JsonElement expectedType = JsonSerializer.SerializeToElement("session_actor");

        Assert.Equal(expectedSessionID, model.SessionID);
        Assert.Equal(expectedSessionThreadID, model.SessionThreadID);
        Assert.Equal(expectedToolUseID, model.ToolUseID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionActor
        {
            SessionID = "session_id",
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            ToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionActor>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionActor
        {
            SessionID = "session_id",
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            ToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionActor>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedSessionID = "session_id";
        string expectedSessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh";
        string expectedToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        JsonElement expectedType = JsonSerializer.SerializeToElement("session_actor");

        Assert.Equal(expectedSessionID, deserialized.SessionID);
        Assert.Equal(expectedSessionThreadID, deserialized.SessionThreadID);
        Assert.Equal(expectedToolUseID, deserialized.ToolUseID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionActor
        {
            SessionID = "session_id",
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            ToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionActor
        {
            SessionID = "session_id",
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
            ToolUseID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
        };

        BetaManagedAgentsBedrockSessionActor copied = new(model);

        Assert.Equal(model, copied);
    }
}
