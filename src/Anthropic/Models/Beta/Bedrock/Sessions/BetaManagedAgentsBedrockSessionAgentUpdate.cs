using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// Mid-session agent configuration update. Only `tools` and `mcp_servers` are updatable.
/// Full replacement: the provided array becomes the new value. To preserve existing
/// entries, GET the session, modify the array, and POST it back.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockSessionAgentUpdate,
        BetaManagedAgentsBedrockSessionAgentUpdateFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockSessionAgentUpdate : JsonModel
{
    /// <summary>
    /// Replacement MCP server list. Full replacement: the provided array becomes
    /// the new value. Send an empty array or null to clear; omit to preserve.
    /// </summary>
    public IReadOnlyList<BetaManagedAgentsGatewayMcpServerParams>? McpServers
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<BetaManagedAgentsGatewayMcpServerParams>
            >("mcp_servers");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsGatewayMcpServerParams>?>(
                "mcp_servers",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Replacement tool list. Full replacement: the provided array becomes the new
    /// value. Send an empty array or null to clear; omit to preserve. `web_fetch`
    /// and `web_search` are not supported on Amazon Bedrock: a `configs` entry that
    /// names either fails with a 400 error.
    /// </summary>
    public IReadOnlyList<BetaManagedAgentsBedrockAgentToolParams>? Tools
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<BetaManagedAgentsBedrockAgentToolParams>
            >("tools");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsBedrockAgentToolParams>?>(
                "tools",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.McpServers ?? [])
        {
            item.Validate();
        }
        foreach (var item in this.Tools ?? [])
        {
            item.Validate();
        }
    }

    public BetaManagedAgentsBedrockSessionAgentUpdate() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockSessionAgentUpdate(
        BetaManagedAgentsBedrockSessionAgentUpdate betaManagedAgentsBedrockSessionAgentUpdate
    )
        : base(betaManagedAgentsBedrockSessionAgentUpdate) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockSessionAgentUpdate(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockSessionAgentUpdate(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockSessionAgentUpdateFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockSessionAgentUpdate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockSessionAgentUpdateFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockSessionAgentUpdate>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockSessionAgentUpdate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockSessionAgentUpdate.FromRawUnchecked(rawData);
}
