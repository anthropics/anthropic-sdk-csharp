using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Services.Beta;

namespace Anthropic.Models.Beta.Agents;

/// <summary>
/// A single page from the paginated endpoint that <see cref="IAgentService.List(AgentListParams, CancellationToken)"/> queries.
/// </summary>
public sealed class AgentListPage : IPage<BetaManagedAgentsAgent>
{
    readonly AgentListParams parameters;
    readonly AgentListPageResponse response;
    readonly Func<AgentListParams, CancellationToken, Task<AgentListPage>> getPage;

    public AgentListPage(
        IAgentServiceWithRawResponse service,
        AgentListParams parameters,
        AgentListPageResponse response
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

    internal AgentListPage(
        AgentListParams parameters,
        AgentListPageResponse response,
        Func<AgentListParams, CancellationToken, Task<AgentListPage>> getPage
    )
    {
        this.parameters = parameters;
        this.response = response;
        this.getPage = getPage;
    }

    /// <inheritdoc/>
    public IReadOnlyList<BetaManagedAgentsAgent> Items
    {
        get { return response.Data; }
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
    async Task<IPage<BetaManagedAgentsAgent>> IPage<BetaManagedAgentsAgent>.Next(
        CancellationToken cancellationToken
    ) => await this.Next(cancellationToken).ConfigureAwait(false);

    /// <inheritdoc cref="IPage{T}.Next"/>
    public async Task<AgentListPage> Next(CancellationToken cancellationToken = default)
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
        if (obj is not AgentListPage other)
        {
            return false;
        }

        return Enumerable.SequenceEqual(this.Items, other.Items);
    }

    public override int GetHashCode() => 0;
}
