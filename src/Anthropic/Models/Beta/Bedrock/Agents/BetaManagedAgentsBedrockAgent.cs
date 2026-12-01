using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Agents;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// A Managed Agents `agent` on Amazon Bedrock.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaManagedAgentsBedrockAgent, BetaManagedAgentsBedrockAgentFromRaw>)
)]
public sealed record class BetaManagedAgentsBedrockAgent : JsonModel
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
    /// When the agent was archived. Null if not archived.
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
    /// When version 1 was created. The same on every version.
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
    /// The caller that created the agent. The same on every version. Null when no
    /// creator was recorded.
    /// </summary>
    public required BetaManagedAgentsCallerIdentity? CreatedBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsCallerIdentity>("created_by");
        }
        init { this._rawData.Set("created_by", value); }
    }

    /// <summary>
    /// Description of what the agent does. Null until set.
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
    /// Arbitrary key-value metadata.
    /// </summary>
    public required IReadOnlyDictionary<string, string> Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<FrozenDictionary<string, string>>("metadata");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, string>>(
                "metadata",
                FrozenDictionary.ToFrozenDictionary(value)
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
    /// Multiagent orchestration configuration. Null when the agent is single-threaded.
    /// </summary>
    public required BetaManagedAgentsBedrockMultiagent? Multiagent
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsBedrockMultiagent>("multiagent");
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
    /// ARN of the agent itself, not of an IAM role. It never changes. Null for an
    /// agent that was created without one.
    /// </summary>
    public required string? ResourceArn
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("resource_arn");
        }
        init { this._rawData.Set("resource_arn", value); }
    }

    /// <summary>
    /// Folders of skills available to the agent.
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
    /// System prompt. Null until set.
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
    /// Tool configurations available to the agent, with every default filled in.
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
    /// When this version was written.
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
    /// The agent's current version. Starts at 1 and increments when an update changes
    /// the agent.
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

    /// <summary>
    /// The IAM role that a session of this agent can take when its create-session
    /// request names no role (see the text of `execution_identity` on create session),
    /// as an object: `{"type": "aws_role", "role_arn": "&lt;role ARN&gt;"}`. It is
    /// set when the agent is created and never changes, so every version returns
    /// the same value. A different role needs a new agent. This field does not limit
    /// the roles of the agent's sessions: a create-session request can name another
    /// role. It is not the execution role of the session's sandbox. This field is
    /// null only for an agent that was stored with no role, which no request can create.
    /// </summary>
    public BetaManagedAgentsBedrockExecutionIdentity? ExecutionIdentity
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsBedrockExecutionIdentity>(
                "execution_identity"
            );
        }
        init { this._rawData.Set("execution_identity", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.ArchivedAt;
        _ = this.CreatedAt;
        this.CreatedBy?.Validate();
        _ = this.Description;
        foreach (var item in this.McpServers)
        {
            item.Validate();
        }
        _ = this.Metadata;
        this.Model.Validate();
        this.Multiagent?.Validate();
        _ = this.Name;
        _ = this.ResourceArn;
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
        _ = this.UpdatedAt;
        _ = this.Version;
        this.ExecutionIdentity?.Validate();
    }

    public BetaManagedAgentsBedrockAgent()
    {
        this.Type = JsonSerializer.SerializeToElement("agent");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockAgent(
        BetaManagedAgentsBedrockAgent betaManagedAgentsBedrockAgent
    )
        : base(betaManagedAgentsBedrockAgent) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockAgent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("agent");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockAgent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockAgentFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockAgent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockAgentFromRaw : IFromRawJson<BetaManagedAgentsBedrockAgent>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockAgent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockAgent.FromRawUnchecked(rawData);
}
