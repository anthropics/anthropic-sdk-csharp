using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages;

[JsonConverter(typeof(BetaStopReasonConverter))]
public enum BetaStopReason
{
    EndTurn = 0,
    MaxTokens = 1,
    StopSequence = 2,
    ToolUse = 3,
    PauseTurn = 4,
    ServerTimeout = 129584179,
    Compaction = 5,
    Refusal = 6,
    ModelContextWindowExceeded = 7,
    SchemaEnforcementFailed = 938449583,
}

sealed class BetaStopReasonConverter : JsonConverter<BetaStopReason>
{
    public override BetaStopReason Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "end_turn" => BetaStopReason.EndTurn,
            "max_tokens" => BetaStopReason.MaxTokens,
            "stop_sequence" => BetaStopReason.StopSequence,
            "tool_use" => BetaStopReason.ToolUse,
            "pause_turn" => BetaStopReason.PauseTurn,
            "server_timeout" => BetaStopReason.ServerTimeout,
            "compaction" => BetaStopReason.Compaction,
            "refusal" => BetaStopReason.Refusal,
            "model_context_window_exceeded" => BetaStopReason.ModelContextWindowExceeded,
            "schema_enforcement_failed" => BetaStopReason.SchemaEnforcementFailed,
            _ => (BetaStopReason)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaStopReason value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaStopReason.EndTurn => "end_turn",
                BetaStopReason.MaxTokens => "max_tokens",
                BetaStopReason.StopSequence => "stop_sequence",
                BetaStopReason.ToolUse => "tool_use",
                BetaStopReason.PauseTurn => "pause_turn",
                BetaStopReason.ServerTimeout => "server_timeout",
                BetaStopReason.Compaction => "compaction",
                BetaStopReason.Refusal => "refusal",
                BetaStopReason.ModelContextWindowExceeded => "model_context_window_exceeded",
                BetaStopReason.SchemaEnforcementFailed => "schema_enforcement_failed",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
