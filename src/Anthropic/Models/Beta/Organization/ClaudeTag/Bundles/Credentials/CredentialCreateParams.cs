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
/// Add a credential to a Bundle. Sessions that use the Bundle can then reach the
/// credential's hosts and paths with any HTTP method. Claude Tag adds the credential
/// to those requests. In an Anthropic-hosted environment, this does not apply to
/// Claude's fetch tool or to API requests and Git operations on GitHub. The secret
/// is not tried against the service, and no response returns it. The request can
/// be sent again after a timeout or a 5xx: it returns 409 if the credential was stored.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class CredentialCreateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? BundleID { get; init; }

    /// <summary>
    /// The hosts to send the credential to. 1 to 100 entries. An entry is a hostname,
    /// or `*.` followed by a domain.
    /// </summary>
    public required IReadOnlyList<string> AllowedHosts
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullStruct<ImmutableArray<string>>("allowed_hosts");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<string>>(
                "allowed_hosts",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// How the credential authenticates.
    /// </summary>
    public required BetaClaudeTagBundleCredentialAuthParam Auth
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<BetaClaudeTagBundleCredentialAuthParam>(
                "auth"
            );
        }
        init { this._rawBodyData.Set("auth", value); }
    }

    /// <summary>
    /// A single-line name, up to 255 characters.
    /// </summary>
    public required string DisplayName
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("display_name");
        }
        init { this._rawBodyData.Set("display_name", value); }
    }

    /// <summary>
    /// The starts of the paths to send the credential to. Up to 8 entries of up
    /// to 128 bytes, each starting with `/`. Null or an empty list allows every path.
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

    public CredentialCreateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CredentialCreateParams(CredentialCreateParams credentialCreateParams)
        : base(credentialCreateParams)
    {
        this.BundleID = credentialCreateParams.BundleID;

        this._rawBodyData = new(credentialCreateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public CredentialCreateParams(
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
    CredentialCreateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string bundleID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.BundleID = bundleID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static CredentialCreateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string bundleID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            bundleID
        );
    }

    public override string ToString() =>
        FriendlyJsonPrinter.Redact(
            JsonSerializer.Serialize(
                FriendlyJsonPrinter.PrintValue(
                    new Dictionary<string, JsonElement>()
                    {
                        ["BundleID"] = JsonSerializer.SerializeToElement(this.BundleID),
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

    public virtual bool Equals(CredentialCreateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.BundleID?.Equals(other.BundleID) ?? other.BundleID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/v1/organizations/claude_tag/bundles/{0}/credentials",
                    ParamsBase.EncodePathSegment(this.BundleID, nameof(this.BundleID))
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route =>
        "/v1/organizations/claude_tag/bundles/{bundle_id}/credentials";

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
