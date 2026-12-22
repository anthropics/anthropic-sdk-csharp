using Anthropic;
using Anthropic.Helpers;
using Anthropic.Models.Beta.Messages;
using Messages = Anthropic.Models.Messages;

// Configured using the ANTHROPIC_API_KEY, ANTHROPIC_AUTH_TOKEN and ANTHROPIC_BASE_URL environment variables
AnthropicClient client = new() { Handlers = [new BetaAutoResumeHandler(maxResumes: 3)] };

BetaMessageContentAggregator aggregator = new();
var responseUpdates = client.Beta.Messages.CreateStreaming(
    new()
    {
        Model = Messages::Model.ClaudeSonnet5_5,
        MaxTokens = 64000,
        Messages = [new BetaUserMessageParam { Content = "Write a novel of about 60000 words." }],
    }
);
await foreach (BetaRawMessageStreamEvent rawEvent in responseUpdates.CollectAsync(aggregator))
{
    if (
        rawEvent.TryPickContentBlockDelta(out var deltaEvent)
        && deltaEvent.Delta.TryPickText(out var textDelta)
    )
    {
        Console.Write(textDelta.Text);
    }
}

BetaMessage message = aggregator.Message();
Console.WriteLine(
    $"\n\nStopped with {message.StopReason?.Raw()} after {message.Usage.Iterations?.Count} requests."
);
