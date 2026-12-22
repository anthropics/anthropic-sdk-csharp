using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// A credential of the type `anthropic_oidc`, which is managed in claude.ai.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleCredentialAnthropicOidcAuth,
        BetaClaudeTagBundleCredentialAnthropicOidcAuthFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleCredentialAnthropicOidcAuth : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("anthropic_oidc")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaClaudeTagBundleCredentialAnthropicOidcAuth()
    {
        this.Type = JsonSerializer.SerializeToElement("anthropic_oidc");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredentialAnthropicOidcAuth(
        BetaClaudeTagBundleCredentialAnthropicOidcAuth betaClaudeTagBundleCredentialAnthropicOidcAuth
    )
        : base(betaClaudeTagBundleCredentialAnthropicOidcAuth) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleCredentialAnthropicOidcAuth(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("anthropic_oidc");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleCredentialAnthropicOidcAuth(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleCredentialAnthropicOidcAuthFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleCredentialAnthropicOidcAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleCredentialAnthropicOidcAuthFromRaw
    : IFromRawJson<BetaClaudeTagBundleCredentialAnthropicOidcAuth>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleCredentialAnthropicOidcAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleCredentialAnthropicOidcAuth.FromRawUnchecked(rawData);
}
