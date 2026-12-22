using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// Send an access token that Claude Tag gets with a signed JWT (RFC 7523). A field
/// left out is unchanged.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate,
        BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdateFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate : JsonModel
{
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
    /// The JWT's `aud` claim.
    /// </summary>
    public string? Audience
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("audience");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("audience");
                return;
            }

            this._rawData.Set("audience", value);
        }
    }

    /// <summary>
    /// The JWT's `iss` claim.
    /// </summary>
    public string? Issuer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("issuer");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("issuer");
                return;
            }

            this._rawData.Set("issuer", value);
        }
    }

    /// <summary>
    /// How many seconds each JWT is valid, 1 to 3,600. Null resets it to 300.
    /// </summary>
    public int? JwtLifetimeSeconds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("jwt_lifetime_seconds");
        }
        init { this._rawData.Set("jwt_lifetime_seconds", value); }
    }

    /// <summary>
    /// An unencrypted RSA private key in PEM format. Required when the update changes
    /// another field of `auth` or lets the credential match requests that it did
    /// not match before. A new key sent alone keeps the current `token_endpoint`,
    /// so check that URL first. Never returned.
    /// </summary>
    public string? PrivateKey
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("private_key");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("private_key");
                return;
            }

            this._rawData.Set("private_key", value);
        }
    }

    /// <summary>
    /// The JWT's `scope` claim. Null sends none.
    /// </summary>
    public string? Scope
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("scope");
        }
        init { this._rawData.Set("scope", value); }
    }

    /// <summary>
    /// The JWT's `sub` claim. Null sends none.
    /// </summary>
    public string? Subject
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("subject");
        }
        init { this._rawData.Set("subject", value); }
    }

    /// <summary>
    /// The HTTPS URL that exchanges the JWT for an access token.
    /// </summary>
    public string? TokenEndpoint
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("token_endpoint");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("token_endpoint");
                return;
            }

            this._rawData.Set("token_endpoint", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("oauth2_jwt_bearer")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Audience;
        _ = this.Issuer;
        _ = this.JwtLifetimeSeconds;
        _ = this.PrivateKey;
        _ = this.Scope;
        _ = this.Subject;
        _ = this.TokenEndpoint;
    }

    internal override string Redact(string json) =>
        FriendlyJsonPrinter.Redact(json, "private_key", "token_endpoint");

    public BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate()
    {
        this.Type = JsonSerializer.SerializeToElement("oauth2_jwt_bearer");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate(
        BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate betaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate
    )
        : base(betaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("oauth2_jwt_bearer");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdateFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdateFromRaw
    : IFromRawJson<BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate.FromRawUnchecked(rawData);
}
