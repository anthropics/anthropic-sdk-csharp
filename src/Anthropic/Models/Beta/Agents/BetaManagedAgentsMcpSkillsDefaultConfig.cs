using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Agents;

/// <summary>
/// Resolved default configuration for all skills from an MCP server.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsMcpSkillsDefaultConfig,
        BetaManagedAgentsMcpSkillsDefaultConfigFromRaw
    >)
)]
public sealed record class BetaManagedAgentsMcpSkillsDefaultConfig : JsonModel
{
    /// <summary>
    /// Permission policy for reading a skill.
    /// </summary>
    public required BetaManagedAgentsMcpSkillPermissionPolicy PermissionPolicy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsMcpSkillPermissionPolicy>(
                "permission_policy"
            );
        }
        init { this._rawData.Set("permission_policy", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.PermissionPolicy.Validate();
    }

    public BetaManagedAgentsMcpSkillsDefaultConfig() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsMcpSkillsDefaultConfig(
        BetaManagedAgentsMcpSkillsDefaultConfig betaManagedAgentsMcpSkillsDefaultConfig
    )
        : base(betaManagedAgentsMcpSkillsDefaultConfig) { }
#pragma warning restore CS8618

    public BetaManagedAgentsMcpSkillsDefaultConfig(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsMcpSkillsDefaultConfig(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsMcpSkillsDefaultConfigFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsMcpSkillsDefaultConfig FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaManagedAgentsMcpSkillsDefaultConfig(
        BetaManagedAgentsMcpSkillPermissionPolicy permissionPolicy
    )
        : this()
    {
        this.PermissionPolicy = permissionPolicy;
    }
}

class BetaManagedAgentsMcpSkillsDefaultConfigFromRaw
    : IFromRawJson<BetaManagedAgentsMcpSkillsDefaultConfig>
{
    /// <inheritdoc/>
    public BetaManagedAgentsMcpSkillsDefaultConfig FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsMcpSkillsDefaultConfig.FromRawUnchecked(rawData);
}
