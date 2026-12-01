using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Sessions.Threads;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Threads;

/// <summary>
/// An execution thread within a `session` on Amazon Bedrock. Each session has one
/// primary thread plus zero or more child threads.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockSessionThread,
        BetaManagedAgentsBedrockSessionThreadFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockSessionThread : JsonModel
{
    /// <summary>
    /// Unique identifier for this thread.
    /// </summary>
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
    /// Resolved agent definition for this thread. Snapshot of the agent at thread
    /// creation time.
    /// </summary>
    public required BetaManagedAgentsBedrockSessionThreadAgentEntry Agent
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsBedrockSessionThreadAgentEntry>(
                "agent"
            );
        }
        init { this._rawData.Set("agent", value); }
    }

    /// <summary>
    /// When the thread was archived. Null if not archived.
    /// </summary>
    public required DateTimeOffset? ArchivedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("archived_at");
        }
        init { this._rawData.Set("archived_at", value); }
    }

    /// <summary>
    /// When the thread was created.
    /// </summary>
    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// Parent thread that spawned this thread. Null for the primary thread.
    /// </summary>
    public required string? ParentThreadID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("parent_thread_id");
        }
        init { this._rawData.Set("parent_thread_id", value); }
    }

    /// <summary>
    /// The session this thread belongs to.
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
    /// Timing statistics for this thread. Null until the thread first runs.
    /// </summary>
    public required BetaManagedAgentsSessionThreadStats? Stats
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsSessionThreadStats>("stats");
        }
        init { this._rawData.Set("stats", value); }
    }

    /// <summary>
    /// Current execution status of the thread.
    /// </summary>
    public required ApiEnum<string, BetaManagedAgentsSessionThreadStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, BetaManagedAgentsSessionThreadStatus>
            >("status");
        }
        init { this._rawData.Set("status", value); }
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
    /// When the thread was last updated.
    /// </summary>
    public required DateTimeOffset UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <summary>
    /// Cumulative token usage for this thread. Null until the thread first runs.
    /// </summary>
    public required BetaManagedAgentsSessionThreadUsage? Usage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsSessionThreadUsage>("usage");
        }
        init { this._rawData.Set("usage", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.Agent.Validate();
        _ = this.ArchivedAt;
        _ = this.CreatedAt;
        _ = this.ParentThreadID;
        _ = this.SessionID;
        this.Stats?.Validate();
        this.Status.Validate();
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("session_thread")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.UpdatedAt;
        this.Usage?.Validate();
    }

    public BetaManagedAgentsBedrockSessionThread()
    {
        this.Type = JsonSerializer.SerializeToElement("session_thread");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockSessionThread(
        BetaManagedAgentsBedrockSessionThread betaManagedAgentsBedrockSessionThread
    )
        : base(betaManagedAgentsBedrockSessionThread) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockSessionThread(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("session_thread");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockSessionThread(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockSessionThreadFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockSessionThread FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockSessionThreadFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockSessionThread>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockSessionThread FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockSessionThread.FromRawUnchecked(rawData);
}
