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
        BetaManagedAgentsMcpSkillsEnabledParams,
        BetaManagedAgentsMcpSkillsEnabledParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsMcpSkillsEnabledParams : JsonModel
{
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
    /// Default configuration for all skills from this server.
    /// </summary>
    public BetaManagedAgentsMcpSkillsDefaultConfigParams? DefaultConfig
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsMcpSkillsDefaultConfigParams>(
                "default_config"
            );
        }
        init { this._rawData.Set("default_config", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("enabled")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        this.DefaultConfig?.Validate();
    }

    public BetaManagedAgentsMcpSkillsEnabledParams()
    {
        this.Type = JsonSerializer.SerializeToElement("enabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsMcpSkillsEnabledParams(
        BetaManagedAgentsMcpSkillsEnabledParams betaManagedAgentsMcpSkillsEnabledParams
    )
        : base(betaManagedAgentsMcpSkillsEnabledParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsMcpSkillsEnabledParams(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("enabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsMcpSkillsEnabledParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsMcpSkillsEnabledParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsMcpSkillsEnabledParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsMcpSkillsEnabledParamsFromRaw
    : IFromRawJson<BetaManagedAgentsMcpSkillsEnabledParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsMcpSkillsEnabledParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsMcpSkillsEnabledParams.FromRawUnchecked(rawData);
}
