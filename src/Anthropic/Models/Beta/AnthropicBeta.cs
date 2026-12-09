using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// Beta names you can send in the `anthropic-beta` header.
///
/// <para>See [Beta headers](https://platform.claude.com/docs/en/api/beta-headers)
/// for how to send them and where to find the name a feature needs.</para>
/// </summary>
[JsonConverter(typeof(AnthropicBetaConverter))]
public enum AnthropicBeta
{
    ComputerUse2024_10_22 = 0,
    ComputerUse2025_01_24 = 1,
    Output128k2025_02_19 = 2,
    McpClient2025_04_04 = 3,
    McpClient2025_11_20 = 4,
    DevFullThinking2025_05_14 = 5,
    InterleavedThinking2025_05_14 = 6,
    CodeExecution2025_05_22 = 7,
    Context1m2025_08_07 = 8,
    ContextManagement2025_06_27 = 9,
    ModelContextWindowExceeded2025_08_26 = 10,
    FastMode2026_02_01 = 11,
    Output300k2026_03_24 = 12,
    UserProfiles2026_03_24 = 13,
    UserProfiles2026_08_18 = 14,
    UserProfiles2026_09_04 = 15,
    AdvisorTool2026_03_01 = 16,
    ManagedAgents2026_04_01 = 17,
    Dreaming2026_04_21 = 18,
    ThinkingTokenCount2026_05_13 = 19,
    ServerSideFallback2026_06_01 = 20,
    ServerSideFallback2026_07_01 = 21,
    FallbackCredit2026_06_01 = 22,
    FallbackCredit2026_07_01 = 23,
    AgentMemory2026_07_22 = 24,
    MidConversationToolChanges2026_07_01 = 25,
    Compact2026_01_12 = 26,
    ComputerUse2025_11_24 = 27,
    McpTunnels2026_06_22 = 28,
    StructuredOutputs2025_11_13 = 29,
    TaskBudgets2026_03_13 = 30,
    ThinkingDisplayUpdates2026_08_18 = 31,
    MidConversationOutputConfig2026_07_01 = 32,
    ThinkingBindingControls2026_08_01 = 33,
    MidConversationSystemClearAt2026_08_21 = 34,
    Compact2026_09_04 = 35,
    InlineTools2026_09_15 = 36,
    McpClient2026_09_15 = 37,
    CEPlugins2026_09_01 = 38,
    SpendLimitReads2026_09_26 = 39,
    TelemetryDestinations2026_08_11 = 40,
    Webhooks2026_10_07 = 41,
    AdminUserSignOut2026_10_08 = 42,
    MessageThreads2026_08_12 = 43,
    AnalyticsUsageCost2026_08_24 = 44,
    ExperimentalClaudeTag2026_10_21 = 45,

    [Obsolete("This value is no longer needed. Remove it from your requests.")]
    MessageBatches2024_09_24 = 46,

    [Obsolete("This value is no longer needed. Remove it from your requests.")]
    PromptCaching2024_07_31 = 47,

    [Obsolete("This value is no longer needed. Remove it from your requests.")]
    Pdfs2024_09_25 = 48,

    [Obsolete("This value is no longer needed. Remove it from your requests.")]
    TokenCounting2024_11_01 = 49,

    [Obsolete("This value is no longer needed. Remove it from your requests.")]
    TokenEfficientTools2025_02_19 = 50,

    [Obsolete(
        "Sending this value selects the beta response shapes. Removing it moves you to the current shapes, so follow the migration steps: https://platform.claude.com/docs/en/build-with-claude/files#migrate-from-files-api-2025-04-14"
    )]
    FilesApi2025_04_14 = 51,

    [Obsolete("This value is no longer needed. Remove it from your requests.")]
    ExtendedCacheTtl2025_04_11 = 52,

    [Obsolete(
        "Sending this value selects the beta response shapes. Removing it moves you to the current shapes, so follow the migration steps: https://platform.claude.com/docs/en/build-with-claude/skills-guide#migrate-from-skills-2025-10-02"
    )]
    Skills2025_10_02 = 53,

    [Obsolete("This value is no longer needed. Remove it from your requests.")]
    CacheDiagnosis2026_04_07 = 54,

    [Obsolete("This value is no longer needed. Remove it from your requests.")]
    CEUserManagement2026_07_13 = 55,
    AdminIPAllowlist2026_10_22 = 849924627,
    CEClaudeCodeManagedSettings2026_10_06 = 56,
    CEConnectors2026_09_16 = 1826618460,
    CEProjectTags2026_10_09 = 316274497,
    Efs2026_10_01 = 79987699,
    GoogleManagedDataControls2026_09_01 = 106673710,
    PlatformEfsAttestation2026_11_05 = 937348647,
    UserProfilesBilling2026_10_01 = 57,
}

