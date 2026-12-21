using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Academy.Enrollments;

/// <summary>
/// The member has withdrawn from the course.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        AcademyEnrollmentWithdrawnStatus,
        AcademyEnrollmentWithdrawnStatusFromRaw
    >)
)]
public sealed record class AcademyEnrollmentWithdrawnStatus : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("withdrawn")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public AcademyEnrollmentWithdrawnStatus()
    {
        this.Type = JsonSerializer.SerializeToElement("withdrawn");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AcademyEnrollmentWithdrawnStatus(
        AcademyEnrollmentWithdrawnStatus academyEnrollmentWithdrawnStatus
    )
        : base(academyEnrollmentWithdrawnStatus) { }
#pragma warning restore CS8618

    public AcademyEnrollmentWithdrawnStatus(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("withdrawn");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AcademyEnrollmentWithdrawnStatus(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AcademyEnrollmentWithdrawnStatusFromRaw.FromRawUnchecked"/>
    public static AcademyEnrollmentWithdrawnStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class AcademyEnrollmentWithdrawnStatusFromRaw : IFromRawJson<AcademyEnrollmentWithdrawnStatus>
{
    /// <inheritdoc/>
    public AcademyEnrollmentWithdrawnStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => AcademyEnrollmentWithdrawnStatus.FromRawUnchecked(rawData);
}
