using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Organization.Analytics.Cost;

/// <summary>
/// The dimension values one cost row is broken out by, including `cost_type` and `token_type`.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaAnalyticsCostGroup, BetaAnalyticsCostGroupFromRaw>))]
public sealed record class BetaAnalyticsCostGroup : JsonModel
{
    /// <summary>
    /// The identity the usage is attributed to: the user if one is attributed, else
    /// the service account, else the federated (cloud-platform) identity, else the
    /// API key. Populated only when `actor` is in `group_by[]`; null for usage with
    /// no attributable identity, and for users' and federated identities' usage when
    /// the reader is a member who can see only some workspaces. Distinct identities
    /// the server cannot render also read null, each as its own row.
    /// </summary>
    public required BetaAnalyticsActor? Actor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaAnalyticsActor>("actor");
        }
        init { this._rawData.Set("actor", value); }
    }

    /// <summary>
    /// Kind of identity the usage is attributed to; matches `actor.type` when `actor`
    /// is set. Populated only when `actor_type` is in `group_by[]`.
    /// </summary>
    public required ApiEnum<string, BetaAnalyticsActorType>? ActorType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, BetaAnalyticsActorType>>(
                "actor_type"
            );
        }
        init { this._rawData.Set("actor_type", value); }
    }

    /// <summary>
    /// Claude Managed Agents agent whose session incurred the usage. Populated only
    /// when `agent_id` is in `group_by[]`; null for usage outside a managed session.
    /// </summary>
    public required string? AgentID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("agent_id");
        }
        init { this._rawData.Set("agent_id", value); }
    }

    /// <summary>
    /// API key that authenticated the requests, as a tagged API key ID, whichever
    /// identity `actor` resolves to. Populated only when `api_key_id` is in `group_by[]`;
    /// null for usage not authenticated by an API key.
    /// </summary>
    public required string? ApiKeyID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("api_key_id");
        }
        init { this._rawData.Set("api_key_id", value); }
    }

    /// <summary>
    /// claude.ai Project the usage ran in, as its Project ID (for example `claude_proj_...`
    /// or `chan_...`), never the Project name. Claude Enterprise organizations only:
    /// where the organization can't use this dimension, a request that groups or
    /// filters by it gets a 400. Null unless `claude_project_id` is in `group_by[]`;
    /// also null for usage outside a Project, for products that do not record a Project,
    /// for most usage from before Project IDs were captured, and for some usage that
    /// had no Project assigned when it ran. Grouping by it cannot be combined with
    /// `group_by[]=rbac_group_id` or the `rbac_group_ids[]` filter. Grouped only
    /// by it, by Project tags, or by both (on `/cost`, `cost_type` and `token_type`
    /// don't count as other dimensions), the date range may span at most 3 days
    /// with `time_bucket_width` "1h" and at most 6 hours with "1m"; a parent organization's
    /// API key can group by it only with daily buckets or none, and can't group
    /// by a Project tag. Grouping by it or a Project tag with any other dimension
    /// needs daily buckets or none, an `ending_at`, and a date range of at most 3
    /// days; a parent organization's API key can't group that way.
    /// </summary>
    public required string? ClaudeProjectID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("claude_project_id");
        }
        init { this._rawData.Set("claude_project_id", value); }
    }

    /// <summary>
    /// Claude Tag (Claude in Slack) spend category: `engaged` (a person addressed
    /// Claude in a channel or thread), `proactive` (Claude responded without being
    /// addressed), `scheduled` (a scheduled routine ran), `monitoring` (Claude watching
    /// a channel it was asked to monitor), or `dm` (direct messages with Claude).
    /// Populated only when `claude_tag_category` is in `group_by[]`; null for usage
    /// that is not Claude Tag. New categories may be added over time.
    /// </summary>
    public required ApiEnum<string, BetaAnalyticsClaudeTagCategory>? ClaudeTagCategory
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, BetaAnalyticsClaudeTagCategory>>(
                "claude_tag_category"
            );
        }
        init { this._rawData.Set("claude_tag_category", value); }
    }

    /// <summary>
    /// Slack user ID (for example `U0123ABCDEF`) of the member the Claude Tag (Claude
    /// in Slack) usage is attributed to, not a claude.ai user ID. Populated only
    /// when `claude_tag_user_id` is in `group_by[]`; null for usage that is not Claude
    /// Tag and for Claude Tag usage that is not attributed to a single user (for
    /// example `monitoring`, and `proactive` usage Claude initiated), so per-user
    /// rows can sum to less than the Claude Tag total. Cannot be combined with `group_by[]=rbac_group_id`
    /// or the `rbac_group_ids[]` filter.
    /// </summary>
    public required string? ClaudeTagUserID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("claude_tag_user_id");
        }
        init { this._rawData.Set("claude_tag_user_id", value); }
    }

    /// <summary>
    /// Context-window pricing tier of the usage or cost. Null unless `context_window`
    /// is in `group_by[]`; it can also be null on grouped rows with no context-window
    /// tier, such as code execution.
    /// </summary>
    public required ApiEnum<string, BetaAnalyticsContextWindow>? ContextWindow
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, BetaAnalyticsContextWindow>>(
                "context_window"
            );
        }
        init { this._rawData.Set("context_window", value); }
    }

    /// <summary>
    /// Cost component breakdown; null when returning the combined total.
    /// </summary>
    public required ApiEnum<string, BetaAnalyticsGroupedCostType>? CostType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, BetaAnalyticsGroupedCostType>>(
                "cost_type"
            );
        }
        init { this._rawData.Set("cost_type", value); }
    }

    /// <summary>
    /// Deployment that started the Claude Managed Agents session. Populated only
    /// when `deployment_id` is in `group_by[]`; null for usage outside a managed
    /// session and for sessions no deployment started.
    /// </summary>
    public required string? DeploymentID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("deployment_id");
        }
        init { this._rawData.Set("deployment_id", value); }
    }

    /// <summary>
    /// Claude Managed Agents environment the session ran in. Populated only when
    /// `environment_id` is in `group_by[]`; null for usage outside a managed session.
    /// </summary>
    public required string? EnvironmentID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("environment_id");
        }
        init { this._rawData.Set("environment_id", value); }
    }

    /// <summary>
    /// Inference region of the usage or cost. Null unless `inference_geo` is in
    /// `group_by[]`; it can also be null on grouped rows where the region is not
    /// set (the rows that `inference_geos[]=not_available` matches).
    /// </summary>
    public required ApiEnum<string, BetaAnalyticsUsageCostInferenceGeo>? InferenceGeo
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, BetaAnalyticsUsageCostInferenceGeo>
            >("inference_geo");
        }
        init { this._rawData.Set("inference_geo", value); }
    }

    /// <summary>
    /// Model that produced the usage or cost, as a model name in the form the `models[]`
    /// filter accepts (for example, `claude-opus-5-5`). Null unless `model` is in
    /// `group_by[]`; it can also be null on grouped rows whose usage or cost is
    /// not attributed to a specific model, such as code execution or some flat fees.
    /// </summary>
    public required string? Model
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("model");
        }
        init { this._rawData.Set("model", value); }
    }

    /// <summary>
    /// UUID of the child organization the usage belongs to, on a parent organization's
    /// report across its children. Null unless `organization_id` is in `group_by[]`.
    /// </summary>
    public required string? OrganizationID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("organization_id");
        }
        init { this._rawData.Set("organization_id", value); }
    }

    /// <summary>
    /// Product surface that produced the usage or cost. Null unless product is in
    /// `group_by[]`; it can also be null on grouped rows whose usage cannot be attributed
    /// to a known surface. Values include `chat`, `claude_code`, `cowork`, `office_agent`,
    /// `claude_in_chrome`, `claude_design`, `claude_tag`, `chat_cowork_unified`,
    /// `claude_meetings`, and `science`. `claude_tag` is Claude Tag, the Claude
    /// product in Slack. `chat_cowork_unified` is Chat and Cowork unified, Cowork's
    /// features inside claude.ai chat: chat and Cowork usage by a member who has
    /// it turned on is reported under this value instead of `chat` or `cowork`.
    /// It is accepted as a filter only where Chat and Cowork unified is available.
    /// `claude_meetings` is work that Claude Meetings runs for the organization
    /// rather than for a user account. Some of that work is reported under `claude_code`
    /// instead, including work from before the organization's reports began to show
    /// `claude_meetings`. Other Claude Meetings usage, such as Claude using a member's
    /// connectors in a meeting, is reported as a member's own usage and not under
    /// `claude_meetings`. `science` is Claude Science. Use of the Claude Science
    /// plugin in chat and Cowork can be reported under `chat`, `cowork`, or `chat_cowork_unified`
    /// instead. `cc_security_autopatch` is work that Claude Security runs for the
    /// organization. Some unattributed usage is reported as "other".
    /// </summary>
    public required string? Product
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("product");
        }
        init { this._rawData.Set("product", value); }
    }

    /// <summary>
    /// RBAC group (team) the usage is attributed to, in the public tagged `rbac_group_...`
    /// spelling — the same spelling the activity resources use for this key, so
    /// the same team has one id across resources and it round-trips as an `rbac_group_ids[]`
    /// filter value. Populated only when `rbac_group_id` is in `group_by[]`. Any-membership
    /// semantics: a user in several groups contributes their full usage to each
    /// of those groups' rows, so the named-group rows overlap and their sum can exceed
    /// the org total. A null value is the single unassigned row: users in no group
    /// on that (UTC) day. For the true org total, run the same query without `group_by[]`.
    /// </summary>
    public required string? RbacGroupID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("rbac_group_id");
        }
        init { this._rawData.Set("rbac_group_id", value); }
    }

    /// <summary>
    /// Service tier the usage was served at. Populated only when `service_tier` is
    /// in `group_by[]`; null for usage with no service tier (for example, code execution).
    /// </summary>
    public required ApiEnum<string, BetaAnalyticsServiceTier>? ServiceTier
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, BetaAnalyticsServiceTier>>(
                "service_tier"
            );
        }
        init { this._rawData.Set("service_tier", value); }
    }

    /// <summary>
    /// Claude Managed Agents session that incurred the usage. Populated only when
    /// `session_id` is in `group_by[]`; null for usage outside a managed session.
    /// </summary>
    public required string? SessionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("session_id");
        }
        init { this._rawData.Set("session_id", value); }
    }

    /// <summary>
    /// Slack channel the usage originated from. Populated only when `slack_channel_id`
    /// is in `group_by[]`; null for usage outside Slack, for some Claude Tag usage
    /// that has no channel recorded, and for usage recorded before channel attribution
    /// was enabled.
    /// </summary>
    public required string? SlackChannelID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("slack_channel_id");
        }
        init { this._rawData.Set("slack_channel_id", value); }
    }

    /// <summary>
    /// Inference speed mode of the usage or cost: `fast` or `standard`. Null unless
    /// `speed` is in `group_by[]`.
    /// </summary>
    public required ApiEnum<string, BetaAnalyticsSpeed>? Speed
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, BetaAnalyticsSpeed>>("speed");
        }
        init { this._rawData.Set("speed", value); }
    }

    /// <summary>
    /// The row's value for each tag in `group_by[]`, under its namespace, as in `{"claude_project":
    /// {"cost_code": "CC4410"}}`. A value is null for usage with no value for that
    /// key. Keys match ignoring case, so a row's key can differ in case from the
    /// key you sent. Under `claude_apps`, a value that isn't one of the key's values
    /// shows as `anthropic:unknown:&lt;id&gt;`, where `&lt;id&gt;` is the value's
    /// ID, or as `anthropic:unknown` if it has no ID. You can filter on these labels.
    /// Null unless a tag is in `group_by[]`.
    /// </summary>
    public required IReadOnlyDictionary<string, IReadOnlyDictionary<string, string?>>? Tags
    {
        get
        {
            this._rawData.Freeze();
            var value = this._rawData.GetNullableClass<
                FrozenDictionary<string, FrozenDictionary<string, string?>>
            >("tags");
            if (value == null)
            {
                return null;
            }

            return FrozenDictionary.ToFrozenDictionary(
                value,
                entry => entry.Key,
                (entry) => (IReadOnlyDictionary<string, string?>)entry.Value
            );
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, FrozenDictionary<string, string?>>?>(
                "tags",
                value == null
                    ? null
                    : FrozenDictionary.ToFrozenDictionary(
                        value,
                        entry => entry.Key,
                        (entry) => FrozenDictionary.ToFrozenDictionary(entry.Value)
                    )
            );
        }
    }

    /// <summary>
    /// Token type when `cost_type` is `tokens`; null otherwise.
    /// </summary>
    public required ApiEnum<string, BetaAnalyticsTokenType>? TokenType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, BetaAnalyticsTokenType>>(
                "token_type"
            );
        }
        init { this._rawData.Set("token_type", value); }
    }

    /// <summary>
    /// User profile the usage was attributed to, as a tagged `uprof_` ID. Populated
    /// only when `user_profile_id` is in `group_by[]`; null for usage that named
    /// no profile.
    /// </summary>
    public required string? UserProfileID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("user_profile_id");
        }
        init { this._rawData.Set("user_profile_id", value); }
    }

    /// <summary>
    /// Workspace the usage occurred in, as a tagged workspace ID, including a Claude
    /// Platform organization's default workspace. Populated only when `workspace_id`
    /// is in `group_by[]`; null for usage in a Claude Enterprise organization's
    /// default workspace, which is its only workspace.
    /// </summary>
    public required string? WorkspaceID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("workspace_id");
        }
        init { this._rawData.Set("workspace_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Actor?.Validate();
        this.ActorType?.Validate();
        _ = this.AgentID;
        _ = this.ApiKeyID;
        _ = this.ClaudeProjectID;
        this.ClaudeTagCategory?.Validate();
        _ = this.ClaudeTagUserID;
        this.ContextWindow?.Validate();
        this.CostType?.Validate();
        _ = this.DeploymentID;
        _ = this.EnvironmentID;
        this.InferenceGeo?.Validate();
        _ = this.Model;
        _ = this.OrganizationID;
        _ = this.Product;
        _ = this.RbacGroupID;
        this.ServiceTier?.Validate();
        _ = this.SessionID;
        _ = this.SlackChannelID;
        this.Speed?.Validate();
        _ = this.Tags;
        this.TokenType?.Validate();
        _ = this.UserProfileID;
        _ = this.WorkspaceID;
    }

    public BetaAnalyticsCostGroup() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaAnalyticsCostGroup(BetaAnalyticsCostGroup betaAnalyticsCostGroup)
        : base(betaAnalyticsCostGroup) { }
#pragma warning restore CS8618

    public BetaAnalyticsCostGroup(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaAnalyticsCostGroup(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaAnalyticsCostGroupFromRaw.FromRawUnchecked"/>
    public static BetaAnalyticsCostGroup FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaAnalyticsCostGroupFromRaw : IFromRawJson<BetaAnalyticsCostGroup>
{
    /// <inheritdoc/>
    public BetaAnalyticsCostGroup FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaAnalyticsCostGroup.FromRawUnchecked(rawData);
}
