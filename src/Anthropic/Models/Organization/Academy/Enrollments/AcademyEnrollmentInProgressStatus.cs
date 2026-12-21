using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Academy.Enrollments;

/// <summary>
/// The member has started a lesson.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        AcademyEnrollmentInProgressStatus,
        AcademyEnrollmentInProgressStatusFromRaw
    >)
)]
public sealed record class AcademyEnrollmentInProgressStatus : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("in_progress")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public AcademyEnrollmentInProgressStatus()
    {
        this.Type = JsonSerializer.SerializeToElement("in_progress");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AcademyEnrollmentInProgressStatus(
        AcademyEnrollmentInProgressStatus academyEnrollmentInProgressStatus
    )
        : base(academyEnrollmentInProgressStatus) { }
#pragma warning restore CS8618

    public AcademyEnrollmentInProgressStatus(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("in_progress");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AcademyEnrollmentInProgressStatus(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AcademyEnrollmentInProgressStatusFromRaw.FromRawUnchecked"/>
    public static AcademyEnrollmentInProgressStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class AcademyEnrollmentInProgressStatusFromRaw : IFromRawJson<AcademyEnrollmentInProgressStatus>
{
    /// <inheritdoc/>
    public AcademyEnrollmentInProgressStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => AcademyEnrollmentInProgressStatus.FromRawUnchecked(rawData);
}
