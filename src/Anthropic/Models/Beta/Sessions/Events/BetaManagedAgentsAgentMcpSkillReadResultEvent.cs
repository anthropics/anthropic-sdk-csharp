using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions.Events;

/// <summary>
/// Event representing the result of reading one file of a skill from an MCP server.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsAgentMcpSkillReadResultEvent,
        BetaManagedAgentsAgentMcpSkillReadResultEventFromRaw
    >)
)]
public sealed record class BetaManagedAgentsAgentMcpSkillReadResultEvent : JsonModel
{
    /// <summary>
    /// Unique identifier for this event.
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
    /// What the model received from the read, or why the read failed or was denied.
    /// </summary>
    public required IReadOnlyList<BetaManagedAgentsMcpSkillReadContent> Content
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaManagedAgentsMcpSkillReadContent>
            >("content");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsMcpSkillReadContent>>(
                "content",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// True if the read failed or was denied.
    /// </summary>
    public required bool IsError
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_error");
        }
        init { this._rawData.Set("is_error", value); }
    }

    /// <summary>
    /// The id of the `agent.mcp_skill_read` event this result corresponds to.
    /// </summary>
    public required string McpSkillReadID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("mcp_skill_read_id");
        }
        init { this._rawData.Set("mcp_skill_read_id", value); }
    }

    /// <summary>
    /// Timestamp when this event was processed.
    /// </summary>
    public required DateTimeOffset ProcessedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("processed_at");
        }
        init { this._rawData.Set("processed_at", value); }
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
        _ = this.ID;
        foreach (var item in this.Content)
        {
            item.Validate();
        }
        _ = this.IsError;
        _ = this.McpSkillReadID;
        _ = this.ProcessedAt;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("agent.mcp_skill_read_result")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsAgentMcpSkillReadResultEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("agent.mcp_skill_read_result");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsAgentMcpSkillReadResultEvent(
        BetaManagedAgentsAgentMcpSkillReadResultEvent betaManagedAgentsAgentMcpSkillReadResultEvent
    )
        : base(betaManagedAgentsAgentMcpSkillReadResultEvent) { }
#pragma warning restore CS8618

    public BetaManagedAgentsAgentMcpSkillReadResultEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("agent.mcp_skill_read_result");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsAgentMcpSkillReadResultEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsAgentMcpSkillReadResultEventFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsAgentMcpSkillReadResultEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsAgentMcpSkillReadResultEventFromRaw
    : IFromRawJson<BetaManagedAgentsAgentMcpSkillReadResultEvent>
{
    /// <inheritdoc/>
    public BetaManagedAgentsAgentMcpSkillReadResultEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsAgentMcpSkillReadResultEvent.FromRawUnchecked(rawData);
}
