using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Connectors;

namespace Anthropic.Models.Beta.Organization.ConnectorRequestBlocks;

/// <summary>
/// Stops the organization's members from asking for one directory connector. It has
/// no ID of its own and is addressed by `directory_connector.id`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaConnectorRequestBlock, BetaConnectorRequestBlockFromRaw>)
)]
public sealed record class BetaConnectorRequestBlock : JsonModel
{
    /// <summary>
    /// RFC 3339 datetime string: when the block was last set. Setting a block through
    /// this API when one is already present does not change it, and an owner who
    /// declines the connector with a block again in claude.ai moves it.
    /// </summary>
    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// The blocked directory connector. When the connector directory does not show
    /// the listing to the organization, only `id` is set.
    /// </summary>
    public required BetaDirectoryConnector DirectoryConnector
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaDirectoryConnector>("directory_connector");
        }
        init { this._rawData.Set("directory_connector", value); }
    }

    /// <summary>
    /// Object type. Always `connector_request_block`.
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
        _ = this.CreatedAt;
        this.DirectoryConnector.Validate();
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("connector_request_block")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaConnectorRequestBlock()
    {
        this.Type = JsonSerializer.SerializeToElement("connector_request_block");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaConnectorRequestBlock(BetaConnectorRequestBlock betaConnectorRequestBlock)
        : base(betaConnectorRequestBlock) { }
#pragma warning restore CS8618

    public BetaConnectorRequestBlock(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("connector_request_block");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaConnectorRequestBlock(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaConnectorRequestBlockFromRaw.FromRawUnchecked"/>
    public static BetaConnectorRequestBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaConnectorRequestBlockFromRaw : IFromRawJson<BetaConnectorRequestBlock>
{
    /// <inheritdoc/>
    public BetaConnectorRequestBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaConnectorRequestBlock.FromRawUnchecked(rawData);
}
