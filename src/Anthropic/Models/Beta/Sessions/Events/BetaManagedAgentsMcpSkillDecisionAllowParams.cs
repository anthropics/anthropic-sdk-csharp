using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions.Events;

/// <summary>
/// Allows the read.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsMcpSkillDecisionAllowParams,
        BetaManagedAgentsMcpSkillDecisionAllowParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsMcpSkillDecisionAllowParams : JsonModel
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

    public BetaManagedAgentsMcpSkillDecisionAllowParams()
    {
        this.Type = JsonSerializer.SerializeToElement("allow");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsMcpSkillDecisionAllowParams(
        BetaManagedAgentsMcpSkillDecisionAllowParams betaManagedAgentsMcpSkillDecisionAllowParams
    )
        : base(betaManagedAgentsMcpSkillDecisionAllowParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsMcpSkillDecisionAllowParams(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("allow");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsMcpSkillDecisionAllowParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsMcpSkillDecisionAllowParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsMcpSkillDecisionAllowParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsMcpSkillDecisionAllowParamsFromRaw
    : IFromRawJson<BetaManagedAgentsMcpSkillDecisionAllowParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsMcpSkillDecisionAllowParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsMcpSkillDecisionAllowParams.FromRawUnchecked(rawData);
}
