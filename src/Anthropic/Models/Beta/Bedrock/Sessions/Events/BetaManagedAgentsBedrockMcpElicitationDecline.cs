using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// The person said no. The tool call ends with an error result.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockMcpElicitationDecline,
        BetaManagedAgentsBedrockMcpElicitationDeclineFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockMcpElicitationDecline : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("decline")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsBedrockMcpElicitationDecline()
    {
        this.Type = JsonSerializer.SerializeToElement("decline");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockMcpElicitationDecline(
        BetaManagedAgentsBedrockMcpElicitationDecline betaManagedAgentsBedrockMcpElicitationDecline
    )
        : base(betaManagedAgentsBedrockMcpElicitationDecline) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockMcpElicitationDecline(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("decline");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockMcpElicitationDecline(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockMcpElicitationDeclineFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockMcpElicitationDecline FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockMcpElicitationDeclineFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockMcpElicitationDecline>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockMcpElicitationDecline FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockMcpElicitationDecline.FromRawUnchecked(rawData);
}
