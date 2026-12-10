using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.MemoryStores.MemoryVersions;

/// <summary>
/// A write that an agent made through a memory tool.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockSessionActor,
        BetaManagedAgentsBedrockSessionActorFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockSessionActor : JsonModel
{
    /// <summary>
    /// ID of the session (`sesn_...`).
    /// </summary>
    public required string SessionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("session_id");
        }
        init { this._rawData.Set("session_id", value); }
    }

    /// <summary>
    /// ID of the thread whose agent made the call (`sthr_...`).
    /// </summary>
    public required string SessionThreadID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("session_thread_id");
        }
        init { this._rawData.Set("session_thread_id", value); }
    }

    /// <summary>
    /// The `id` of the call's `agent.tool_use` event (`sevt_...`).
    /// </summary>
    public required string ToolUseID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("tool_use_id");
        }
        init { this._rawData.Set("tool_use_id", value); }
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
        _ = this.SessionID;
        _ = this.SessionThreadID;
        _ = this.ToolUseID;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("session_actor")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsBedrockSessionActor()
    {
        this.Type = JsonSerializer.SerializeToElement("session_actor");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockSessionActor(
        BetaManagedAgentsBedrockSessionActor betaManagedAgentsBedrockSessionActor
    )
        : base(betaManagedAgentsBedrockSessionActor) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockSessionActor(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("session_actor");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockSessionActor(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockSessionActorFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockSessionActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockSessionActorFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockSessionActor>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockSessionActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockSessionActor.FromRawUnchecked(rawData);
}
