using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;
using Anthropic.Tests.TestHelpers;

namespace Anthropic.Tests.Helpers;

record struct Reply(string Stop, params JsonObject[] Blocks)
{
    public string? Token { get; set; }

    public string? Container { get; set; }

    public int? CutAfter { get; set; }

    public int ReplayedLength { get; set; }

    readonly JsonObject Delta =>
        new()
        {
            ["stop_reason"] = Stop,
            ["stop_sequence"] = null,
            ["container"] =
                Container == null
                    ? null
                    : new JsonObject
                    {
                        ["id"] = Container,
                        ["expires_at"] = "2026-01-01T00:00:00Z",
                    },
            ["stop_details"] = new JsonObject
            {
                ["type"] = Stop,
                ["resumption"] = AutoResumeTestSupport.Json(
                    Token == null
                        ? """{"type":"unavailable"}"""
                        : $$"""{"type":"available","token":"{{Token}}"}"""
                ),
            },
        };

    public readonly JsonObject Message(int number)
    {
        var message = Envelope(number);
        foreach (var field in Delta)
        {
            message[field.Key] = field.Value?.DeepClone();
        }
        var complete = CutAfter == null ? Blocks : Blocks.Take(Blocks.Length - 1);
        message["content"] = new JsonArray([.. complete.Select(block => block.DeepClone())]);
        return message;
    }

    public readonly string Sse(int number)
    {
        List<JsonObject> events =
        [
            new() { ["type"] = "message_start", ["message"] = Envelope(number) },
        ];
        for (var index = 0; index < Blocks.Length; index++)
        {
            var isCut = CutAfter != null && index == Blocks.Length - 1;
            var (type, field) = Blocks[index].ContainsKey("input")
                ? ("input_json_delta", "partial_json")
                : ("text_delta", "text");
            var start = Blocks[index].DeepClone().AsObject();
            start[type == "text_delta" ? "text" : "input"] =
                type == "text_delta" ? "" : new JsonObject();
            var text =
                Blocks[index]["input"]?.ToJsonString() ?? Blocks[index]["text"]!.GetValue<string>();
            text = isCut ? text.Substring(0, CutAfter!.Value) : text;
            var replayed = index == 0 ? ReplayedLength : 0;

            void Add(string name, string key, JsonNode value, bool isReplayed = false) =>
                events.Add(
                    new()
                    {
                        ["type"] = $"content_block_{name}",
                        ["index"] = index,
                        ["replayed"] = isReplayed,
                        [key] = value,
                    }
                );
            JsonObject Part(string part) => new() { ["type"] = type, [field] = part };
            Add("start", "content_block", start);
            Add("delta", "delta", Part(text.Substring(0, replayed)), isReplayed: true);
            Add("delta", "delta", Part(text.Substring(replayed)));
            Add("stop", "incomplete", isCut);
        }
        events.Add(
            new()
            {
                ["type"] = "message_delta",
                ["delta"] = Delta,
                ["usage"] = new JsonObject { ["output_tokens"] = 1 },
            }
        );
        events.Add(new() { ["type"] = "message_stop" });
        return ResumptionStream.Sse(events.Select(streamEvent => streamEvent.ToJsonString()));
    }

    static JsonObject Envelope(int number) =>
        AutoResumeTestSupport.Json(
            $$$"""{"id":"m{{{number}}}","type":"message","role":"assistant","model":"m","content":[],"incomplete_content":[],"stop_reason":null,"stop_sequence":null,"usage":{"input_tokens":10,"output_tokens":1}}"""
        );
}

static class AutoResumeTestSupport
{
    public static JsonObject Json(string json) => JsonNode.Parse(json)!.AsObject();

    public static JsonObject Text(string text) => new() { ["type"] = "text", ["text"] = text };

    public static Reply Timeout(string? token, params JsonObject[] blocks) =>
        new("server_timeout", blocks.Length == 0 ? [Text("a")] : blocks) { Token = token };

    public static Reply Done(params JsonObject[] blocks) =>
        new("end_turn", blocks.Length == 0 ? [Text("end")] : blocks);

    public static FakeTransport Transport(params Reply[] replies) =>
        replies.Aggregate(new FakeTransport(), (transport, reply) => transport.Enqueue(reply));

    public static FakeTransport Enqueue(this FakeTransport transport, Reply reply) =>
        transport.Enqueue(() =>
        {
            var number = transport.RequestCount;
            var response = JsonNodes.GetBool(transport.JsonBodies.Last()["stream"])
                ? transport.Response(200, reply.Sse(number), "text/event-stream")
                : transport.Response(200, reply.Message(number).ToJsonString(), "application/json");
            response.Headers.Add("request-id", $"r{number}");
            return Task.FromResult(response);
        });

    public static FakeTransport EnqueueError(
        this FakeTransport transport,
        int status,
        int retryAfterMs = 1
    ) =>
        transport.Enqueue(() =>
        {
            var response = transport.Response(
                status,
                FallbackTestSupport.ErrorBody(status),
                "application/json"
            );
            response.Headers.Add("retry-after-ms", $"{retryAfterMs}");
            response.Headers.Add("request-id", $"r{transport.RequestCount}");
            return Task.FromResult(response);
        });

    public static AnthropicClient Client(
        FakeTransport transport,
        params DelegatingHandler[] handlers
    ) =>
        new()
        {
            HttpClient = new HttpClient(transport),
            ApiKey = "test-key",
            BaseUrl = "http://localhost",
            Handlers = handlers,
        };

    public static MessageCreateParams Params(string fields = "{}")
    {
        var body = Json(
            """{"model":"m","max_tokens":8000,"messages":[{"role":"user","content":"hi"}]}"""
        );
        foreach (var field in Json(fields))
        {
            body[field.Key] = field.Value?.DeepClone();
        }
        return MessageCreateParams.FromRawUnchecked(
            new Dictionary<string, JsonElement>(),
            new Dictionary<string, JsonElement>(),
            body.Deserialize<Dictionary<string, JsonElement>>()!
        );
    }
}
