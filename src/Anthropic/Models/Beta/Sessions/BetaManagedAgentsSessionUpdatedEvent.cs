using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions;

/// <summary>
/// Emitted when an UpdateSession request changed at least one field. Carries only
/// the fields that changed; absent fields were not part of the update. The new configuration
/// applies from the next turn.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsSessionUpdatedEvent,
        BetaManagedAgentsSessionUpdatedEventFromRaw
    >)
)]
public sealed record class BetaManagedAgentsSessionUpdatedEvent : JsonModel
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
    public BetaManagedAgentsSessionAgent? Agent
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsSessionAgent>("agent");
        }
        init { this._rawData.Set("agent", value); }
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
    /// The session's full metadata bag after the update. Present when the update
    /// set non-empty metadata; absent when metadata was unchanged or cleared to empty.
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
        init { this._rawData.Set("title", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.ProcessedAt;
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

    internal override string Redact(string json) =>
        FriendlyJsonPrinter.Redact(json, "mcp_servers.url");

    public BetaManagedAgentsSessionUpdatedEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("session.updated");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsSessionUpdatedEvent(
        BetaManagedAgentsSessionUpdatedEvent betaManagedAgentsSessionUpdatedEvent
    )
        : base(betaManagedAgentsSessionUpdatedEvent) { }
#pragma warning restore CS8618

    public BetaManagedAgentsSessionUpdatedEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("session.updated");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsSessionUpdatedEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsSessionUpdatedEventFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsSessionUpdatedEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsSessionUpdatedEventFromRaw
    : IFromRawJson<BetaManagedAgentsSessionUpdatedEvent>
{
    /// <inheritdoc/>
    public BetaManagedAgentsSessionUpdatedEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsSessionUpdatedEvent.FromRawUnchecked(rawData);
}
