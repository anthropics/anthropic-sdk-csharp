using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Services.Beta.Sessions;

namespace Anthropic.Models.Beta.Sessions.Threads;

/// <summary>
/// A single page from the paginated endpoint that <see cref="IThreadService.List(ThreadListParams, CancellationToken)"/> queries.
/// </summary>
public sealed class ThreadListPage : IPage<BetaManagedAgentsSessionThread>
{
    readonly ThreadListParams parameters;
    readonly ThreadListPageResponse response;
    readonly Func<ThreadListParams, CancellationToken, Task<ThreadListPage>> getPage;

    public ThreadListPage(
        IThreadServiceWithRawResponse service,
        ThreadListParams parameters,
        ThreadListPageResponse response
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

    internal ThreadListPage(
        ThreadListParams parameters,
        ThreadListPageResponse response,
        Func<ThreadListParams, CancellationToken, Task<ThreadListPage>> getPage
    )
    {
        this.parameters = parameters;
        this.response = response;
        this.getPage = getPage;
    }

    /// <inheritdoc/>
    public IReadOnlyList<BetaManagedAgentsSessionThread> Items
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
    async Task<IPage<BetaManagedAgentsSessionThread>> IPage<BetaManagedAgentsSessionThread>.Next(
        CancellationToken cancellationToken
    ) => await this.Next(cancellationToken).ConfigureAwait(false);

    /// <inheritdoc cref="IPage{T}.Next"/>
    public async Task<ThreadListPage> Next(CancellationToken cancellationToken = default)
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
        if (obj is not ThreadListPage other)
        {
            return false;
        }

        return Enumerable.SequenceEqual(this.Items, other.Items);
    }

    public override int GetHashCode() => 0;
}
