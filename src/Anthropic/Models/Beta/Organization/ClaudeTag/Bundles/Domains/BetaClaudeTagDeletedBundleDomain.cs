using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

/// <summary>
/// Confirms that a Bundle Domain was deleted.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagDeletedBundleDomain,
        BetaClaudeTagDeletedBundleDomainFromRaw
    >)
)]
public sealed record class BetaClaudeTagDeletedBundleDomain : JsonModel
{
    /// <summary>
    /// The identifier the Bundle Domain had.
    /// </summary>
    public required string BundleDomainID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("bundle_domain_id");
        }
        init { this._rawData.Set("bundle_domain_id", value); }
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
        _ = this.BundleDomainID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("bundle_domain_deleted")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaClaudeTagDeletedBundleDomain()
    {
        this.Type = JsonSerializer.SerializeToElement("bundle_domain_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagDeletedBundleDomain(
        BetaClaudeTagDeletedBundleDomain betaClaudeTagDeletedBundleDomain
    )
        : base(betaClaudeTagDeletedBundleDomain) { }
#pragma warning restore CS8618

    public BetaClaudeTagDeletedBundleDomain(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("bundle_domain_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagDeletedBundleDomain(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagDeletedBundleDomainFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagDeletedBundleDomain FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaClaudeTagDeletedBundleDomain(string bundleDomainID)
        : this()
    {
        this.BundleDomainID = bundleDomainID;
    }
}

class BetaClaudeTagDeletedBundleDomainFromRaw : IFromRawJson<BetaClaudeTagDeletedBundleDomain>
{
    /// <inheritdoc/>
    public BetaClaudeTagDeletedBundleDomain FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagDeletedBundleDomain.FromRawUnchecked(rawData);
}
