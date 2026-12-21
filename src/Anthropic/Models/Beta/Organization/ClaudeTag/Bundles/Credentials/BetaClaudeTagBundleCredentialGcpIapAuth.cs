using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// A credential of the type `gcp_iap`, which is managed in claude.ai.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleCredentialGcpIapAuth,
        BetaClaudeTagBundleCredentialGcpIapAuthFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleCredentialGcpIapAuth : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("gcp_iap")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaClaudeTagBundleCredentialGcpIapAuth()
    {
        this.Type = JsonSerializer.SerializeToElement("gcp_iap");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredentialGcpIapAuth(
        BetaClaudeTagBundleCredentialGcpIapAuth betaClaudeTagBundleCredentialGcpIapAuth
    )
        : base(betaClaudeTagBundleCredentialGcpIapAuth) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleCredentialGcpIapAuth(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("gcp_iap");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleCredentialGcpIapAuth(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleCredentialGcpIapAuthFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleCredentialGcpIapAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleCredentialGcpIapAuthFromRaw
    : IFromRawJson<BetaClaudeTagBundleCredentialGcpIapAuth>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleCredentialGcpIapAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleCredentialGcpIapAuth.FromRawUnchecked(rawData);
}
