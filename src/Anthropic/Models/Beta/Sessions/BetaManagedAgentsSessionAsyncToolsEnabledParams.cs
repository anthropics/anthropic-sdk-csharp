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
        BetaManagedAgentsSessionAsyncToolsEnabledParams,
        BetaManagedAgentsSessionAsyncToolsEnabledParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsSessionAsyncToolsEnabledParams : JsonModel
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

    public BetaManagedAgentsSessionAsyncToolsEnabledParams()
    {
        this.Type = JsonSerializer.SerializeToElement("enabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsSessionAsyncToolsEnabledParams(
        BetaManagedAgentsSessionAsyncToolsEnabledParams betaManagedAgentsSessionAsyncToolsEnabledParams
    )
        : base(betaManagedAgentsSessionAsyncToolsEnabledParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsSessionAsyncToolsEnabledParams(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("enabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsSessionAsyncToolsEnabledParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsSessionAsyncToolsEnabledParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsSessionAsyncToolsEnabledParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsSessionAsyncToolsEnabledParamsFromRaw
    : IFromRawJson<BetaManagedAgentsSessionAsyncToolsEnabledParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsSessionAsyncToolsEnabledParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsSessionAsyncToolsEnabledParams.FromRawUnchecked(rawData);
}
