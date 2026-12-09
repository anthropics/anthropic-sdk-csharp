using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Organization.ConnectorRequests;

[JsonConverter(
    typeof(JsonModelConverter<
        ConnectorRequestListPageResponse,
        ConnectorRequestListPageResponseFromRaw
    >)
)]
public sealed record class ConnectorRequestListPageResponse : JsonModel
{
    public required IReadOnlyList<BetaConnectorRequest> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<BetaConnectorRequest>>("data");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaConnectorRequest>>(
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

    public ConnectorRequestListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ConnectorRequestListPageResponse(
        ConnectorRequestListPageResponse connectorRequestListPageResponse
    )
        : base(connectorRequestListPageResponse) { }
#pragma warning restore CS8618

    public ConnectorRequestListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ConnectorRequestListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ConnectorRequestListPageResponseFromRaw.FromRawUnchecked"/>
    public static ConnectorRequestListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ConnectorRequestListPageResponseFromRaw : IFromRawJson<ConnectorRequestListPageResponse>
{
    /// <inheritdoc/>
    public ConnectorRequestListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ConnectorRequestListPageResponse.FromRawUnchecked(rawData);
}
