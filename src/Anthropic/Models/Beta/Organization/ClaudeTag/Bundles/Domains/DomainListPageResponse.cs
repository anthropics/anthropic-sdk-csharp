using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

[JsonConverter(typeof(JsonModelConverter<DomainListPageResponse, DomainListPageResponseFromRaw>))]
public sealed record class DomainListPageResponse : JsonModel
{
    /// <summary>
    /// Bundle Domains on this page, newest first.
    /// </summary>
    public required IReadOnlyList<BetaClaudeTagBundleDomain> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<BetaClaudeTagBundleDomain>>(
                "data"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaClaudeTagBundleDomain>>(
                "data",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Cursor for the next page. Null on the last page.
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

    public DomainListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DomainListPageResponse(DomainListPageResponse domainListPageResponse)
        : base(domainListPageResponse) { }
#pragma warning restore CS8618

    public DomainListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DomainListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DomainListPageResponseFromRaw.FromRawUnchecked"/>
    public static DomainListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DomainListPageResponseFromRaw : IFromRawJson<DomainListPageResponse>
{
    /// <inheritdoc/>
    public DomainListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => DomainListPageResponse.FromRawUnchecked(rawData);
}
