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

namespace Anthropic.Models.Beta.Organization.Analytics.UserCostReport;

/// <summary>
/// [Legacy] Get per-user cost in USD across a date range.
///
/// <para>Returns cost per user, ranked by spend; `group_by[]` or `bucket_width`
/// splits a user across several rows. Use this to see which users account for the
/// most cost. Only cost attributed to a user account is included, so cost with no
/// user account, such as Code Review usage and Claude Tag usage in Slack channels,
/// is left out. Claude Tag one-to-one direct messages are included, with product
/// `claude-tag`, only for members who have connected a Claude account. To see all
/// cost by product, call `GET /v1/organizations/analytics/cost_report` with `group_by[]=product`.
/// Available to organizations on a Claude Enterprise plan. Requires an API key with
/// the `read:analytics` scope.</para>
///
/// <para>This endpoint is one of the legacy Claude Enterprise usage and cost reports.
/// For new integrations, use [`GET /v1/organizations/analytics/cost`](/docs/en/api/beta/organization/analytics/cost/list)
/// in the Usage and Cost Analytics API instead. To move an existing integration,
/// see [Migrate from the Claude Enterprise usage and cost reports](/docs/en/manage-claude/usage-cost-analytics-api#migrate-from-enterprise-analytics-reports).</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class UserCostReportListParams : ParamsBase
{
    /// <summary>
    /// Start of range, inclusive. RFC 3339 tz-aware. Must be no earlier than 2026-01-01T00:00:00Z
    /// and, on the first page, on a UTC day no more than 456 days before the current
    /// UTC day.
    /// </summary>
    public required DateTimeOffset StartingAt
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNotNullStruct<DateTimeOffset>("starting_at");
        }
        init { this._rawQueryData.Set("starting_at", value); }
    }

    /// <summary>
    /// Time-bucket granularity. When set, each row's `starting_at` and `ending_at`
    /// are populated and one actor may span several rows (one per time bucket with
    /// usage). The time bucket counts toward `limit`, so one page can return multiple
    /// rows for the same actor. `ending_at` is required when `bucket_width` is set,
    /// and with `bucket_width="1m"` the range may span at most 24 hours. When omitted,
    /// each row aggregates the requested range with `starting_at` and `ending_at`
    /// each rounded down to the hour.
    /// </summary>
    public ApiEnum<string, BucketWidth>? BucketWidth
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<ApiEnum<string, BucketWidth>>(
                "bucket_width"
            );
        }
        init { this._rawQueryData.Set("bucket_width", value); }
    }

    /// <summary>
    /// Filter to Claude Tag (Claude in Slack) usage in specific spend categories.
    /// Usage with no category never matches. Use `group_by[]=claude_tag_category`
    /// to break out per-category values.
    /// </summary>
    public IReadOnlyList<ApiEnum<string, BetaAnalyticsClaudeTagCategory>>? ClaudeTagCategories
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<
                ImmutableArray<ApiEnum<string, BetaAnalyticsClaudeTagCategory>>
            >("claude_tag_categories");
        }
        init
        {
            this._rawQueryData.Set<ImmutableArray<
                ApiEnum<string, BetaAnalyticsClaudeTagCategory>
            >?>(
                "claude_tag_categories",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Filter to Claude Tag (Claude in Slack) usage attributed to specific Slack
    /// users, by Slack user ID (for example `U0123ABCDEF`), not claude.ai user ID.
    /// Usage that is not Claude Tag, and Claude Tag usage not attributed to a single
    /// user, never matches. Use `group_by[]=claude_tag_user_id` to break out per-user values.
    /// </summary>
    public IReadOnlyList<string>? ClaudeTagUserIds
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<ImmutableArray<string>>(
                "claude_tag_user_ids"
            );
        }
        init
        {
            this._rawQueryData.Set<ImmutableArray<string>?>(
                "claude_tag_user_ids",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Filter to specific context-window pricing tiers. Use `group_by[]=context_window`
    /// to break out per-tier values.
    /// </summary>
    public IReadOnlyList<ApiEnum<string, BetaAnalyticsContextWindow>>? ContextWindows
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<
                ImmutableArray<ApiEnum<string, BetaAnalyticsContextWindow>>
            >("context_windows");
        }
        init
        {
            this._rawQueryData.Set<ImmutableArray<ApiEnum<string, BetaAnalyticsContextWindow>>?>(
                "context_windows",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// End of range, exclusive. When omitted, defaults to the earlier of now and
    /// `starting_at` + 31 days. The range may span at most 31 days. A `starting_at`
    /// or `ending_at` in the last second of a minute, such as 23:59:59, counts as
    /// the start of the next minute.
    /// </summary>
    public DateTimeOffset? EndingAt
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<DateTimeOffset>("ending_at");
        }
        init { this._rawQueryData.Set("ending_at", value); }
    }

    /// <summary>
    /// If true, omit rows for users who are deleted (`deleted: true`). A page may
    /// contain fewer than `limit` rows; use `has_more` and `next_page` to paginate
    /// as usual.
    /// </summary>
    public bool? ExcludeDeletedUsers
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<bool>("exclude_deleted_users");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("exclude_deleted_users");
                return;
            }

            this._rawQueryData.Set("exclude_deleted_users", value);
        }
    }

    /// <summary>
    /// Break each actor's row out by the given dimensions. Accepts the same values
    /// as the bucketed `/cost_report` endpoint. The `product`, `model`, `context_window`,
    /// `inference_geo`, and `speed` dimensions — and the time bucket, when `bucket_width`
    /// is set — count toward `limit`. `cost_type` and `token_type` do not: `cost_type`
    /// returns one row per cost component (tokens, web search, code execution);
    /// `token_type` returns one row per token type, each with `cost_type: "tokens"`;
    /// combining both returns the per-token-type rows plus the web-search and code-execution
    /// rows. A page can therefore contain more rows than `limit` when `cost_type`
    /// or `token_type` is requested.
    /// </summary>
    public IReadOnlyList<ApiEnum<string, GroupBy>>? GroupBy
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<ImmutableArray<ApiEnum<string, GroupBy>>>(
                "group_by"
            );
        }
        init
        {
            this._rawQueryData.Set<ImmutableArray<ApiEnum<string, GroupBy>>?>(
                "group_by",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Filter to specific inference regions. `not_available` matches rows where the
    /// region is unset. Use `group_by[]=inference_geo` to break out per-region values.
    /// </summary>
    public IReadOnlyList<ApiEnum<string, BetaAnalyticsInferenceGeoFilter>>? InferenceGeos
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<
                ImmutableArray<ApiEnum<string, BetaAnalyticsInferenceGeoFilter>>
            >("inference_geos");
        }
        init
        {
            this._rawQueryData.Set<ImmutableArray<
                ApiEnum<string, BetaAnalyticsInferenceGeoFilter>
            >?>("inference_geos", value == null ? null : ImmutableArray.ToImmutableArray(value));
        }
    }

    /// <summary>
    /// Number of rows per page (1-1000, default 20). One row per actor unless `group_by[]`
    /// or `bucket_width` splits an actor across rows; `cost_type`/`token_type` fan-out
    /// rows (cost endpoint only) are the exception — they do not count toward this
    /// limit, so `data` can exceed it.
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
    /// Models to include. Defaults to all models. Use `group_by[]=model` to break
    /// out per-model values.
    /// </summary>
    public IReadOnlyList<string>? Models
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<ImmutableArray<string>>("models");
        }
        init
        {
            this._rawQueryData.Set<ImmutableArray<string>?>(
                "models",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Sort direction. Defaults to `desc`.
    /// </summary>
    public ApiEnum<string, Order>? Order
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<ApiEnum<string, Order>>("order");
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
    /// Metric to rank actors by. Defaults to `amount`.
    /// </summary>
    public ApiEnum<string, OrderBy>? OrderBy
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<ApiEnum<string, OrderBy>>("order_by");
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
    /// Opaque cursor from a previous response's `next_page` field.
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
    /// Product surfaces to include. Defaults to all products.
    /// </summary>
    public IReadOnlyList<ApiEnum<string, BetaAnalyticsProductFilter>>? Products
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<
                ImmutableArray<ApiEnum<string, BetaAnalyticsProductFilter>>
            >("products");
        }
        init
        {
            this._rawQueryData.Set<ImmutableArray<ApiEnum<string, BetaAnalyticsProductFilter>>?>(
                "products",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Filter to usage attributed to specific RBAC groups. Accepts tagged RBAC group
    /// IDs (`rbac_group_...`) or bare group UUIDs. A row matches when the user belonged
    /// to any of the listed groups on the (UTC) day the usage occurred; usage with
    /// no group attribution never matches.
    /// </summary>
    public IReadOnlyList<string>? RbacGroupIds
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<ImmutableArray<string>>("rbac_group_ids");
        }
        init
        {
            this._rawQueryData.Set<ImmutableArray<string>?>(
                "rbac_group_ids",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Filter to usage originating from specific Slack channels. Use `group_by[]=slack_channel_id`
    /// to break out per-channel values.
    /// </summary>
    public IReadOnlyList<string>? SlackChannelIds
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<ImmutableArray<string>>(
                "slack_channel_ids"
            );
        }
        init
        {
            this._rawQueryData.Set<ImmutableArray<string>?>(
                "slack_channel_ids",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Filter to fast or standard inference mode. Use `group_by[]=speed` to break
    /// out per-mode values.
    /// </summary>
    public IReadOnlyList<ApiEnum<string, Speed>>? Speeds
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<ImmutableArray<ApiEnum<string, Speed>>>(
                "speeds"
            );
        }
        init
        {
            this._rawQueryData.Set<ImmutableArray<ApiEnum<string, Speed>>?>(
                "speeds",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Filter to specific users by tagged user ID.
    /// </summary>
    public IReadOnlyList<string>? UserIds
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<ImmutableArray<string>>("user_ids");
        }
        init
        {
            this._rawQueryData.Set<ImmutableArray<string>?>(
                "user_ids",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public UserCostReportListParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UserCostReportListParams(UserCostReportListParams userCostReportListParams)
        : base(userCostReportListParams) { }
#pragma warning restore CS8618

    public UserCostReportListParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UserCostReportListParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static UserCostReportListParams FromRawUnchecked(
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

    public virtual bool Equals(UserCostReportListParams? other)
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
            options.BaseUrl.ToString().TrimEnd('/') + "/v1/organizations/analytics/user_cost_report"
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route => "/v1/organizations/analytics/user_cost_report";

    internal override IReadOnlyList<string> QueryParams =>
        [
            "bucket_width",
            "claude_tag_categories",
            "claude_tag_user_ids",
            "context_windows",
            "ending_at",
            "exclude_deleted_users",
            "group_by",
            "inference_geos",
            "limit",
            "models",
            "order",
            "order_by",
            "page",
            "products",
            "rbac_group_ids",
            "slack_channel_ids",
            "speeds",
            "starting_at",
            "user_ids",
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
/// Time-bucket granularity. When set, each row's `starting_at` and `ending_at` are
/// populated and one actor may span several rows (one per time bucket with usage).
/// The time bucket counts toward `limit`, so one page can return multiple rows for
/// the same actor. `ending_at` is required when `bucket_width` is set, and with
/// `bucket_width="1m"` the range may span at most 24 hours. When omitted, each row
/// aggregates the requested range with `starting_at` and `ending_at` each rounded
/// down to the hour.
/// </summary>
[JsonConverter(typeof(BucketWidthConverter))]
public enum BucketWidth
{
    Day = 0,
    Hour = 1,
    Minute = 2,
}

sealed class BucketWidthConverter : JsonConverter<BucketWidth>
{
    public override BucketWidth Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "1d" => BucketWidth.Day,
            "1h" => BucketWidth.Hour,
            "1m" => BucketWidth.Minute,
            _ => (BucketWidth)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BucketWidth value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BucketWidth.Day => "1d",
                BucketWidth.Hour => "1h",
                BucketWidth.Minute => "1m",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(GroupByConverter))]
public enum GroupBy
{
    ClaudeTagCategory = 0,
    ClaudeTagUserID = 1,
    ContextWindow = 2,
    CostType = 3,
    InferenceGeo = 4,
    Model = 5,
    Product = 6,
    RbacGroupID = 7,
    SlackChannelID = 8,
    Speed = 9,
    TokenType = 10,
}

sealed class GroupByConverter : JsonConverter<GroupBy>
{
    public override GroupBy Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "claude_tag_category" => GroupBy.ClaudeTagCategory,
            "claude_tag_user_id" => GroupBy.ClaudeTagUserID,
            "context_window" => GroupBy.ContextWindow,
            "cost_type" => GroupBy.CostType,
            "inference_geo" => GroupBy.InferenceGeo,
            "model" => GroupBy.Model,
            "product" => GroupBy.Product,
            "rbac_group_id" => GroupBy.RbacGroupID,
            "slack_channel_id" => GroupBy.SlackChannelID,
            "speed" => GroupBy.Speed,
            "token_type" => GroupBy.TokenType,
            _ => (GroupBy)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, GroupBy value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                GroupBy.ClaudeTagCategory => "claude_tag_category",
                GroupBy.ClaudeTagUserID => "claude_tag_user_id",
                GroupBy.ContextWindow => "context_window",
                GroupBy.CostType => "cost_type",
                GroupBy.InferenceGeo => "inference_geo",
                GroupBy.Model => "model",
                GroupBy.Product => "product",
                GroupBy.RbacGroupID => "rbac_group_id",
                GroupBy.SlackChannelID => "slack_channel_id",
                GroupBy.Speed => "speed",
                GroupBy.TokenType => "token_type",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Sort direction. Defaults to `desc`.
/// </summary>
[JsonConverter(typeof(OrderConverter))]
public enum Order
{
    Asc = 0,
    Desc = 1,
}

sealed class OrderConverter : JsonConverter<Order>
{
    public override Order Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "asc" => Order.Asc,
            "desc" => Order.Desc,
            _ => (Order)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Order value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Order.Asc => "asc",
                Order.Desc => "desc",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Metric to rank actors by. Defaults to `amount`.
/// </summary>
[JsonConverter(typeof(OrderByConverter))]
public enum OrderBy
{
    Amount = 0,
    ListAmount = 1,
}

sealed class OrderByConverter : JsonConverter<OrderBy>
{
    public override OrderBy Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "amount" => OrderBy.Amount,
            "list_amount" => OrderBy.ListAmount,
            _ => (OrderBy)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, OrderBy value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                OrderBy.Amount => "amount",
                OrderBy.ListAmount => "list_amount",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(SpeedConverter))]
public enum Speed
{
    Fast = 0,
    Standard = 1,
}

sealed class SpeedConverter : JsonConverter<Speed>
{
    public override Speed Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "fast" => Speed.Fast,
            "standard" => Speed.Standard,
            _ => (Speed)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Speed value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Speed.Fast => "fast",
                Speed.Standard => "standard",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
