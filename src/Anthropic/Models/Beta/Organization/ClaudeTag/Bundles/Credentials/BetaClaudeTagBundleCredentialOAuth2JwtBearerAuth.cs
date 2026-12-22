using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// An access token that Claude Tag gets with a signed JWT (RFC 7523).
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth,
        BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth : JsonModel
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
    /// How many seconds each JWT is valid.
    /// </summary>
    public required int JwtLifetimeSeconds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("jwt_lifetime_seconds");
        }
        init { this._rawData.Set("jwt_lifetime_seconds", value); }
    }

    /// <summary>
    /// The JWT's `scope` claim. Null when it has none.
    /// </summary>
    public required string? Scope
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("scope");
        }
        init { this._rawData.Set("scope", value); }
    }

    /// <summary>
    /// The JWT's `sub` claim. Null when it has none.
    /// </summary>
    public required string? Subject
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("subject");
        }
        init { this._rawData.Set("subject", value); }
    }

    /// <summary>
    /// The URL that exchanges the JWT for an access token.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Audience;
        _ = this.Issuer;
        _ = this.JwtLifetimeSeconds;
        _ = this.Scope;
        _ = this.Subject;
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
    }

    internal override string Redact(string json) =>
        FriendlyJsonPrinter.Redact(json, "token_endpoint");

    public BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth()
    {
        this.Type = JsonSerializer.SerializeToElement("oauth2_jwt_bearer");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth(
        BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth betaClaudeTagBundleCredentialOAuth2JwtBearerAuth
    )
        : base(betaClaudeTagBundleCredentialOAuth2JwtBearerAuth) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("oauth2_jwt_bearer");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthFromRaw
    : IFromRawJson<BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth.FromRawUnchecked(rawData);
}
