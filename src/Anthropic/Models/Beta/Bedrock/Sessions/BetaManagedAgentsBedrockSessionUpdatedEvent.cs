using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Sessions;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// Emitted when a session update changed at least one field. The new configuration
/// applies from the next turn.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockSessionUpdatedEvent,
        BetaManagedAgentsBedrockSessionUpdatedEventFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockSessionUpdatedEvent : JsonModel
{
    /// <summary>
    /// Unique identifier for this event.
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
    /// Timestamp when the update was applied.
    /// </summary>
    public required DateTimeOffset ProcessedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("processed_at");
        }
        init { this._rawData.Set("processed_at", value); }
    }

    /// <summary>
    /// The caller that made the update. Null when none was recorded.
    /// </summary>
    public required BetaManagedAgentsCallerIdentity? SentBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsCallerIdentity>("sent_by");
        }
        init { this._rawData.Set("sent_by", value); }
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
    /// The session's effective agent configuration after the update. Present only
    /// when the update changed `agent` (tools or mcp_servers); when present it is
    /// the full materialised snapshot, not a diff.
    /// </summary>
    public BetaManagedAgentsBedrockSessionAgent? Agent
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsBedrockSessionAgent>("agent");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("agent");
                return;
            }

            this._rawData.Set("agent", value);
        }
    }

    /// <summary>
    /// The session's budget after the update: the new budget when set or replaced,
    /// or null when the update removed it. Present only when the update changed
    /// the budget.
    /// </summary>
    public BetaManagedAgentsBudgetLimit? Budget
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsBudgetLimit>("budget");
        }
        init { this._rawData.Set("budget", value); }
    }

    /// <summary>
    /// The session's full metadata after the update, when this field has entries.
    /// If the field is absent or `{}`, the metadata did not change or was cleared.
    /// To get the metadata, read the session.
    /// </summary>
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, string>>("metadata");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("metadata");
                return;
            }

            this._rawData.Set<FrozenDictionary<string, string>?>(
                "metadata",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// The session's new title. Present only when the update changed it.
    /// </summary>
    public string? Title
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("title");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("title");
                return;
            }

            this._rawData.Set("title", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.ProcessedAt;
        this.SentBy?.Validate();
        if (
            !JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("session.updated"))
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        this.Agent?.Validate();
        this.Budget?.Validate();
        _ = this.Metadata;
        _ = this.Title;
    }

    public BetaManagedAgentsBedrockSessionUpdatedEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("session.updated");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockSessionUpdatedEvent(
        BetaManagedAgentsBedrockSessionUpdatedEvent betaManagedAgentsBedrockSessionUpdatedEvent
    )
        : base(betaManagedAgentsBedrockSessionUpdatedEvent) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockSessionUpdatedEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("session.updated");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockSessionUpdatedEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockSessionUpdatedEventFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockSessionUpdatedEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockSessionUpdatedEventFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockSessionUpdatedEvent>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockSessionUpdatedEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockSessionUpdatedEvent.FromRawUnchecked(rawData);
}
