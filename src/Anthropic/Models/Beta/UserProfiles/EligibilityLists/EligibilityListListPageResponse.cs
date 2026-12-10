using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.UserProfiles.EligibilityLists;

/// <summary>
/// A page of eligibility list versions, newest first.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        EligibilityListListPageResponse,
        EligibilityListListPageResponseFromRaw
    >)
)]
public sealed record class EligibilityListListPageResponse : JsonModel
{
    /// <summary>
    /// Versions on this page.
    /// </summary>
    public required IReadOnlyList<BetaEligibilityList> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<BetaEligibilityList>>("data");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaEligibilityList>>(
                "data",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Cursor for the next page, or `null` when there are no more results.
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

    public EligibilityListListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public EligibilityListListPageResponse(
        EligibilityListListPageResponse eligibilityListListPageResponse
    )
        : base(eligibilityListListPageResponse) { }
#pragma warning restore CS8618

    public EligibilityListListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    EligibilityListListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="EligibilityListListPageResponseFromRaw.FromRawUnchecked"/>
    public static EligibilityListListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class EligibilityListListPageResponseFromRaw : IFromRawJson<EligibilityListListPageResponse>
{
    /// <inheritdoc/>
    public EligibilityListListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => EligibilityListListPageResponse.FromRawUnchecked(rawData);
}
