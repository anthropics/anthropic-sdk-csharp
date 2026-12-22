using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

/// <summary>
/// Let the requests through.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleDomainAllow,
        BetaClaudeTagBundleDomainAllowFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleDomainAllow : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("allow")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaClaudeTagBundleDomainAllow()
    {
        this.Type = JsonSerializer.SerializeToElement("allow");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleDomainAllow(
        BetaClaudeTagBundleDomainAllow betaClaudeTagBundleDomainAllow
    )
        : base(betaClaudeTagBundleDomainAllow) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleDomainAllow(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("allow");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleDomainAllow(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleDomainAllowFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleDomainAllow FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleDomainAllowFromRaw : IFromRawJson<BetaClaudeTagBundleDomainAllow>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleDomainAllow FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleDomainAllow.FromRawUnchecked(rawData);
}
