using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions.Events;

/// <summary>
/// The client allowed the agent to read the MCP skill.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsMcpSkillDecisionAllow,
        BetaManagedAgentsMcpSkillDecisionAllowFromRaw
    >)
)]
public sealed record class BetaManagedAgentsMcpSkillDecisionAllow : JsonModel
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

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("allow")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsMcpSkillDecisionAllow()
    {
        this.Type = JsonSerializer.SerializeToElement("allow");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsMcpSkillDecisionAllow(
        BetaManagedAgentsMcpSkillDecisionAllow betaManagedAgentsMcpSkillDecisionAllow
    )
        : base(betaManagedAgentsMcpSkillDecisionAllow) { }
#pragma warning restore CS8618

    public BetaManagedAgentsMcpSkillDecisionAllow(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("allow");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsMcpSkillDecisionAllow(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsMcpSkillDecisionAllowFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsMcpSkillDecisionAllow FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsMcpSkillDecisionAllowFromRaw
    : IFromRawJson<BetaManagedAgentsMcpSkillDecisionAllow>
{
    /// <inheritdoc/>
    public BetaManagedAgentsMcpSkillDecisionAllow FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsMcpSkillDecisionAllow.FromRawUnchecked(rawData);
}
