using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Services.Beta;

namespace Anthropic.Models.Beta.Sessions;

/// <summary>
/// A single page from the paginated endpoint that <see cref="ISessionService.List(SessionListParams, CancellationToken)"/> queries.
/// </summary>
public sealed class SessionListPage : IPage<BetaManagedAgentsSession>
{
    readonly SessionListParams parameters;
    readonly SessionListPageResponse response;
    readonly Func<SessionListParams, CancellationToken, Task<SessionListPage>> getPage;

    public SessionListPage(
        ISessionServiceWithRawResponse service,
        SessionListParams parameters,
        SessionListPageResponse response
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

    internal SessionListPage(
        SessionListParams parameters,
        SessionListPageResponse response,
        Func<SessionListParams, CancellationToken, Task<SessionListPage>> getPage
    )
    {
        this.parameters = parameters;
        this.response = response;
        this.getPage = getPage;
    }

    /// <inheritdoc/>
    public IReadOnlyList<BetaManagedAgentsSession> Items
    {
        get { return response.Data ?? []; }
    }

    /// <summary>
    /// The response that this page was parsed from.
    /// </summary>
    public SessionListPageResponse Response
    {
        get { return response; }
    }

    /// <inheritdoc cref="SessionListPageResponse.NextPage"/>
    public string? NextPage
    {
        get { return response.NextPage; }
    }

    /// <inheritdoc cref="SessionListPageResponse.PrevPage"/>
    public string? PrevPage
    {
        get { return response.PrevPage; }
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
    async Task<IPage<BetaManagedAgentsSession>> IPage<BetaManagedAgentsSession>.Next(
        CancellationToken cancellationToken
    ) => await this.Next(cancellationToken).ConfigureAwait(false);

    /// <inheritdoc cref="IPage{T}.Next"/>
    public async Task<SessionListPage> Next(CancellationToken cancellationToken = default)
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
        if (obj is not SessionListPage other)
        {
            return false;
        }

        return Enumerable.SequenceEqual(this.Items, other.Items);
    }

    public override int GetHashCode() => 0;
}
