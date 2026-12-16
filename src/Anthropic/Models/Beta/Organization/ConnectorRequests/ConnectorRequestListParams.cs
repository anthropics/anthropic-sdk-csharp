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
/// List the organization's Connector Requests, the most recently requested first.
///
/// <para>A Connector Request gathers the requests that the organization's members
/// make, in claude.ai's connector directory, for one connector. There is one per
/// directory connector that a current member has asked for, identified by `directory_connector.id`,
/// with no ID of its own. Its `status` is `pending` while any member is waiting for
/// a decision, and otherwise reports the most recent decision, made through this
/// API or by an owner in claude.ai. When a member asks again after a decision, the
/// same Connector Request returns to `pending`. Only current members' requests count:
/// when a member leaves, their requests stop counting, and a Connector Request with
/// no requester left is no longer returned.</para>
///
/// <para>Filters combine, and apply again on every page, so a Connector Request
/// decided while you page through `status[]=pending` drops out of later pages, and
/// one asked for again while you page can appear twice or be skipped. A recent decision
/// or block change, made through this API or in claude.ai, may not show in reads
/// right away.</para>
///
/// <para>**Accepted credentials:** an Admin API key with the `read:connectors` or
/// `read:org_audit` scope, or a Compliance Access Key with the `read:compliance_org_data`
/// scope. That scope is accepted only while the Compliance API is enabled.</para>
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
public record class ConnectorRequestListParams : ParamsBase
{
    /// <summary>
    /// Only the Connector Requests these members asked for (user IDs, prefixed `user_`);
    /// at most 100.
    /// </summary>
    public IReadOnlyList<string>? ActorIds
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<ImmutableArray<string>>("actor_ids");
        }
        init
        {
            this._rawQueryData.Set<ImmutableArray<string>?>(
                "actor_ids",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Only the Connector Requests for these directory connectors (prefixed `mcpd_`);
    /// at most 100.
    /// </summary>
    public IReadOnlyList<string>? DirectoryConnectorIds
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<ImmutableArray<string>>(
                "directory_connector_ids"
            );
        }
        init
        {
            this._rawQueryData.Set<ImmutableArray<string>?>(
                "directory_connector_ids",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Page size; default 20, max 100.
    /// </summary>
    public long? Limit
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<long>("limit");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("limit");
                return;
            }

            this._rawQueryData.Set("limit", value);
        }
    }

    /// <summary>
    /// For a `read:compliance_org_data` or `read:org_audit` key created for all of
    /// a parent organization's linked organizations: a child organization of that
    /// parent to read instead of the organization the key was created in, given as
    /// the organization's UUID or its `org_`-prefixed ID. A value that is neither
    /// returns a 400; an organization that is not a child of the key's parent, or
    /// where the Connectors API is not available, returns a 404. Any other key may
    /// pass only its own organization's ID here; another organization returns a
    /// 404. A key with no organization of its own must always pass `organization_id`.
    /// </summary>
    public string? OrganizationID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("organization_id");
        }
        init { this._rawQueryData.Set("organization_id", value); }
    }

    /// <summary>
    /// Opaque cursor from a previous response's `next_page`.
    /// </summary>
    public string? Page
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("page");
        }
        init { this._rawQueryData.Set("page", value); }
    }

    /// <summary>
    /// Only Connector Requests with these statuses. Omit for all.
    /// </summary>
    public IReadOnlyList<ApiEnum<string, BetaConnectorRequestStatus>>? Status
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<
                ImmutableArray<ApiEnum<string, BetaConnectorRequestStatus>>
            >("status");
        }
        init
        {
            this._rawQueryData.Set<ImmutableArray<ApiEnum<string, BetaConnectorRequestStatus>>?>(
                "status",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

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

    public ConnectorRequestListParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ConnectorRequestListParams(ConnectorRequestListParams connectorRequestListParams)
        : base(connectorRequestListParams) { }
#pragma warning restore CS8618

    public ConnectorRequestListParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ConnectorRequestListParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static ConnectorRequestListParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData)
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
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

    public virtual bool Equals(ConnectorRequestListParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/') + "/v1/organizations/connector_requests"
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route => "/v1/organizations/connector_requests";

    internal override IReadOnlyList<string> QueryParams =>
        ["actor_ids", "directory_connector_ids", "limit", "organization_id", "page", "status"];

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
