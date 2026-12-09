using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ConnectorRequestBlocks;

[JsonConverter(
    typeof(JsonModelConverter<
        BetaDeletedConnectorRequestBlock,
        BetaDeletedConnectorRequestBlockFromRaw
    >)
)]
public sealed record class BetaDeletedConnectorRequestBlock : JsonModel
{
    /// <summary>
    /// The directory connector whose block was removed (prefixed `mcpd_`).
    /// </summary>
    public required string DirectoryConnectorID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("directory_connector_id");
        }
        init { this._rawData.Set("directory_connector_id", value); }
    }

    /// <summary>
    /// Object type. Always `connector_request_block_deleted`.
    /// </summary>
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.DirectoryConnectorID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("connector_request_block_deleted")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaDeletedConnectorRequestBlock()
    {
        this.Type = JsonSerializer.SerializeToElement("connector_request_block_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaDeletedConnectorRequestBlock(
        BetaDeletedConnectorRequestBlock betaDeletedConnectorRequestBlock
    )
        : base(betaDeletedConnectorRequestBlock) { }
#pragma warning restore CS8618

    public BetaDeletedConnectorRequestBlock(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("connector_request_block_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaDeletedConnectorRequestBlock(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaDeletedConnectorRequestBlockFromRaw.FromRawUnchecked"/>
    public static BetaDeletedConnectorRequestBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaDeletedConnectorRequestBlock(string directoryConnectorID)
        : this()
    {
        this.DirectoryConnectorID = directoryConnectorID;
    }
}

class BetaDeletedConnectorRequestBlockFromRaw : IFromRawJson<BetaDeletedConnectorRequestBlock>
{
    /// <inheritdoc/>
    public BetaDeletedConnectorRequestBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaDeletedConnectorRequestBlock.FromRawUnchecked(rawData);
}
