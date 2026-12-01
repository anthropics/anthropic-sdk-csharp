using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

[JsonConverter(typeof(BetaManagedAgentsBedrockDeltaTypeConverter))]
public enum BetaManagedAgentsBedrockDeltaType
{
    AgentMessage = 1316618648,
    AgentThinking = 1864550341,
}

sealed class BetaManagedAgentsBedrockDeltaTypeConverter
    : JsonConverter<BetaManagedAgentsBedrockDeltaType>
{
    public override BetaManagedAgentsBedrockDeltaType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "agent.message" => BetaManagedAgentsBedrockDeltaType.AgentMessage,
            "agent.thinking" => BetaManagedAgentsBedrockDeltaType.AgentThinking,
            _ => (BetaManagedAgentsBedrockDeltaType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockDeltaType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockDeltaType.AgentMessage => "agent.message",
                BetaManagedAgentsBedrockDeltaType.AgentThinking => "agent.thinking",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
