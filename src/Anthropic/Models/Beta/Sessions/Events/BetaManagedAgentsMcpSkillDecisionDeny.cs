using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions.Events;

/// <summary>
/// The client denied the agent's request to read the MCP skill.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsMcpSkillDecisionDeny,
        BetaManagedAgentsMcpSkillDecisionDenyFromRaw
    >)
)]
public sealed record class BetaManagedAgentsMcpSkillDecisionDeny : JsonModel
{
    /// <summary>
    /// Why the read was denied. Null if no message was sent.
    /// </summary>
    public required string? Message
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("message");
        }
        init { this._rawData.Set("message", value); }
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
        _ = this.Message;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("deny")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsMcpSkillDecisionDeny()
    {
        this.Type = JsonSerializer.SerializeToElement("deny");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsMcpSkillDecisionDeny(
        BetaManagedAgentsMcpSkillDecisionDeny betaManagedAgentsMcpSkillDecisionDeny
    )
        : base(betaManagedAgentsMcpSkillDecisionDeny) { }
#pragma warning restore CS8618

    public BetaManagedAgentsMcpSkillDecisionDeny(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("deny");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsMcpSkillDecisionDeny(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsMcpSkillDecisionDenyFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsMcpSkillDecisionDeny FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaManagedAgentsMcpSkillDecisionDeny(string? message)
        : this()
    {
        this.Message = message;
    }
}

class BetaManagedAgentsMcpSkillDecisionDenyFromRaw
    : IFromRawJson<BetaManagedAgentsMcpSkillDecisionDeny>
{
    /// <inheritdoc/>
    public BetaManagedAgentsMcpSkillDecisionDeny FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsMcpSkillDecisionDeny.FromRawUnchecked(rawData);
}
