using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Organization.ConnectorRequests.Requesters;

[JsonConverter(
    typeof(JsonModelConverter<RequesterListPageResponse, RequesterListPageResponseFromRaw>)
)]
public sealed record class RequesterListPageResponse : JsonModel
{
    public required IReadOnlyList<BetaConnectorRequestRequester> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<BetaConnectorRequestRequester>>(
                "data"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaConnectorRequestRequester>>(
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

    public RequesterListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public RequesterListPageResponse(RequesterListPageResponse requesterListPageResponse)
        : base(requesterListPageResponse) { }
#pragma warning restore CS8618

    public RequesterListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    RequesterListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="RequesterListPageResponseFromRaw.FromRawUnchecked"/>
    public static RequesterListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class RequesterListPageResponseFromRaw : IFromRawJson<RequesterListPageResponse>
{
    /// <inheritdoc/>
    public RequesterListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => RequesterListPageResponse.FromRawUnchecked(rawData);
}
