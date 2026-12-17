using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions.Events;

/// <summary>
/// This version of the MCP skill has no current approval in this session. The skill's
/// permission_policy is ask_once, so evaluated_permission is "ask".
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsAgentToolEvaluationAskOnce,
        BetaManagedAgentsAgentToolEvaluationAskOnceFromRaw
    >)
)]
public sealed record class BetaManagedAgentsAgentToolEvaluationAskOnce : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("ask_once")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsAgentToolEvaluationAskOnce()
    {
        this.Type = JsonSerializer.SerializeToElement("ask_once");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsAgentToolEvaluationAskOnce(
        BetaManagedAgentsAgentToolEvaluationAskOnce betaManagedAgentsAgentToolEvaluationAskOnce
    )
        : base(betaManagedAgentsAgentToolEvaluationAskOnce) { }
#pragma warning restore CS8618

    public BetaManagedAgentsAgentToolEvaluationAskOnce(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("ask_once");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsAgentToolEvaluationAskOnce(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsAgentToolEvaluationAskOnceFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsAgentToolEvaluationAskOnce FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsAgentToolEvaluationAskOnceFromRaw
    : IFromRawJson<BetaManagedAgentsAgentToolEvaluationAskOnce>
{
    /// <inheritdoc/>
    public BetaManagedAgentsAgentToolEvaluationAskOnce FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsAgentToolEvaluationAskOnce.FromRawUnchecked(rawData);
}
