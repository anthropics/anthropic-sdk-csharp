using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions;

/// <summary>
/// The agent can keep working while its tool calls run.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsSessionAsyncToolsEnabled,
        BetaManagedAgentsSessionAsyncToolsEnabledFromRaw
    >)
)]
public sealed record class BetaManagedAgentsSessionAsyncToolsEnabled : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("enabled")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsSessionAsyncToolsEnabled()
    {
        this.Type = JsonSerializer.SerializeToElement("enabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsSessionAsyncToolsEnabled(
        BetaManagedAgentsSessionAsyncToolsEnabled betaManagedAgentsSessionAsyncToolsEnabled
    )
        : base(betaManagedAgentsSessionAsyncToolsEnabled) { }
#pragma warning restore CS8618

    public BetaManagedAgentsSessionAsyncToolsEnabled(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("enabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsSessionAsyncToolsEnabled(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsSessionAsyncToolsEnabledFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsSessionAsyncToolsEnabled FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsSessionAsyncToolsEnabledFromRaw
    : IFromRawJson<BetaManagedAgentsSessionAsyncToolsEnabled>
{
    /// <inheritdoc/>
    public BetaManagedAgentsSessionAsyncToolsEnabled FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsSessionAsyncToolsEnabled.FromRawUnchecked(rawData);
}
