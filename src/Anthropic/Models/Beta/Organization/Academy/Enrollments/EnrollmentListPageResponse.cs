using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Organization.Academy.Enrollments;

[JsonConverter(
    typeof(JsonModelConverter<EnrollmentListPageResponse, EnrollmentListPageResponseFromRaw>)
)]
public sealed record class EnrollmentListPageResponse : JsonModel
{
    public required IReadOnlyList<BetaAcademyEnrollment> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<BetaAcademyEnrollment>>("data");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaAcademyEnrollment>>(
                "data",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Token to provide in as `page` in the subsequent request to retrieve the next
    /// page of data.
    /// </summary>
    public required string? NextPage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("next_page");
        }
        init { this._rawData.Set("next_page", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Data)
        {
            item.Validate();
        }
        _ = this.NextPage;
    }

    public EnrollmentListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public EnrollmentListPageResponse(EnrollmentListPageResponse enrollmentListPageResponse)
        : base(enrollmentListPageResponse) { }
#pragma warning restore CS8618

    public EnrollmentListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    EnrollmentListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="EnrollmentListPageResponseFromRaw.FromRawUnchecked"/>
    public static EnrollmentListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class EnrollmentListPageResponseFromRaw : IFromRawJson<EnrollmentListPageResponse>
{
    /// <inheritdoc/>
    public EnrollmentListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => EnrollmentListPageResponse.FromRawUnchecked(rawData);
}
