using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// A credential of the type `oauth2_client_credentials`, which is managed in claude.ai.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth,
        BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuthFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth : JsonModel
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
                JsonSerializer.SerializeToElement("oauth2_client_credentials")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth()
    {
        this.Type = JsonSerializer.SerializeToElement("oauth2_client_credentials");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth(
        BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth betaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth
    )
        : base(betaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("oauth2_client_credentials");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuthFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuthFromRaw
    : IFromRawJson<BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth.FromRawUnchecked(rawData);
}
