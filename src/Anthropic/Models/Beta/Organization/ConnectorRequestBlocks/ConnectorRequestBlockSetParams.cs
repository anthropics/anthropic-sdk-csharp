using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Services.Beta.Organization;

namespace Anthropic.Models.Beta.Organization.ConnectorRequestBlocks;

/// <summary>
/// Block one directory connector for the organization, whether or not any member
/// asked for it.
///
/// <para>Members can no longer ask for the connector, and every member waiting on
/// it is denied, as the Deny Connector Request endpoint does. The block is set whatever
/// the Connector Request's `status`. A block that is already present is left as it
/// is and returned. Only a connector that the connector directory lists and shows
/// to the organization can be blocked with this endpoint, and any other returns
/// `404`. To block one that it no longer shows, deny its Connector Request with
/// `block`. A block on a connector that the organization has enabled takes effect
/// once the connector is removed.</para>
///
/// <para>Setting a block is done in steps that each take effect on their own. A `503`
/// means the call may have stopped part of the way: members it denied stay denied,
/// no block was recorded, and repeating the call finishes it. A `503` with error
/// code `block_not_recorded` means that every waiting member was denied but the
/// block was not recorded. Repeat the call to finish. If the directory has stopped
/// showing the connector meanwhile, the repeat returns `404`, and denying its Connector
/// Request with `block` sets the block instead.</para>
///
/// <para>**Accepted credentials:** an Admin API key with the `write:connector_requests` scope.</para>
///
/// <para>Every request must include the beta header `anthropic-beta: ce-connectors-2026-09-16`.
/// A request without it returns `404`, exactly as if the endpoint did not exist.
/// The Connectors API is in beta and is available to Claude Enterprise organizations
/// only. It is not available to Claude Platform (Claude Console) organizations, or
/// to organizations with HIPAA readiness enabled.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class ConnectorRequestBlockSetParams : ParamsBase
{
    public string? DirectoryConnectorID { get; init; }

    /// <summary>
    /// This endpoint is in beta: requests must send `ce-connectors-2026-09-16` in
    /// this header.
    /// </summary>
    public IReadOnlyList<ApiEnum<string, AnthropicBeta>>? Betas
    {
        get
        {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableStruct<
                ImmutableArray<ApiEnum<string, AnthropicBeta>>
            >("anthropic-beta");
        }
        init
        {
            if (value == null)
            {
                this._rawHeaderData.Remove("anthropic-beta");
                return;
            }

            this._rawHeaderData.Set<ImmutableArray<ApiEnum<string, AnthropicBeta>>?>(
                "anthropic-beta",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public ConnectorRequestBlockSetParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ConnectorRequestBlockSetParams(
        ConnectorRequestBlockSetParams connectorRequestBlockSetParams
    )
        : base(connectorRequestBlockSetParams)
    {
        this.DirectoryConnectorID = connectorRequestBlockSetParams.DirectoryConnectorID;
    }
#pragma warning restore CS8618

    public ConnectorRequestBlockSetParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ConnectorRequestBlockSetParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        string directoryConnectorID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.DirectoryConnectorID = directoryConnectorID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static ConnectorRequestBlockSetParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        string directoryConnectorID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            directoryConnectorID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["DirectoryConnectorID"] = JsonSerializer.SerializeToElement(
                        this.DirectoryConnectorID
                    ),
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(ConnectorRequestBlockSetParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (
                this.DirectoryConnectorID?.Equals(other.DirectoryConnectorID)
                ?? other.DirectoryConnectorID == null
            )
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/v1/organizations/connector_request_blocks/{0}",
                    ParamsBase.EncodePathSegment(
                        this.DirectoryConnectorID,
                        nameof(this.DirectoryConnectorID)
                    )
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route =>
        "/v1/organizations/connector_request_blocks/{directory_connector_id}";

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        ConnectorRequestBlockService.AddDefaultHeaders(request);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}
