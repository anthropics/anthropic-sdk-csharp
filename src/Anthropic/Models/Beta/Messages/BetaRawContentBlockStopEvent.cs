using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

[JsonConverter(
    typeof(JsonModelConverter<BetaRawContentBlockStopEvent, BetaRawContentBlockStopEventFromRaw>)
)]
public sealed record class BetaRawContentBlockStopEvent : JsonModel
{
    public required long Index
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("index");
        }
        init { this._rawData.Set("index", value); }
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
    /// `true` when the block is left out of `content`, because the response stopped
    /// or a fallback model took over before the block was complete. A `fallback`
    /// block that follows has the same `index`. Do not run an incomplete `tool_use`
    /// block, or parse the input of an incomplete `tool_use`, `server_tool_use` or
    /// `mcp_tool_use` block. `false` when the block is in `content`.
    /// </summary>
    public bool? Incomplete
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("incomplete");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("incomplete");
                return;
            }

            this._rawData.Set("incomplete", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Index;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("content_block_stop")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Incomplete;
    }

    public BetaRawContentBlockStopEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("content_block_stop");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaRawContentBlockStopEvent(BetaRawContentBlockStopEvent betaRawContentBlockStopEvent)
        : base(betaRawContentBlockStopEvent) { }
#pragma warning restore CS8618

    public BetaRawContentBlockStopEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("content_block_stop");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaRawContentBlockStopEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaRawContentBlockStopEventFromRaw.FromRawUnchecked"/>
    public static BetaRawContentBlockStopEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaRawContentBlockStopEvent(long index)
        : this()
    {
        this.Index = index;
    }
}

class BetaRawContentBlockStopEventFromRaw : IFromRawJson<BetaRawContentBlockStopEvent>
{
    /// <inheritdoc/>
    public BetaRawContentBlockStopEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaRawContentBlockStopEvent.FromRawUnchecked(rawData);
}
