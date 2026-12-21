using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// A header for a credential to send.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleCredentialHeaderParam,
        BetaClaudeTagBundleCredentialHeaderParamFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleCredentialHeaderParam : JsonModel
{
    /// <summary>
    /// An HTTP header name, up to 128 bytes.
    /// </summary>
    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// The header's whole value, with any scheme, as in `Bearer sk_...`. Up to 8,192
    /// bytes. Never returned.
    /// </summary>
    public required string Value
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("value");
        }
        init { this._rawData.Set("value", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Name;
        _ = this.Value;
    }

    internal override string Redact(string json) => FriendlyJsonPrinter.Redact(json, "value");

    public BetaClaudeTagBundleCredentialHeaderParam() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredentialHeaderParam(
        BetaClaudeTagBundleCredentialHeaderParam betaClaudeTagBundleCredentialHeaderParam
    )
        : base(betaClaudeTagBundleCredentialHeaderParam) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleCredentialHeaderParam(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleCredentialHeaderParam(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleCredentialHeaderParamFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleCredentialHeaderParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleCredentialHeaderParamFromRaw
    : IFromRawJson<BetaClaudeTagBundleCredentialHeaderParam>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleCredentialHeaderParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleCredentialHeaderParam.FromRawUnchecked(rawData);
}
