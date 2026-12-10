using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions;

/// <summary>
/// The agent waits for the results of its tool calls before resuming work.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsSessionAsyncToolsDisabledParams,
        BetaManagedAgentsSessionAsyncToolsDisabledParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsSessionAsyncToolsDisabledParams : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("disabled")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsSessionAsyncToolsDisabledParams()
    {
        this.Type = JsonSerializer.SerializeToElement("disabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsSessionAsyncToolsDisabledParams(
        BetaManagedAgentsSessionAsyncToolsDisabledParams betaManagedAgentsSessionAsyncToolsDisabledParams
    )
        : base(betaManagedAgentsSessionAsyncToolsDisabledParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsSessionAsyncToolsDisabledParams(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("disabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsSessionAsyncToolsDisabledParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsSessionAsyncToolsDisabledParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsSessionAsyncToolsDisabledParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsSessionAsyncToolsDisabledParamsFromRaw
    : IFromRawJson<BetaManagedAgentsSessionAsyncToolsDisabledParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsSessionAsyncToolsDisabledParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsSessionAsyncToolsDisabledParams.FromRawUnchecked(rawData);
}
