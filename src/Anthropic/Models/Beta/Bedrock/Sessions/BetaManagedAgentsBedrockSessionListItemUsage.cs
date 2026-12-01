using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// Cumulative token usage for a `session` in the list of sessions on Amazon Bedrock:
/// the input and output token counts only. Retrieve the session to read the other counts.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockSessionListItemUsage,
        BetaManagedAgentsBedrockSessionListItemUsageFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockSessionListItemUsage : JsonModel
{
    /// <summary>
    /// Total input tokens consumed across all turns.
    /// </summary>
    public long? InputTokens
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("input_tokens");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("input_tokens");
                return;
            }

            this._rawData.Set("input_tokens", value);
        }
    }

    /// <summary>
    /// Total output tokens generated across all turns.
    /// </summary>
    public long? OutputTokens
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("output_tokens");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("output_tokens");
                return;
            }

            this._rawData.Set("output_tokens", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.InputTokens;
        _ = this.OutputTokens;
    }

    public BetaManagedAgentsBedrockSessionListItemUsage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockSessionListItemUsage(
        BetaManagedAgentsBedrockSessionListItemUsage betaManagedAgentsBedrockSessionListItemUsage
    )
        : base(betaManagedAgentsBedrockSessionListItemUsage) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockSessionListItemUsage(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockSessionListItemUsage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockSessionListItemUsageFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockSessionListItemUsage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockSessionListItemUsageFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockSessionListItemUsage>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockSessionListItemUsage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockSessionListItemUsage.FromRawUnchecked(rawData);
}
