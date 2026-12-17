using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Agents;

/// <summary>
/// The agent can read this server's skills.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsMcpSkillsEnabled,
        BetaManagedAgentsMcpSkillsEnabledFromRaw
    >)
)]
public sealed record class BetaManagedAgentsMcpSkillsEnabled : JsonModel
{
    /// <summary>
    /// Default configuration for all skills from this server.
    /// </summary>
    public required BetaManagedAgentsMcpSkillsDefaultConfig DefaultConfig
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsMcpSkillsDefaultConfig>(
                "default_config"
            );
        }
        init { this._rawData.Set("default_config", value); }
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
        this.DefaultConfig.Validate();
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("enabled")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsMcpSkillsEnabled()
    {
        this.Type = JsonSerializer.SerializeToElement("enabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsMcpSkillsEnabled(
        BetaManagedAgentsMcpSkillsEnabled betaManagedAgentsMcpSkillsEnabled
    )
        : base(betaManagedAgentsMcpSkillsEnabled) { }
#pragma warning restore CS8618

    public BetaManagedAgentsMcpSkillsEnabled(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("enabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsMcpSkillsEnabled(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsMcpSkillsEnabledFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsMcpSkillsEnabled FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaManagedAgentsMcpSkillsEnabled(BetaManagedAgentsMcpSkillsDefaultConfig defaultConfig)
        : this()
    {
        this.DefaultConfig = defaultConfig;
    }
}

class BetaManagedAgentsMcpSkillsEnabledFromRaw : IFromRawJson<BetaManagedAgentsMcpSkillsEnabled>
{
    /// <inheritdoc/>
    public BetaManagedAgentsMcpSkillsEnabled FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsMcpSkillsEnabled.FromRawUnchecked(rawData);
}
