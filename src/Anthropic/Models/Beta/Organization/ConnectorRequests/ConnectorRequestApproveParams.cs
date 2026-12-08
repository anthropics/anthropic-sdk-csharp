using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Services.Beta.Organization;

namespace Anthropic.Models.Beta.Organization.ConnectorRequests;

/// <summary>
/// Approve the organization's Connector Request for one directory connector: enable
/// the connector for the organization and approve every member waiting on it.
///
/// <para>The connector is enabled exactly as when an owner enables it in claude.ai
/// with no options: under the listing's name and URL, without managed sign-in, and
/// with no RBAC Role assignment, so members whose role grants all connectors can
/// use it at once. Every waiting member is approved, with this key as `resolved_by`
/// and one new `resolution_id`, any Connector Request Block on the connector is removed,
/// and the returned Connector Request's `connector_id` is the enabled Connector's
/// ID. If the organization already has a Connector for the listing, nothing is created
/// and the members are approved against it.</para>
///
/// <para>The call is accepted while the Connector Request is `pending` or `approved`.
/// While it is `approved` and the organization still has the Connector, the call
/// enables nothing and only removes any block. While it is `denied`, the call returns
/// a `400` with error code `connector_request_denied`, because enabling a connector
/// with nobody waiting would leave the status `denied`. Enable the connector in claude.ai's
/// settings instead, or remove any Connector Request Block and approve after a member
/// asks again.</para>
///
/// <para>Some connectors cannot be enabled through this API while the organization
/// has no Connector for the listing, and return a `400`: one that needs input at
/// enable time that only claude.ai's settings can take (`connector_requires_setup`,
/// whose `details.setup` says which input), one the organization enabled earlier
/// and has since removed (`connector_previously_removed`), any connector while the
/// organization must accept legal terms each time it enables one (`legal_attestation_required`),
/// and one that cannot be enabled in claude.ai either (`connector_unavailable`).
/// In the first three cases an owner can enable the connector in claude.ai, which
/// approves this request; in the last, deny the request so that the members waiting
/// on it are answered. Approvals that enable a connector are also rate limited for
/// each organization, beyond the Admin API's request limits, and a `429` means nothing changed.</para>
///
/// <para>Approving is done in steps that each take effect on their own. A `503`
/// means the call may have stopped part of the way: a Connector it enabled stays
/// enabled, members it approved stay approved, and repeating the call finishes it.
/// A `503` with error code `block_not_removed` means that everything but removing
/// the block was done. Repeat the call, or delete the Connector Request Block, to finish.</para>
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
public record class ConnectorRequestApproveParams : ParamsBase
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

    public ConnectorRequestApproveParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ConnectorRequestApproveParams(
        ConnectorRequestApproveParams connectorRequestApproveParams
    )
        : base(connectorRequestApproveParams)
    {
        this.DirectoryConnectorID = connectorRequestApproveParams.DirectoryConnectorID;
    }
#pragma warning restore CS8618

    public ConnectorRequestApproveParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ConnectorRequestApproveParams(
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
    public static ConnectorRequestApproveParams FromRawUnchecked(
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

    public virtual bool Equals(ConnectorRequestApproveParams? other)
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
                    "/v1/organizations/connector_requests/{0}/approve",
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
        "/v1/organizations/connector_requests/{directory_connector_id}/approve";

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        ConnectorRequestService.AddDefaultHeaders(request);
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
