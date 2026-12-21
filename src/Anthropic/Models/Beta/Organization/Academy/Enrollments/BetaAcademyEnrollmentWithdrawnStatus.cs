using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Academy.Enrollments;

/// <summary>
/// The member has withdrawn from the course.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaAcademyEnrollmentWithdrawnStatus,
        BetaAcademyEnrollmentWithdrawnStatusFromRaw
    >)
)]
public sealed record class BetaAcademyEnrollmentWithdrawnStatus : JsonModel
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

    public BetaAcademyEnrollmentWithdrawnStatus()
    {
        this.Type = JsonSerializer.SerializeToElement("withdrawn");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaAcademyEnrollmentWithdrawnStatus(
        BetaAcademyEnrollmentWithdrawnStatus betaAcademyEnrollmentWithdrawnStatus
    )
        : base(betaAcademyEnrollmentWithdrawnStatus) { }
#pragma warning restore CS8618

    public BetaAcademyEnrollmentWithdrawnStatus(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("withdrawn");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaAcademyEnrollmentWithdrawnStatus(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaAcademyEnrollmentWithdrawnStatusFromRaw.FromRawUnchecked"/>
    public static BetaAcademyEnrollmentWithdrawnStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaAcademyEnrollmentWithdrawnStatusFromRaw
    : IFromRawJson<BetaAcademyEnrollmentWithdrawnStatus>
{
    /// <inheritdoc/>
    public BetaAcademyEnrollmentWithdrawnStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaAcademyEnrollmentWithdrawnStatus.FromRawUnchecked(rawData);
}
