using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Academy.Enrollments;

/// <summary>
/// The member has enrolled.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        AcademyEnrollmentEnrolledStatus,
        AcademyEnrollmentEnrolledStatusFromRaw
    >)
)]
public sealed record class AcademyEnrollmentEnrolledStatus : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("enrolled")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public AcademyEnrollmentEnrolledStatus()
    {
        this.Type = JsonSerializer.SerializeToElement("enrolled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AcademyEnrollmentEnrolledStatus(
        AcademyEnrollmentEnrolledStatus academyEnrollmentEnrolledStatus
    )
        : base(academyEnrollmentEnrolledStatus) { }
#pragma warning restore CS8618

    public AcademyEnrollmentEnrolledStatus(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("enrolled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AcademyEnrollmentEnrolledStatus(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AcademyEnrollmentEnrolledStatusFromRaw.FromRawUnchecked"/>
    public static AcademyEnrollmentEnrolledStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class AcademyEnrollmentEnrolledStatusFromRaw : IFromRawJson<AcademyEnrollmentEnrolledStatus>
{
    /// <inheritdoc/>
    public AcademyEnrollmentEnrolledStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => AcademyEnrollmentEnrolledStatus.FromRawUnchecked(rawData);
}
