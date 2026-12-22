using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

/// <summary>
/// Refuse the requests.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleDomainBlock,
        BetaClaudeTagBundleDomainBlockFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleDomainBlock : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("block")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaClaudeTagBundleDomainBlock()
    {
        this.Type = JsonSerializer.SerializeToElement("block");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleDomainBlock(
        BetaClaudeTagBundleDomainBlock betaClaudeTagBundleDomainBlock
    )
        : base(betaClaudeTagBundleDomainBlock) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleDomainBlock(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("block");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleDomainBlock(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleDomainBlockFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleDomainBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleDomainBlockFromRaw : IFromRawJson<BetaClaudeTagBundleDomainBlock>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleDomainBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleDomainBlock.FromRawUnchecked(rawData);
}
