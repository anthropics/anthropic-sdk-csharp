using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Agents;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Sessions;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsBedrockMultiagentRosterEntryParamsTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        BetaManagedAgentsBedrockMultiagentRosterEntryParams value = "string";
        value.Validate();
    }

    [Fact]
    public void AgentValidationWorks()
    {
        BetaManagedAgentsBedrockMultiagentRosterEntryParams value =
            new BetaManagedAgentsAgentParams() { ID = "x", Version = 0 };
        value.Validate();
    }

    [Fact]
    public void MultiagentSelfValidationWorks()
    {
        BetaManagedAgentsBedrockMultiagentRosterEntryParams value =
            new BetaManagedAgentsMultiagentSelfParams();
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockMultiagentRosterEntryParams value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockMultiagentRosterEntryParams>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockMultiagentRosterEntryParams value =
            new BetaManagedAgentsAgentParams() { ID = "x", Version = 0 };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockMultiagentRosterEntryParams>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void MultiagentSelfSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockMultiagentRosterEntryParams value =
            new BetaManagedAgentsMultiagentSelfParams();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockMultiagentRosterEntryParams>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsBedrockMultiagentRosterEntryParams value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "agent"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        JsonElement expectedType = JsonSerializer.SerializeToElement("agent");

        Assert.NotNull(value.Type);
        Assert.True(JsonElement.DeepEquals(expectedType, value.Type.Value));

        BetaManagedAgentsBedrockMultiagentRosterEntryParams emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Null(emptyValue.Type);
    }
}
