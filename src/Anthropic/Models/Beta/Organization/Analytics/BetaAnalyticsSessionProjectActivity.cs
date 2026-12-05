using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Organization.Analytics;

/// <summary>
/// Per-project activity data for a given day, for projects in the new projects experience.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaAnalyticsSessionProjectActivity,
        BetaAnalyticsSessionProjectActivityFromRaw
    >)
)]
public sealed record class BetaAnalyticsSessionProjectActivity : JsonModel
{
    /// <summary>
    /// List-price (rate-card) value of the requests sessions made in this project,
    /// as a decimal string in the minor unit of `currency`. Undiscounted, and it
    /// does not tie to billed spend. Null under the same conditions as `estimated_overage_spend`.
    /// </summary>
    public required string? AttributedListPrice
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("attributed_list_price");
        }
        init { this._rawData.Set("attributed_list_price", value); }
    }

    /// <summary>
    /// Project creation timestamp in RFC 3339 format. Null if no creation was recorded.
    /// </summary>
    public required DateTimeOffset? CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// User who created the project. Null if no creation was recorded, or if the
    /// creator's account no longer exists.
    /// </summary>
    public required BetaAnalyticsProjectCreatorActor? CreatedBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaAnalyticsProjectCreatorActor>("created_by");
        }
        init { this._rawData.Set("created_by", value); }
    }

    /// <summary>
    /// Currency for this row's monetary fields (`estimated_overage_spend` and `attributed_list_price`),
    /// as an uppercase ISO-4217 code. Always "USD" when either amount is populated;
    /// null whenever both amounts are null.
    /// </summary>
    public required string? Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

    /// <summary>
    /// Number of sessions (the project chat or a thread) that made at least one
    /// request to Claude. A failed or cancelled request counts only if its list price
    /// is above zero. Null on aggregated rows where a distinct count cannot be computed.
    /// </summary>
    public required long? DistinctSessionCount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("distinct_session_count");
        }
        init { this._rawData.Set("distinct_session_count", value); }
    }

    /// <summary>
    /// Number of distinct users with activity in the project on the requested day,
    /// or, in date-range mode, over the requested window — recomputed as an exact
    /// distinct count over the window's per-member daily rows, never a sum of per-day
    /// values. A user has activity if they sent a message, or if a session or routine
    /// they started made a request to Claude. A failed or cancelled request counts
    /// only if its list price is above zero.
    /// </summary>
    public required long DistinctUserCount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("distinct_user_count");
        }
        init { this._rawData.Set("distinct_user_count", value); }
    }

    /// <summary>
    /// Estimated overage spend attributed to this project, as a decimal string in
    /// the minor unit of `currency` (cents for USD): an allocation of each member's
    /// daily post-discount, pre-credit metered overage spend on each product these
    /// sessions billed under, across that member's projects, in proportion to the
    /// list price of the requests their sessions made in each. Usage outside a project
    /// is not represented. An estimate, not a billing number. Null when spend reporting
    /// is not enabled for this organization or spend data is temporarily unavailable.
    /// Date-range rollup mode returns the window's sum.
    /// </summary>
    public required string? EstimatedOverageSpend
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("estimated_overage_spend");
        }
        init { this._rawData.Set("estimated_overage_spend", value); }
    }

    /// <summary>
    /// Number of messages users sent in the project on the requested day
    /// </summary>
    public required long MessageCount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("message_count");
        }
        init { this._rawData.Set("message_count", value); }
    }

    /// <summary>
    /// Tagged project identifier (e.g. `chan_...`)
    /// </summary>
    public required string ProjectID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("project_id");
        }
        init { this._rawData.Set("project_id", value); }
    }

    /// <summary>
    /// Name a member gave the project. Null when there is no name to show: the project
    /// has no name, is private, is deleted, or cannot be resolved.
    /// </summary>
    public required string? ProjectName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("project_name");
        }
        init { this._rawData.Set("project_name", value); }
    }

    /// <summary>
    /// State of the project now, not on the requested day. `active` or `archived`,
    /// or null when the project is deleted or cannot be resolved. More values may
    /// be added.
    /// </summary>
    public required ApiEnum<string, BetaAnalyticsSessionProjectStatus>? ProjectStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, BetaAnalyticsSessionProjectStatus>
            >("project_status");
        }
        init { this._rawData.Set("project_status", value); }
    }

    /// <summary>
    /// Product the project's usage bills under for its whole life, set when the project
    /// is created: `claude_code` or `chat_cowork_unified` (Chat and Cowork unified).
    /// Omitted when the product is not known. More values may be added. Not a `group_by[]`
    /// or `filter[]` dimension here.
    /// </summary>
    public string? Product
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("product");
        }
        init { this._rawData.Set("product", value); }
    }

    /// <summary>
    /// Tagged RBAC group identifier (`rbac_group_...`), matching the spend-limits
    /// API spelling. Present only when the request grouped by `rbac_group_id`.
    /// </summary>
    public string? RbacGroupID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("rbac_group_id");
        }
        init { this._rawData.Set("rbac_group_id", value); }
    }

    /// <summary>
    /// Resolved RBAC group display name, alongside `rbac_group_id` when name resolution
    /// is available. Null if the group has been deleted or its name could not be
    /// resolved; `rbac_group_id` remains the stable key.
    /// </summary>
    public string? RbacGroupName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("rbac_group_name");
        }
        init { this._rawData.Set("rbac_group_name", value); }
    }

    /// <summary>
    /// Tagged user identifier (e.g. `user_...`). Present only when the request grouped
    /// by `user_id`.
    /// </summary>
    public string? UserID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("user_id");
        }
        init { this._rawData.Set("user_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AttributedListPrice;
        _ = this.CreatedAt;
        this.CreatedBy?.Validate();
        _ = this.Currency;
        _ = this.DistinctSessionCount;
        _ = this.DistinctUserCount;
        _ = this.EstimatedOverageSpend;
        _ = this.MessageCount;
        _ = this.ProjectID;
        _ = this.ProjectName;
        this.ProjectStatus?.Validate();
        _ = this.Product;
        _ = this.RbacGroupID;
        _ = this.RbacGroupName;
        _ = this.UserID;
    }

    public BetaAnalyticsSessionProjectActivity() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaAnalyticsSessionProjectActivity(
        BetaAnalyticsSessionProjectActivity betaAnalyticsSessionProjectActivity
    )
        : base(betaAnalyticsSessionProjectActivity) { }
#pragma warning restore CS8618

    public BetaAnalyticsSessionProjectActivity(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaAnalyticsSessionProjectActivity(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaAnalyticsSessionProjectActivityFromRaw.FromRawUnchecked"/>
    public static BetaAnalyticsSessionProjectActivity FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaAnalyticsSessionProjectActivityFromRaw : IFromRawJson<BetaAnalyticsSessionProjectActivity>
{
    /// <inheritdoc/>
    public BetaAnalyticsSessionProjectActivity FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaAnalyticsSessionProjectActivity.FromRawUnchecked(rawData);
}
