using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Services.Beta.Organization.Workspaces;
using ServiceAccounts = Anthropic.Models.Beta.Organization.ServiceAccounts;

namespace Anthropic.Models.Beta.Organization.Workspaces.ServiceAccounts;

/// <summary>
/// A single page from the paginated endpoint that <see cref="IServiceAccountService.List(ServiceAccountListParams, CancellationToken)"/> queries.
/// </summary>
public sealed class ServiceAccountListPage
    : IPage<ServiceAccounts::BetaServiceAccountWorkspaceMember>
{
    readonly ServiceAccountListParams parameters;
    readonly ServiceAccountListPageResponse response;
    readonly Func<
        ServiceAccountListParams,
        CancellationToken,
        Task<ServiceAccountListPage>
    > getPage;

    public ServiceAccountListPage(
        IServiceAccountServiceWithRawResponse service,
        ServiceAccountListParams parameters,
        ServiceAccountListPageResponse response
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

    internal ServiceAccountListPage(
        ServiceAccountListParams parameters,
        ServiceAccountListPageResponse response,
        Func<ServiceAccountListParams, CancellationToken, Task<ServiceAccountListPage>> getPage
    )
    {
        this.parameters = parameters;
        this.response = response;
        this.getPage = getPage;
    }

    /// <inheritdoc/>
    public IReadOnlyList<ServiceAccounts::BetaServiceAccountWorkspaceMember> Items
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
        IPage<ServiceAccounts::BetaServiceAccountWorkspaceMember>
    > IPage<ServiceAccounts::BetaServiceAccountWorkspaceMember>.Next(
        CancellationToken cancellationToken
    ) => await this.Next(cancellationToken).ConfigureAwait(false);

    /// <inheritdoc cref="IPage{T}.Next"/>
    public async Task<ServiceAccountListPage> Next(CancellationToken cancellationToken = default)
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
        if (obj is not ServiceAccountListPage other)
        {
            return false;
        }

        return Enumerable.SequenceEqual(this.Items, other.Items);
    }

    public override int GetHashCode() => 0;
}
