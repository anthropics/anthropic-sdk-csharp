using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Organization.Analytics;

/// <summary>
/// Per-user activity data for a given day.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaAnalyticsUserActivity, BetaAnalyticsUserActivityFromRaw>)
)]
public sealed record class BetaAnalyticsUserActivity : JsonModel
{
    /// <summary>
    /// Claude.ai activity metrics for a single user on a given day.
    /// </summary>
    public required BetaAnalyticsChatMetrics ChatMetrics
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaAnalyticsChatMetrics>("chat_metrics");
        }
        init { this._rawData.Set("chat_metrics", value); }
    }

    /// <summary>
    /// Number of the user's requests to Claude models that ran under a tag, across
    /// all products. A request in a project counts if the project has a tag. Any
    /// other request counts if its chat or session has one. A recent day's count
    /// can still grow. Null if tags aren't available to the organization, the date
    /// range is over 31 days, rows are grouped, the request filters by `rbac_group_id`
    /// or `project_id`, or the counts can't be read.
    /// </summary>
    public required long? ClaudeAppsTaggedRequestCount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("claude_apps_tagged_request_count");
        }
        init { this._rawData.Set("claude_apps_tagged_request_count", value); }
    }

    /// <summary>
    /// Claude Code activity metrics for a single user on a given day.
    /// </summary>
    public required BetaAnalyticsClaudeCodeMetrics ClaudeCodeMetrics
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaAnalyticsClaudeCodeMetrics>(
                "claude_code_metrics"
            );
        }
        init { this._rawData.Set("claude_code_metrics", value); }
    }

    /// <summary>
    /// Number of completed connector file downloads by the user, into any product.
    /// File content that a connector takes or returns inside a tool call does not
    /// count, which leaves out the Google Drive, Gmail and Microsoft 365 connectors.
    /// A transfer on a day when the user had no other activity is not reported. Null
    /// if the organization has a customer-managed encryption key, on a row filtered
    /// by project, when no covered day was measured, and when the value cannot be
    /// read for the request. Counted from 2026-12-14; a date range that starts earlier
    /// covers only the days since.
    /// </summary>
    public required long? ConnectorFileDownloadCount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("connector_file_download_count");
        }
        init { this._rawData.Set("connector_file_download_count", value); }
    }

    /// <summary>
    /// Number of completed connector file uploads by the user, from any product.
    /// File content that a connector takes or returns inside a tool call does not
    /// count, which leaves out the Google Drive, Gmail and Microsoft 365 connectors.
    /// A transfer on a day when the user had no other activity is not reported. Null
    /// if the organization has a customer-managed encryption key, on a row filtered
    /// by project, when no covered day was measured, and when the value cannot be
    /// read for the request. Counted from 2026-12-14; a date range that starts earlier
    /// covers only the days since.
    /// </summary>
    public required long? ConnectorFileUploadCount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("connector_file_upload_count");
        }
        init { this._rawData.Set("connector_file_upload_count", value); }
    }

    /// <summary>
    /// Cowork activity metrics for a single user on a given day.
    /// </summary>
    public required BetaAnalyticsCoworkMetrics CoworkMetrics
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaAnalyticsCoworkMetrics>("cowork_metrics");
        }
        init { this._rawData.Set("cowork_metrics", value); }
    }

    /// <summary>
    /// Claude Design activity metrics for a single user on a given day.
    /// </summary>
    public required BetaAnalyticsDesignMetrics DesignMetrics
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaAnalyticsDesignMetrics>("design_metrics");
        }
        init { this._rawData.Set("design_metrics", value); }
    }

    /// <summary>
    /// Number of distinct active users represented by this row. Only set for grouped
    /// rollups (`group_by[]`); null for per-user rows. In date-range mode, recomputed
    /// as an exact distinct count of the group's active members over the requested
    /// window, never a sum of per-day values.
    /// </summary>
    public required long? DistinctUserCount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("distinct_user_count");
        }
        init { this._rawData.Set("distinct_user_count", value); }
    }

    /// <summary>
    /// Office Agent activity metrics for a single user on a given day, broken out
    /// by Office product.
    /// </summary>
    public required BetaAnalyticsOfficeMetrics OfficeMetrics
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaAnalyticsOfficeMetrics>("office_metrics");
        }
        init { this._rawData.Set("office_metrics", value); }
    }

    /// <summary>
    /// Claude Science activity metrics for a single user on a given day.
    /// </summary>
    public required BetaAnalyticsScienceMetrics ScienceMetrics
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaAnalyticsScienceMetrics>("science_metrics");
        }
        init { this._rawData.Set("science_metrics", value); }
    }

    /// <summary>
    /// The user this row describes. Null on rows aggregated across users.
    /// </summary>
    public required BetaAnalyticsUser? User
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaAnalyticsUser>("user");
        }
        init { this._rawData.Set("user", value); }
    }

    /// <summary>
    /// Number of web searches performed
    /// </summary>
    public required long WebSearchCount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("web_search_count");
        }
        init { this._rawData.Set("web_search_count", value); }
    }

    /// <summary>
    /// Activity recorded while the member had Chat and Cowork unified (Cowork's features
    /// inside claude.ai chat) turned on, split into `chat` (chat activity) and `sessions`
    /// (Cowork activity). Omitted from the response where Chat and Cowork unified
    /// is not available.
    /// </summary>
    public BetaAnalyticsChatCoworkUnifiedMetrics? ChatCoworkUnifiedMetrics
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaAnalyticsChatCoworkUnifiedMetrics>(
                "chat_cowork_unified_metrics"
            );
        }
        init { this._rawData.Set("chat_cowork_unified_metrics", value); }
    }

    /// <summary>
    /// Claude Tag activity in Slack by a user who has linked a Claude account. Activity
    /// by Slack users who have not linked an account appears only in the `/summaries`
    /// Claude Tag counts, so these rows do not add up to those counts. Omitted from
    /// the response on deployments that do not offer Claude Tag reporting.
    /// </summary>
    public BetaAnalyticsClaudeTagMetrics? ClaudeTagMetrics
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaAnalyticsClaudeTagMetrics>(
                "claude_tag_metrics"
            );
        }
        init { this._rawData.Set("claude_tag_metrics", value); }
    }

    /// <summary>
    /// Most recent UTC day (YYYY-MM-DD) on which the user had any counted activity,
    /// within the requested window: equal to the requested `date` in single-day
    /// mode, and to the latest active day from `starting_date` (inclusive) to `ending_date`
    /// (exclusive) in date-range rollup mode — never a day earlier than the window
    /// start. On filtered requests (`filter[]`) only days matching the filter count:
    /// with `filter[]=rbac_group_id:{id}` it is the last day the user was active
    /// while a member of that group, consistent with the row's other metrics. On
    /// grouped (`group_by[]`) rows it is the latest day any member of the group was
    /// active (the requested `date` in single-day mode). Omitted from the response
    /// while last-activity reporting is not enabled for this organization.
    /// </summary>
    public string? LastActivityDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("last_activity_date");
        }
        init { this._rawData.Set("last_activity_date", value); }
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

    /// <inheritdoc/>
    public override void Validate()
    {
        this.ChatMetrics.Validate();
        _ = this.ClaudeAppsTaggedRequestCount;
        this.ClaudeCodeMetrics.Validate();
        _ = this.ConnectorFileDownloadCount;
        _ = this.ConnectorFileUploadCount;
        this.CoworkMetrics.Validate();
        this.DesignMetrics.Validate();
        _ = this.DistinctUserCount;
        this.OfficeMetrics.Validate();
        this.ScienceMetrics.Validate();
        this.User?.Validate();
        _ = this.WebSearchCount;
        this.ChatCoworkUnifiedMetrics?.Validate();
        this.ClaudeTagMetrics?.Validate();
        _ = this.LastActivityDate;
        _ = this.RbacGroupID;
        _ = this.RbacGroupName;
    }

    public BetaAnalyticsUserActivity() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaAnalyticsUserActivity(BetaAnalyticsUserActivity betaAnalyticsUserActivity)
        : base(betaAnalyticsUserActivity) { }
#pragma warning restore CS8618

    public BetaAnalyticsUserActivity(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaAnalyticsUserActivity(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaAnalyticsUserActivityFromRaw.FromRawUnchecked"/>
    public static BetaAnalyticsUserActivity FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaAnalyticsUserActivityFromRaw : IFromRawJson<BetaAnalyticsUserActivity>
{
    /// <inheritdoc/>
    public BetaAnalyticsUserActivity FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaAnalyticsUserActivity.FromRawUnchecked(rawData);
}
