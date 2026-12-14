using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// Document content, specified directly as base64 data or as text. Amazon Bedrock
/// does not take a document by URL or by file ID. A base64 document must be a PDF,
/// with `media_type` set to `application/pdf`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockDocumentBlock,
        BetaManagedAgentsBedrockDocumentBlockFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockDocumentBlock : JsonModel
{
    /// <summary>
    /// The source of the document data.
    /// </summary>
    public required BetaManagedAgentsBedrockDocumentSource Source
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsBedrockDocumentSource>("source");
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

    /// <summary>
    /// Additional context about the document for the model.
    /// </summary>
    public string? Context
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("context");
        }
        init { this._rawData.Set("context", value); }
    }

    /// <summary>
    /// The title of the document.
    /// </summary>
    public string? Title
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("title");
        }
        init { this._rawData.Set("title", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Source.Validate();
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("document")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Context;
        _ = this.Title;
    }

    public BetaManagedAgentsBedrockDocumentBlock()
    {
        this.Type = JsonSerializer.SerializeToElement("document");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockDocumentBlock(
        BetaManagedAgentsBedrockDocumentBlock betaManagedAgentsBedrockDocumentBlock
    )
        : base(betaManagedAgentsBedrockDocumentBlock) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockDocumentBlock(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("document");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockDocumentBlock(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockDocumentBlockFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockDocumentBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockDocumentBlock(BetaManagedAgentsBedrockDocumentSource source)
        : this()
    {
        this.Source = source;
    }
}

class BetaManagedAgentsBedrockDocumentBlockFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockDocumentBlock>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockDocumentBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockDocumentBlock.FromRawUnchecked(rawData);
}
