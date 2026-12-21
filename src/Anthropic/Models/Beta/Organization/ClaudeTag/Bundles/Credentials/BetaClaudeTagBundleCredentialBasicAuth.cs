using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// The credential sends a username and password by HTTP Basic authentication. Neither
/// is returned.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleCredentialBasicAuth,
        BetaClaudeTagBundleCredentialBasicAuthFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleCredentialBasicAuth : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("basic")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaClaudeTagBundleCredentialBasicAuth()
    {
        this.Type = JsonSerializer.SerializeToElement("basic");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredentialBasicAuth(
        BetaClaudeTagBundleCredentialBasicAuth betaClaudeTagBundleCredentialBasicAuth
    )
        : base(betaClaudeTagBundleCredentialBasicAuth) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleCredentialBasicAuth(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("basic");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleCredentialBasicAuth(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleCredentialBasicAuthFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleCredentialBasicAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleCredentialBasicAuthFromRaw
    : IFromRawJson<BetaClaudeTagBundleCredentialBasicAuth>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleCredentialBasicAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleCredentialBasicAuth.FromRawUnchecked(rawData);
}