sealed class AnthropicBetaConverter : JsonConverter<AnthropicBeta>
{
    public override AnthropicBeta Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "computer-use-2024-10-22" => AnthropicBeta.ComputerUse2024_10_22,
            "computer-use-2025-01-24" => AnthropicBeta.ComputerUse2025_01_24,
            "output-128k-2025-02-19" => AnthropicBeta.Output128k2025_02_19,
            "mcp-client-2025-04-04" => AnthropicBeta.McpClient2025_04_04,
            "mcp-client-2025-11-20" => AnthropicBeta.McpClient2025_11_20,
            "dev-full-thinking-2025-05-14" => AnthropicBeta.DevFullThinking2025_05_14,
            "interleaved-thinking-2025-05-14" => AnthropicBeta.InterleavedThinking2025_05_14,
            "code-execution-2025-05-22" => AnthropicBeta.CodeExecution2025_05_22,
            "context-1m-2025-08-07" => AnthropicBeta.Context1m2025_08_07,
            "context-management-2025-06-27" => AnthropicBeta.ContextManagement2025_06_27,
            "model-context-window-exceeded-2025-08-26" =>
                AnthropicBeta.ModelContextWindowExceeded2025_08_26,
            "fast-mode-2026-02-01" => AnthropicBeta.FastMode2026_02_01,
            "output-300k-2026-03-24" => AnthropicBeta.Output300k2026_03_24,
            "user-profiles-2026-03-24" => AnthropicBeta.UserProfiles2026_03_24,
            "user-profiles-2026-08-18" => AnthropicBeta.UserProfiles2026_08_18,
            "user-profiles-2026-09-04" => AnthropicBeta.UserProfiles2026_09_04,
            "advisor-tool-2026-03-01" => AnthropicBeta.AdvisorTool2026_03_01,
            "managed-agents-2026-04-01" => AnthropicBeta.ManagedAgents2026_04_01,
            "dreaming-2026-04-21" => AnthropicBeta.Dreaming2026_04_21,
            "thinking-token-count-2026-05-13" => AnthropicBeta.ThinkingTokenCount2026_05_13,
            "server-side-fallback-2026-06-01" => AnthropicBeta.ServerSideFallback2026_06_01,
            "server-side-fallback-2026-07-01" => AnthropicBeta.ServerSideFallback2026_07_01,
            "fallback-credit-2026-06-01" => AnthropicBeta.FallbackCredit2026_06_01,
            "fallback-credit-2026-07-01" => AnthropicBeta.FallbackCredit2026_07_01,
            "agent-memory-2026-07-22" => AnthropicBeta.AgentMemory2026_07_22,
            "mid-conversation-tool-changes-2026-07-01" =>
                AnthropicBeta.MidConversationToolChanges2026_07_01,
            "compact-2026-01-12" => AnthropicBeta.Compact2026_01_12,
            "computer-use-2025-11-24" => AnthropicBeta.ComputerUse2025_11_24,
            "mcp-tunnels-2026-06-22" => AnthropicBeta.McpTunnels2026_06_22,
            "structured-outputs-2025-11-13" => AnthropicBeta.StructuredOutputs2025_11_13,
            "task-budgets-2026-03-13" => AnthropicBeta.TaskBudgets2026_03_13,
            "thinking-display-updates-2026-08-18" => AnthropicBeta.ThinkingDisplayUpdates2026_08_18,
            "mid-conversation-output-config-2026-07-01" =>
                AnthropicBeta.MidConversationOutputConfig2026_07_01,
            "thinking-binding-controls-2026-08-01" =>
                AnthropicBeta.ThinkingBindingControls2026_08_01,
            "mid-conversation-system-clear-at-2026-08-21" =>
                AnthropicBeta.MidConversationSystemClearAt2026_08_21,
            "compact-2026-09-04" => AnthropicBeta.Compact2026_09_04,
            "inline-tools-2026-09-15" => AnthropicBeta.InlineTools2026_09_15,
            "mcp-client-2026-09-15" => AnthropicBeta.McpClient2026_09_15,
            "ce-plugins-2026-09-01" => AnthropicBeta.CEPlugins2026_09_01,
            "spend-limit-reads-2026-09-26" => AnthropicBeta.SpendLimitReads2026_09_26,
            "telemetry-destinations-2026-08-11" => AnthropicBeta.TelemetryDestinations2026_08_11,
            "webhooks-2026-10-07" => AnthropicBeta.Webhooks2026_10_07,
            "admin-user-sign-out-2026-10-08" => AnthropicBeta.AdminUserSignOut2026_10_08,
            "message-threads-2026-08-12" => AnthropicBeta.MessageThreads2026_08_12,
            "analytics-usage-cost-2026-08-24" => AnthropicBeta.AnalyticsUsageCost2026_08_24,
            "experimental-claude-tag-2026-10-21" => AnthropicBeta.ExperimentalClaudeTag2026_10_21,
            "message-batches-2024-09-24" => AnthropicBeta.MessageBatches2024_09_24,
            "prompt-caching-2024-07-31" => AnthropicBeta.PromptCaching2024_07_31,
            "pdfs-2024-09-25" => AnthropicBeta.Pdfs2024_09_25,
            "token-counting-2024-11-01" => AnthropicBeta.TokenCounting2024_11_01,
            "token-efficient-tools-2025-02-19" => AnthropicBeta.TokenEfficientTools2025_02_19,
            "files-api-2025-04-14" => AnthropicBeta.FilesApi2025_04_14,
            "extended-cache-ttl-2025-04-11" => AnthropicBeta.ExtendedCacheTtl2025_04_11,
            "skills-2025-10-02" => AnthropicBeta.Skills2025_10_02,
            "cache-diagnosis-2026-04-07" => AnthropicBeta.CacheDiagnosis2026_04_07,
            "ce-user-management-2026-07-13" => AnthropicBeta.CEUserManagement2026_07_13,
            "admin-ip-allowlist-2026-10-22" => AnthropicBeta.AdminIPAllowlist2026_10_22,
            "ce-claude-code-managed-settings-2026-10-06" =>
                AnthropicBeta.CEClaudeCodeManagedSettings2026_10_06,
            "ce-connectors-2026-09-16" => AnthropicBeta.CEConnectors2026_09_16,
            "ce-project-tags-2026-10-09" => AnthropicBeta.CEProjectTags2026_10_09,
            "efs-2026-10-01" => AnthropicBeta.Efs2026_10_01,
            "google-managed-data-controls-2026-09-01" =>
                AnthropicBeta.GoogleManagedDataControls2026_09_01,
            "platform-efs-attestation-2026-11-05" => AnthropicBeta.PlatformEfsAttestation2026_11_05,
            "user-profiles-billing-2026-10-01" => AnthropicBeta.UserProfilesBilling2026_10_01,
            _ => (AnthropicBeta)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        AnthropicBeta value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                AnthropicBeta.ComputerUse2024_10_22 => "computer-use-2024-10-22",
                AnthropicBeta.ComputerUse2025_01_24 => "computer-use-2025-01-24",
                AnthropicBeta.Output128k2025_02_19 => "output-128k-2025-02-19",
                AnthropicBeta.McpClient2025_04_04 => "mcp-client-2025-04-04",
                AnthropicBeta.McpClient2025_11_20 => "mcp-client-2025-11-20",
                AnthropicBeta.DevFullThinking2025_05_14 => "dev-full-thinking-2025-05-14",
                AnthropicBeta.InterleavedThinking2025_05_14 => "interleaved-thinking-2025-05-14",
                AnthropicBeta.CodeExecution2025_05_22 => "code-execution-2025-05-22",
                AnthropicBeta.Context1m2025_08_07 => "context-1m-2025-08-07",
                AnthropicBeta.ContextManagement2025_06_27 => "context-management-2025-06-27",
                AnthropicBeta.ModelContextWindowExceeded2025_08_26 =>
                    "model-context-window-exceeded-2025-08-26",
                AnthropicBeta.FastMode2026_02_01 => "fast-mode-2026-02-01",
                AnthropicBeta.Output300k2026_03_24 => "output-300k-2026-03-24",
                AnthropicBeta.UserProfiles2026_03_24 => "user-profiles-2026-03-24",
                AnthropicBeta.UserProfiles2026_08_18 => "user-profiles-2026-08-18",
                AnthropicBeta.UserProfiles2026_09_04 => "user-profiles-2026-09-04",
                AnthropicBeta.AdvisorTool2026_03_01 => "advisor-tool-2026-03-01",
                AnthropicBeta.ManagedAgents2026_04_01 => "managed-agents-2026-04-01",
                AnthropicBeta.Dreaming2026_04_21 => "dreaming-2026-04-21",
                AnthropicBeta.ThinkingTokenCount2026_05_13 => "thinking-token-count-2026-05-13",
                AnthropicBeta.ServerSideFallback2026_06_01 => "server-side-fallback-2026-06-01",
                AnthropicBeta.ServerSideFallback2026_07_01 => "server-side-fallback-2026-07-01",
                AnthropicBeta.FallbackCredit2026_06_01 => "fallback-credit-2026-06-01",
                AnthropicBeta.FallbackCredit2026_07_01 => "fallback-credit-2026-07-01",
                AnthropicBeta.AgentMemory2026_07_22 => "agent-memory-2026-07-22",
                AnthropicBeta.MidConversationToolChanges2026_07_01 =>
                    "mid-conversation-tool-changes-2026-07-01",
                AnthropicBeta.Compact2026_01_12 => "compact-2026-01-12",
                AnthropicBeta.ComputerUse2025_11_24 => "computer-use-2025-11-24",
                AnthropicBeta.McpTunnels2026_06_22 => "mcp-tunnels-2026-06-22",
                AnthropicBeta.StructuredOutputs2025_11_13 => "structured-outputs-2025-11-13",
                AnthropicBeta.TaskBudgets2026_03_13 => "task-budgets-2026-03-13",
                AnthropicBeta.ThinkingDisplayUpdates2026_08_18 =>
                    "thinking-display-updates-2026-08-18",
                AnthropicBeta.MidConversationOutputConfig2026_07_01 =>
                    "mid-conversation-output-config-2026-07-01",
                AnthropicBeta.ThinkingBindingControls2026_08_01 =>
                    "thinking-binding-controls-2026-08-01",
                AnthropicBeta.MidConversationSystemClearAt2026_08_21 =>
                    "mid-conversation-system-clear-at-2026-08-21",
                AnthropicBeta.Compact2026_09_04 => "compact-2026-09-04",
                AnthropicBeta.InlineTools2026_09_15 => "inline-tools-2026-09-15",
                AnthropicBeta.McpClient2026_09_15 => "mcp-client-2026-09-15",
                AnthropicBeta.CEPlugins2026_09_01 => "ce-plugins-2026-09-01",
                AnthropicBeta.SpendLimitReads2026_09_26 => "spend-limit-reads-2026-09-26",
                AnthropicBeta.TelemetryDestinations2026_08_11 =>
                    "telemetry-destinations-2026-08-11",
                AnthropicBeta.Webhooks2026_10_07 => "webhooks-2026-10-07",
                AnthropicBeta.AdminUserSignOut2026_10_08 => "admin-user-sign-out-2026-10-08",
                AnthropicBeta.MessageThreads2026_08_12 => "message-threads-2026-08-12",
                AnthropicBeta.AnalyticsUsageCost2026_08_24 => "analytics-usage-cost-2026-08-24",
                AnthropicBeta.ExperimentalClaudeTag2026_10_21 =>
                    "experimental-claude-tag-2026-10-21",
                AnthropicBeta.MessageBatches2024_09_24 => "message-batches-2024-09-24",
                AnthropicBeta.PromptCaching2024_07_31 => "prompt-caching-2024-07-31",
                AnthropicBeta.Pdfs2024_09_25 => "pdfs-2024-09-25",
                AnthropicBeta.TokenCounting2024_11_01 => "token-counting-2024-11-01",
                AnthropicBeta.TokenEfficientTools2025_02_19 => "token-efficient-tools-2025-02-19",
                AnthropicBeta.FilesApi2025_04_14 => "files-api-2025-04-14",
                AnthropicBeta.ExtendedCacheTtl2025_04_11 => "extended-cache-ttl-2025-04-11",
                AnthropicBeta.Skills2025_10_02 => "skills-2025-10-02",
                AnthropicBeta.CacheDiagnosis2026_04_07 => "cache-diagnosis-2026-04-07",
                AnthropicBeta.CEUserManagement2026_07_13 => "ce-user-management-2026-07-13",
                AnthropicBeta.AdminIPAllowlist2026_10_22 => "admin-ip-allowlist-2026-10-22",
                AnthropicBeta.CEClaudeCodeManagedSettings2026_10_06 =>
                    "ce-claude-code-managed-settings-2026-10-06",
                AnthropicBeta.CEConnectors2026_09_16 => "ce-connectors-2026-09-16",
                AnthropicBeta.CEProjectTags2026_10_09 => "ce-project-tags-2026-10-09",
                AnthropicBeta.Efs2026_10_01 => "efs-2026-10-01",
                AnthropicBeta.GoogleManagedDataControls2026_09_01 =>
                    "google-managed-data-controls-2026-09-01",
                AnthropicBeta.PlatformEfsAttestation2026_11_05 =>
                    "platform-efs-attestation-2026-11-05",
                AnthropicBeta.UserProfilesBilling2026_10_01 => "user-profiles-billing-2026-10-01",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
