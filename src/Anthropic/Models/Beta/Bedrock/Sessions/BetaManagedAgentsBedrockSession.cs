using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Sessions;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// A Managed Agents `session` on Amazon Bedrock.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockSession,
        BetaManagedAgentsBedrockSessionFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockSession : JsonModel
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
    /// The session's copy of its agent.
    /// </summary>
    public required BetaManagedAgentsBedrockSessionAgent Agent
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsBedrockSessionAgent>("agent");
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
    /// The session's enforced spend ceiling, or null when no budget is set. The field
    /// can also be absent: read that as no budget.
    /// </summary>
    public required BetaManagedAgentsBudgetLimit? Budget
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsBudgetLimit>("budget");
        }
        init { this._rawData.Set("budget", value); }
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
    /// The caller that created the session. Null when no creator was recorded.
    /// </summary>
    public required BetaManagedAgentsCallerIdentity? CreatedBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsCallerIdentity>("created_by");
        }
        init { this._rawData.Set("created_by", value); }
    }

    /// <summary>
    /// ARN of the sandbox where the session's built-in tools run.
    /// </summary>
    public required string EnvironmentID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("environment_id");
        }
        init { this._rawData.Set("environment_id", value); }
    }

    /// <summary>
    /// Arbitrary key-value metadata.
    /// </summary>
    public required IReadOnlyDictionary<string, string> Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<FrozenDictionary<string, string>>("metadata");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, string>>(
                "metadata",
                FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Per-outcome evaluation state. Amazon Bedrock does not support outcomes, so
    /// the list is empty unless the session already holds one.
    /// </summary>
    public required IReadOnlyList<BetaManagedAgentsOutcomeEvaluationResource> OutcomeEvaluations
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaManagedAgentsOutcomeEvaluationResource>
            >("outcome_evaluations");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsOutcomeEvaluationResource>>(
                "outcome_evaluations",
                ImmutableArray.ToImmutableArray(value)
            );
        }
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
    /// Resources of the session's sandbox. They cannot be changed after the session
    /// is created.
    /// </summary>
    public required IReadOnlyList<BetaManagedAgentsBedrockSessionResource> Resources
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaManagedAgentsBedrockSessionResource>
            >("resources");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsBedrockSessionResource>>(
                "resources",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Timing statistics for the session.
    /// </summary>
    public required BetaManagedAgentsSessionStats Stats
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsSessionStats>("stats");
        }
        init { this._rawData.Set("stats", value); }
    }

    /// <summary>
    /// Current status of the session.
    /// </summary>
    public required ApiEnum<string, BetaManagedAgentsBedrockSessionStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, BetaManagedAgentsBedrockSessionStatus>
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
    /// Cumulative token usage for the session.
    /// </summary>
    public required BetaManagedAgentsSessionUsage Usage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaManagedAgentsSessionUsage>("usage");
        }
        init { this._rawData.Set("usage", value); }
    }

    /// <summary>
    /// Absolute path in the sandbox where the session's built-in tools start.
    /// </summary>
    public required string WorkingDirectory
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("working_directory");
        }
        init { this._rawData.Set("working_directory", value); }
    }

    /// <summary>
    /// The IAM role that the session runs as, as an object: `{"type": "aws_role",
    /// "role_arn": "&lt;role ARN&gt;"}`. The role is set when the session is created
    /// and does not change. It is not the execution role of the sandbox that `environment_id`
    /// names. This field is null only for a session that was stored with no role,
    /// which no request can create.
    /// </summary>
    public BetaManagedAgentsBedrockExecutionIdentity? ExecutionIdentity
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaManagedAgentsBedrockExecutionIdentity>(
                "execution_identity"
            );
        }
        init { this._rawData.Set("execution_identity", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.Agent.Validate();
        _ = this.ArchivedAt;
        this.Budget?.Validate();
        _ = this.CreatedAt;
        this.CreatedBy?.Validate();
        _ = this.EnvironmentID;
        _ = this.Metadata;
        foreach (var item in this.OutcomeEvaluations)
        {
            item.Validate();
        }
        _ = this.ResourceArn;
        foreach (var item in this.Resources)
        {
            item.Validate();
        }
        this.Stats.Validate();
        this.Status.Validate();
        _ = this.Title;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("session")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.UpdatedAt;
        this.Usage.Validate();
        _ = this.WorkingDirectory;
        this.ExecutionIdentity?.Validate();
    }

    public BetaManagedAgentsBedrockSession()
    {
        this.Type = JsonSerializer.SerializeToElement("session");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockSession(
        BetaManagedAgentsBedrockSession betaManagedAgentsBedrockSession
    )
        : base(betaManagedAgentsBedrockSession) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockSession(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("session");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockSession(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockSessionFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockSession FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockSessionFromRaw : IFromRawJson<BetaManagedAgentsBedrockSession>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockSession FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockSession.FromRawUnchecked(rawData);
}

/// <summary>
/// Current status of the session.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsBedrockSessionStatusConverter))]
public enum BetaManagedAgentsBedrockSessionStatus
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

sealed class BetaManagedAgentsBedrockSessionStatusConverter
    : JsonConverter<BetaManagedAgentsBedrockSessionStatus>
{
    public override BetaManagedAgentsBedrockSessionStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "rescheduling" => BetaManagedAgentsBedrockSessionStatus.Rescheduling,
            "running" => BetaManagedAgentsBedrockSessionStatus.Running,
            "idle" => BetaManagedAgentsBedrockSessionStatus.Idle,
            "terminated" => BetaManagedAgentsBedrockSessionStatus.Terminated,
            _ => (BetaManagedAgentsBedrockSessionStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockSessionStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockSessionStatus.Rescheduling => "rescheduling",
                BetaManagedAgentsBedrockSessionStatus.Running => "running",
                BetaManagedAgentsBedrockSessionStatus.Idle => "idle",
                BetaManagedAgentsBedrockSessionStatus.Terminated => "terminated",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
