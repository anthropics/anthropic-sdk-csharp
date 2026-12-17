using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Sessions.Events;

public class BetaManagedAgentsUserMcpSkillConfirmationEventParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsUserMcpSkillConfirmationEventParams
        {
            Decision = new BetaManagedAgentsMcpSkillDecisionAllowParams(),
            McpSkillReadID = "x",
        };

        BetaManagedAgentsMcpSkillDecisionParams expectedDecision =
            new BetaManagedAgentsMcpSkillDecisionAllowParams();
        string expectedMcpSkillReadID = "x";
        JsonElement expectedType = JsonSerializer.SerializeToElement("user.mcp_skill_confirmation");

        Assert.Equal(expectedDecision, model.Decision);
        Assert.Equal(expectedMcpSkillReadID, model.McpSkillReadID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsUserMcpSkillConfirmationEventParams
        {
            Decision = new BetaManagedAgentsMcpSkillDecisionAllowParams(),
            McpSkillReadID = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsUserMcpSkillConfirmationEventParams>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsUserMcpSkillConfirmationEventParams
        {
            Decision = new BetaManagedAgentsMcpSkillDecisionAllowParams(),
            McpSkillReadID = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsUserMcpSkillConfirmationEventParams>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        BetaManagedAgentsMcpSkillDecisionParams expectedDecision =
            new BetaManagedAgentsMcpSkillDecisionAllowParams();
        string expectedMcpSkillReadID = "x";
        JsonElement expectedType = JsonSerializer.SerializeToElement("user.mcp_skill_confirmation");

        Assert.Equal(expectedDecision, deserialized.Decision);
        Assert.Equal(expectedMcpSkillReadID, deserialized.McpSkillReadID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsUserMcpSkillConfirmationEventParams
        {
            Decision = new BetaManagedAgentsMcpSkillDecisionAllowParams(),
            McpSkillReadID = "x",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsUserMcpSkillConfirmationEventParams
        {
            Decision = new BetaManagedAgentsMcpSkillDecisionAllowParams(),
            McpSkillReadID = "x",
        };

        BetaManagedAgentsUserMcpSkillConfirmationEventParams copied = new(model);

        Assert.Equal(model, copied);
    }
}
