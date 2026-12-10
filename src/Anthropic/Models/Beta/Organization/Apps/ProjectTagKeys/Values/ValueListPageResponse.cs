using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys.Values;

/// <summary>
/// A page of a tag key's listed values.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ValueListPageResponse, ValueListPageResponseFromRaw>))]
public sealed record class ValueListPageResponse : JsonModel
{
    /// <summary>
    /// Listed values on this page, ordered by their lower-case form.
    /// </summary>
    public required IReadOnlyList<BetaProjectTagValue> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<BetaProjectTagValue>>("data");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaProjectTagValue>>(
                "data",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Opaque cursor for the next page, or `null` if there are no more results.
    /// Pass it as `page`.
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

    public ValueListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ValueListPageResponse(ValueListPageResponse valueListPageResponse)
        : base(valueListPageResponse) { }
#pragma warning restore CS8618

    public ValueListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ValueListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ValueListPageResponseFromRaw.FromRawUnchecked"/>
    public static ValueListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ValueListPageResponseFromRaw : IFromRawJson<ValueListPageResponse>
{
    /// <inheritdoc/>
    public ValueListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ValueListPageResponse.FromRawUnchecked(rawData);
}
