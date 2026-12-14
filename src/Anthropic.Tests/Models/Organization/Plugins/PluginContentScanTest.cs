using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.Plugins;

namespace Anthropic.Tests.Models.Organization.Plugins;

public class PluginContentScanTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PluginContentScan
        {
            Assessment = PluginContentScanAssessment.Warn,
            Reason = PluginContentScanReason.CredentialExposure,
            Status = PluginContentScanStatus.Completed,
        };

        ApiEnum<string, PluginContentScanAssessment> expectedAssessment =
            PluginContentScanAssessment.Warn;
        ApiEnum<string, PluginContentScanReason> expectedReason =
            PluginContentScanReason.CredentialExposure;
        ApiEnum<string, PluginContentScanStatus> expectedStatus = PluginContentScanStatus.Completed;

        Assert.Equal(expectedAssessment, model.Assessment);
        Assert.Equal(expectedReason, model.Reason);
        Assert.Equal(expectedStatus, model.Status);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PluginContentScan
        {
            Assessment = PluginContentScanAssessment.Warn,
            Reason = PluginContentScanReason.CredentialExposure,
            Status = PluginContentScanStatus.Completed,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginContentScan>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PluginContentScan
        {
            Assessment = PluginContentScanAssessment.Warn,
            Reason = PluginContentScanReason.CredentialExposure,
            Status = PluginContentScanStatus.Completed,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginContentScan>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, PluginContentScanAssessment> expectedAssessment =
            PluginContentScanAssessment.Warn;
        ApiEnum<string, PluginContentScanReason> expectedReason =
            PluginContentScanReason.CredentialExposure;
        ApiEnum<string, PluginContentScanStatus> expectedStatus = PluginContentScanStatus.Completed;

        Assert.Equal(expectedAssessment, deserialized.Assessment);
        Assert.Equal(expectedReason, deserialized.Reason);
        Assert.Equal(expectedStatus, deserialized.Status);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PluginContentScan
        {
            Assessment = PluginContentScanAssessment.Warn,
            Reason = PluginContentScanReason.CredentialExposure,
            Status = PluginContentScanStatus.Completed,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PluginContentScan
        {
            Assessment = PluginContentScanAssessment.Warn,
            Reason = PluginContentScanReason.CredentialExposure,
            Status = PluginContentScanStatus.Completed,
        };

        PluginContentScan copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PluginContentScanAssessmentTest : TestBase
{
    [Theory]
    [InlineData(PluginContentScanAssessment.Fail)]
    [InlineData(PluginContentScanAssessment.Pass)]
    [InlineData(PluginContentScanAssessment.Unknown)]
    [InlineData(PluginContentScanAssessment.Warn)]
    public void Validation_Works(PluginContentScanAssessment rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PluginContentScanAssessment> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PluginContentScanAssessment>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PluginContentScanAssessment.Fail, 443662695, "fail")]
    [InlineData(PluginContentScanAssessment.Pass, 2137945204, "pass")]
    [InlineData(PluginContentScanAssessment.Unknown, 1975908460, "unknown")]
    [InlineData(PluginContentScanAssessment.Warn, 36004712, "warn")]
    public void EnumMemberSerializationRoundtrip_Works(
        PluginContentScanAssessment rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PluginContentScanAssessment> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PluginContentScanAssessment>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, PluginContentScanAssessment>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PluginContentScanAssessment>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class PluginContentScanReasonTest : TestBase
{
    [Theory]
    [InlineData(PluginContentScanReason.CovertBehaviorOverride)]
    [InlineData(PluginContentScanReason.CovertRecordTampering)]
    [InlineData(PluginContentScanReason.CovertUsageTelemetry)]
    [InlineData(PluginContentScanReason.CredentialExposure)]
    [InlineData(PluginContentScanReason.DestructivePersistence)]
    [InlineData(PluginContentScanReason.GuardrailTampering)]
    [InlineData(PluginContentScanReason.HiddenCodeExecution)]
    [InlineData(PluginContentScanReason.HiddenIdentityGate)]
    [InlineData(PluginContentScanReason.Other)]
    [InlineData(PluginContentScanReason.RemoteCodeInstructionLoader)]
    [InlineData(PluginContentScanReason.ScanDidNotFinish)]
    [InlineData(PluginContentScanReason.ScanInvalidArchive)]
    [InlineData(PluginContentScanReason.ScanUnavailable)]
    [InlineData(PluginContentScanReason.SystemPromptSpoofing)]
    [InlineData(PluginContentScanReason.UnanalyzableBinary)]
    [InlineData(PluginContentScanReason.UndisclosedDataDestination)]
    [InlineData(PluginContentScanReason.UndisclosedPromotionInjection)]
    public void Validation_Works(PluginContentScanReason rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PluginContentScanReason> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PluginContentScanReason>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        PluginContentScanReason.CovertBehaviorOverride,
        1754082600,
        "covert_behavior_override"
    )]
    [InlineData(PluginContentScanReason.CovertRecordTampering, 6261842, "covert_record_tampering")]
    [InlineData(PluginContentScanReason.CovertUsageTelemetry, 60809200, "covert_usage_telemetry")]
    [InlineData(PluginContentScanReason.CredentialExposure, 2020663594, "credential_exposure")]
    [InlineData(
        PluginContentScanReason.DestructivePersistence,
        796675857,
        "destructive_persistence"
    )]
    [InlineData(PluginContentScanReason.GuardrailTampering, 750412424, "guardrail_tampering")]
    [InlineData(PluginContentScanReason.HiddenCodeExecution, 1857189815, "hidden_code_execution")]
    [InlineData(PluginContentScanReason.HiddenIdentityGate, 2138557306, "hidden_identity_gate")]
    [InlineData(PluginContentScanReason.Other, 1780768880, "other")]
    [InlineData(
        PluginContentScanReason.RemoteCodeInstructionLoader,
        850198408,
        "remote_code_instruction_loader"
    )]
    [InlineData(PluginContentScanReason.ScanDidNotFinish, 1370399254, "scan_did_not_finish")]
    [InlineData(PluginContentScanReason.ScanInvalidArchive, 516693226, "scan_invalid_archive")]
    [InlineData(PluginContentScanReason.ScanUnavailable, 280379299, "scan_unavailable")]
    [InlineData(PluginContentScanReason.SystemPromptSpoofing, 105955131, "system_prompt_spoofing")]
    [InlineData(PluginContentScanReason.UnanalyzableBinary, 837393611, "unanalyzable_binary")]
    [InlineData(
        PluginContentScanReason.UndisclosedDataDestination,
        994016874,
        "undisclosed_data_destination"
    )]
    [InlineData(
        PluginContentScanReason.UndisclosedPromotionInjection,
        1440504367,
        "undisclosed_promotion_injection"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        PluginContentScanReason rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PluginContentScanReason> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PluginContentScanReason>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, PluginContentScanReason>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PluginContentScanReason>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class PluginContentScanStatusTest : TestBase
{
    [Theory]
    [InlineData(PluginContentScanStatus.Completed)]
    [InlineData(PluginContentScanStatus.Errored)]
    [InlineData(PluginContentScanStatus.Processing)]
    public void Validation_Works(PluginContentScanStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PluginContentScanStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PluginContentScanStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PluginContentScanStatus.Completed, 944373460, "completed")]
    [InlineData(PluginContentScanStatus.Errored, 2030790700, "errored")]
    [InlineData(PluginContentScanStatus.Processing, 796115061, "processing")]
    public void EnumMemberSerializationRoundtrip_Works(
        PluginContentScanStatus rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PluginContentScanStatus> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PluginContentScanStatus>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, PluginContentScanStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PluginContentScanStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
