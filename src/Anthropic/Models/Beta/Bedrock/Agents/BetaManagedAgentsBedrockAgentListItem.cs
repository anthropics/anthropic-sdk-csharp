using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// A Managed Agents `agent` on Amazon Bedrock, as a list returns it, with only these
/// fields. To read the other fields, such as `system`, `tools` and `metadata`, retrieve
/// the agent by its `id`, with `version` for a version that is not the current one.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockAgentListItem,
        BetaManagedAgentsBedrockAgentListItemFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockAgentListItem : JsonModel
{
    /// <summary>
    /// Unique identifier of the agent.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// When the agent was archived. Null if not archived.
    /// </summary>
    public required DateTimeOffset? ArchivedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("archived_at");
        }
        init { this._rawData.Set("archived_at", value); }
    }

    /// <summary>
    /// When version 1 was created. The same on every version.
    /// </summary>
    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// Model the agent uses. A list returns only the model's `id`.
    /// </summary>
    public required BetaManagedAgentsBedrockAgentListItemModel Model
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsBedrockAgentListItemModel>(
                "model"
            );
        }
        init { this._rawData.Set("model", value); }
    }

    /// <summary>
    /// Human-readable name of the agent.
    /// </summary>
    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// ARN of the agent itself, not of an IAM role. It never changes. Null for an
    /// agent that was created without one.
    /// </summary>
    public required string? ResourceArn
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("resource_arn");
        }
        init { this._rawData.Set("resource_arn", value); }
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

    /// <summary>
    /// When this version was written.
    /// </summary>
    public required DateTimeOffset UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <summary>
    /// The version of the agent that this item shows. In the list of agents, it is
    /// the agent's current version. In the list of an agent's versions, each item
    /// shows a different version. Starts at 1 and increments when an update changes
    /// the agent.
    /// </summary>
    public required int Version
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("version");
        }
        init { this._rawData.Set("version", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.ArchivedAt;
        _ = this.CreatedAt;
        this.Model.Validate();
        _ = this.Name;
        _ = this.ResourceArn;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("agent")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.UpdatedAt;
        _ = this.Version;
    }

    public BetaManagedAgentsBedrockAgentListItem()
    {
        this.Type = JsonSerializer.SerializeToElement("agent");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockAgentListItem(
        BetaManagedAgentsBedrockAgentListItem betaManagedAgentsBedrockAgentListItem
    )
        : base(betaManagedAgentsBedrockAgentListItem) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockAgentListItem(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("agent");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockAgentListItem(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockAgentListItemFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockAgentListItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockAgentListItemFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockAgentListItem>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockAgentListItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockAgentListItem.FromRawUnchecked(rawData);
}
