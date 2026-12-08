using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Connectors;

namespace Anthropic.Models.Beta.Organization.ConnectorRequests;

/// <summary>
/// The requests the organization's current members made for one directory connector,
/// gathered into one object. It has no ID of its own and is addressed by `directory_connector.id`.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaConnectorRequest, BetaConnectorRequestFromRaw>))]
public sealed record class BetaConnectorRequest : JsonModel
{
    /// <summary>
    /// Whether a Connector Request Block is set on the connector, so that members
    /// cannot ask for it.
    /// </summary>
    public required bool Blocked
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("blocked");
        }
        init { this._rawData.Set("blocked", value); }
    }

    /// <summary>
    /// ID of the organization's Connector for this listing (prefixed `mcpsrv_`),
    /// however it was added. null while the organization has none, including after
    /// it removed one.
    /// </summary>
    public required string? ConnectorID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("connector_id");
        }
        init { this._rawData.Set("connector_id", value); }
    }

    /// <summary>
    /// RFC 3339 datetime string: when the earliest of its current requesters asked.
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
    /// The directory connector the members asked for.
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
    /// RFC 3339 datetime string: when a member most recently asked.
    /// </summary>
    public required DateTimeOffset LatestRequestedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("latest_requested_at");
        }
        init { this._rawData.Set("latest_requested_at", value); }
    }

    /// <summary>
    /// Identifies the decision that `status` reports (prefixed `rsln_`); the same
    /// on every requester that decision answered. null while `pending`, or when that
    /// decision was made before decisions had identifiers.
    /// </summary>
    public required string? ResolutionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("resolution_id");
        }
        init { this._rawData.Set("resolution_id", value); }
    }

    /// <summary>
    /// RFC 3339 datetime string: when the decision that `status` reports was made;
    /// null while `pending`.
    /// </summary>
    public required DateTimeOffset? ResolvedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("resolved_at");
        }
        init { this._rawData.Set("resolved_at", value); }
    }

    /// <summary>
    /// Who made the decision that `status` reports: an `api_actor` for an Admin
    /// API key, named even after the key is deleted, or a `user_actor` for an owner
    /// in claude.ai. null while `pending`, when the deciding owner has left the organization
    /// or deleted their account, or when Anthropic enabled the connector.
    /// </summary>
    public required BetaConnectorRequestResolvedBy? ResolvedBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaConnectorRequestResolvedBy>("resolved_by");
        }
        init { this._rawData.Set("resolved_by", value); }
    }

    /// <summary>
    /// `pending` while any member is waiting for a decision; otherwise the most
    /// recent decision, `approved` or `denied`, whether made through this API or
    /// in claude.ai. It reports the requests, not whether the connector is enabled now.
    /// </summary>
    public required ApiEnum<string, BetaConnectorRequestStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, BetaConnectorRequestStatus>>(
                "status"
            );
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// Object type. Always `connector_request`.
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
        _ = this.Blocked;
        _ = this.ConnectorID;
        _ = this.CreatedAt;
        this.DirectoryConnector.Validate();
        _ = this.LatestRequestedAt;
        _ = this.ResolutionID;
        _ = this.ResolvedAt;
        this.ResolvedBy?.Validate();
        this.Status.Validate();
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("connector_request")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaConnectorRequest()
    {
        this.Type = JsonSerializer.SerializeToElement("connector_request");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaConnectorRequest(BetaConnectorRequest betaConnectorRequest)
        : base(betaConnectorRequest) { }
#pragma warning restore CS8618

    public BetaConnectorRequest(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("connector_request");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaConnectorRequest(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaConnectorRequestFromRaw.FromRawUnchecked"/>
    public static BetaConnectorRequest FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaConnectorRequestFromRaw : IFromRawJson<BetaConnectorRequest>
{
    /// <inheritdoc/>
    public BetaConnectorRequest FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaConnectorRequest.FromRawUnchecked(rawData);
}
