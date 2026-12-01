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
/// Resolved coordinator topology with a concrete agent roster.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockMultiagentCoordinator,
        BetaManagedAgentsBedrockMultiagentCoordinatorFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockMultiagentCoordinator : JsonModel
{
    /// <summary>
    /// Agents the coordinator may spawn as session threads, each resolved to a specific version.
    /// </summary>
    public required IReadOnlyList<BetaManagedAgentsBedrockMultiagentRosterEntry> Agents
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaManagedAgentsBedrockMultiagentRosterEntry>
            >("agents");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsBedrockMultiagentRosterEntry>>(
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

    public BetaManagedAgentsBedrockMultiagentCoordinator()
    {
        this.Type = JsonSerializer.SerializeToElement("coordinator");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockMultiagentCoordinator(
        BetaManagedAgentsBedrockMultiagentCoordinator betaManagedAgentsBedrockMultiagentCoordinator
    )
        : base(betaManagedAgentsBedrockMultiagentCoordinator) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockMultiagentCoordinator(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("coordinator");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockMultiagentCoordinator(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockMultiagentCoordinatorFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockMultiagentCoordinator FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockMultiagentCoordinator(
        IReadOnlyList<BetaManagedAgentsBedrockMultiagentRosterEntry> agents
    )
        : this()
    {
        this.Agents = agents;
    }
}

class BetaManagedAgentsBedrockMultiagentCoordinatorFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockMultiagentCoordinator>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockMultiagentCoordinator FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockMultiagentCoordinator.FromRawUnchecked(rawData);
}
