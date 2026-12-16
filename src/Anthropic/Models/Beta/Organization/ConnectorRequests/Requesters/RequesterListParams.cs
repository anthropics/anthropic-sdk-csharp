using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Services.Beta.Organization.ConnectorRequests;

namespace Anthropic.Models.Beta.Organization.ConnectorRequests.Requesters;

/// <summary>
/// List the members who asked for one directory connector, one entry per request,
/// newest first.
///
/// <para>A member who asked again after a decision has one entry per request, and
/// only current members' requests are listed. The entries that one decision answered
/// share its `resolution_id`, so filter by `resolution_ids[]` to list the members
/// one decision answered. Returns `404` when no current member of the organization
/// has asked for the connector.</para>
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
public record class RequesterListParams : ParamsBase
{
    public string? DirectoryConnectorID { get; init; }

    /// <summary>
    /// Only these members' requests (user IDs, prefixed `user_`); at most 100.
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
    /// Only the requests these decisions answered (`resolution_id` values, prefixed
    /// `rsln_`); at most 100.
    /// </summary>
    public IReadOnlyList<string>? ResolutionIds
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<ImmutableArray<string>>("resolution_ids");
        }
        init
        {
            this._rawQueryData.Set<ImmutableArray<string>?>(
                "resolution_ids",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Only requests with these statuses. Omit for all.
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

    public RequesterListParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public RequesterListParams(RequesterListParams requesterListParams)
        : base(requesterListParams)
    {
        this.DirectoryConnectorID = requesterListParams.DirectoryConnectorID;
    }
#pragma warning restore CS8618

    public RequesterListParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    RequesterListParams(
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
    public static RequesterListParams FromRawUnchecked(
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

    public virtual bool Equals(RequesterListParams? other)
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
                    "/v1/organizations/connector_requests/{0}/requesters",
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
        "/v1/organizations/connector_requests/{directory_connector_id}/requesters";

    internal override IReadOnlyList<string> QueryParams =>
        ["actor_ids", "limit", "organization_id", "page", "resolution_ids", "status"];

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        RequesterService.AddDefaultHeaders(request);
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
