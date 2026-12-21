using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// A secret a Bundle holds for an outside service. Claude Tag adds it to the requests
/// that a session sends to that service, and does not give it to the session.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaClaudeTagBundleCredential, BetaClaudeTagBundleCredentialFromRaw>)
)]
public sealed record class BetaClaudeTagBundleCredential : JsonModel
{
    /// <summary>
    /// The credential's identifier. Starts with `apc_`.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// The hosts the credential is sent to. An entry is a hostname, or `*.` followed
    /// by a domain, which covers the hosts under that domain and not the domain itself.
    /// Never empty.
    /// </summary>
    public required IReadOnlyList<string> AllowedHosts
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("allowed_hosts");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "allowed_hosts",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// How the credential authenticates.
    /// </summary>
    public required BetaClaudeTagBundleCredentialAuth Auth
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaClaudeTagBundleCredentialAuth>("auth");
        }
        init { this._rawData.Set("auth", value); }
    }

    /// <summary>
    /// The Bundle's identifier. Starts with `capp_`.
    /// </summary>
    public required string BundleID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("bundle_id");
        }
        init { this._rawData.Set("bundle_id", value); }
    }

    /// <summary>
    /// Time the credential was created.
    /// </summary>
    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// The credential's name. Always set.
    /// </summary>
    public required string DisplayName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("display_name");
        }
        init { this._rawData.Set("display_name", value); }
    }

    /// <summary>
    /// Time the credential was last sent. Null when it never was. It can trail the
    /// last use.
    /// </summary>
    public required DateTimeOffset? LastUsedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("last_used_at");
        }
        init { this._rawData.Set("last_used_at", value); }
    }

    /// <summary>
    /// The starts of the paths the credential is sent to. Empty when every path
    /// is allowed. Null when `read_only` is true.
    /// </summary>
    public required IReadOnlyList<string>? PathPrefixes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("path_prefixes");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>?>(
                "path_prefixes",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// True when this API cannot update or delete the credential. A person changes
    /// it in claude.ai.
    /// </summary>
    public required bool ReadOnly
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("read_only");
        }
        init { this._rawData.Set("read_only", value); }
    }

    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Time of the last change to the credential.
    /// </summary>
    public required DateTimeOffset UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.AllowedHosts;
        this.Auth.Validate();
        _ = this.BundleID;
        _ = this.CreatedAt;
        _ = this.DisplayName;
        _ = this.LastUsedAt;
        _ = this.PathPrefixes;
        _ = this.ReadOnly;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("bundle_credential")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.UpdatedAt;
    }

    internal override string Redact(string json) =>
        FriendlyJsonPrinter.Redact(json, "auth.token_endpoint");

    public BetaClaudeTagBundleCredential()
    {
        this.Type = JsonSerializer.SerializeToElement("bundle_credential");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredential(
        BetaClaudeTagBundleCredential betaClaudeTagBundleCredential
    )
        : base(betaClaudeTagBundleCredential) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleCredential(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("bundle_credential");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleCredential(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleCredentialFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleCredential FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleCredentialFromRaw : IFromRawJson<BetaClaudeTagBundleCredential>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleCredential FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleCredential.FromRawUnchecked(rawData);
}
