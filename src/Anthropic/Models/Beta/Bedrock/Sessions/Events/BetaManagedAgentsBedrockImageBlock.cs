using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// Image content, specified directly as base64 data. Amazon Bedrock does not take
/// an image by URL or by file ID.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockImageBlock,
        BetaManagedAgentsBedrockImageBlockFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockImageBlock : JsonModel
{
    /// <summary>
    /// The source of the image data.
    /// </summary>
    public required BetaManagedAgentsBedrockImageSource Source
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsBedrockImageSource>("source");
        }
        init { this._rawData.Set("source", value); }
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
        this.Source.Validate();
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("image")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsBedrockImageBlock()
    {
        this.Type = JsonSerializer.SerializeToElement("image");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockImageBlock(
        BetaManagedAgentsBedrockImageBlock betaManagedAgentsBedrockImageBlock
    )
        : base(betaManagedAgentsBedrockImageBlock) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockImageBlock(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("image");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockImageBlock(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockImageBlockFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockImageBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockImageBlock(BetaManagedAgentsBedrockImageSource source)
        : this()
    {
        this.Source = source;
    }
}

class BetaManagedAgentsBedrockImageBlockFromRaw : IFromRawJson<BetaManagedAgentsBedrockImageBlock>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockImageBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockImageBlock.FromRawUnchecked(rawData);
}
