using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// A coordinator topology: the session's primary thread orchestrates work by spawning
/// session threads, each running an agent drawn from the `agents` roster.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockMultiagentCoordinatorParams,
        BetaManagedAgentsBedrockMultiagentCoordinatorParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockMultiagentCoordinatorParams : JsonModel
{
    /// <summary>
    /// Agents the coordinator may spawn as session threads. 1–20 entries. Each entry
    /// is an agent ID string, a versioned `{"type":"agent","id","version"}` reference,
    /// or `{"type":"self"}` to allow recursive self-invocation. Entries must reference
    /// distinct agents (after resolving `self` and string forms); at most one `self`.
    /// No two entries can name agents with the same name, in any letter case. Referenced
    /// agents must exist, must not be archived, and must not themselves have `multiagent`
    /// set (depth limit 1).
    /// </summary>
    public required IReadOnlyList<BetaManagedAgentsBedrockMultiagentRosterEntryParams> Agents
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaManagedAgentsBedrockMultiagentRosterEntryParams>
            >("agents");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsBedrockMultiagentRosterEntryParams>>(
                "agents",
                ImmutableArray.ToImmutableArray(value)
            );
        }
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
        foreach (var item in this.Agents)
        {
            item.Validate();
        }
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("coordinator")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsBedrockMultiagentCoordinatorParams()
    {
        this.Type = JsonSerializer.SerializeToElement("coordinator");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockMultiagentCoordinatorParams(
        BetaManagedAgentsBedrockMultiagentCoordinatorParams betaManagedAgentsBedrockMultiagentCoordinatorParams
    )
        : base(betaManagedAgentsBedrockMultiagentCoordinatorParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockMultiagentCoordinatorParams(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("coordinator");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockMultiagentCoordinatorParams(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockMultiagentCoordinatorParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockMultiagentCoordinatorParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockMultiagentCoordinatorParams(
        IReadOnlyList<BetaManagedAgentsBedrockMultiagentRosterEntryParams> agents
    )
        : this()
    {
        this.Agents = agents;
    }
}

class BetaManagedAgentsBedrockMultiagentCoordinatorParamsFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockMultiagentCoordinatorParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockMultiagentCoordinatorParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockMultiagentCoordinatorParams.FromRawUnchecked(rawData);
}
