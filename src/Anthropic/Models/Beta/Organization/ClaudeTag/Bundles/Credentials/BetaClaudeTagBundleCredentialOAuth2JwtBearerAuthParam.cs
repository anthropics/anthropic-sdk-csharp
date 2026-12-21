using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// Send an access token that Claude Tag gets with a signed JWT (RFC 7523).
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam,
        BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParamFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam : JsonModel
{
    /// <summary>
    /// The JWT's `aud` claim.
    /// </summary>
    public required string Audience
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("audience");
        }
        init { this._rawData.Set("audience", value); }
    }

    /// <summary>
    /// The JWT's `iss` claim.
    /// </summary>
    public required string Issuer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("issuer");
        }
        init { this._rawData.Set("issuer", value); }
    }

    /// <summary>
    /// An unencrypted RSA private key in PEM format. Never returned.
    /// </summary>
    public required string PrivateKey
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("private_key");
        }
        init { this._rawData.Set("private_key", value); }
    }

    /// <summary>
    /// The HTTPS URL that exchanges the JWT for an access token.
    /// </summary>
    public required string TokenEndpoint
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("token_endpoint");
        }
        init { this._rawData.Set("token_endpoint", value); }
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
    /// How many seconds each JWT is valid, 1 to 3,600. Defaults to 300.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Audience;
        _ = this.Issuer;
        _ = this.PrivateKey;
        _ = this.TokenEndpoint;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("oauth2_jwt_bearer")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.JwtLifetimeSeconds;
        _ = this.Scope;
        _ = this.Subject;
    }

    internal override string Redact(string json) =>
        FriendlyJsonPrinter.Redact(json, "private_key", "token_endpoint");

    public BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam()
    {
        this.Type = JsonSerializer.SerializeToElement("oauth2_jwt_bearer");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam(
        BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam betaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam
    )
        : base(betaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("oauth2_jwt_bearer");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParamFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParamFromRaw
    : IFromRawJson<BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam.FromRawUnchecked(rawData);
}
