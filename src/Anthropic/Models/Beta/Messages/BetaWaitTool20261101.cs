using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// The tool that the model calls when it has nothing to do until a running tool
/// call has a result.
///
/// <para>Declare it from the first request of a conversation, so that `tools` does
/// not change midway. A request must declare it once `messages` holds a `tool_result`
/// whose `status` is `running`, or a later result for the same call.</para>
///
/// <para>The API does not wait. After a `wait` call, send your next request when
/// a result is ready, or when any `timeout_seconds` in the `wait` call's input or
/// your `max_wait_seconds` has passed. In that request, answer the `wait` call with
/// a `tool_result` of its own, and send each ready result as a `tool_result` with
/// the `tool_use_id` of the call that it belongs to.</para>
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaWaitTool20261101, BetaWaitTool20261101FromRaw>))]
public sealed record class BetaWaitTool20261101 : JsonModel
{
    /// <summary>
    /// Name of the tool.
    ///
    /// <para>This is how the tool will be called by the model and in `tool_use` blocks.</para>
    /// </summary>
    public JsonElement Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("name");
        }
        init { this._rawData.Set("name", value); }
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
    /// Create a cache control breakpoint at this content block.
    /// </summary>
    public BetaCacheControlEphemeral? CacheControl
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaCacheControlEphemeral>("cache_control");
        }
        init { this._rawData.Set("cache_control", value); }
    }

    /// <summary>
    /// The longest that one wait may last, in seconds. The model is told this limit.
    /// The API does not enforce it, so your code must end the wait.
    /// </summary>
    public long? MaxWaitSeconds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("max_wait_seconds");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("max_wait_seconds");
                return;
            }

            this._rawData.Set("max_wait_seconds", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Name, JsonSerializer.SerializeToElement("wait")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("wait_20261101")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        this.CacheControl?.Validate();
        _ = this.MaxWaitSeconds;
    }

    public BetaWaitTool20261101()
    {
        this.Name = JsonSerializer.SerializeToElement("wait");
        this.Type = JsonSerializer.SerializeToElement("wait_20261101");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaWaitTool20261101(BetaWaitTool20261101 betaWaitTool20261101)
        : base(betaWaitTool20261101) { }
#pragma warning restore CS8618

    public BetaWaitTool20261101(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Name = JsonSerializer.SerializeToElement("wait");
        this.Type = JsonSerializer.SerializeToElement("wait_20261101");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaWaitTool20261101(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaWaitTool20261101FromRaw.FromRawUnchecked"/>
    public static BetaWaitTool20261101 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaWaitTool20261101FromRaw : IFromRawJson<BetaWaitTool20261101>
{
    /// <inheritdoc/>
    public BetaWaitTool20261101 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaWaitTool20261101.FromRawUnchecked(rawData);
}
