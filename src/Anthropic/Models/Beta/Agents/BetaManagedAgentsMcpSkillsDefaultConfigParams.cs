using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Agents;

/// <summary>
/// Default configuration for all skills from an MCP server.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsMcpSkillsDefaultConfigParams,
        BetaManagedAgentsMcpSkillsDefaultConfigParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsMcpSkillsDefaultConfigParams : JsonModel
{
    /// <summary>
    /// Permission policy for reading a skill. Defaults to `ask_once`.
    /// </summary>
    public BetaManagedAgentsMcpSkillPermissionPolicy? PermissionPolicy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsMcpSkillPermissionPolicy>(
                "permission_policy"
            );
        }
        init { this._rawData.Set("permission_policy", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.PermissionPolicy?.Validate();
    }

    public BetaManagedAgentsMcpSkillsDefaultConfigParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsMcpSkillsDefaultConfigParams(
        BetaManagedAgentsMcpSkillsDefaultConfigParams betaManagedAgentsMcpSkillsDefaultConfigParams
    )
        : base(betaManagedAgentsMcpSkillsDefaultConfigParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsMcpSkillsDefaultConfigParams(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsMcpSkillsDefaultConfigParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsMcpSkillsDefaultConfigParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsMcpSkillsDefaultConfigParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsMcpSkillsDefaultConfigParamsFromRaw
    : IFromRawJson<BetaManagedAgentsMcpSkillsDefaultConfigParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsMcpSkillsDefaultConfigParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsMcpSkillsDefaultConfigParams.FromRawUnchecked(rawData);
}
