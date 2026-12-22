using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Messages;
using Microsoft.Extensions.AI;
using BetaParams = Anthropic.Models.Beta.Messages.MessageCreateParams;

namespace Anthropic.Tests.Core;

public class CodeInterpreterInputsTest
{
    [Theory]
    [InlineData("user reply:a user", "user [a] reply:a user [a,b]")]
    [InlineData("user reply:c user", "user [c] reply:c user [a,b]")]
    [InlineData("user reply user", "user reply user [a,b]")]
    [InlineData("user user system", "user user [a,b] system")]
    [InlineData("system", "system [a,b]")]
    [InlineData("user reply:a result reply result", "user [a] reply:a result reply result")]
    [InlineData("user reply: result", "user reply: result")]
    [InlineData("user reply result", "user [a,b] reply result")]
    [InlineData("user reply:a result user", "user [a] reply:a result user [a,b]")]
    public void AddTo_PlacesUploads(string history, string expected)
    {
        using IChatClient client = new AnthropicClient { ApiKey = "key" }.AsIChatClient("model");

        var (messages, _) = new CodeInterpreterInputs().AddTo(
            history.Split(' ').Select(CreateMessage),
            CreateOptions("a", "b"),
            client
        );

        Assert.Equal(
            expected,
            string.Join(" ", messages.Select(m => m.MessageId ?? $"[{FileIds(m)}]"))
        );

        static string FileIds(ChatMessage message) =>
            string.Join(
                ",",
                message.Contents.Cast<CodeInterpreterInputs.Upload>().Select(u => u.File.FileId)
            );
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, false, true)]
    [InlineData(false, true, false)]
    [InlineData(false, true, true)]
    [InlineData(true, false, false)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(true, true, true)]
    public async Task SavedChat_KeepsEarlierTurnsWhenInputsChange(
        bool beta,
        bool streaming,
        bool reuseContainer
    )
    {
        RecordingHandler handler = new(streaming);
        AnthropicClient anthropic = new() { ApiKey = "key", HttpClient = new(handler) };
        using IChatClient client = beta
            ? anthropic.Beta.AsIChatClient("model")
            : anthropic.AsIChatClient("model");
        CancellationToken token = TestContext.Current.CancellationToken;
        List<ChatMessage> history = [];
        int factoryCalls = 0;

        foreach (
            ChatOptions options in new[]
            {
                CreateOptions("a"),
                CreateOptions("a", "b"),
                CreateOptions("b"),
            }
        )
        {
            if (reuseContainer && history.Count > 0)
            {
                options.RawRepresentationFactory = _ =>
                {
                    factoryCalls++;
                    return beta
                        ? new BetaParams
                        {
                            MaxTokens = 1,
                            Model = "model",
                            Messages = [],
                            Container = "container_1",
                        }
                        : new MessageCreateParams
                        {
                            MaxTokens = 1,
                            Model = "model",
                            Messages = [],
                            Container = "container_1",
                        };
                };
            }

            history.Add(new(ChatRole.User, "ask"));
            history.AddMessages(
                await (
                    streaming
                        ? client
                            .GetStreamingResponseAsync(history, options, token)
                            .ToChatResponseAsync(token)
                        : client.GetResponseAsync(history, options, token)
                )
            );
            history = JsonSerializer.Deserialize<List<ChatMessage>>(
                JsonSerializer.Serialize(history, AIJsonUtilities.DefaultOptions),
                AIJsonUtilities.DefaultOptions
            )!;
        }

        string[] expected = reuseContainer
            ? ["ask a", "ask a ok ask b", "ask a ok ask b ok ask"]
            : ["ask a", "ask a ok ask a b", "ask a ok ask a b ok ask b"];
        Assert.Equal(expected, handler.Requests);
        Assert.Equal(reuseContainer ? 2 : 0, factoryCalls);
    }

    [Fact]
    public void AddTo_WithoutTheTool_ReplaysOnlyEarlierTurns()
    {
        var (messages, _) = new CodeInterpreterInputs().AddTo(
            "user reply:a user reply:b result".Split(' ').Select(CreateMessage),
            null,
            null!
        );

        Assert.Equal("a", Assert.Single(GetUploads(messages)).FileId);
    }

    [Fact]
    public void AddTo_KeepsCacheControlOnTheNewestUpload()
    {
        ChatOptions options = new()
        {
            Tools =
            [
                new HostedCodeInterpreterTool
                {
                    Inputs = [new HostedFileContent("a").WithCacheControl(Ttl.Ttl1h)],
                },
            ],
        };

        var (messages, _) = new CodeInterpreterInputs().AddTo(
            "user reply:a user reply:a result".Split(' ').Select(CreateMessage),
            options,
            null!
        );

        Assert.Equal(
            [false, true],
            GetUploads(messages).Select(f => f.GetCacheControl() is not null)
        );
    }

    [Fact]
    public void AddTo_EmptyInputs_AreRecordedAndAddNoFactory()
    {
        CodeInterpreterInputs inputs = new();
        TextContent reply = new("text");

        var (_, options) = inputs.AddTo([CreateMessage("user")], CreateOptions(), null!);
        inputs.KeepOn([reply]);

        Assert.Null(options!.RawRepresentationFactory);
        Assert.Equal("", reply.AdditionalProperties![CodeInterpreterInputs.Key]);
    }

    [Fact]
    public void KeepOn_RepeatsTheRecordInAFunctionLoop()
    {
        CodeInterpreterInputs inputs = new();
        TextContent reply = new("text");

        inputs.AddTo(
            "user reply:a result".Split(' ').Select(CreateMessage),
            CreateOptions("a", "b"),
            null!
        );
        inputs.KeepOn([reply]);

        Assert.Equal("a", reply.AdditionalProperties?[CodeInterpreterInputs.Key]);
    }

    [Theory]
    [InlineData("\"container_1\"", 1)]
    [InlineData("""{"id":"container_1"}""", 1)]
    [InlineData("""{"id":null,"skills":[]}""", 2)]
    [InlineData("null", 2)]
    public void AddTo_ReadsARawContainer(string json, int expectedUploads)
    {
        JsonElement container = JsonSerializer.Deserialize<JsonElement>(json);
        object[] templates =
        [
            new MessageCreateParams
            {
                MaxTokens = 1,
                Model = "model",
                Messages = [],
                Container = new(container),
            },
            new BetaParams
            {
                MaxTokens = 1,
                Model = "model",
                Messages = [],
                Container = new(container),
            },
        ];

        foreach (object template in templates)
        {
            ChatOptions options = CreateOptions("a");
            options.RawRepresentationFactory = _ => template;

            var (messages, _) = new CodeInterpreterInputs().AddTo(
                "user reply:a user".Split(' ').Select(CreateMessage),
                options,
                null!
            );

            Assert.Equal(expectedUploads, GetUploads(messages).Count());
        }
    }

    private static IEnumerable<HostedFileContent> GetUploads(IEnumerable<ChatMessage> messages) =>
        messages
            .SelectMany(m => m.Contents)
            .OfType<CodeInterpreterInputs.Upload>()
            .Select(u => u.File);

    private static ChatOptions CreateOptions(params string[] fileIds) =>
        new()
        {
            Tools =
            [
                new HostedCodeInterpreterTool
                {
                    Inputs = [.. fileIds.Select(id => new HostedFileContent(id))],
                },
            ],
        };

    private static ChatMessage CreateMessage(string name)
    {
        string[] parts = name.Split(':');
        ChatMessage message = parts[0] switch
        {
            "reply" => new(ChatRole.Assistant, "text"),
            "result" => new(ChatRole.Tool, [new FunctionResultContent("call", "text")]),
            _ => new(new ChatRole(name), "text"),
        };
        message.MessageId = name;
        if (parts.Length > 1)
        {
            message.Contents[0].AdditionalProperties = new()
            {
                [CodeInterpreterInputs.Key] = parts[1],
            };
        }

        return message;
    }

    private sealed class RecordingHandler(bool streaming) : HttpMessageHandler
    {
        private const string Reply =
            """{"id":"m","type":"message","role":"assistant","model":"model","content":[{"type":"text","text":"ok"}],"stop_reason":"end_turn","usage":{"input_tokens":1,"output_tokens":1}}""";

        private const string Events = """
            event: content_block_start
            data: {"type":"content_block_start","index":0,"content_block":{"type":"text","text":""}}

            event: content_block_delta
            data: {"type":"content_block_delta","index":0,"delta":{"type":"text_delta","text":"ok"}}

            event: content_block_stop
            data: {"type":"content_block_stop","index":0}


            """;

        public List<string> Requests { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            string body = await request.Content!.ReadAsStringAsync(
#if NET
                cancellationToken
#endif
            );
            var blocks = JsonNode.Parse(body)!["messages"]!
                .AsArray()
                .SelectMany(m => m!["content"]!.AsArray());
            Requests.Add(string.Join(" ", blocks.Select(b => b!["text"] ?? b["file_id"])));
            return new() { Content = new StringContent(streaming ? Events : Reply) };
        }
    }
}
