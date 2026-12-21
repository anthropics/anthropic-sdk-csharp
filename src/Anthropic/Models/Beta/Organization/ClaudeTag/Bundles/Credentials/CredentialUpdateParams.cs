using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Services.Beta.Organization.ClaudeTag.Bundles;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// Change a credential of a Bundle. It keeps its identifier. If any field is refused,
/// no field is stored. A field left out is unchanged. You must include the secret
/// if the update lets the credential match requests that it did not match before
/// or changes a setting in `auth`. A credential whose `read_only` is true is changed
/// in claude.ai.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class CredentialUpdateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public required string BundleID { get; init; }

    public string? CredentialID { get; init; }

    /// <summary>
    /// The hosts to send the credential to, as the whole list. 1 to 100 entries.
    /// An entry is a hostname, or `*.` followed by a domain.
    /// </summary>
    public IReadOnlyList<string>? AllowedHosts
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<string>>("allowed_hosts");
        }
        init
        {
            if (value == null)
            {
                this._rawBodyData.Remove("allowed_hosts");
                return;
            }

            this._rawBodyData.Set<ImmutableArray<string>?>(
                "allowed_hosts",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// How the credential authenticates. Its `type` must match the credential's.
    /// For `bearer` and `basic`, it replaces the whole object. For `gcp_service_account_key`
    /// and `oauth2_jwt_bearer`, a field left out is unchanged.
    /// </summary>
    public BetaClaudeTagBundleCredentialAuthUpdate? Auth
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BetaClaudeTagBundleCredentialAuthUpdate>(
                "auth"
            );
        }
        init
        {
            if (value == null)
            {
                this._rawBodyData.Remove("auth");
                return;
            }

            this._rawBodyData.Set("auth", value);
        }
    }

    /// <summary>
    /// A single-line name, up to 255 characters.
    /// </summary>
    public string? DisplayName
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("display_name");
        }
        init
        {
            if (value == null)
            {
                this._rawBodyData.Remove("display_name");
                return;
            }

            this._rawBodyData.Set("display_name", value);
        }
    }

    /// <summary>
    /// The starts of the paths to send the credential to, as the whole list. Up to
    /// 8 entries of up to 128 bytes, each starting with `/`. Null or an empty list
    /// allows every path.
    /// </summary>
    public IReadOnlyList<string>? PathPrefixes
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<string>>("path_prefixes");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<string>?>(
                "path_prefixes",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// This endpoint is in beta: requests must send `experimental-claude-tag-2026-10-21`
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

    public CredentialUpdateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CredentialUpdateParams(CredentialUpdateParams credentialUpdateParams)
        : base(credentialUpdateParams)
    {
        this.BundleID = credentialUpdateParams.BundleID;
        this.CredentialID = credentialUpdateParams.CredentialID;

        this._rawBodyData = new(credentialUpdateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public CredentialUpdateParams(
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
    CredentialUpdateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string bundleID,
        string credentialID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.BundleID = bundleID;
        this.CredentialID = credentialID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static CredentialUpdateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string bundleID,
        string credentialID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            bundleID,
            credentialID
        );
    }

    public override string ToString() =>
        FriendlyJsonPrinter.Redact(
            JsonSerializer.Serialize(
                FriendlyJsonPrinter.PrintValue(
                    new Dictionary<string, JsonElement>()
                    {
                        ["BundleID"] = JsonSerializer.SerializeToElement(this.BundleID),
                        ["CredentialID"] = JsonSerializer.SerializeToElement(this.CredentialID),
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
            ),
            "headers.value",
            "auth.password",
            "auth.username",
            "auth.key",
            "auth.private_key",
            "auth.token_endpoint"
        );

    public virtual bool Equals(CredentialUpdateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this.BundleID.Equals(other.BundleID)
            && (this.CredentialID?.Equals(other.CredentialID) ?? other.CredentialID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/v1/organizations/claude_tag/bundles/{0}/credentials/{1}",
                    ParamsBase.EncodePathSegment(this.BundleID, nameof(this.BundleID)),
                    ParamsBase.EncodePathSegment(this.CredentialID, nameof(this.CredentialID))
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route =>
        "/v1/organizations/claude_tag/bundles/{bundle_id}/credentials/{credential_id}";

    internal override HttpContent? BodyContent()
    {
        return ParamsBase.JsonBodyContent(this.RawBodyData);
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        CredentialService.AddDefaultHeaders(request);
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
