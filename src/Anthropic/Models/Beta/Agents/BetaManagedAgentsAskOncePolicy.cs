using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Agents;

/// <summary>
/// The agent asks for confirmation once for each version of a skill in a session.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsAskOncePolicy,
        BetaManagedAgentsAskOncePolicyFromRaw
    >)
)]
public sealed record class BetaManagedAgentsAskOncePolicy : JsonModel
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

    public BetaManagedAgentsAskOncePolicy()
    {
        this.Type = JsonSerializer.SerializeToElement("ask_once");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsAskOncePolicy(
        BetaManagedAgentsAskOncePolicy betaManagedAgentsAskOncePolicy
    )
        : base(betaManagedAgentsAskOncePolicy) { }
#pragma warning restore CS8618

    public BetaManagedAgentsAskOncePolicy(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("ask_once");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsAskOncePolicy(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsAskOncePolicyFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsAskOncePolicy FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsAskOncePolicyFromRaw : IFromRawJson<BetaManagedAgentsAskOncePolicy>
{
    /// <inheritdoc/>
    public BetaManagedAgentsAskOncePolicy FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsAskOncePolicy.FromRawUnchecked(rawData);
}
