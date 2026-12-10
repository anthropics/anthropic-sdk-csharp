using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.MemoryStores.Memories;
using Anthropic.Services.Beta.Bedrock.MemoryStores;

namespace Anthropic.Models.Beta.Bedrock.MemoryStores.Memories;

/// <summary>
/// A single page from the paginated endpoint that <see cref="IBedrockMemoryService.List(BedrockMemoryListParams, CancellationToken)"/> queries.
/// </summary>
public sealed class BedrockMemoryListPage : IPage<BetaManagedAgentsMemoryListItem>
{
    readonly BedrockMemoryListParams parameters;
    readonly BedrockMemoryListPageResponse response;
    readonly Func<BedrockMemoryListParams, CancellationToken, Task<BedrockMemoryListPage>> getPage;

    public BedrockMemoryListPage(
        IBedrockMemoryServiceWithRawResponse service,
        BedrockMemoryListParams parameters,
        BedrockMemoryListPageResponse response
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

    internal BedrockMemoryListPage(
        BedrockMemoryListParams parameters,
        BedrockMemoryListPageResponse response,
        Func<BedrockMemoryListParams, CancellationToken, Task<BedrockMemoryListPage>> getPage
    )
    {
        this.parameters = parameters;
        this.response = response;
        this.getPage = getPage;
    }

    /// <inheritdoc/>
    public IReadOnlyList<BetaManagedAgentsMemoryListItem> Items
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
    async Task<IPage<BetaManagedAgentsMemoryListItem>> IPage<BetaManagedAgentsMemoryListItem>.Next(
        CancellationToken cancellationToken
    ) => await this.Next(cancellationToken).ConfigureAwait(false);

    /// <inheritdoc cref="IPage{T}.Next"/>
    public async Task<BedrockMemoryListPage> Next(CancellationToken cancellationToken = default)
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
        if (obj is not BedrockMemoryListPage other)
        {
            return false;
        }

        return Enumerable.SequenceEqual(this.Items, other.Items);
    }

    public override int GetHashCode() => 0;
}
