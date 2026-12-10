using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Services.Beta.Bedrock.Sessions.Threads;
using Events = Anthropic.Models.Beta.Bedrock.Sessions.Events;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Threads.Events;

/// <summary>
/// A single page from the paginated endpoint that <see cref="IBedrockEventService.List(BedrockEventListParams, CancellationToken)"/> queries.
/// </summary>
public sealed class BedrockEventListPage : IPage<Events::BetaManagedAgentsBedrockSessionEvent>
{
    readonly BedrockEventListParams parameters;
    readonly BedrockEventListPageResponse response;
    readonly Func<BedrockEventListParams, CancellationToken, Task<BedrockEventListPage>> getPage;

    public BedrockEventListPage(
        IBedrockEventServiceWithRawResponse service,
        BedrockEventListParams parameters,
        BedrockEventListPageResponse response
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

    internal BedrockEventListPage(
        BedrockEventListParams parameters,
        BedrockEventListPageResponse response,
        Func<BedrockEventListParams, CancellationToken, Task<BedrockEventListPage>> getPage
    )
    {
        this.parameters = parameters;
        this.response = response;
        this.getPage = getPage;
    }

    /// <inheritdoc/>
    public IReadOnlyList<Events::BetaManagedAgentsBedrockSessionEvent> Items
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
    async Task<
        IPage<Events::BetaManagedAgentsBedrockSessionEvent>
    > IPage<Events::BetaManagedAgentsBedrockSessionEvent>.Next(
        CancellationToken cancellationToken
    ) => await this.Next(cancellationToken).ConfigureAwait(false);

    /// <inheritdoc cref="IPage{T}.Next"/>
    public async Task<BedrockEventListPage> Next(CancellationToken cancellationToken = default)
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
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(JsonSerializer.SerializeToElement(this.Items)),
            ModelBase.ToStringSerializerOptions
        );

    public override bool Equals(object? obj)
    {
        if (obj is not BedrockEventListPage other)
        {
            return false;
        }

        return Enumerable.SequenceEqual(this.Items, other.Items);
    }

    public override int GetHashCode() => 0;
}
