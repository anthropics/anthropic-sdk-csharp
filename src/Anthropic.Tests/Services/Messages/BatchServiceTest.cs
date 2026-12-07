using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Anthropic.Models.Messages;
using Batches = Anthropic.Models.Messages.Batches;

namespace Anthropic.Tests.Services.Messages;

public class BatchServiceTest : TestBase
{
    public async Task Create_Works()
    {
        var messageBatch = await this.client.Messages.Batches.Create(
            new()
            {
                Requests =
                [
                    new()
                    {
                        CustomID = "my-custom-id-1",
                        Params = new()
                        {
                            MaxTokens = 1024,
                            Messages = [new UserMessageParam("Hello, world")],
                            Model = Model.ClaudeOpus5_5,
                            CacheControl = new() { Ttl = Ttl.Ttl5m },
                            Container = new ContainerParams()
                            {
                                ID = "id",
                                Skills =
                                [
                                    new()
                                    {
                                        SkillID = "pdf",
                                        Type = SkillParamsType.Anthropic,
                                        Version = "latest",
                                    },
                                ],
                            },
                            Diagnostics = new() { PreviousMessageID = "previous_message_id" },
                            InferenceGeo = "inference_geo",
                            Metadata = new() { UserID = "13803d75-b4b5-4c3e-b2a2-6f21399b021b" },
                            OutputConfig = new()
                            {
                                Effort = Effort.Low,
                                Format = new()
                                {
                                    Schema = new Dictionary<string, JsonElement>()
                                    {
                                        { "foo", JsonSerializer.SerializeToElement("bar") },
                                    },
                                },
                            },
                            ServiceTier = Batches::ServiceTier.Auto,
                            Speed = Batches::Speed.Standard,
                            StopSequences = ["string"],
                            Stream = false,
                            System = new(
                                [
                                    new TextBlockParam()
                                    {
                                        Text = "Today's date is 2024-06-01.",
                                        CacheControl = new() { Ttl = Ttl.Ttl5m },
                                        Citations =
                                        [
                                            new CitationCharLocationParam()
                                            {
                                                CitedText = "The grass is green. The sky is blue.",
                                                DocumentIndex = 0,
                                                DocumentTitle = "x",
                                                EndCharIndex = 0,
                                                StartCharIndex = 0,
                                            },
                                        ],
                                    },
                                ]
                            ),
                            Thinking = new ThinkingConfigAdaptive()
                            {
                                Display = Display.Summarized,
                            },
                            ToolChoice = new ToolChoiceAuto() { DisableParallelToolUse = true },
                            Tools =
                            [
                                new Tool()
                                {
                                    InputSchema = new()
                                    {
                                        Properties = new Dictionary<string, JsonElement>()
                                        {
                                            {
                                                "location",
                                                JsonSerializer.Deserialize<JsonElement>(
                                                    """
                                                    {
                                                      "description": "The city and state, e.g. San Francisco, CA",
                                                      "type": "string"
                                                    }
                                                    """
                                                )
                                            },
                                            {
                                                "unit",
                                                JsonSerializer.Deserialize<JsonElement>(
                                                    """
                                                    {
                                                      "description": "Unit for the output - one of (celsius, fahrenheit)",
                                                      "type": "string"
                                                    }
                                                    """
                                                )
                                            },
                                        },
                                        Required = ["location"],
                                    },
                                    Name = "name",
                                    AllowedCallers = [ToolAllowedCaller.Direct],
                                    CacheControl = new() { Ttl = Ttl.Ttl5m },
                                    DeferLoading = true,
                                    Description = "Get the current weather in a given location",
                                    EagerInputStreaming = true,
                                    InputExamples =
                                    [
                                        new Dictionary<string, JsonElement>()
                                        {
                                            { "foo", JsonSerializer.SerializeToElement("bar") },
                                        },
                                    ],
                                    Strict = true,
                                    Type = Type.Custom,
                                },
                            ],
                        },
                    },
                ],
            },
            TestContext.Current.CancellationToken
        );
        messageBatch.Validate();
    }

    public async Task Retrieve_Works()
    {
        var messageBatch = await this.client.Messages.Batches.Retrieve(
            "message_batch_id",
            new(),
            TestContext.Current.CancellationToken
        );
        messageBatch.Validate();
    }

    public async Task List_Works()
    {
        var page = await this.client.Messages.Batches.List(
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    public async Task Delete_Works()
    {
        var deletedMessageBatch = await this.client.Messages.Batches.Delete(
            "message_batch_id",
            new(),
            TestContext.Current.CancellationToken
        );
        deletedMessageBatch.Validate();
    }

    public async Task Cancel_Works()
    {
        var messageBatch = await this.client.Messages.Batches.Cancel(
            "message_batch_id",
            new(),
            TestContext.Current.CancellationToken
        );
        messageBatch.Validate();
    }

    public async Task ResultsStreaming_Works()
    {
        var stream = this.client.Messages.Batches.ResultsStreaming(
            "message_batch_id",
            new(),
            TestContext.Current.CancellationToken
        );

        await foreach (var messageBatchIndividualResponse in stream)
        {
            messageBatchIndividualResponse.Validate();
        }
    }
}
