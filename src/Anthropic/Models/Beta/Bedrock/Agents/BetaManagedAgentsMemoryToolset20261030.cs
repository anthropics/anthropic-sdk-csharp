using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Agents;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// The memory toolset of an agent, with every default filled in.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsMemoryToolset20261030,
        BetaManagedAgentsMemoryToolset20261030FromRaw
    >)
)]
public sealed record class BetaManagedAgentsMemoryToolset20261030 : JsonModel
{
    /// <summary>
    /// The entries the request sent, in its order. Empty if it sent none.
    /// </summary>
    public required IReadOnlyList<BetaManagedAgentsMemoryToolConfig> Configs
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaManagedAgentsMemoryToolConfig>
            >("configs");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsMemoryToolConfig>>(
                "configs",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Resolved default configuration for agent tools.
    /// </summary>
    public required BetaManagedAgentsAgentToolsetDefaultConfig DefaultConfig
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsAgentToolsetDefaultConfig>(
                "default_config"
            );
        }
        init { this._rawData.Set("default_config", value); }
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
        foreach (var item in this.Configs)
        {
            item.Validate();
        }
        this.DefaultConfig.Validate();
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("memory_toolset_20261030")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsMemoryToolset20261030()
    {
        this.Type = JsonSerializer.SerializeToElement("memory_toolset_20261030");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsMemoryToolset20261030(
        BetaManagedAgentsMemoryToolset20261030 betaManagedAgentsMemoryToolset20261030
    )
        : base(betaManagedAgentsMemoryToolset20261030) { }
#pragma warning restore CS8618

    public BetaManagedAgentsMemoryToolset20261030(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("memory_toolset_20261030");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsMemoryToolset20261030(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsMemoryToolset20261030FromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsMemoryToolset20261030 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsMemoryToolset20261030FromRaw
    : IFromRawJson<BetaManagedAgentsMemoryToolset20261030>
{
    /// <inheritdoc/>
    public BetaManagedAgentsMemoryToolset20261030 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsMemoryToolset20261030.FromRawUnchecked(rawData);
}
