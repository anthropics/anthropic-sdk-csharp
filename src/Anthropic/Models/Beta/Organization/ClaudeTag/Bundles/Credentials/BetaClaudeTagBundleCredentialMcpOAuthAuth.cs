using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// A credential of the type `mcp_oauth`, which is managed in claude.ai.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleCredentialMcpOAuthAuth,
        BetaClaudeTagBundleCredentialMcpOAuthAuthFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleCredentialMcpOAuthAuth : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("mcp_oauth")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaClaudeTagBundleCredentialMcpOAuthAuth()
    {
        this.Type = JsonSerializer.SerializeToElement("mcp_oauth");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredentialMcpOAuthAuth(
        BetaClaudeTagBundleCredentialMcpOAuthAuth betaClaudeTagBundleCredentialMcpOAuthAuth
    )
        : base(betaClaudeTagBundleCredentialMcpOAuthAuth) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleCredentialMcpOAuthAuth(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("mcp_oauth");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleCredentialMcpOAuthAuth(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleCredentialMcpOAuthAuthFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleCredentialMcpOAuthAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleCredentialMcpOAuthAuthFromRaw
    : IFromRawJson<BetaClaudeTagBundleCredentialMcpOAuthAuth>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleCredentialMcpOAuthAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleCredentialMcpOAuthAuth.FromRawUnchecked(rawData);
}
