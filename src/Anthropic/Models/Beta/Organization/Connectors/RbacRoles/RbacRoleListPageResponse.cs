using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Organization.Connectors.RbacRoles;

[JsonConverter(
    typeof(JsonModelConverter<RbacRoleListPageResponse, RbacRoleListPageResponseFromRaw>)
)]
public sealed record class RbacRoleListPageResponse : JsonModel
{
    public required IReadOnlyList<BetaConnectorRbacRole> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<BetaConnectorRbacRole>>("data");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaConnectorRbacRole>>(
                "data",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Token to provide in as `page` in the subsequent request to retrieve the next
    /// page of data.
    /// </summary>
    public required string? NextPage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("next_page");
        }
        init { this._rawData.Set("next_page", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Data)
        {
            item.Validate();
        }
        _ = this.NextPage;
    }

    public RbacRoleListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public RbacRoleListPageResponse(RbacRoleListPageResponse rbacRoleListPageResponse)
        : base(rbacRoleListPageResponse) { }
#pragma warning restore CS8618

    public RbacRoleListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    RbacRoleListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="RbacRoleListPageResponseFromRaw.FromRawUnchecked"/>
    public static RbacRoleListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class RbacRoleListPageResponseFromRaw : IFromRawJson<RbacRoleListPageResponse>
{
    /// <inheritdoc/>
    public RbacRoleListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => RbacRoleListPageResponse.FromRawUnchecked(rawData);
}
