using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Services.Beta.Organization.SpendLimits;

namespace Anthropic.Models.Beta.Organization.SpendLimits.IncreaseRequests;

/// <summary>
/// A single page from the paginated endpoint that <see cref="IIncreaseRequestService.List(IncreaseRequestListParams, CancellationToken)"/> queries.
/// </summary>
public sealed class IncreaseRequestListPage : IPage<BetaSpendLimitIncreaseRequest>
{
    readonly IncreaseRequestListParams parameters;
    readonly IncreaseRequestListPageResponse response;
    readonly Func<
        IncreaseRequestListParams,
        CancellationToken,
        Task<IncreaseRequestListPage>
    > getPage;

    public IncreaseRequestListPage(
        IIncreaseRequestServiceWithRawResponse service,
        IncreaseRequestListParams parameters,
        IncreaseRequestListPageResponse response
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

    internal IncreaseRequestListPage(
        IncreaseRequestListParams parameters,
        IncreaseRequestListPageResponse response,
        Func<IncreaseRequestListParams, CancellationToken, Task<IncreaseRequestListPage>> getPage
    )
    {
        this.parameters = parameters;
        this.response = response;
        this.getPage = getPage;
    }

    /// <inheritdoc/>
    public IReadOnlyList<BetaSpendLimitIncreaseRequest> Items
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
    async Task<IPage<BetaSpendLimitIncreaseRequest>> IPage<BetaSpendLimitIncreaseRequest>.Next(
        CancellationToken cancellationToken
    ) => await this.Next(cancellationToken).ConfigureAwait(false);

    /// <inheritdoc cref="IPage{T}.Next"/>
    public async Task<IncreaseRequestListPage> Next(CancellationToken cancellationToken = default)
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
        if (obj is not IncreaseRequestListPage other)
        {
            return false;
        }

        return Enumerable.SequenceEqual(this.Items, other.Items);
    }

    public override int GetHashCode() => 0;
}
