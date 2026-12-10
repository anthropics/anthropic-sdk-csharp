using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Services.Beta.Organization.Workspaces;

namespace Anthropic.Models.Beta.Organization.Workspaces.Members;

/// <summary>
/// A single page from the paginated endpoint that <see cref="IMemberService.List(MemberListParams, CancellationToken)"/> queries.
/// </summary>
public sealed class MemberListPage : IPage<BetaWorkspaceMember>
{
    readonly MemberListParams parameters;
    readonly MemberListPageResponse response;
    readonly Func<MemberListParams, CancellationToken, Task<MemberListPage>> getPage;

    public MemberListPage(
        IMemberServiceWithRawResponse service,
        MemberListParams parameters,
        MemberListPageResponse response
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

    internal MemberListPage(
        MemberListParams parameters,
        MemberListPageResponse response,
        Func<MemberListParams, CancellationToken, Task<MemberListPage>> getPage
    )
    {
        this.parameters = parameters;
        this.response = response;
        this.getPage = getPage;
    }

    /// <inheritdoc/>
    public IReadOnlyList<BetaWorkspaceMember> Items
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
            if (parameters.BeforeID != null)
            {
                return response.FirstID != null;
            }
            return response.LastID != null;
        }
        catch (AnthropicInvalidDataException)
        {
            // If accessing the response data to determine if there's a next page failed, then just
            // assume there's no next page.
            return false;
        }
    }

    /// <inheritdoc/>
    async Task<IPage<BetaWorkspaceMember>> IPage<BetaWorkspaceMember>.Next(
        CancellationToken cancellationToken
    ) => await this.Next(cancellationToken).ConfigureAwait(false);

    /// <inheritdoc cref="IPage{T}.Next"/>
    public async Task<MemberListPage> Next(CancellationToken cancellationToken = default)
    {
        if (parameters.BeforeID != null)
        {
            var previousCursor =
                response.FirstID ?? throw new InvalidOperationException("Cannot request next page");
            return await getPage(parameters with { BeforeID = previousCursor }, cancellationToken)
                .ConfigureAwait(false);
        }
        var nextCursor =
            response.LastID ?? throw new InvalidOperationException("Cannot request next page");
        return await getPage(parameters with { AfterID = nextCursor }, cancellationToken)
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
        if (obj is not MemberListPage other)
        {
            return false;
        }

        return Enumerable.SequenceEqual(this.Items, other.Items);
    }

    public override int GetHashCode() => 0;
}
