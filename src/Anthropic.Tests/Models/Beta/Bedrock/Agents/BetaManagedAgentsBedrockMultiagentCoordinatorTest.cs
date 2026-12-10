using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Agents;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsBedrockMultiagentCoordinatorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockMultiagentCoordinator
        {
            Agents =
            [
                new BetaManagedAgentsAgentReference()
                {
                    ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                    Version = 1,
                },
            ],
        };

        List<BetaManagedAgentsBedrockMultiagentRosterEntry> expectedAgents =
        [
            new BetaManagedAgentsAgentReference()
            {
                ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                Version = 1,
            },
        ];
        JsonElement expectedType = JsonSerializer.SerializeToElement("coordinator");

        Assert.Equal(expectedAgents.Count, model.Agents.Count);
        for (int i = 0; i < expectedAgents.Count; i++)
        {
            Assert.Equal(expectedAgents[i], model.Agents[i]);
        }
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockMultiagentCoordinator
        {
            Agents =
            [
                new BetaManagedAgentsAgentReference()
                {
                    ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                    Version = 1,
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockMultiagentCoordinator>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockMultiagentCoordinator
        {
            Agents =
            [
                new BetaManagedAgentsAgentReference()
                {
                    ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                    Version = 1,
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockMultiagentCoordinator>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<BetaManagedAgentsBedrockMultiagentRosterEntry> expectedAgents =
        [
            new BetaManagedAgentsAgentReference()
            {
                ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                Version = 1,
            },
        ];
        JsonElement expectedType = JsonSerializer.SerializeToElement("coordinator");

        Assert.Equal(expectedAgents.Count, deserialized.Agents.Count);
        for (int i = 0; i < expectedAgents.Count; i++)
        {
            Assert.Equal(expectedAgents[i], deserialized.Agents[i]);
        }
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockMultiagentCoordinator
        {
            Agents =
            [
                new BetaManagedAgentsAgentReference()
                {
                    ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                    Version = 1,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockMultiagentCoordinator
        {
            Agents =
            [
                new BetaManagedAgentsAgentReference()
                {
                    ID = "agent_011CZkYqphY8vELVzwCUpqiQ",
                    Version = 1,
                },
            ],
        };

        BetaManagedAgentsBedrockMultiagentCoordinator copied = new(model);

        Assert.Equal(model, copied);
    }
}
