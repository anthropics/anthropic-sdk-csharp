using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Connectors;

/// <summary>
/// A connector's listing in the connector directory, embedded to identify a Connector
/// Request, a Connector Request Block or the listing a Connector was added from.
/// Not a resource of this API.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaDirectoryConnector, BetaDirectoryConnectorFromRaw>))]
public sealed record class BetaDirectoryConnector : JsonModel
{
    /// <summary>
    /// Tagged ID of the directory listing (`mcpd_` prefix). The same for every organization;
    /// distinct from the `mcpsrv_` ID an organization's enabled connector has.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// The listing's one-line description; null when the listing gives none, or once delisted.
    /// </summary>
    public required string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// The listing's page in the connector directory on claude.ai; null when the
    /// listing has no page yet, or once delisted.
    /// </summary>
    public required string? DirectoryUrl
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("directory_url");
        }
        init { this._rawData.Set("directory_url", value); }
    }

    /// <summary>
    /// The listing's display name as members see it; when the directory no longer
    /// lists the connector, the name it last gave it, or null.
    /// </summary>
    public required string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// Object type. Always `directory_connector`.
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

    /// <summary>
    /// The origin (scheme://host[:port]) of the server's URL, never its path or query;
    /// null when the listing has no fixed URL (none, or one chosen at enable time),
    /// or once delisted.
    /// </summary>
    public required string? Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("url");
        }
        init { this._rawData.Set("url", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Description;
        _ = this.DirectoryUrl;
        _ = this.Name;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("directory_connector")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Url;
    }

    public BetaDirectoryConnector()
    {
        this.Type = JsonSerializer.SerializeToElement("directory_connector");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaDirectoryConnector(BetaDirectoryConnector betaDirectoryConnector)
        : base(betaDirectoryConnector) { }
#pragma warning restore CS8618

    public BetaDirectoryConnector(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("directory_connector");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaDirectoryConnector(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaDirectoryConnectorFromRaw.FromRawUnchecked"/>
    public static BetaDirectoryConnector FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaDirectoryConnectorFromRaw : IFromRawJson<BetaDirectoryConnector>
{
    /// <inheritdoc/>
    public BetaDirectoryConnector FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaDirectoryConnector.FromRawUnchecked(rawData);
}
