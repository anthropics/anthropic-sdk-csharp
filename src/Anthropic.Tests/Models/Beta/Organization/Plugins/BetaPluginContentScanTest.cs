using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Plugins;

namespace Anthropic.Tests.Models.Beta.Organization.Plugins;

public class BetaPluginContentScanTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaPluginContentScan
        {
            Assessment = Assessment.Warn,
            Reason = BetaPluginContentScanReason.CredentialExposure,
            Status = Status.Completed,
        };

        ApiEnum<string, Assessment> expectedAssessment = Assessment.Warn;
        ApiEnum<string, BetaPluginContentScanReason> expectedReason =
            BetaPluginContentScanReason.CredentialExposure;
        ApiEnum<string, Status> expectedStatus = Status.Completed;

        Assert.Equal(expectedAssessment, model.Assessment);
        Assert.Equal(expectedReason, model.Reason);
        Assert.Equal(expectedStatus, model.Status);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaPluginContentScan
        {
            Assessment = Assessment.Warn,
            Reason = BetaPluginContentScanReason.CredentialExposure,
            Status = Status.Completed,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaPluginContentScan>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaPluginContentScan
        {
            Assessment = Assessment.Warn,
            Reason = BetaPluginContentScanReason.CredentialExposure,
            Status = Status.Completed,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaPluginContentScan>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Assessment> expectedAssessment = Assessment.Warn;
        ApiEnum<string, BetaPluginContentScanReason> expectedReason =
            BetaPluginContentScanReason.CredentialExposure;
        ApiEnum<string, Status> expectedStatus = Status.Completed;

        Assert.Equal(expectedAssessment, deserialized.Assessment);
        Assert.Equal(expectedReason, deserialized.Reason);
        Assert.Equal(expectedStatus, deserialized.Status);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaPluginContentScan
        {
            Assessment = Assessment.Warn,
            Reason = BetaPluginContentScanReason.CredentialExposure,
            Status = Status.Completed,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaPluginContentScan
        {
            Assessment = Assessment.Warn,
            Reason = BetaPluginContentScanReason.CredentialExposure,
            Status = Status.Completed,
        };

        BetaPluginContentScan copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class AssessmentTest : TestBase
{
    [Theory]
    [InlineData(Assessment.Fail)]
    [InlineData(Assessment.Pass)]
    [InlineData(Assessment.Unknown)]
    [InlineData(Assessment.Warn)]
    public void Validation_Works(Assessment rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Assessment> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Assessment>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Assessment.Fail, 0, "fail")]
    [InlineData(Assessment.Pass, 1, "pass")]
    [InlineData(Assessment.Unknown, 2, "unknown")]
    [InlineData(Assessment.Warn, 3, "warn")]
    public void EnumMemberSerializationRoundtrip_Works(
        Assessment rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Assessment> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Assessment>>(
            apiJson,
            ModelBase.SerializerOptions
        );

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Assessment>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Assessment>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class BetaPluginContentScanReasonTest : TestBase
{
    [Theory]
    [InlineData(BetaPluginContentScanReason.CovertBehaviorOverride)]
    [InlineData(BetaPluginContentScanReason.CovertRecordTampering)]
    [InlineData(BetaPluginContentScanReason.CovertUsageTelemetry)]
    [InlineData(BetaPluginContentScanReason.CredentialExposure)]
    [InlineData(BetaPluginContentScanReason.DestructivePersistence)]
    [InlineData(BetaPluginContentScanReason.GuardrailTampering)]
    [InlineData(BetaPluginContentScanReason.HiddenCodeExecution)]
    [InlineData(BetaPluginContentScanReason.HiddenIdentityGate)]
    [InlineData(BetaPluginContentScanReason.Other)]
    [InlineData(BetaPluginContentScanReason.RemoteCodeInstructionLoader)]
    [InlineData(BetaPluginContentScanReason.ScanDidNotFinish)]
    [InlineData(BetaPluginContentScanReason.ScanInvalidArchive)]
    [InlineData(BetaPluginContentScanReason.ScanUnavailable)]
    [InlineData(BetaPluginContentScanReason.SystemPromptSpoofing)]
    [InlineData(BetaPluginContentScanReason.UnanalyzableBinary)]
    [InlineData(BetaPluginContentScanReason.UndisclosedDataDestination)]
    [InlineData(BetaPluginContentScanReason.UndisclosedPromotionInjection)]
    public void Validation_Works(BetaPluginContentScanReason rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaPluginContentScanReason> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaPluginContentScanReason>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        BetaPluginContentScanReason.CovertBehaviorOverride,
        1754082600,
        "covert_behavior_override"
    )]
    [InlineData(
        BetaPluginContentScanReason.CovertRecordTampering,
        6261842,
        "covert_record_tampering"
    )]
    [InlineData(
        BetaPluginContentScanReason.CovertUsageTelemetry,
        60809200,
        "covert_usage_telemetry"
    )]
    [InlineData(BetaPluginContentScanReason.CredentialExposure, 2020663594, "credential_exposure")]
    [InlineData(
        BetaPluginContentScanReason.DestructivePersistence,
        796675857,
        "destructive_persistence"
    )]
    [InlineData(BetaPluginContentScanReason.GuardrailTampering, 750412424, "guardrail_tampering")]
    [InlineData(
        BetaPluginContentScanReason.HiddenCodeExecution,
        1857189815,
        "hidden_code_execution"
    )]
    [InlineData(BetaPluginContentScanReason.HiddenIdentityGate, 2138557306, "hidden_identity_gate")]
    [InlineData(BetaPluginContentScanReason.Other, 1780768880, "other")]
    [InlineData(
        BetaPluginContentScanReason.RemoteCodeInstructionLoader,
        850198408,
        "remote_code_instruction_loader"
    )]
    [InlineData(BetaPluginContentScanReason.ScanDidNotFinish, 1370399254, "scan_did_not_finish")]
    [InlineData(BetaPluginContentScanReason.ScanInvalidArchive, 516693226, "scan_invalid_archive")]
    [InlineData(BetaPluginContentScanReason.ScanUnavailable, 280379299, "scan_unavailable")]
    [InlineData(
        BetaPluginContentScanReason.SystemPromptSpoofing,
        105955131,
        "system_prompt_spoofing"
    )]
    [InlineData(BetaPluginContentScanReason.UnanalyzableBinary, 837393611, "unanalyzable_binary")]
    [InlineData(
        BetaPluginContentScanReason.UndisclosedDataDestination,
        994016874,
        "undisclosed_data_destination"
    )]
    [InlineData(
        BetaPluginContentScanReason.UndisclosedPromotionInjection,
        1440504367,
        "undisclosed_promotion_injection"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaPluginContentScanReason rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaPluginContentScanReason> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BetaPluginContentScanReason>>(
            apiJson,
            ModelBase.SerializerOptions
        );

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaPluginContentScanReason>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BetaPluginContentScanReason>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class StatusTest : TestBase
{
    [Theory]
    [InlineData(Status.Completed)]
    [InlineData(Status.Errored)]
    [InlineData(Status.Processing)]
    public void Validation_Works(Status rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Status> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Status.Completed, 0, "completed")]
    [InlineData(Status.Errored, 1, "errored")]
    [InlineData(Status.Processing, 2, "processing")]
    public void EnumMemberSerializationRoundtrip_Works(Status rawValue, int number, string apiValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Status> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            apiJson,
            ModelBase.SerializerOptions
        );

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
