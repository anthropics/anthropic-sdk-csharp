using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.UserProfiles;

/// <summary>
/// Why Anthropic placed this enforcement action: `unsupported_region`, `fraud_or_abuse`,
/// `high_harm`, `usage_policy_violation`, `account_compromise` or `unspecified`.
/// More values may be added; read a value you do not recognize as `unspecified`.
/// </summary>
[JsonConverter(typeof(BetaUserProfileEnforcementActionReasonConverter))]
public enum BetaUserProfileEnforcementActionReason
{
    UnsupportedRegion = 2119195443,
    FraudOrAbuse = 1463894367,
    HighHarm = 892570055,
    UsagePolicyViolation = 871290443,
    AccountCompromise = 237098753,
    Unspecified = 12629444,
}

sealed class BetaUserProfileEnforcementActionReasonConverter
    : JsonConverter<BetaUserProfileEnforcementActionReason>
{
    public override BetaUserProfileEnforcementActionReason Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "unsupported_region" => BetaUserProfileEnforcementActionReason.UnsupportedRegion,
            "fraud_or_abuse" => BetaUserProfileEnforcementActionReason.FraudOrAbuse,
            "high_harm" => BetaUserProfileEnforcementActionReason.HighHarm,
            "usage_policy_violation" => BetaUserProfileEnforcementActionReason.UsagePolicyViolation,
            "account_compromise" => BetaUserProfileEnforcementActionReason.AccountCompromise,
            "unspecified" => BetaUserProfileEnforcementActionReason.Unspecified,
            _ => (BetaUserProfileEnforcementActionReason)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaUserProfileEnforcementActionReason value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaUserProfileEnforcementActionReason.UnsupportedRegion => "unsupported_region",
                BetaUserProfileEnforcementActionReason.FraudOrAbuse => "fraud_or_abuse",
                BetaUserProfileEnforcementActionReason.HighHarm => "high_harm",
                BetaUserProfileEnforcementActionReason.UsagePolicyViolation =>
                    "usage_policy_violation",
                BetaUserProfileEnforcementActionReason.AccountCompromise => "account_compromise",
                BetaUserProfileEnforcementActionReason.Unspecified => "unspecified",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
