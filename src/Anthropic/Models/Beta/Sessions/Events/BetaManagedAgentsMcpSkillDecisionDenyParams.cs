using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions.Events;

/// <summary>
/// Denies the read. The agent receives an error result instead.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsMcpSkillDecisionDenyParams,
        BetaManagedAgentsMcpSkillDecisionDenyParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsMcpSkillDecisionDenyParams : JsonModel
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
    /// Optional text that tells the agent why the read was denied. Maximum 10,000 characters.
    /// </summary>
    public string? Message
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("message");
        }
        init { this._rawData.Set("message", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("deny")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Message;
    }

    public BetaManagedAgentsMcpSkillDecisionDenyParams()
    {
        this.Type = JsonSerializer.SerializeToElement("deny");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsMcpSkillDecisionDenyParams(
        BetaManagedAgentsMcpSkillDecisionDenyParams betaManagedAgentsMcpSkillDecisionDenyParams
    )
        : base(betaManagedAgentsMcpSkillDecisionDenyParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsMcpSkillDecisionDenyParams(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("deny");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsMcpSkillDecisionDenyParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsMcpSkillDecisionDenyParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsMcpSkillDecisionDenyParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsMcpSkillDecisionDenyParamsFromRaw
    : IFromRawJson<BetaManagedAgentsMcpSkillDecisionDenyParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsMcpSkillDecisionDenyParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsMcpSkillDecisionDenyParams.FromRawUnchecked(rawData);
}
