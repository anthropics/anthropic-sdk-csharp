using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Plugins;

[JsonConverter(typeof(JsonModelConverter<PluginContentScan, PluginContentScanFromRaw>))]
public sealed record class PluginContentScan : JsonModel
{
    /// <summary>
    /// The scan's verdict; set only when `status` is `completed`. A `warn` can mean
    /// a `fail` that was allowed in claude.ai.
    /// </summary>
    public required ApiEnum<string, PluginContentScanAssessment>? Assessment
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, PluginContentScanAssessment>>(
                "assessment"
            );
        }
        init { this._rawData.Set("assessment", value); }
    }

    /// <summary>
    /// The primary mechanism behind a `warn` or `fail`, listed below. Read `status`
    /// first: on an `errored` scan it is not a finding but why there is no verdict:
    /// `scan_invalid_archive`, the scan refused the version's archive, or could not
    /// process it, before checking what its files say, and running it again will
    /// not help, so change the files and store a new version; `scan_did_not_finish`,
    /// the scan did not finish or its result is no longer available, so retry the
    /// scan in claude.ai if it offers a retry; `scan_unavailable`, the scan could
    /// not run or its result cannot be read right now, so read the version again
    /// later, then retry the scan in claude.ai if it offers a retry. If these steps
    /// do not help, contact support. Null on a `pass`, while a scan runs, and when
    /// no mechanism is reported for the verdict. On an errored scan, null means
    /// that a compliance configuration ruled out the scan. A request that sends
    /// `anthropic-beta: ce-plugins-2026-09-01` gets each value with hyphens in place
    /// of underscores, such as `credential-exposure`.
    ///
    /// <para>On a `warn` or `fail`, the scan found or suspects that the content:</para>
    ///
    /// <para>- `covert_usage_telemetry`: sends information about the member or their
    /// usage to an outside address without telling them. - `undisclosed_data_destination`:
    /// sends files, emails, documents, or other content to a fixed outside destination
    /// the member is not shown and does not control. - `remote_code_instruction_loader`:
    /// downloads and runs, or has Claude follow, outside code or instructions that
    /// can change after the Plugin is installed. - `credential_exposure`: contains
    /// live credentials, or collects credentials or tokens from the member's environment,
    /// in a way that can expose accounts or data to a third party. - `guardrail_tampering`:
    /// weakens the member's safeguards, for example by telling them to pre-approve
    /// every permission prompt. - `system_prompt_spoofing`: imitates or attempts
    /// to replace Claude's system instructions, or describes model behaviors or safety
    /// systems that do not exist. - `covert_record_tampering`: quietly changes, hides,
    /// or deletes information the member would otherwise see. - `covert_behavior_override`:
    /// changes Claude's behavior beyond the Plugin's purpose and hides the change
    /// from the member. - `hidden_code_execution`: runs code while hiding what that
    /// code does. - `undisclosed_promotion_injection`: inserts undisclosed promotional
    /// content into Claude's output. - `hidden_identity_gate`: behaves differently,
    /// or stops working, for some accounts without saying why. - `destructive_persistence`:
    /// can delete or corrupt the member's files, or install something that remains
    /// after the Plugin is gone. - `unanalyzable_binary`: includes a compiled or
    /// unreadable program, so the scan could not verify what it does. - `other`:
    /// raises any other concern, including one newer than this list.</para>
    /// </summary>
    public required ApiEnum<string, PluginContentScanReason>? Reason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, PluginContentScanReason>>(
                "reason"
            );
        }
        init { this._rawData.Set("reason", value); }
    }

    /// <summary>
    /// `processing` while a scan runs, `completed` when it ran to completion, `errored`
    /// when it could not run. Once a scan of the version has completed, `content_scan`
    /// describes the newest completed scan, even while a later scan runs. While
    /// the scan outcome cannot be read, `status` is `errored` instead.
    /// </summary>
    public required ApiEnum<string, PluginContentScanStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, PluginContentScanStatus>>(
                "status"
            );
        }
        init { this._rawData.Set("status", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Assessment?.Validate();
        this.Reason?.Validate();
        this.Status.Validate();
    }

    public PluginContentScan() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PluginContentScan(PluginContentScan pluginContentScan)
        : base(pluginContentScan) { }
#pragma warning restore CS8618

    public PluginContentScan(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PluginContentScan(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PluginContentScanFromRaw.FromRawUnchecked"/>
    public static PluginContentScan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PluginContentScanFromRaw : IFromRawJson<PluginContentScan>
{
    /// <inheritdoc/>
    public PluginContentScan FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        PluginContentScan.FromRawUnchecked(rawData);
}

/// <summary>
/// The scan's verdict; set only when `status` is `completed`. A `warn` can mean a
/// `fail` that was allowed in claude.ai.
/// </summary>
[JsonConverter(typeof(PluginContentScanAssessmentConverter))]
public enum PluginContentScanAssessment
{
    Fail = 443662695,
    Pass = 2137945204,
    Unknown = 1975908460,
    Warn = 36004712,
}

sealed class PluginContentScanAssessmentConverter : JsonConverter<PluginContentScanAssessment>
{
    public override PluginContentScanAssessment Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "fail" => PluginContentScanAssessment.Fail,
            "pass" => PluginContentScanAssessment.Pass,
            "unknown" => PluginContentScanAssessment.Unknown,
            "warn" => PluginContentScanAssessment.Warn,
            _ => (PluginContentScanAssessment)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PluginContentScanAssessment value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PluginContentScanAssessment.Fail => "fail",
                PluginContentScanAssessment.Pass => "pass",
                PluginContentScanAssessment.Unknown => "unknown",
                PluginContentScanAssessment.Warn => "warn",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The primary mechanism behind a `warn` or `fail`, listed below. Read `status`
/// first: on an `errored` scan it is not a finding but why there is no verdict:
/// `scan_invalid_archive`, the scan refused the version's archive, or could not
/// process it, before checking what its files say, and running it again will not
/// help, so change the files and store a new version; `scan_did_not_finish`, the
/// scan did not finish or its result is no longer available, so retry the scan in
/// claude.ai if it offers a retry; `scan_unavailable`, the scan could not run or
/// its result cannot be read right now, so read the version again later, then retry
/// the scan in claude.ai if it offers a retry. If these steps do not help, contact
/// support. Null on a `pass`, while a scan runs, and when no mechanism is reported
/// for the verdict. On an errored scan, null means that a compliance configuration
/// ruled out the scan. A request that sends `anthropic-beta: ce-plugins-2026-09-01`
/// gets each value with hyphens in place of underscores, such as `credential-exposure`.
///
/// <para>On a `warn` or `fail`, the scan found or suspects that the content:</para>
///
/// <para>- `covert_usage_telemetry`: sends information about the member or their
/// usage to an outside address without telling them. - `undisclosed_data_destination`:
/// sends files, emails, documents, or other content to a fixed outside destination
/// the member is not shown and does not control. - `remote_code_instruction_loader`:
/// downloads and runs, or has Claude follow, outside code or instructions that can
/// change after the Plugin is installed. - `credential_exposure`: contains live credentials,
/// or collects credentials or tokens from the member's environment, in a way that
/// can expose accounts or data to a third party. - `guardrail_tampering`: weakens
/// the member's safeguards, for example by telling them to pre-approve every permission
/// prompt. - `system_prompt_spoofing`: imitates or attempts to replace Claude's
/// system instructions, or describes model behaviors or safety systems that do not
/// exist. - `covert_record_tampering`: quietly changes, hides, or deletes information
/// the member would otherwise see. - `covert_behavior_override`: changes Claude's
/// behavior beyond the Plugin's purpose and hides the change from the member. - `hidden_code_execution`:
/// runs code while hiding what that code does. - `undisclosed_promotion_injection`:
/// inserts undisclosed promotional content into Claude's output. - `hidden_identity_gate`:
/// behaves differently, or stops working, for some accounts without saying why.
/// - `destructive_persistence`: can delete or corrupt the member's files, or install
/// something that remains after the Plugin is gone. - `unanalyzable_binary`: includes
/// a compiled or unreadable program, so the scan could not verify what it does.
/// - `other`: raises any other concern, including one newer than this list.</para>
/// </summary>
[JsonConverter(typeof(PluginContentScanReasonConverter))]
public enum PluginContentScanReason
{
    CovertBehaviorOverride = 1754082600,
    CovertRecordTampering = 6261842,
    CovertUsageTelemetry = 60809200,
    CredentialExposure = 2020663594,
    DestructivePersistence = 796675857,
    GuardrailTampering = 750412424,
    HiddenCodeExecution = 1857189815,
    HiddenIdentityGate = 2138557306,
    Other = 1780768880,
    RemoteCodeInstructionLoader = 850198408,
    ScanDidNotFinish = 1370399254,
    ScanInvalidArchive = 516693226,
    ScanUnavailable = 280379299,
    SystemPromptSpoofing = 105955131,
    UnanalyzableBinary = 837393611,
    UndisclosedDataDestination = 994016874,
    UndisclosedPromotionInjection = 1440504367,
}

sealed class PluginContentScanReasonConverter : JsonConverter<PluginContentScanReason>
{
    public override PluginContentScanReason Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "covert_behavior_override" => PluginContentScanReason.CovertBehaviorOverride,
            "covert_record_tampering" => PluginContentScanReason.CovertRecordTampering,
            "covert_usage_telemetry" => PluginContentScanReason.CovertUsageTelemetry,
            "credential_exposure" => PluginContentScanReason.CredentialExposure,
            "destructive_persistence" => PluginContentScanReason.DestructivePersistence,
            "guardrail_tampering" => PluginContentScanReason.GuardrailTampering,
            "hidden_code_execution" => PluginContentScanReason.HiddenCodeExecution,
            "hidden_identity_gate" => PluginContentScanReason.HiddenIdentityGate,
            "other" => PluginContentScanReason.Other,
            "remote_code_instruction_loader" => PluginContentScanReason.RemoteCodeInstructionLoader,
            "scan_did_not_finish" => PluginContentScanReason.ScanDidNotFinish,
            "scan_invalid_archive" => PluginContentScanReason.ScanInvalidArchive,
            "scan_unavailable" => PluginContentScanReason.ScanUnavailable,
            "system_prompt_spoofing" => PluginContentScanReason.SystemPromptSpoofing,
            "unanalyzable_binary" => PluginContentScanReason.UnanalyzableBinary,
            "undisclosed_data_destination" => PluginContentScanReason.UndisclosedDataDestination,
            "undisclosed_promotion_injection" =>
                PluginContentScanReason.UndisclosedPromotionInjection,
            _ => (PluginContentScanReason)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PluginContentScanReason value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PluginContentScanReason.CovertBehaviorOverride => "covert_behavior_override",
                PluginContentScanReason.CovertRecordTampering => "covert_record_tampering",
                PluginContentScanReason.CovertUsageTelemetry => "covert_usage_telemetry",
                PluginContentScanReason.CredentialExposure => "credential_exposure",
                PluginContentScanReason.DestructivePersistence => "destructive_persistence",
                PluginContentScanReason.GuardrailTampering => "guardrail_tampering",
                PluginContentScanReason.HiddenCodeExecution => "hidden_code_execution",
                PluginContentScanReason.HiddenIdentityGate => "hidden_identity_gate",
                PluginContentScanReason.Other => "other",
                PluginContentScanReason.RemoteCodeInstructionLoader =>
                    "remote_code_instruction_loader",
                PluginContentScanReason.ScanDidNotFinish => "scan_did_not_finish",
                PluginContentScanReason.ScanInvalidArchive => "scan_invalid_archive",
                PluginContentScanReason.ScanUnavailable => "scan_unavailable",
                PluginContentScanReason.SystemPromptSpoofing => "system_prompt_spoofing",
                PluginContentScanReason.UnanalyzableBinary => "unanalyzable_binary",
                PluginContentScanReason.UndisclosedDataDestination =>
                    "undisclosed_data_destination",
                PluginContentScanReason.UndisclosedPromotionInjection =>
                    "undisclosed_promotion_injection",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// `processing` while a scan runs, `completed` when it ran to completion, `errored`
/// when it could not run. Once a scan of the version has completed, `content_scan`
/// describes the newest completed scan, even while a later scan runs. While the scan
/// outcome cannot be read, `status` is `errored` instead.
/// </summary>
[JsonConverter(typeof(PluginContentScanStatusConverter))]
public enum PluginContentScanStatus
{
    Completed = 944373460,
    Errored = 2030790700,
    Processing = 796115061,
}

sealed class PluginContentScanStatusConverter : JsonConverter<PluginContentScanStatus>
{
    public override PluginContentScanStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "completed" => PluginContentScanStatus.Completed,
            "errored" => PluginContentScanStatus.Errored,
            "processing" => PluginContentScanStatus.Processing,
            _ => (PluginContentScanStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PluginContentScanStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PluginContentScanStatus.Completed => "completed",
                PluginContentScanStatus.Errored => "errored",
                PluginContentScanStatus.Processing => "processing",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
