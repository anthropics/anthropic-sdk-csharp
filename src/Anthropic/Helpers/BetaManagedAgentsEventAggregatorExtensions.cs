using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;
using Anthropic.Models.Beta.Bedrock.Sessions.Threads;
using Anthropic.Models.Beta.Sessions.Events;
using Anthropic.Models.Beta.Sessions.Threads;

namespace Anthropic.Helpers;

/// <summary>
/// Extension methods for chaining a <see cref="BetaManagedAgentsEventAggregator"/> onto a session
/// or thread event stream, and for feeding it thread events and Amazon Bedrock events.
/// </summary>
public static class BetaManagedAgentsEventAggregatorExtensions
{
    /// <summary>
    /// Feeds each event from <paramref name="source"/> into <paramref name="aggregator"/> as it is
    /// enumerated, mirroring the stream back to the caller. Lets callers chain aggregation onto the
    /// stream instead of calling <see cref="BetaManagedAgentsEventAggregator.Aggregate"/> in the loop
    /// body:
    ///
    /// <code>
    /// var aggregator = new BetaManagedAgentsEventAggregator();
    /// await foreach (var events in stream.CollectAsync(aggregator))
    /// {
    ///     if (events.TryPickDeltaEvent(out var delta))
    ///     {
    ///         Console.Write(aggregator.TryGetAgentMessageText(delta.EventID) ?? "");
    ///     }
    /// }
    /// </code>
    /// </summary>
    /// <param name="source">The session or thread event stream to aggregate.</param>
    /// <param name="aggregator">The aggregator to feed with each event.</param>
    /// <returns>An <see cref="IAsyncEnumerable{T}"/> that mirrors <paramref name="source"/>.</returns>
    public static async IAsyncEnumerable<BetaManagedAgentsStreamSessionEvents> CollectAsync(
        this IAsyncEnumerable<BetaManagedAgentsStreamSessionEvents> source,
        BetaManagedAgentsEventAggregator aggregator,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        await foreach (var events in source.WithCancellation(cancellationToken))
        {
            aggregator.Aggregate(events);
            yield return events;
        }
    }

    /// <inheritdoc cref="CollectAsync(IAsyncEnumerable{BetaManagedAgentsStreamSessionEvents}, BetaManagedAgentsEventAggregator, CancellationToken)"/>
    public static async IAsyncEnumerable<BetaManagedAgentsStreamBedrockSessionEvents> CollectAsync(
        this IAsyncEnumerable<BetaManagedAgentsStreamBedrockSessionEvents> source,
        BetaManagedAgentsEventAggregator aggregator
    )
    {
        await foreach (var events in source)
        {
            aggregator.Aggregate(events);
            yield return events;
        }
    }

    /// <inheritdoc cref="CollectAsync(IAsyncEnumerable{BetaManagedAgentsStreamSessionEvents}, BetaManagedAgentsEventAggregator, CancellationToken)"/>
    public static async IAsyncEnumerable<BetaManagedAgentsStreamSessionThreadEvents> CollectAsync(
        this IAsyncEnumerable<BetaManagedAgentsStreamSessionThreadEvents> source,
        BetaManagedAgentsEventAggregator aggregator
    )
    {
        await foreach (var events in source)
        {
            aggregator.Aggregate(events);
            yield return events;
        }
    }

    /// <inheritdoc cref="CollectAsync(IAsyncEnumerable{BetaManagedAgentsStreamSessionEvents}, BetaManagedAgentsEventAggregator, CancellationToken)"/>
    public static async IAsyncEnumerable<BetaManagedAgentsStreamBedrockSessionThreadEvents> CollectAsync(
        this IAsyncEnumerable<BetaManagedAgentsStreamBedrockSessionThreadEvents> source,
        BetaManagedAgentsEventAggregator aggregator
    )
    {
        await foreach (var events in source)
        {
            aggregator.Aggregate(events);
            yield return events;
        }
    }

    /// <summary>
    /// Folds a single event of a thread stream, or of an Amazon Bedrock session stream, into the
    /// aggregated snapshots, the way <see cref="BetaManagedAgentsEventAggregator.Aggregate"/> folds
    /// one of a Claude API session stream.
    /// </summary>
    /// <param name="aggregator">The aggregator to feed with the event.</param>
    /// <param name="events">The stream event to fold.</param>
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when an <c>event_delta</c>'s content index skips past the end of the
    /// accumulated content, or when its content fragment is malformed.
    /// </exception>
    // An extension, not an overload: the unions convert implicitly from the event classes they
    // share, so a second instance method would make Aggregate(deltaEvent) ambiguous.
    public static void Aggregate(
        this BetaManagedAgentsEventAggregator aggregator,
        BetaManagedAgentsStreamBedrockSessionEvents events
    )
    {
        if (events.TryPickStartEvent(out var startEvent))
        {
            aggregator.OpenPreview(startEvent);
        }
        else if (events.TryPickDeltaEvent(out var deltaEvent))
        {
            aggregator.AppendDelta(deltaEvent);
        }
        else if (events.TryPickAgentMessageEvent(out var agentMessageEvent))
        {
            aggregator.ReplacePreview(agentMessageEvent);
        }
        else if (events.TryPickSpanModelRequestEndEvent(out _))
        {
            aggregator.DropOpenPreviews();
        }
    }

    /// <inheritdoc cref="Aggregate(BetaManagedAgentsEventAggregator, BetaManagedAgentsStreamBedrockSessionEvents)"/>
    public static void Aggregate(
        this BetaManagedAgentsEventAggregator aggregator,
        BetaManagedAgentsStreamSessionThreadEvents events
    )
    {
        if (events.TryPickStartEvent(out var startEvent))
        {
            aggregator.OpenPreview(startEvent);
        }
        else if (events.TryPickDeltaEvent(out var deltaEvent))
        {
            aggregator.AppendDelta(deltaEvent);
        }
        else if (events.TryPickAgentMessageEvent(out var agentMessageEvent))
        {
            aggregator.ReplacePreview(agentMessageEvent);
        }
        else if (events.TryPickSpanModelRequestEndEvent(out _))
        {
            aggregator.DropOpenPreviews();
        }
    }

    /// <inheritdoc cref="Aggregate(BetaManagedAgentsEventAggregator, BetaManagedAgentsStreamBedrockSessionEvents)"/>
    public static void Aggregate(
        this BetaManagedAgentsEventAggregator aggregator,
        BetaManagedAgentsStreamBedrockSessionThreadEvents events
    )
    {
        if (events.TryPickStartEvent(out var startEvent))
        {
            aggregator.OpenPreview(startEvent);
        }
        else if (events.TryPickDeltaEvent(out var deltaEvent))
        {
            aggregator.AppendDelta(deltaEvent);
        }
        else if (events.TryPickAgentMessageEvent(out var agentMessageEvent))
        {
            aggregator.ReplacePreview(agentMessageEvent);
        }
        else if (events.TryPickSpanModelRequestEndEvent(out _))
        {
            aggregator.DropOpenPreviews();
        }
    }
}
