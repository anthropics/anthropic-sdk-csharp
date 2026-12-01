using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// The person left without choosing. The tool call ends with an error result.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockMcpElicitationCancel,
        BetaManagedAgentsBedrockMcpElicitationCancelFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockMcpElicitationCancel : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("cancel")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsBedrockMcpElicitationCancel()
    {
        this.Type = JsonSerializer.SerializeToElement("cancel");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockMcpElicitationCancel(
        BetaManagedAgentsBedrockMcpElicitationCancel betaManagedAgentsBedrockMcpElicitationCancel
    )
        : base(betaManagedAgentsBedrockMcpElicitationCancel) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockMcpElicitationCancel(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("cancel");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockMcpElicitationCancel(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockMcpElicitationCancelFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockMcpElicitationCancel FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockMcpElicitationCancelFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockMcpElicitationCancel>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockMcpElicitationCancel FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockMcpElicitationCancel.FromRawUnchecked(rawData);
}
