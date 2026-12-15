using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Services.Beta.Organization;

namespace Anthropic.Models.Beta.Organization.Connectors;

/// <summary>
/// List the organization's Connectors, the most recently added first.
///
/// <para>A Connector is a remote MCP server the organization has added for its members:
/// from the connector directory in claude.ai, as a custom connector by URL, by approving
/// a Connector Request, or added by Anthropic (see `created_by`). A removed connector
/// is not listed. `enabled` is the owner's on/off switch, and `tool_policies` are
/// the most the owner lets members allow for each tool, with `*` as the connector-wide
/// default. What each RBAC Role grants for a connector is on the List Connector RBAC
/// Roles endpoint.</para>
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
public record class ConnectorListParams : ParamsBase
{
    /// <summary>
    /// RFC 3339 timestamp bound; combine [gte], [gt], [lte], [lt].
    /// </summary>
    public DateTimeOffset? CreatedAtGt
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<DateTimeOffset>("created_at[gt]");
        }
        init { this._rawQueryData.Set("created_at[gt]", value); }
    }

    /// <summary>
    /// RFC 3339 timestamp bound; combine [gte], [gt], [lte], [lt].
    /// </summary>
    public DateTimeOffset? CreatedAtGte
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<DateTimeOffset>("created_at[gte]");
        }
        init { this._rawQueryData.Set("created_at[gte]", value); }
    }

    /// <summary>
    /// RFC 3339 timestamp bound; combine [gte], [gt], [lte], [lt].
    /// </summary>
    public DateTimeOffset? CreatedAtLt
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<DateTimeOffset>("created_at[lt]");
        }
        init { this._rawQueryData.Set("created_at[lt]", value); }
    }

    /// <summary>
    /// RFC 3339 timestamp bound; combine [gte], [gt], [lte], [lt].
    /// </summary>
    public DateTimeOffset? CreatedAtLte
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<DateTimeOffset>("created_at[lte]");
        }
        init { this._rawQueryData.Set("created_at[lte]", value); }
    }

    /// <summary>
    /// Only connectors added from these directory listings (prefixed `mcpd_`); at
    /// most 100.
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
    /// Only connectors whose `enabled` switch has this value.
    /// </summary>
    public bool? Enabled
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<bool>("enabled");
        }
        init { this._rawQueryData.Set("enabled", value); }
    }

    /// <summary>
    /// Only connectors added this way: `directory` or `custom`.
    /// </summary>
    public ApiEnum<string, InstallationSource>? InstallationSource
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<ApiEnum<string, InstallationSource>>(
                "installation_source"
            );
        }
        init { this._rawQueryData.Set("installation_source", value); }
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

    public ConnectorListParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ConnectorListParams(ConnectorListParams connectorListParams)
        : base(connectorListParams) { }
#pragma warning restore CS8618

    public ConnectorListParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ConnectorListParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static ConnectorListParams FromRawUnchecked(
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

    public virtual bool Equals(ConnectorListParams? other)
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
            options.BaseUrl.ToString().TrimEnd('/') + "/v1/organizations/connectors"
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route => "/v1/organizations/connectors";

    internal override IReadOnlyList<string> QueryParams =>
        [
            "created_at[gt]",
            "created_at[gte]",
            "created_at[lt]",
            "created_at[lte]",
            "directory_connector_ids",
            "enabled",
            "installation_source",
            "limit",
            "organization_id",
            "page",
        ];

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        ConnectorService.AddDefaultHeaders(request);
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

/// <summary>
/// Only connectors added this way: `directory` or `custom`.
/// </summary>
[JsonConverter(typeof(InstallationSourceConverter))]
public enum InstallationSource
{
    Custom = 201725516,
    Directory = 619648324,
}

sealed class InstallationSourceConverter : JsonConverter<InstallationSource>
{
    public override InstallationSource Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "custom" => InstallationSource.Custom,
            "directory" => InstallationSource.Directory,
            _ => (InstallationSource)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InstallationSource value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InstallationSource.Custom => "custom",
                InstallationSource.Directory => "directory",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
