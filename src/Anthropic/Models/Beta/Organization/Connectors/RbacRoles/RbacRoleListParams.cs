using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Services.Beta.Organization.Connectors;

namespace Anthropic.Models.Beta.Organization.Connectors.RbacRoles;

/// <summary>
/// List what each of the organization's RBAC Roles grants for one Connector.
///
/// <para>There is one entry per RBAC Role the organization has, whether or not the
/// role grants the connector, in the order the List RBAC Roles endpoint returns the
/// roles. RBAC Roles limit only members whose organization role is `managed`. Such
/// a member may use the connector when any RBAC Role they hold grants it, and the
/// Connector's `enabled` switch and `tool_policies` still apply. An organization
/// with no RBAC Roles gets an empty list. Read a role's `display_name` with the Get
/// RBAC Role endpoint, which needs its own scopes.</para>
///
/// <para>An entry's `permission` is `unknown` when this endpoint did not determine
/// that role's access, because the role holds more permissions than this endpoint
/// reads or was no longer found when its permissions were read. Do not read `unknown`
/// as `blocked`. Read the page again, and if the value persists, list that role's
/// permissions with the List RBAC Role Permissions endpoint, which needs one of
/// its own scopes, such as `read:org_audit`.</para>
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
public record class RbacRoleListParams : ParamsBase
{
    public string? ConnectorID { get; init; }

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

    public RbacRoleListParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public RbacRoleListParams(RbacRoleListParams rbacRoleListParams)
        : base(rbacRoleListParams)
    {
        this.ConnectorID = rbacRoleListParams.ConnectorID;
    }
#pragma warning restore CS8618

    public RbacRoleListParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    RbacRoleListParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        string connectorID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.ConnectorID = connectorID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static RbacRoleListParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        string connectorID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            connectorID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["ConnectorID"] = JsonSerializer.SerializeToElement(this.ConnectorID),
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

    public virtual bool Equals(RbacRoleListParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.ConnectorID?.Equals(other.ConnectorID) ?? other.ConnectorID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/v1/organizations/connectors/{0}/rbac_roles",
                    ParamsBase.EncodePathSegment(this.ConnectorID, nameof(this.ConnectorID))
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route => "/v1/organizations/connectors/{connector_id}/rbac_roles";

    internal override IReadOnlyList<string> QueryParams => ["limit", "organization_id", "page"];

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        RbacRoleService.AddDefaultHeaders(request);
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
