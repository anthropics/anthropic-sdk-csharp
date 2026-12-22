using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Helpers;
using BedrockEvents = Anthropic.Models.Beta.Bedrock.Sessions.Events;
using BedrockThreads = Anthropic.Models.Beta.Bedrock.Sessions.Threads;
using Events = Anthropic.Models.Beta.Sessions.Events;
using Threads = Anthropic.Models.Beta.Sessions.Threads;

namespace Anthropic.Tests.Helpers;

public class BetaManagedAgentsEventAggregatorExtensionsTest
{
    static Events::BetaManagedAgentsStreamSessionEvents SseEvent(string json)
    {
        var deserialized = JsonSerializer.Deserialize<Events::BetaManagedAgentsStreamSessionEvents>(
            json,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);
        return deserialized;
    }

    static Events::BetaManagedAgentsStreamSessionEvents EventStart(string eventID)
    {
        return SseEvent(
            $$$"""{"type":"event_start","event":{"type":"agent.message","id":"{{{eventID}}}"}}"""
        );
    }

    static Events::BetaManagedAgentsStreamSessionEvents EventDelta(
        string eventID,
        string text,
        long index
    )
    {
        return SseEvent(
            $$$$"""{"type":"event_delta","event_id":"{{{{eventID}}}}","delta":{"type":"content_delta","index":{{{{index}}}},"content":{"type":"text","text":"{{{{text}}}}"}}}"""
        );
    }

    static async IAsyncEnumerable<Events::BetaManagedAgentsStreamSessionEvents> GetTestValues(
        params Events::BetaManagedAgentsStreamSessionEvents[] events
    )
    {
        foreach (var streamEvents in events)
        {
            yield return streamEvents;
        }
        await Task.CompletedTask;
    }

    [Fact]
    public async Task CollectAsyncFeedsAggregatorAndMirrorsStream()
    {
        var aggregator = new BetaManagedAgentsEventAggregator();
        var source = GetTestValues(EventStart("evt_1"), EventDelta("evt_1", "Hello", 0));

        var seen = new List<Events::BetaManagedAgentsStreamSessionEvents>();
        await foreach (var events in source.CollectAsync(aggregator, TestContext.Current.CancellationToken))
        {
            seen.Add(events);
        }

        Assert.Equal(2, seen.Count);
        Assert.Equal("Hello", aggregator.GetAgentMessageText("evt_1"));
    }

    static async IAsyncEnumerable<T> GetTestValues<T>(params string[] jsons)
    {
        foreach (var json in jsons)
        {
            var deserialized = JsonSerializer.Deserialize<T>(json, ModelBase.SerializerOptions);
            Assert.NotNull(deserialized);
            yield return deserialized;
        }
        await Task.CompletedTask;
    }

    static async Task<int> Count<T>(IAsyncEnumerable<T> source)
    {
        var count = 0;
        await foreach (var _ in source)
        {
            count++;
        }
        return count;
    }

    [Theory]
    [InlineData(typeof(Threads::BetaManagedAgentsStreamSessionThreadEvents))]
    [InlineData(typeof(BedrockEvents::BetaManagedAgentsStreamBedrockSessionEvents))]
    [InlineData(typeof(BedrockThreads::BetaManagedAgentsStreamBedrockSessionThreadEvents))]
    public async Task CollectAsyncFeedsAggregatorAndMirrorsEveryOtherStream(Type union)
    {
        var aggregator = new BetaManagedAgentsEventAggregator();
        string[] stream =
        [
            """{"type":"event_start","event":{"type":"agent.message","id":"evt_1"}}""",
            """{"type":"event_delta","event_id":"evt_1","delta":{"type":"content_delta","index":0,"content":{"type":"text","text":"Hello"}}}""",
        ];

        int seen;
        if (union == typeof(Threads::BetaManagedAgentsStreamSessionThreadEvents))
        {
            seen = await Count(
                GetTestValues<Threads::BetaManagedAgentsStreamSessionThreadEvents>(stream)
                    .CollectAsync(aggregator)
            );
        }
        else if (union == typeof(BedrockEvents::BetaManagedAgentsStreamBedrockSessionEvents))
        {
            seen = await Count(
                GetTestValues<BedrockEvents::BetaManagedAgentsStreamBedrockSessionEvents>(stream)
                    .CollectAsync(aggregator)
            );
        }
        else
        {
            seen = await Count(
                GetTestValues<BedrockThreads::BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                        stream
                    )
                    .CollectAsync(aggregator)
            );
        }

        Assert.Equal(2, seen);
        Assert.Equal("Hello", aggregator.GetAgentMessageText("evt_1"));
    }

    [Fact]
    public async Task CollectAsyncForwardsTheTokenFromWithCancellationToTheSource()
    {
        using var cts = new CancellationTokenSource();
        CancellationToken? received = null;
        async IAsyncEnumerable<Events::BetaManagedAgentsStreamSessionEvents> Source(
            [EnumeratorCancellation] CancellationToken token = default
        )
        {
            received = token;
            yield return EventStart("evt_1");
            await Task.CompletedTask;
        }

#pragma warning disable xUnit1051
        await foreach (
            var _ in Source()
                .CollectAsync(new BetaManagedAgentsEventAggregator())
                .WithCancellation(cts.Token)
        ) { }
#pragma warning restore xUnit1051

        Assert.Equal(cts.Token, received);
    }
}
