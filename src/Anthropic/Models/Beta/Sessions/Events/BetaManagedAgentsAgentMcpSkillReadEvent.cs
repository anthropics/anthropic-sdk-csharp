using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions.Events;

/// <summary>
/// Event emitted when the agent asks to read one file of a skill from an MCP server.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsAgentMcpSkillReadEvent,
        BetaManagedAgentsAgentMcpSkillReadEventFromRaw
    >)
)]
public sealed record class BetaManagedAgentsAgentMcpSkillReadEvent : JsonModel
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
    /// The result of the permission check for this read. If the result is `ask`,
    /// the agent will wait for a `user.mcp_skill_confirmation` event.
    /// </summary>
    public required ApiEnum<string, BetaManagedAgentsAgentEvaluatedPermission> EvaluatedPermission
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, BetaManagedAgentsAgentEvaluatedPermission>
            >("evaluated_permission");
        }
        init { this._rawData.Set("evaluated_permission", value); }
    }

    /// <summary>
    /// The permission policy or earlier confirmation that produced `evaluated_permission`.
    /// Null when the read was denied before any policy applied.
    /// </summary>
    public required BetaManagedAgentsAgentToolEvaluation? Evaluation
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsAgentToolEvaluation>(
                "evaluation"
            );
        }
        init { this._rawData.Set("evaluation", value); }
    }

    /// <summary>
    /// Name of the MCP server providing the skill.
    /// </summary>
    public required string McpServerName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("mcp_server_name");
        }
        init { this._rawData.Set("mcp_server_name", value); }
    }

    /// <summary>
    /// Path of the file to read, relative to the directory that contains `SKILL.md`.
    /// The file can be `SKILL.md` itself or a supporting file.
    /// </summary>
    public required string Path
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("path");
        }
        init { this._rawData.Set("path", value); }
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

    /// <summary>
    /// The subagent's thread, when this event was cross-posted to the primary thread's
    /// stream to ask for confirmation. Null on a thread's own events.
    /// </summary>
    public required string? SessionThreadID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("session_thread_id");
        }
        init { this._rawData.Set("session_thread_id", value); }
    }

    /// <summary>
    /// Skill description provided by the MCP server. This field is null if the server
    /// hasn't listed the skill.
    /// </summary>
    public required string? SkillDescription
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("skill_description");
        }
        init { this._rawData.Set("skill_description", value); }
    }

    /// <summary>
    /// Skill name provided by the MCP server. Multiple skills can have the same name.
    /// This field is null if the server hasn't listed the skill.
    /// </summary>
    public required string? SkillName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("skill_name");
        }
        init { this._rawData.Set("skill_name", value); }
    }

    /// <summary>
    /// URI of the skill's `SKILL.md`, which identifies the skill on its server.
    /// </summary>
    public required string SkillUri
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("skill_uri");
        }
        init { this._rawData.Set("skill_uri", value); }
    }

    /// <summary>
    /// Opaque value that changes when any file in the skill changes. The agent will
    /// only receive content from this version. This field is null if the version
    /// isn't known yet, such as when the MCP server hasn't listed the skill.
    /// </summary>
    public required string? SkillVersion
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("skill_version");
        }
        init { this._rawData.Set("skill_version", value); }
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
        this.EvaluatedPermission.Validate();
        this.Evaluation?.Validate();
        _ = this.McpServerName;
        _ = this.Path;
        _ = this.ProcessedAt;
        _ = this.SessionThreadID;
        _ = this.SkillDescription;
        _ = this.SkillName;
        _ = this.SkillUri;
        _ = this.SkillVersion;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("agent.mcp_skill_read")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsAgentMcpSkillReadEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("agent.mcp_skill_read");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsAgentMcpSkillReadEvent(
        BetaManagedAgentsAgentMcpSkillReadEvent betaManagedAgentsAgentMcpSkillReadEvent
    )
        : base(betaManagedAgentsAgentMcpSkillReadEvent) { }
#pragma warning restore CS8618

    public BetaManagedAgentsAgentMcpSkillReadEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("agent.mcp_skill_read");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsAgentMcpSkillReadEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsAgentMcpSkillReadEventFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsAgentMcpSkillReadEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsAgentMcpSkillReadEventFromRaw
    : IFromRawJson<BetaManagedAgentsAgentMcpSkillReadEvent>
{
    /// <inheritdoc/>
    public BetaManagedAgentsAgentMcpSkillReadEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsAgentMcpSkillReadEvent.FromRawUnchecked(rawData);
}
