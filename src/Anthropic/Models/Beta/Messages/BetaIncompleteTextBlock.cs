using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

[JsonConverter(typeof(JsonModelConverter<BetaIncompleteTextBlock, BetaIncompleteTextBlockFromRaw>))]
public sealed record class BetaIncompleteTextBlock : JsonModel
{
    public required IReadOnlyList<BetaTextCitation>? Citations
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<BetaTextCitation>>("citations");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaTextCitation>?>(
                "citations",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required string Text
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("text");
        }
        init { this._rawData.Set("text", value); }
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
        foreach (var item in this.Citations ?? [])
        {
            item.Validate();
        }
        _ = this.Text;
        if (
            !JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("incomplete_text"))
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaIncompleteTextBlock()
    {
        this.Type = JsonSerializer.SerializeToElement("incomplete_text");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaIncompleteTextBlock(BetaIncompleteTextBlock betaIncompleteTextBlock)
        : base(betaIncompleteTextBlock) { }
#pragma warning restore CS8618

    public BetaIncompleteTextBlock(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("incomplete_text");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaIncompleteTextBlock(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaIncompleteTextBlockFromRaw.FromRawUnchecked"/>
    public static BetaIncompleteTextBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaIncompleteTextBlockFromRaw : IFromRawJson<BetaIncompleteTextBlock>
{
    /// <inheritdoc/>
    public BetaIncompleteTextBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaIncompleteTextBlock.FromRawUnchecked(rawData);
}
