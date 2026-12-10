using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Services.Beta.Organization.Analytics;

namespace Anthropic.Models.Beta.Organization.Analytics.UserUsageReport;

/// <summary>
/// A single page from the paginated endpoint that <see cref="IUserUsageReportService.List(UserUsageReportListParams, CancellationToken)"/> queries.
/// </summary>
public sealed class UserUsageReportListPage : IPage<BetaAnalyticsUsageUsersItem>
{
    readonly UserUsageReportListParams parameters;
    readonly UserUsageReportListPageResponse response;
    readonly Func<
        UserUsageReportListParams,
        CancellationToken,
        Task<UserUsageReportListPage>
    > getPage;

    public UserUsageReportListPage(
        IUserUsageReportServiceWithRawResponse service,
        UserUsageReportListParams parameters,
        UserUsageReportListPageResponse response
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

    internal UserUsageReportListPage(
        UserUsageReportListParams parameters,
        UserUsageReportListPageResponse response,
        Func<UserUsageReportListParams, CancellationToken, Task<UserUsageReportListPage>> getPage
    )
    {
        this.parameters = parameters;
        this.response = response;
        this.getPage = getPage;
    }

    /// <inheritdoc/>
    public IReadOnlyList<BetaAnalyticsUsageUsersItem> Items
    {
        get { return response.Data; }
    }

    /// <inheritdoc/>
    public bool HasNext()
    {
        try
        {
            if (response.HasMore == false)
            {
                return false;
            }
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
    async Task<IPage<BetaAnalyticsUsageUsersItem>> IPage<BetaAnalyticsUsageUsersItem>.Next(
        CancellationToken cancellationToken
    ) => await this.Next(cancellationToken).ConfigureAwait(false);

    /// <inheritdoc cref="IPage{T}.Next"/>
    public async Task<UserUsageReportListPage> Next(CancellationToken cancellationToken = default)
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
        if (obj is not UserUsageReportListPage other)
        {
            return false;
        }

        return Enumerable.SequenceEqual(this.Items, other.Items);
    }

    public override int GetHashCode() => 0;
}
