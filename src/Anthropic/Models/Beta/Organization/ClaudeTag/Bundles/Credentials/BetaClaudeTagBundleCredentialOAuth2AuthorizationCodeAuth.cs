using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// A credential of the type `oauth2_authorization_code`, which is managed in claude.ai.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth,
        BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuthFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth : JsonModel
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

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("oauth2_authorization_code")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth()
    {
        this.Type = JsonSerializer.SerializeToElement("oauth2_authorization_code");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth(
        BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth betaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth
    )
        : base(betaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("oauth2_authorization_code");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuthFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuthFromRaw
    : IFromRawJson<BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth.FromRawUnchecked(rawData);
}
