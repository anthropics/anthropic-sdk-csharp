using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Services.Beta.Organization;

namespace Anthropic.Models.Beta.Organization.TelemetryDestinations;

/// <summary>
/// A single page from the paginated endpoint that <see cref="ITelemetryDestinationService.List(TelemetryDestinationListParams, CancellationToken)"/> queries.
/// </summary>
public sealed class TelemetryDestinationListPage : IPage<BetaTelemetryDestination>
{
    readonly TelemetryDestinationListParams parameters;
    readonly TelemetryDestinationListPageResponse response;
    readonly Func<
        TelemetryDestinationListParams,
        CancellationToken,
        Task<TelemetryDestinationListPage>
    > getPage;

    public TelemetryDestinationListPage(
        ITelemetryDestinationServiceWithRawResponse service,
        TelemetryDestinationListParams parameters,
        TelemetryDestinationListPageResponse response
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

    internal TelemetryDestinationListPage(
        TelemetryDestinationListParams parameters,
        TelemetryDestinationListPageResponse response,
        Func<
            TelemetryDestinationListParams,
            CancellationToken,
            Task<TelemetryDestinationListPage>
        > getPage
    )
    {
        this.parameters = parameters;
        this.response = response;
        this.getPage = getPage;
    }

    /// <inheritdoc/>
    public IReadOnlyList<BetaTelemetryDestination> Items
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
    async Task<IPage<BetaTelemetryDestination>> IPage<BetaTelemetryDestination>.Next(
        CancellationToken cancellationToken
    ) => await this.Next(cancellationToken).ConfigureAwait(false);

    /// <inheritdoc cref="IPage{T}.Next"/>
    public async Task<TelemetryDestinationListPage> Next(
        CancellationToken cancellationToken = default
    )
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
        if (obj is not TelemetryDestinationListPage other)
        {
            return false;
        }

        return Enumerable.SequenceEqual(this.Items, other.Items);
    }

    public override int GetHashCode() => 0;
}
