using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.UserProfiles;

/// <summary>
/// Anthropic's enforcement status of this profile: `unrestricted`, `pending`, `restricted`
/// or `banned`. More values may be added; read a value you do not recognize as `restricted`.
/// </summary>
[JsonConverter(typeof(BetaUserProfileEnforcementStatusConverter))]
public enum BetaUserProfileEnforcementStatus
{
    Unrestricted = 1944171415,
    Pending = 156685866,
    Restricted = 1721003354,
    Banned = 111269177,
}

sealed class BetaUserProfileEnforcementStatusConverter
    : JsonConverter<BetaUserProfileEnforcementStatus>
{
    public override BetaUserProfileEnforcementStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "unrestricted" => BetaUserProfileEnforcementStatus.Unrestricted,
            "pending" => BetaUserProfileEnforcementStatus.Pending,
            "restricted" => BetaUserProfileEnforcementStatus.Restricted,
            "banned" => BetaUserProfileEnforcementStatus.Banned,
            _ => (BetaUserProfileEnforcementStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaUserProfileEnforcementStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaUserProfileEnforcementStatus.Unrestricted => "unrestricted",
                BetaUserProfileEnforcementStatus.Pending => "pending",
                BetaUserProfileEnforcementStatus.Restricted => "restricted",
                BetaUserProfileEnforcementStatus.Banned => "banned",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
