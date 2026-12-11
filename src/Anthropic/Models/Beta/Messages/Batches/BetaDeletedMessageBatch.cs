using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages.Batches;

[JsonConverter(typeof(JsonModelConverter<BetaDeletedMessageBatch, BetaDeletedMessageBatchFromRaw>))]
public sealed record class BetaDeletedMessageBatch : JsonModel
{
    /// <summary>
    /// ID of the Message Batch.
    /// </summary>
    [Obsolete("Use `message_batch_id` instead; `id` always has the same value.")]
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// ID of the Message Batch.
    /// </summary>
    public required string MessageBatchID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("message_batch_id");
        }
        init { this._rawData.Set("message_batch_id", value); }
    }

    /// <summary>
    /// Deleted object type.
    ///
    /// <para>For Message Batches, this is always `"message_batch_deleted"`.</para>
    /// </summary>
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
        _ = this.ID;
        _ = this.MessageBatchID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("message_batch_deleted")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    [Obsolete("Required properties are deprecated: id")]
    public BetaDeletedMessageBatch()
    {
        this.Type = JsonSerializer.SerializeToElement("message_batch_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    [Obsolete("Required properties are deprecated: id")]
    public BetaDeletedMessageBatch(BetaDeletedMessageBatch betaDeletedMessageBatch)
        : base(betaDeletedMessageBatch) { }
#pragma warning restore CS8618

    [Obsolete("Required properties are deprecated: id")]
    public BetaDeletedMessageBatch(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("message_batch_deleted");
    }

#pragma warning disable CS8618
    [Obsolete("Required properties are deprecated: id")]
    [SetsRequiredMembers]
    BetaDeletedMessageBatch(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaDeletedMessageBatchFromRaw.FromRawUnchecked"/>
    public static BetaDeletedMessageBatch FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaDeletedMessageBatchFromRaw : IFromRawJson<BetaDeletedMessageBatch>
{
    /// <inheritdoc/>
    public BetaDeletedMessageBatch FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaDeletedMessageBatch.FromRawUnchecked(rawData);
}
