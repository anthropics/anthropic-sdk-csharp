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
/// One member's record in one Claude Academy course.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaAcademyEnrollment, BetaAcademyEnrollmentFromRaw>))]
public sealed record class BetaAcademyEnrollment : JsonModel
{
    /// <summary>
    /// Tagged ID of the enrollment (`acen_` prefix).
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
    /// The member whose enrollment this is. Check `type` before reading the other
    /// fields, because other types can be added.
    /// </summary>
    public required BetaAcademyEnrollmentActor Actor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaAcademyEnrollmentActor>("actor");
        }
        init { this._rawData.Set("actor", value); }
    }

    /// <summary>
    /// RFC 3339 timestamp of when the member's badge for the course was issued; null
    /// while the member has no badge.
    /// </summary>
    public required DateTimeOffset? BadgeIssuedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("badge_issued_at");
        }
        init { this._rawData.Set("badge_issued_at", value); }
    }

    /// <summary>
    /// ID of the course (`acco_` prefix).
    /// </summary>
    public required string CourseID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("course_id");
        }
        init { this._rawData.Set("course_id", value); }
    }

    /// <summary>
    /// The course's current title, in English; null when the course is no longer
    /// offered to the organization.
    /// </summary>
    public required string? CourseTitle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("course_title");
        }
        init { this._rawData.Set("course_title", value); }
    }

    /// <summary>
    /// RFC 3339 timestamp of when the member first enrolled.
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
    /// How far the member got. Treat a `type` that you do not recognize as not completed.
    /// </summary>
    public required BetaAcademyEnrollmentStatus Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaAcademyEnrollmentStatus>("status");
        }
        init { this._rawData.Set("status", value); }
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
    /// RFC 3339 timestamp of the latest of: when Claude Academy recorded the enrollment,
    /// the last change to `status` or `badge_issued_at`, and when the member moved
    /// the enrollment to this organization.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.Actor.Validate();
        _ = this.BadgeIssuedAt;
        _ = this.CourseID;
        _ = this.CourseTitle;
        _ = this.CreatedAt;
        this.Status.Validate();
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("academy_enrollment")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.UpdatedAt;
    }

    public BetaAcademyEnrollment()
    {
        this.Type = JsonSerializer.SerializeToElement("academy_enrollment");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaAcademyEnrollment(BetaAcademyEnrollment betaAcademyEnrollment)
        : base(betaAcademyEnrollment) { }
#pragma warning restore CS8618

    public BetaAcademyEnrollment(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("academy_enrollment");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaAcademyEnrollment(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaAcademyEnrollmentFromRaw.FromRawUnchecked"/>
    public static BetaAcademyEnrollment FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaAcademyEnrollmentFromRaw : IFromRawJson<BetaAcademyEnrollment>
{
    /// <inheritdoc/>
    public BetaAcademyEnrollment FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaAcademyEnrollment.FromRawUnchecked(rawData);
}
