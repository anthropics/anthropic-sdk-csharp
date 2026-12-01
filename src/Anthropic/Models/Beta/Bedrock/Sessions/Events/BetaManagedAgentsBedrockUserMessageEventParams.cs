using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// Parameters for sending a user message to the session.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockUserMessageEventParams,
        BetaManagedAgentsBedrockUserMessageEventParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockUserMessageEventParams : JsonModel
{
    /// <summary>
    /// Array of content blocks for the user message.
    /// </summary>
    public required IReadOnlyList<BetaManagedAgentsBedrockUserContentBlock> Content
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaManagedAgentsBedrockUserContentBlock>
            >("content");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsBedrockUserContentBlock>>(
                "content",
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
        foreach (var item in this.Content)
        {
            item.Validate();
        }
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("user.message")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsBedrockUserMessageEventParams()
    {
        this.Type = JsonSerializer.SerializeToElement("user.message");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockUserMessageEventParams(
        BetaManagedAgentsBedrockUserMessageEventParams betaManagedAgentsBedrockUserMessageEventParams
    )
        : base(betaManagedAgentsBedrockUserMessageEventParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockUserMessageEventParams(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("user.message");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockUserMessageEventParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockUserMessageEventParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockUserMessageEventParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockUserMessageEventParams(
        IReadOnlyList<BetaManagedAgentsBedrockUserContentBlock> content
    )
        : this()
    {
        this.Content = content;
    }
}

class BetaManagedAgentsBedrockUserMessageEventParamsFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockUserMessageEventParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockUserMessageEventParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockUserMessageEventParams.FromRawUnchecked(rawData);
}
