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
/// Gives an agent the memory tools, through which it reads and writes the memory
/// stores attached to its session. An entry with `type` alone enables every memory
/// tool with `always_allow`.
///
/// <para>A thread is offered a memory tool only if its own agent's entry enables
/// it and the session has a `memory_store` resource. A writing tool also needs a
/// store attached `read_write`.</para>
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsMemoryToolset20261030Params,
        BetaManagedAgentsMemoryToolset20261030ParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsMemoryToolset20261030Params : JsonModel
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
    /// Per-tool configuration overrides. Null is treated as an empty array.
    /// </summary>
    public IReadOnlyList<BetaManagedAgentsMemoryToolConfigParams>? Configs
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<BetaManagedAgentsMemoryToolConfigParams>
            >("configs");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsMemoryToolConfigParams>?>(
                "configs",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Default configuration applied to all tools in this set. Defaults: `enabled`
    /// true, `permission_policy` `always_allow`.
    /// </summary>
    public BetaManagedAgentsAgentToolsetDefaultConfigParams? DefaultConfig
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsAgentToolsetDefaultConfigParams>(
                "default_config"
            );
        }
        init { this._rawData.Set("default_config", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("memory_toolset_20261030")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        foreach (var item in this.Configs ?? [])
        {
            item.Validate();
        }
        this.DefaultConfig?.Validate();
    }

    public BetaManagedAgentsMemoryToolset20261030Params()
    {
        this.Type = JsonSerializer.SerializeToElement("memory_toolset_20261030");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsMemoryToolset20261030Params(
        BetaManagedAgentsMemoryToolset20261030Params betaManagedAgentsMemoryToolset20261030Params
    )
        : base(betaManagedAgentsMemoryToolset20261030Params) { }
#pragma warning restore CS8618

    public BetaManagedAgentsMemoryToolset20261030Params(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("memory_toolset_20261030");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsMemoryToolset20261030Params(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsMemoryToolset20261030ParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsMemoryToolset20261030Params FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsMemoryToolset20261030ParamsFromRaw
    : IFromRawJson<BetaManagedAgentsMemoryToolset20261030Params>
{
    /// <inheritdoc/>
    public BetaManagedAgentsMemoryToolset20261030Params FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsMemoryToolset20261030Params.FromRawUnchecked(rawData);
}
