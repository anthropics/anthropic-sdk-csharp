using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Services.Beta.Organization;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

/// <summary>
/// Replace the organization's IP allowlist with a new list, in one atomic write.
/// Ranges the request leaves out are removed. This does not turn enforcement on
/// or off.
///
/// <para>Send the `ip_ranges_version` from the read the change is based on. If the
/// list has changed since then and the request would change it, the request returns
/// `409` with the error code `ip_allowlist_version_mismatch`: read the list again,
/// reapply your change to it, and send the new version.</para>
///
/// <para>While the list is enforced, it cannot be empty and must include the address
/// the request comes from. Only that address is checked, so a replace can shut out
/// your other systems. A change normally applies within about 15 minutes and can
/// take longer. Until then, a removed range can still be accepted and an added one
/// refused, so wait before you move traffic to a new range.</para>
///
/// <para>A request cannot grow the list past 1,000 ranges, and a new range can be
/// no broader than `/8` in IPv4 or `/32` in IPv6. One request can add and remove
/// up to 450 ranges in total, so make a larger change over several requests.</para>
///
/// <para>An SDK can retry a request by itself, so an error can follow an attempt
/// that applied. Wait a few seconds and read the list before you retry.</para>
///
/// <para>**Accepted credentials:** in a Claude Enterprise organization, an organization-level
/// Admin API key with the `write:ip_allowlist` scope. In a Claude Console organization,
/// an Admin API key, an OAuth access token with the `org:admin` scope, or a personal
/// key or service account key that isn't scoped to a workspace and whose linked
/// account has the admin role.</para>
///
/// <para>While the list is enforced and holds a range, a request from an address
/// outside it returns `403`.</para>
///
/// <para>Every request must include the beta header `anthropic-beta: admin-ip-allowlist-2026-10-22`.
/// A request without it, or from an organization not enabled for this beta, returns
/// `404`. The IP Allowlist API is in beta and is available to Claude Enterprise and
/// Claude Console organizations. It is not available to organizations managed through
/// a cloud provider.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class IPAllowlistUpdateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    /// <summary>
    /// Every range the list should hold, each an IPv4 or IPv6 range in CIDR notation
    /// or a single address. The response returns each range in a normalized form,
    /// so `10.0.0.5/24` becomes `10.0.0.0/24`.
    /// </summary>
    public required IReadOnlyList<string> IPRanges
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullStruct<ImmutableArray<string>>("ip_ranges");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<string>>(
                "ip_ranges",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The `ip_ranges_version` from the read or replace this change is based on.
    /// </summary>
    public required string IPRangesVersion
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("ip_ranges_version");
        }
        init { this._rawBodyData.Set("ip_ranges_version", value); }
    }

    /// <summary>
    /// This endpoint is in beta: requests must send `admin-ip-allowlist-2026-10-22`
    /// in this header.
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

    public IPAllowlistUpdateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public IPAllowlistUpdateParams(IPAllowlistUpdateParams ipAllowlistUpdateParams)
        : base(ipAllowlistUpdateParams)
    {
        this._rawBodyData = new(ipAllowlistUpdateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public IPAllowlistUpdateParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    IPAllowlistUpdateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static IPAllowlistUpdateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData)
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
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(IPAllowlistUpdateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/') + "/v1/organizations/ip_allowlist"
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route => "/v1/organizations/ip_allowlist";

    internal override HttpContent? BodyContent()
    {
        return ParamsBase.JsonBodyContent(this.RawBodyData);
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        IPAllowlistService.AddDefaultHeaders(request);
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
