using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// A header a credential sends.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleCredentialHeader,
        BetaClaudeTagBundleCredentialHeaderFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleCredentialHeader : JsonModel
{
    /// <summary>
    /// The header's name.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Name;
    }

    public BetaClaudeTagBundleCredentialHeader() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredentialHeader(
        BetaClaudeTagBundleCredentialHeader betaClaudeTagBundleCredentialHeader
    )
        : base(betaClaudeTagBundleCredentialHeader) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleCredentialHeader(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleCredentialHeader(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleCredentialHeaderFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleCredentialHeader FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredentialHeader(string name)
        : this()
    {
        this.Name = name;
    }
}

class BetaClaudeTagBundleCredentialHeaderFromRaw : IFromRawJson<BetaClaudeTagBundleCredentialHeader>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleCredentialHeader FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleCredentialHeader.FromRawUnchecked(rawData);
}
