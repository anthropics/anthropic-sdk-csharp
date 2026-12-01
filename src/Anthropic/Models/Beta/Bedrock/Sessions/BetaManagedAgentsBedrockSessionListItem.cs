using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// A Managed Agents `session` on Amazon Bedrock, as the list of sessions returns
/// it. This type has only these fields. Of a session's resources, a list shows only
/// the memory stores, each as its type tag and two IDs. To read the other fields,
/// such as `metadata`, `stats`, the full `agent` and every resource in full, retrieve
/// the session by its `id`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockSessionListItem,
        BetaManagedAgentsBedrockSessionListItemFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockSessionListItem : JsonModel
{
    /// <summary>
    /// Unique identifier of the session.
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
    /// The ID and the version of the agent that the session was created from. Retrieve
    /// the session to read its copy of the agent.
    /// </summary>
    public required BetaManagedAgentsBedrockSessionListItemAgent Agent
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsBedrockSessionListItemAgent>(
                "agent"
            );
        }
        init { this._rawData.Set("agent", value); }
    }

    /// <summary>
    /// When the session was archived. Null if not archived.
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
    /// When the session was created.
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
    /// True when the caller that made this list request created the session. Otherwise false.
    /// </summary>
    public required bool CreatedByMe
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("created_by_me");
        }
        init { this._rawData.Set("created_by_me", value); }
    }

    /// <summary>
    /// ARN of the session itself, not of an IAM role. It never changes. Null for
    /// a session that was created without one.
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

    /// <summary>
    /// The session's memory store resources, each as its type tag and two IDs. A
    /// list shows no other kind of resource: a session whose resources are all of
    /// other kinds has an empty list here. Retrieve the session to read every resource
    /// in full.
    /// </summary>
    public required IReadOnlyList<BetaManagedAgentsBedrockSessionListItemResource> Resources
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaManagedAgentsBedrockSessionListItemResource>
            >("resources");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsBedrockSessionListItemResource>>(
                "resources",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Current status of the session.
    /// </summary>
    public required ApiEnum<string, BetaManagedAgentsBedrockSessionListItemStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, BetaManagedAgentsBedrockSessionListItemStatus>
            >("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// Human-readable session title. Null until set.
    /// </summary>
    public required string? Title
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("title");
        }
        init { this._rawData.Set("title", value); }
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
    /// When the session was last updated.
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
    /// Cumulative token usage for the session. A list returns only `input_tokens`
    /// and `output_tokens`.
    /// </summary>
    public required BetaManagedAgentsBedrockSessionListItemUsage? Usage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsBedrockSessionListItemUsage>(
                "usage"
            );
        }
        init { this._rawData.Set("usage", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.Agent.Validate();
        _ = this.ArchivedAt;
        _ = this.CreatedAt;
        _ = this.CreatedByMe;
        _ = this.ResourceArn;
        foreach (var item in this.Resources)
        {
            item.Validate();
        }
        this.Status.Validate();
        _ = this.Title;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("session")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.UpdatedAt;
        this.Usage?.Validate();
    }

    public BetaManagedAgentsBedrockSessionListItem()
    {
        this.Type = JsonSerializer.SerializeToElement("session");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockSessionListItem(
        BetaManagedAgentsBedrockSessionListItem betaManagedAgentsBedrockSessionListItem
    )
        : base(betaManagedAgentsBedrockSessionListItem) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockSessionListItem(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("session");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockSessionListItem(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockSessionListItemFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockSessionListItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockSessionListItemFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockSessionListItem>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockSessionListItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockSessionListItem.FromRawUnchecked(rawData);
}

/// <summary>
/// Current status of the session.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsBedrockSessionListItemStatusConverter))]
public enum BetaManagedAgentsBedrockSessionListItemStatus
{
    /// <summary>
    /// Transient error occurred, retrying automatically.
    /// </summary>
    Rescheduling = 1119503949,

    /// <summary>
    /// Agent is actively executing.
    /// </summary>
    Running = 1021872976,

    /// <summary>
    /// Agent is waiting for input, including user messages or tool confirmations.
    /// Sessions start in idle.
    /// </summary>
    Idle = 1049175565,

    /// <summary>
    /// Session has ended, either due to an error or completion.
    /// </summary>
    Terminated = 204140668,
}

sealed class BetaManagedAgentsBedrockSessionListItemStatusConverter
    : JsonConverter<BetaManagedAgentsBedrockSessionListItemStatus>
{
    public override BetaManagedAgentsBedrockSessionListItemStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "rescheduling" => BetaManagedAgentsBedrockSessionListItemStatus.Rescheduling,
            "running" => BetaManagedAgentsBedrockSessionListItemStatus.Running,
            "idle" => BetaManagedAgentsBedrockSessionListItemStatus.Idle,
            "terminated" => BetaManagedAgentsBedrockSessionListItemStatus.Terminated,
            _ => (BetaManagedAgentsBedrockSessionListItemStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockSessionListItemStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockSessionListItemStatus.Rescheduling => "rescheduling",
                BetaManagedAgentsBedrockSessionListItemStatus.Running => "running",
                BetaManagedAgentsBedrockSessionListItemStatus.Idle => "idle",
                BetaManagedAgentsBedrockSessionListItemStatus.Terminated => "terminated",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
