using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Organization.Plugins.InstallationSettings;

/// <summary>
/// Set or change an organization-owned Plugin's installation setting for the whole
/// organization or for one RBAC Group.
///
/// <para>Writing the value a target already holds of its own changes nothing.</para>
///
/// <para>A member-owned Plugin has shares instead of installation settings, so this
/// path returns 404 for one.</para>
///
/// <para>Send a Plugin's installation-setting writes one at a time. If several writes
/// for the same Plugin arrive at the same time, the server handles them one after
/// another and can answer some of them with `503` instead of applying them. That
/// `503` carries `x-should-retry: true`, and the write is safe to repeat: wait a
/// second or two, then send it again.</para>
///
/// <para>**Accepted credentials:** an Admin API key with the `write:plugins` scope.</para>
///
/// <para>**Rate limit:** 60 requests per minute per organization, shared by all Plugins
/// API requests that create, change, or delete something.</para>
///
/// <para>The `anthropic-beta: ce-plugins-2026-09-01` header is accepted but not
/// required. A request without it must send `anthropic-version`. The Plugins API
/// is available to Claude Enterprise organizations only. It is not available to Claude
/// Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class InstallationSettingUpdateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public required string PluginID { get; init; }

    public string? Target { get; init; }

    /// <summary>
    /// The installation setting the target is to hold for this Plugin: one of `required`,
    /// `auto_install`, `available`, `not_available`.
    /// </summary>
    public required ApiEnum<string, BetaPluginInstallationPreference> InstallationPreference
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<
                ApiEnum<string, BetaPluginInstallationPreference>
            >("installation_preference");
        }
        init { this._rawBodyData.Set("installation_preference", value); }
    }

    /// <summary>
    /// Optional header to specify the beta version(s) you want to use.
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

    public InstallationSettingUpdateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InstallationSettingUpdateParams(
        InstallationSettingUpdateParams installationSettingUpdateParams
    )
        : base(installationSettingUpdateParams)
    {
        this.PluginID = installationSettingUpdateParams.PluginID;
        this.Target = installationSettingUpdateParams.Target;

        this._rawBodyData = new(installationSettingUpdateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public InstallationSettingUpdateParams(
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
    InstallationSettingUpdateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string pluginID,
        string target
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.PluginID = pluginID;
        this.Target = target;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static InstallationSettingUpdateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string pluginID,
        string target
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            pluginID,
            target
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["PluginID"] = JsonSerializer.SerializeToElement(this.PluginID),
                    ["Target"] = JsonSerializer.SerializeToElement(this.Target),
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

    public virtual bool Equals(InstallationSettingUpdateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this.PluginID.Equals(other.PluginID)
            && (this.Target?.Equals(other.Target) ?? other.Target == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/v1/organizations/plugins/{0}/installation_settings/{1}",
                    ParamsBase.EncodePathSegment(this.PluginID, nameof(this.PluginID)),
                    ParamsBase.EncodePathSegment(this.Target, nameof(this.Target))
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route =>
        "/v1/organizations/plugins/{plugin_id}/installation_settings/{target}";

    internal override HttpContent? BodyContent()
    {
        return ParamsBase.JsonBodyContent(this.RawBodyData);
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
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
