using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Academy.Enrollments;

/// <summary>
/// The member has enrolled.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaAcademyEnrollmentEnrolledStatus,
        BetaAcademyEnrollmentEnrolledStatusFromRaw
    >)
)]
public sealed record class BetaAcademyEnrollmentEnrolledStatus : JsonModel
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

    public BetaAcademyEnrollmentEnrolledStatus()
    {
        this.Type = JsonSerializer.SerializeToElement("enrolled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaAcademyEnrollmentEnrolledStatus(
        BetaAcademyEnrollmentEnrolledStatus betaAcademyEnrollmentEnrolledStatus
    )
        : base(betaAcademyEnrollmentEnrolledStatus) { }
#pragma warning restore CS8618

    public BetaAcademyEnrollmentEnrolledStatus(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("enrolled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaAcademyEnrollmentEnrolledStatus(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaAcademyEnrollmentEnrolledStatusFromRaw.FromRawUnchecked"/>
    public static BetaAcademyEnrollmentEnrolledStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaAcademyEnrollmentEnrolledStatusFromRaw : IFromRawJson<BetaAcademyEnrollmentEnrolledStatus>
{
    /// <inheritdoc/>
    public BetaAcademyEnrollmentEnrolledStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaAcademyEnrollmentEnrolledStatus.FromRawUnchecked(rawData);
}
