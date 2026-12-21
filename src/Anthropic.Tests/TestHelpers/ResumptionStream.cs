using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace Anthropic.Tests.TestHelpers;

/// <summary>Builds streams in which a block can be cut off.</summary>
static class ResumptionStream
{
    public record struct StreamedBlock(string Start, string[] Deltas, bool Incomplete = false)
    {
        public readonly StreamedBlock Cut() => this with { Incomplete = true };
    }

    public static readonly StreamedBlock[] CallsAfterFallback =
    [
        Text("Hi."),
        Call("toolu_cut", """{"location":"Berlin"}""").Cut(),
        new("""{"type":"fallback","from":{"model":"model-a"},"to":{"model":"model-b"}}""", []),
        Call("toolu_a", """{"location":""", "\"Paris\"}"),
        Call("toolu_b", """{"location":""", "\"Rome\"}"),
    ];

    public static StreamedBlock Text(params string[] parts) =>
        new("""{"type":"text","text":""}""", Deltas("text_delta", "text", parts));

    public static StreamedBlock Thinking(params string[] parts) =>
        new(
            """{"type":"thinking","thinking":"","signature":""}""",
            Deltas("thinking_delta", "thinking", parts)
        );

    public static StreamedBlock SignedThinking(string text, string signature) =>
        Thinking() with
        {
            Deltas =
            [
                .. Deltas("thinking_delta", "thinking", [text]),
                .. Deltas("signature_delta", "signature", [signature]),
            ],
        };

    public static StreamedBlock Call(string id, params string[] parts) =>
        new(
            $$$"""{"type":"tool_use","id":"{{{id}}}","name":"get_weather","input":{}}""",
            Deltas("input_json_delta", "partial_json", parts)
        );

    public static string[] Events(string stopReason, params StreamedBlock[] blocks)
    {
        List<string> events =
        [
            """{"type":"message_start","message":{"id":"msg_1","type":"message","role":"assistant","content":[],"incomplete_content":[],"model":"model-a","stop_reason":null,"stop_sequence":null,"usage":{"input_tokens":1,"output_tokens":1}}}""",
        ];
        var index = 0;
        foreach (var block in blocks)
        {
            events.Add(
                $$"""{"type":"content_block_start","index":{{index}},"content_block":{{block.Start}}}"""
            );
            events.AddRange(
                block.Deltas.Select(delta =>
                    $$"""{"type":"content_block_delta","index":{{index}},"replayed":false,"delta":{{delta}}}"""
                )
            );
            events.Add(
                $$"""{"type":"content_block_stop","index":{{index}},"incomplete":{{Json(block.Incomplete)}}}"""
            );
            index += block.Incomplete ? 0 : 1;
        }
        events.Add(
            $$$"""{"type":"message_delta","delta":{"stop_reason":"{{{stopReason}}}","stop_sequence":null},"usage":{"output_tokens":5}}"""
        );
        events.Add("""{"type":"message_stop"}""");
        return [.. events];
    }

    public static string Sse(IEnumerable<string> events) =>
        string.Concat(
            events.Select(data =>
                $"event: {JsonSerializer.Deserialize<JsonElement>(data).GetProperty("type")}\ndata: {data}\n\n"
            )
        );

    static string[] Deltas(string type, string field, string[] parts) =>
        [.. parts.Select(part => $$"""{"type":"{{type}}","{{field}}":{{Json(part)}}}""")];

    static string Json<T>(T value) => JsonSerializer.Serialize(value);
}
