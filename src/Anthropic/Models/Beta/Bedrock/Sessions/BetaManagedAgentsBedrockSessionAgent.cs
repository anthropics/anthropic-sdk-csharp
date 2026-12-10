using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Agents;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// Resolved `agent` definition for a `session` on Amazon Bedrock. Snapshot of the
/// `agent` at `session` creation time.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockSessionAgent,
        BetaManagedAgentsBedrockSessionAgentFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockSessionAgent : JsonModel
{
    /// <summary>
    /// Unique identifier of the agent.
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
    /// Description of what the agent does. Null if unset.
    /// </summary>
    public required string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// MCP servers the agent connects to.
    /// </summary>
    public required IReadOnlyList<BetaManagedAgentsGatewayMcpServer> McpServers
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaManagedAgentsGatewayMcpServer>
            >("mcp_servers");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsGatewayMcpServer>>(
                "mcp_servers",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Model the agent uses.
    /// </summary>
    public required BetaManagedAgentsModelConfig Model
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsModelConfig>("model");
        }
        init { this._rawData.Set("model", value); }
    }

    /// <summary>
    /// Resolved multiagent orchestration configuration. Null when the agent is single-threaded.
    /// </summary>
    public required BetaManagedAgentsBedrockSessionMultiagent? Multiagent
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsBedrockSessionMultiagent>(
                "multiagent"
            );
        }
        init { this._rawData.Set("multiagent", value); }
    }

    /// <summary>
    /// Human-readable name of the agent.
    /// </summary>
    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// Folders of skills available to the agent, with `{session_id}` filled in.
    /// </summary>
    public required IReadOnlyList<BetaManagedAgentsSandboxSkill> Skills
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<BetaManagedAgentsSandboxSkill>>(
                "skills"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsSandboxSkill>>(
                "skills",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// System prompt. Null if unset.
    /// </summary>
    public required string? System
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("system");
        }
        init { this._rawData.Set("system", value); }
    }

    /// <summary>
    /// Tool configurations available to the agent.
    /// </summary>
    public required IReadOnlyList<BetaManagedAgentsBedrockAgentTool> Tools
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaManagedAgentsBedrockAgentTool>
            >("tools");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsBedrockAgentTool>>(
                "tools",
                ImmutableArray.ToImmutableArray(value)
            );
        }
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
    /// Version of the agent the session was created from.
    /// </summary>
    public required int Version
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("version");
        }
        init { this._rawData.Set("version", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Description;
        foreach (var item in this.McpServers)
        {
            item.Validate();
        }
        this.Model.Validate();
        this.Multiagent?.Validate();
        _ = this.Name;
        foreach (var item in this.Skills)
        {
            item.Validate();
        }
        _ = this.System;
        foreach (var item in this.Tools)
        {
            item.Validate();
        }
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("agent")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Version;
    }

    public BetaManagedAgentsBedrockSessionAgent()
    {
        this.Type = JsonSerializer.SerializeToElement("agent");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockSessionAgent(
        BetaManagedAgentsBedrockSessionAgent betaManagedAgentsBedrockSessionAgent
    )
        : base(betaManagedAgentsBedrockSessionAgent) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockSessionAgent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("agent");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockSessionAgent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockSessionAgentFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockSessionAgent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockSessionAgentFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockSessionAgent>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockSessionAgent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockSessionAgent.FromRawUnchecked(rawData);
}
