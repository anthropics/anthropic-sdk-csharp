using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// Resolved coordinator topology with full agent definitions for each roster member.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockSessionMultiagentCoordinator,
        BetaManagedAgentsBedrockSessionMultiagentCoordinatorFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockSessionMultiagentCoordinator : JsonModel
{
    /// <summary>
    /// Full `agent` definitions the coordinator may spawn as session threads.
    /// </summary>
    public required IReadOnlyList<BetaManagedAgentsBedrockSessionRosterEntry> Agents
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaManagedAgentsBedrockSessionRosterEntry>
            >("agents");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsBedrockSessionRosterEntry>>(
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

    public BetaManagedAgentsBedrockSessionMultiagentCoordinator()
    {
        this.Type = JsonSerializer.SerializeToElement("coordinator");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockSessionMultiagentCoordinator(
        BetaManagedAgentsBedrockSessionMultiagentCoordinator betaManagedAgentsBedrockSessionMultiagentCoordinator
    )
        : base(betaManagedAgentsBedrockSessionMultiagentCoordinator) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockSessionMultiagentCoordinator(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("coordinator");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockSessionMultiagentCoordinator(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockSessionMultiagentCoordinatorFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockSessionMultiagentCoordinator FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockSessionMultiagentCoordinator(
        IReadOnlyList<BetaManagedAgentsBedrockSessionRosterEntry> agents
    )
        : this()
    {
        this.Agents = agents;
    }
}

class BetaManagedAgentsBedrockSessionMultiagentCoordinatorFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockSessionMultiagentCoordinator>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockSessionMultiagentCoordinator FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockSessionMultiagentCoordinator.FromRawUnchecked(rawData);
}
