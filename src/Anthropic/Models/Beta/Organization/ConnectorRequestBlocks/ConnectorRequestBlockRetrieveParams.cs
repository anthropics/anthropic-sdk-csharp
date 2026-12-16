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
/// Retrieve the organization's Connector Request Block for one directory connector.
///
/// <para>Returns `404` when the connector is not blocked.</para>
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
public record class ConnectorRequestBlockRetrieveParams : ParamsBase
{
    public string? DirectoryConnectorID { get; init; }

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

    public ConnectorRequestBlockRetrieveParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ConnectorRequestBlockRetrieveParams(
        ConnectorRequestBlockRetrieveParams connectorRequestBlockRetrieveParams
    )
        : base(connectorRequestBlockRetrieveParams)
    {
        this.DirectoryConnectorID = connectorRequestBlockRetrieveParams.DirectoryConnectorID;
    }
#pragma warning restore CS8618

    public ConnectorRequestBlockRetrieveParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ConnectorRequestBlockRetrieveParams(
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
    public static ConnectorRequestBlockRetrieveParams FromRawUnchecked(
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

    public virtual bool Equals(ConnectorRequestBlockRetrieveParams? other)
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

    internal override IReadOnlyList<string> QueryParams => ["organization_id"];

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
