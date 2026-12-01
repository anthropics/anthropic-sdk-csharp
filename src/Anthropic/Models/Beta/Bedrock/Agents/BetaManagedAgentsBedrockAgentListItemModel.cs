using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Models.Beta.Agents;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// The model of an `agent` in a list on Amazon Bedrock: its ID only. Retrieve the
/// agent to read the model's other settings.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockAgentListItemModel,
        BetaManagedAgentsBedrockAgentListItemModelFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockAgentListItemModel : JsonModel
{
    /// <summary>
    /// The model that will power your agent.
    ///
    /// <para>See [models](https://docs.anthropic.com/en/docs/models-overview) for
    /// additional details and options.</para>
    /// </summary>
    public required ApiEnum<string, BetaManagedAgentsModel> ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, BetaManagedAgentsModel>>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.ID.Raw();
    }

    public BetaManagedAgentsBedrockAgentListItemModel() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockAgentListItemModel(
        BetaManagedAgentsBedrockAgentListItemModel betaManagedAgentsBedrockAgentListItemModel
    )
        : base(betaManagedAgentsBedrockAgentListItemModel) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockAgentListItemModel(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockAgentListItemModel(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockAgentListItemModelFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockAgentListItemModel FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockAgentListItemModel(ApiEnum<string, BetaManagedAgentsModel> id)
        : this()
    {
        this.ID = id;
    }
}

class BetaManagedAgentsBedrockAgentListItemModelFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockAgentListItemModel>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockAgentListItemModel FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockAgentListItemModel.FromRawUnchecked(rawData);
}
