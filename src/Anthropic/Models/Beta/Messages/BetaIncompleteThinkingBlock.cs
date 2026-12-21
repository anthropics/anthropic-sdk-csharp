using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

[JsonConverter(
    typeof(JsonModelConverter<BetaIncompleteThinkingBlock, BetaIncompleteThinkingBlockFromRaw>)
)]
public sealed record class BetaIncompleteThinkingBlock : JsonModel
{
    public required string Thinking
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("thinking");
        }
        init { this._rawData.Set("thinking", value); }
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
        _ = this.Thinking;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("incomplete_thinking")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaIncompleteThinkingBlock()
    {
        this.Type = JsonSerializer.SerializeToElement("incomplete_thinking");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaIncompleteThinkingBlock(BetaIncompleteThinkingBlock betaIncompleteThinkingBlock)
        : base(betaIncompleteThinkingBlock) { }
#pragma warning restore CS8618

    public BetaIncompleteThinkingBlock(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("incomplete_thinking");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaIncompleteThinkingBlock(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaIncompleteThinkingBlockFromRaw.FromRawUnchecked"/>
    public static BetaIncompleteThinkingBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaIncompleteThinkingBlock(string thinking)
        : this()
    {
        this.Thinking = thinking;
    }
}

class BetaIncompleteThinkingBlockFromRaw : IFromRawJson<BetaIncompleteThinkingBlock>
{
    /// <inheritdoc/>
    public BetaIncompleteThinkingBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaIncompleteThinkingBlock.FromRawUnchecked(rawData);
}
