using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Services.Beta.Sessions.Threads;
using Events = Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Models.Beta.Sessions.Threads.Events;

/// <summary>
/// A single page from the paginated endpoint that <see cref="IEventService.List(EventListParams, CancellationToken)"/> queries.
/// </summary>
public sealed class EventListPage : IPage<Events::BetaManagedAgentsSessionEvent>
{
    readonly EventListParams parameters;
    readonly EventListPageResponse response;
    readonly Func<EventListParams, CancellationToken, Task<EventListPage>> getPage;

    public EventListPage(
        IEventServiceWithRawResponse service,
        EventListParams parameters,
        EventListPageResponse response
    )
        : this(
            parameters,
            response,
            async (next, token) =>
            {
                using var nextResponse = await service.List(next, token).ConfigureAwait(false);
                return await nextResponse.Deserialize(token).ConfigureAwait(false);
            }
        ) { }

    internal EventListPage(
        EventListParams parameters,
        EventListPageResponse response,
        Func<EventListParams, CancellationToken, Task<EventListPage>> getPage
    )
    {
        this.parameters = parameters;
        this.response = response;
        this.getPage = getPage;
    }

    /// <inheritdoc/>
    public IReadOnlyList<Events::BetaManagedAgentsSessionEvent> Items
    {
        get { return response.Data ?? []; }
    }

    /// <inheritdoc/>
    public bool HasNext()
    {
        try
        {
            return response.NextPage != null;
        }
        catch (AnthropicInvalidDataException)
        {
            // If accessing the response data to determine if there's a next page failed, then just
            // assume there's no next page.
            return false;
        }
    }

    /// <inheritdoc/>
    async Task<
        IPage<Events::BetaManagedAgentsSessionEvent>
    > IPage<Events::BetaManagedAgentsSessionEvent>.Next(CancellationToken cancellationToken) =>
        await this.Next(cancellationToken).ConfigureAwait(false);

    /// <inheritdoc cref="IPage{T}.Next"/>
    public async Task<EventListPage> Next(CancellationToken cancellationToken = default)
    {
        var nextCursor =
            response.NextPage ?? throw new InvalidOperationException("Cannot request next page");
        return await getPage(parameters with { Page = nextCursor }, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public void Validate()
    {
        response.Validate();
    }

    public override string ToString() =>
        FriendlyJsonPrinter.Redact(
            JsonSerializer.Serialize(
                FriendlyJsonPrinter.PrintValue(JsonSerializer.SerializeToElement(this.Items)),
                ModelBase.ToStringSerializerOptions
            ),
            "mcp_servers.url"
        );

    public override bool Equals(object? obj)
    {
        if (obj is not EventListPage other)
        {
            return false;
        }

        return Enumerable.SequenceEqual(this.Items, other.Items);
    }

    public override int GetHashCode() => 0;
}
