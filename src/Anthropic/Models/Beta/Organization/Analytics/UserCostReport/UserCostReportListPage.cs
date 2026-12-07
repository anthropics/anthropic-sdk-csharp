using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Services.Beta.Organization.Analytics;

namespace Anthropic.Models.Beta.Organization.Analytics.UserCostReport;

/// <summary>
/// A single page from the paginated endpoint that <see cref="IUserCostReportService.List(UserCostReportListParams, CancellationToken)"/> queries.
/// </summary>
public sealed class UserCostReportListPage : IPage<BetaAnalyticsCostUsersItem>
{
    readonly UserCostReportListParams parameters;
    readonly UserCostReportListPageResponse response;
    readonly Func<
        UserCostReportListParams,
        CancellationToken,
        Task<UserCostReportListPage>
    > getPage;

    public UserCostReportListPage(
        IUserCostReportServiceWithRawResponse service,
        UserCostReportListParams parameters,
        UserCostReportListPageResponse response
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

    internal UserCostReportListPage(
        UserCostReportListParams parameters,
        UserCostReportListPageResponse response,
        Func<UserCostReportListParams, CancellationToken, Task<UserCostReportListPage>> getPage
    )
    {
        this.parameters = parameters;
        this.response = response;
        this.getPage = getPage;
    }

    /// <inheritdoc/>
    public IReadOnlyList<BetaAnalyticsCostUsersItem> Items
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
    async Task<IPage<BetaAnalyticsCostUsersItem>> IPage<BetaAnalyticsCostUsersItem>.Next(
        CancellationToken cancellationToken
    ) => await this.Next(cancellationToken).ConfigureAwait(false);

    /// <inheritdoc cref="IPage{T}.Next"/>
    public async Task<UserCostReportListPage> Next(CancellationToken cancellationToken = default)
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
        if (obj is not UserCostReportListPage other)
        {
            return false;
        }

        return Enumerable.SequenceEqual(this.Items, other.Items);
    }

    public override int GetHashCode() => 0;
}
