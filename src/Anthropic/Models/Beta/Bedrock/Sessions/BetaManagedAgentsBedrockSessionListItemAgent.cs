using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// The agent of a `session` in the list of sessions on Amazon Bedrock: its ID and
/// version only.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockSessionListItemAgent,
        BetaManagedAgentsBedrockSessionListItemAgentFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockSessionListItemAgent : JsonModel
{
    /// <summary>
    /// Unique identifier of the agent.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// Version of the agent the session was created from.
    /// </summary>
    public required int Version
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("version");
        }
        init { this._rawData.Set("version", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Version;
    }

    public BetaManagedAgentsBedrockSessionListItemAgent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockSessionListItemAgent(
        BetaManagedAgentsBedrockSessionListItemAgent betaManagedAgentsBedrockSessionListItemAgent
    )
        : base(betaManagedAgentsBedrockSessionListItemAgent) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockSessionListItemAgent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockSessionListItemAgent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockSessionListItemAgentFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockSessionListItemAgent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockSessionListItemAgentFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockSessionListItemAgent>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockSessionListItemAgent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockSessionListItemAgent.FromRawUnchecked(rawData);
}
