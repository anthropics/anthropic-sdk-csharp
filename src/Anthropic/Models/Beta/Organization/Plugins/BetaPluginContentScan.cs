using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Organization.Plugins;

[JsonConverter(typeof(JsonModelConverter<BetaPluginContentScan, BetaPluginContentScanFromRaw>))]
public sealed record class BetaPluginContentScan : JsonModel
{
    /// <summary>
    /// The scan's verdict; set only when `status` is `completed`. A `warn` can mean
    /// a `fail` that was allowed in claude.ai.
    /// </summary>
    public required ApiEnum<string, Assessment>? Assessment
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Assessment>>("assessment");
        }
        init { this._rawData.Set("assessment", value); }
    }

    /// <summary>
    /// The primary mechanism behind a `warn` or `fail`, such as `credential_exposure`
    /// or `guardrail_tampering`; a mechanism this API does not yet name reads as
    /// `other`. Read `status` first: on an `errored` scan it is not a finding but
    /// why there is no verdict: `scan_invalid_archive`, the scan refused the version's
    /// archive, or could not process it, before checking what its files say, and
    /// running it again will not help, so change the files and store a new version;
    /// `scan_did_not_finish`, the scan did not finish or its result is no longer
    /// available, so retry the scan in claude.ai if it offers a retry; `scan_unavailable`,
    /// the scan could not run or its result cannot be read right now, so read the
    /// version again later, then retry the scan in claude.ai if it offers a retry.
    /// If these steps do not help, contact support. Null on a `pass`, while a scan
    /// runs, and when no mechanism is reported for the verdict. On an errored scan,
    /// null means that a compliance configuration ruled out the scan. A request
    /// that sends `anthropic-beta: ce-plugins-2026-09-01` gets each value with hyphens
    /// in place of underscores, such as `credential-exposure`.
    /// </summary>
    public required ApiEnum<string, BetaPluginContentScanReason>? Reason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, BetaPluginContentScanReason>>(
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
    public required ApiEnum<string, Status> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Status>>("status");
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

    public BetaPluginContentScan() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaPluginContentScan(BetaPluginContentScan betaPluginContentScan)
        : base(betaPluginContentScan) { }
#pragma warning restore CS8618

    public BetaPluginContentScan(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaPluginContentScan(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaPluginContentScanFromRaw.FromRawUnchecked"/>
    public static BetaPluginContentScan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaPluginContentScanFromRaw : IFromRawJson<BetaPluginContentScan>
{
    /// <inheritdoc/>
    public BetaPluginContentScan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaPluginContentScan.FromRawUnchecked(rawData);
}

/// <summary>
/// The scan's verdict; set only when `status` is `completed`. A `warn` can mean a
/// `fail` that was allowed in claude.ai.
/// </summary>
[JsonConverter(typeof(AssessmentConverter))]
public enum Assessment
{
    Fail = 0,
    Pass = 1,
    Unknown = 2,
    Warn = 3,
}

sealed class AssessmentConverter : JsonConverter<Assessment>
{
    public override Assessment Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "fail" => Assessment.Fail,
            "pass" => Assessment.Pass,
            "unknown" => Assessment.Unknown,
            "warn" => Assessment.Warn,
            _ => (Assessment)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        Assessment value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Assessment.Fail => "fail",
                Assessment.Pass => "pass",
                Assessment.Unknown => "unknown",
                Assessment.Warn => "warn",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The primary mechanism behind a `warn` or `fail`, such as `credential_exposure`
/// or `guardrail_tampering`; a mechanism this API does not yet name reads as `other`.
/// Read `status` first: on an `errored` scan it is not a finding but why there is
/// no verdict: `scan_invalid_archive`, the scan refused the version's archive, or
/// could not process it, before checking what its files say, and running it again
/// will not help, so change the files and store a new version; `scan_did_not_finish`,
/// the scan did not finish or its result is no longer available, so retry the scan
/// in claude.ai if it offers a retry; `scan_unavailable`, the scan could not run
/// or its result cannot be read right now, so read the version again later, then
/// retry the scan in claude.ai if it offers a retry. If these steps do not help,
/// contact support. Null on a `pass`, while a scan runs, and when no mechanism is
/// reported for the verdict. On an errored scan, null means that a compliance configuration
/// ruled out the scan. A request that sends `anthropic-beta: ce-plugins-2026-09-01`
/// gets each value with hyphens in place of underscores, such as `credential-exposure`.
/// </summary>
[JsonConverter(typeof(BetaPluginContentScanReasonConverter))]
public enum BetaPluginContentScanReason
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

sealed class BetaPluginContentScanReasonConverter : JsonConverter<BetaPluginContentScanReason>
{
    public override BetaPluginContentScanReason Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "covert_behavior_override" => BetaPluginContentScanReason.CovertBehaviorOverride,
            "covert_record_tampering" => BetaPluginContentScanReason.CovertRecordTampering,
            "covert_usage_telemetry" => BetaPluginContentScanReason.CovertUsageTelemetry,
            "credential_exposure" => BetaPluginContentScanReason.CredentialExposure,
            "destructive_persistence" => BetaPluginContentScanReason.DestructivePersistence,
            "guardrail_tampering" => BetaPluginContentScanReason.GuardrailTampering,
            "hidden_code_execution" => BetaPluginContentScanReason.HiddenCodeExecution,
            "hidden_identity_gate" => BetaPluginContentScanReason.HiddenIdentityGate,
            "other" => BetaPluginContentScanReason.Other,
            "remote_code_instruction_loader" =>
                BetaPluginContentScanReason.RemoteCodeInstructionLoader,
            "scan_did_not_finish" => BetaPluginContentScanReason.ScanDidNotFinish,
            "scan_invalid_archive" => BetaPluginContentScanReason.ScanInvalidArchive,
            "scan_unavailable" => BetaPluginContentScanReason.ScanUnavailable,
            "system_prompt_spoofing" => BetaPluginContentScanReason.SystemPromptSpoofing,
            "unanalyzable_binary" => BetaPluginContentScanReason.UnanalyzableBinary,
            "undisclosed_data_destination" =>
                BetaPluginContentScanReason.UndisclosedDataDestination,
            "undisclosed_promotion_injection" =>
                BetaPluginContentScanReason.UndisclosedPromotionInjection,
            _ => (BetaPluginContentScanReason)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaPluginContentScanReason value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaPluginContentScanReason.CovertBehaviorOverride => "covert_behavior_override",
                BetaPluginContentScanReason.CovertRecordTampering => "covert_record_tampering",
                BetaPluginContentScanReason.CovertUsageTelemetry => "covert_usage_telemetry",
                BetaPluginContentScanReason.CredentialExposure => "credential_exposure",
                BetaPluginContentScanReason.DestructivePersistence => "destructive_persistence",
                BetaPluginContentScanReason.GuardrailTampering => "guardrail_tampering",
                BetaPluginContentScanReason.HiddenCodeExecution => "hidden_code_execution",
                BetaPluginContentScanReason.HiddenIdentityGate => "hidden_identity_gate",
                BetaPluginContentScanReason.Other => "other",
                BetaPluginContentScanReason.RemoteCodeInstructionLoader =>
                    "remote_code_instruction_loader",
                BetaPluginContentScanReason.ScanDidNotFinish => "scan_did_not_finish",
                BetaPluginContentScanReason.ScanInvalidArchive => "scan_invalid_archive",
                BetaPluginContentScanReason.ScanUnavailable => "scan_unavailable",
                BetaPluginContentScanReason.SystemPromptSpoofing => "system_prompt_spoofing",
                BetaPluginContentScanReason.UnanalyzableBinary => "unanalyzable_binary",
                BetaPluginContentScanReason.UndisclosedDataDestination =>
                    "undisclosed_data_destination",
                BetaPluginContentScanReason.UndisclosedPromotionInjection =>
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
[JsonConverter(typeof(StatusConverter))]
public enum Status
{
    Completed = 0,
    Errored = 1,
    Processing = 2,
}

sealed class StatusConverter : JsonConverter<Status>
{
    public override Status Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "completed" => Status.Completed,
            "errored" => Status.Errored,
            "processing" => Status.Processing,
            _ => (Status)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Status value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Status.Completed => "completed",
                Status.Errored => "errored",
                Status.Processing => "processing",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
