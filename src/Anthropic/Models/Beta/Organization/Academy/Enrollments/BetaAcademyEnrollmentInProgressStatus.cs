using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Academy.Enrollments;

/// <summary>
/// The member has started a lesson.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaAcademyEnrollmentInProgressStatus,
        BetaAcademyEnrollmentInProgressStatusFromRaw
    >)
)]
public sealed record class BetaAcademyEnrollmentInProgressStatus : JsonModel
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

    public BetaAcademyEnrollmentInProgressStatus()
    {
        this.Type = JsonSerializer.SerializeToElement("in_progress");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaAcademyEnrollmentInProgressStatus(
        BetaAcademyEnrollmentInProgressStatus betaAcademyEnrollmentInProgressStatus
    )
        : base(betaAcademyEnrollmentInProgressStatus) { }
#pragma warning restore CS8618

    public BetaAcademyEnrollmentInProgressStatus(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("in_progress");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaAcademyEnrollmentInProgressStatus(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaAcademyEnrollmentInProgressStatusFromRaw.FromRawUnchecked"/>
    public static BetaAcademyEnrollmentInProgressStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaAcademyEnrollmentInProgressStatusFromRaw
    : IFromRawJson<BetaAcademyEnrollmentInProgressStatus>
{
    /// <inheritdoc/>
    public BetaAcademyEnrollmentInProgressStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaAcademyEnrollmentInProgressStatus.FromRawUnchecked(rawData);
}
