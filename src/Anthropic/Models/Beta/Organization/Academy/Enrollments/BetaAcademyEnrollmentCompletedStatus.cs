using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Academy.Enrollments;

/// <summary>
/// The member has completed the course.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaAcademyEnrollmentCompletedStatus,
        BetaAcademyEnrollmentCompletedStatusFromRaw
    >)
)]
public sealed record class BetaAcademyEnrollmentCompletedStatus : JsonModel
{
    /// <summary>
    /// RFC 3339 timestamp of when the member completed the course; null when the
    /// date is not known.
    /// </summary>
    public required DateTimeOffset? CompletedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("completed_at");
        }
        init { this._rawData.Set("completed_at", value); }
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
        _ = this.CompletedAt;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("completed")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaAcademyEnrollmentCompletedStatus()
    {
        this.Type = JsonSerializer.SerializeToElement("completed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaAcademyEnrollmentCompletedStatus(
        BetaAcademyEnrollmentCompletedStatus betaAcademyEnrollmentCompletedStatus
    )
        : base(betaAcademyEnrollmentCompletedStatus) { }
#pragma warning restore CS8618

    public BetaAcademyEnrollmentCompletedStatus(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("completed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaAcademyEnrollmentCompletedStatus(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaAcademyEnrollmentCompletedStatusFromRaw.FromRawUnchecked"/>
    public static BetaAcademyEnrollmentCompletedStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaAcademyEnrollmentCompletedStatus(DateTimeOffset? completedAt)
        : this()
    {
        this.CompletedAt = completedAt;
    }
}

class BetaAcademyEnrollmentCompletedStatusFromRaw
    : IFromRawJson<BetaAcademyEnrollmentCompletedStatus>
{
    /// <inheritdoc/>
    public BetaAcademyEnrollmentCompletedStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaAcademyEnrollmentCompletedStatus.FromRawUnchecked(rawData);
}
