using Anthropic;
using Anthropic.Helpers;
using Anthropic.Models.Beta.Messages;
using Anthropic.Services.Beta.Messages;
using Messages = Anthropic.Models.Messages;

// Configured using the ANTHROPIC_API_KEY, ANTHROPIC_AUTH_TOKEN and ANTHROPIC_BASE_URL environment variables
AnthropicClient client = new();

MessageCreateParams parameters = new()
{
    MaxTokens = 2048,
    Messages =
    [
        new BetaUserMessageParam { Content = "Tell me a story about building the best SDK!" },
    ],
    Model = Messages::Model.ClaudeSonnet5_5,
};

// Each CreateStreaming call sends one request. The returned IAsyncEnumerable is lazy: the request
// is sent when it is enumerated, and enumerating it a second time would send a second request.
var responseUpdates = client.Beta.Messages.CreateStreaming(parameters);

// some streaming endpoints have built-in aggregators that create logically aggregated objects.
// these represent the full stream as a single object.
var message = await responseUpdates.Aggregate().ConfigureAwait(false);
Console.WriteLine(message);

// you can also add an aggregator as part of your LINQ chain to get real-time streaming and aggregation.
// This is a separate request, streamed through the aggregator as the events arrive.
var aggregator = new BetaMessageContentAggregator();
var secondResponseUpdates = client.Beta.Messages.CreateStreaming(parameters);
await foreach (BetaRawMessageStreamEvent rawEvent in secondResponseUpdates.CollectAsync(aggregator))
{
    // do something with the stream events
    if (rawEvent.TryPickContentBlockDelta(out var delta))
    {
        if (delta.Delta.TryPickThinking(out var thinkingDelta))
        {
            Console.Write(thinkingDelta.Thinking);
        }
        else if (delta.Delta.TryPickText(out var textDelta))
        {
            Console.Write(textDelta.Text);
        }
    }
}

// and then get the full aggregated message
var message2 = aggregator.Message();
Console.WriteLine(message2);
