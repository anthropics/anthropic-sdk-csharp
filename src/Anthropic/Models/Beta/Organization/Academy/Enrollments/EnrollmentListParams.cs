using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Academy.Enrollments;

/// <summary>
/// List the Academy Enrollments of the organization's members. Each one shows a
/// member's progress in one Claude Academy course.
///
/// <para>The list includes only current members' enrollments that count toward the
/// organization. An enrollment usually counts toward the organization that the member
/// was signed in to when they enrolled. An enrollment can leave the list without
/// notice, such as when a member leaves the organization or deletes their Claude
/// Academy data.</para>
///
/// <para>**Accepted credentials:** an Admin API key with the `read:academy` scope.</para>
///
/// <para>This endpoint is available to Claude Enterprise organizations only. It
/// is not available to Claude Platform (Claude Console) organizations, or to organizations
/// with HIPAA readiness enabled.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class EnrollmentListParams : ParamsBase
{
    /// <summary>
    /// Number of items to return per page.
    ///
    /// <para>Defaults to `20`. Ranges from `1` to `1000`.</para>
    /// </summary>
    public long? Limit
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<long>("limit");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("limit");
                return;
            }

            this._rawQueryData.Set("limit", value);
        }
    }

    /// <summary>
    /// Sort direction. Defaults to `desc`, newest first.
    /// </summary>
    public ApiEnum<string, BetaAcademyEnrollmentListOrder>? Order
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<
                ApiEnum<string, BetaAcademyEnrollmentListOrder>
            >("order");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("order");
                return;
            }

            this._rawQueryData.Set("order", value);
        }
    }

    /// <summary>
    /// Timestamp field to sort by. Defaults to `created_at`. Enrollments with the
    /// same timestamp are sorted by `id`.
    /// </summary>
    public ApiEnum<string, BetaAcademyEnrollmentListOrderBy>? OrderBy
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<
                ApiEnum<string, BetaAcademyEnrollmentListOrderBy>
            >("order_by");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("order_by");
                return;
            }

            this._rawQueryData.Set("order_by", value);
        }
    }

    /// <summary>
    /// Optionally set to the `next_page` token from the previous response.
    /// </summary>
    public string? Page
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("page");
        }
        init { this._rawQueryData.Set("page", value); }
    }

    /// <summary>
    /// Filter by `updated_at`, as an RFC 3339 timestamp. Set `order_by=updated_at`
    /// too. You can combine [gte], [gt], [lte] and [lt]. [gte] and [gt] also return
    /// enrollments updated slightly before the timestamp.
    /// </summary>
    public DateTimeOffset? UpdatedAtGt
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<DateTimeOffset>("updated_at[gt]");
        }
        init { this._rawQueryData.Set("updated_at[gt]", value); }
    }

    /// <summary>
    /// Filter by `updated_at`, as an RFC 3339 timestamp. Set `order_by=updated_at`
    /// too. You can combine [gte], [gt], [lte] and [lt]. [gte] and [gt] also return
    /// enrollments updated slightly before the timestamp.
    /// </summary>
    public DateTimeOffset? UpdatedAtGte
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<DateTimeOffset>("updated_at[gte]");
        }
        init { this._rawQueryData.Set("updated_at[gte]", value); }
    }

    /// <summary>
    /// Filter by `updated_at`, as an RFC 3339 timestamp. Set `order_by=updated_at`
    /// too. You can combine [gte], [gt], [lte] and [lt]. [gte] and [gt] also return
    /// enrollments updated slightly before the timestamp.
    /// </summary>
    public DateTimeOffset? UpdatedAtLt
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<DateTimeOffset>("updated_at[lt]");
        }
        init { this._rawQueryData.Set("updated_at[lt]", value); }
    }

    /// <summary>
    /// Filter by `updated_at`, as an RFC 3339 timestamp. Set `order_by=updated_at`
    /// too. You can combine [gte], [gt], [lte] and [lt]. [gte] and [gt] also return
    /// enrollments updated slightly before the timestamp.
    /// </summary>
    public DateTimeOffset? UpdatedAtLte
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<DateTimeOffset>("updated_at[lte]");
        }
        init { this._rawQueryData.Set("updated_at[lte]", value); }
    }

    /// <summary>
    /// Optional header to specify the beta version(s) you want to use.
    /// </summary>
    public IReadOnlyList<ApiEnum<string, AnthropicBeta>>? Betas
    {
        get
        {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableStruct<
                ImmutableArray<ApiEnum<string, AnthropicBeta>>
            >("anthropic-beta");
        }
        init
        {
            if (value == null)
            {
                this._rawHeaderData.Remove("anthropic-beta");
                return;
            }

            this._rawHeaderData.Set<ImmutableArray<ApiEnum<string, AnthropicBeta>>?>(
                "anthropic-beta",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public EnrollmentListParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public EnrollmentListParams(EnrollmentListParams enrollmentListParams)
        : base(enrollmentListParams) { }
#pragma warning restore CS8618

    public EnrollmentListParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    EnrollmentListParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static EnrollmentListParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData)
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(EnrollmentListParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/') + "/v1/organizations/academy/enrollments"
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route => "/v1/organizations/academy/enrollments";

    internal override IReadOnlyList<string> QueryParams =>
        [
            "limit",
            "order",
            "order_by",
            "page",
            "updated_at[gt]",
            "updated_at[gte]",
            "updated_at[lt]",
            "updated_at[lte]",
        ];

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// Sort direction. Defaults to `desc`, newest first.
/// </summary>
[JsonConverter(typeof(BetaAcademyEnrollmentListOrderConverter))]
public enum BetaAcademyEnrollmentListOrder
{
    Asc = 755640198,
    Desc = 1005339449,
}

sealed class BetaAcademyEnrollmentListOrderConverter : JsonConverter<BetaAcademyEnrollmentListOrder>
{
    public override BetaAcademyEnrollmentListOrder Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "asc" => BetaAcademyEnrollmentListOrder.Asc,
            "desc" => BetaAcademyEnrollmentListOrder.Desc,
            _ => (BetaAcademyEnrollmentListOrder)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaAcademyEnrollmentListOrder value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaAcademyEnrollmentListOrder.Asc => "asc",
                BetaAcademyEnrollmentListOrder.Desc => "desc",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Timestamp field to sort by. Defaults to `created_at`. Enrollments with the same
/// timestamp are sorted by `id`.
/// </summary>
[JsonConverter(typeof(BetaAcademyEnrollmentListOrderByConverter))]
public enum BetaAcademyEnrollmentListOrderBy
{
    CreatedAt = 1607052486,
    UpdatedAt = 1777428345,
}

sealed class BetaAcademyEnrollmentListOrderByConverter
    : JsonConverter<BetaAcademyEnrollmentListOrderBy>
{
    public override BetaAcademyEnrollmentListOrderBy Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "created_at" => BetaAcademyEnrollmentListOrderBy.CreatedAt,
            "updated_at" => BetaAcademyEnrollmentListOrderBy.UpdatedAt,
            _ => (BetaAcademyEnrollmentListOrderBy)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaAcademyEnrollmentListOrderBy value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaAcademyEnrollmentListOrderBy.CreatedAt => "created_at",
                BetaAcademyEnrollmentListOrderBy.UpdatedAt => "updated_at",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
