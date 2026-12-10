using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Organization.ConnectorRequestBlocks;

[JsonConverter(
    typeof(JsonModelConverter<
        ConnectorRequestBlockListPageResponse,
        ConnectorRequestBlockListPageResponseFromRaw
    >)
)]
public sealed record class ConnectorRequestBlockListPageResponse : JsonModel
{
    public required IReadOnlyList<BetaConnectorRequestBlock> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<BetaConnectorRequestBlock>>(
                "data"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaConnectorRequestBlock>>(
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

    public ConnectorRequestBlockListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ConnectorRequestBlockListPageResponse(
        ConnectorRequestBlockListPageResponse connectorRequestBlockListPageResponse
    )
        : base(connectorRequestBlockListPageResponse) { }
#pragma warning restore CS8618

    public ConnectorRequestBlockListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ConnectorRequestBlockListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ConnectorRequestBlockListPageResponseFromRaw.FromRawUnchecked"/>
    public static ConnectorRequestBlockListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ConnectorRequestBlockListPageResponseFromRaw
    : IFromRawJson<ConnectorRequestBlockListPageResponse>
{
    /// <inheritdoc/>
    public ConnectorRequestBlockListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ConnectorRequestBlockListPageResponse.FromRawUnchecked(rawData);
}
