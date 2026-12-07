using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.UserProfiles;

/// <summary>
/// The next step on this enforcement action: `verify` means the end user can clear
/// the action by passing an identity check. More values may be added; read a value
/// you do not recognize as `null`.
/// </summary>
[JsonConverter(typeof(BetaUserProfileEnforcementActionNextStepConverter))]
public enum BetaUserProfileEnforcementActionNextStep
{
    Verify = 1153841761,
}

sealed class BetaUserProfileEnforcementActionNextStepConverter
    : JsonConverter<BetaUserProfileEnforcementActionNextStep>
{
    public override BetaUserProfileEnforcementActionNextStep Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "verify" => BetaUserProfileEnforcementActionNextStep.Verify,
            _ => (BetaUserProfileEnforcementActionNextStep)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaUserProfileEnforcementActionNextStep value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaUserProfileEnforcementActionNextStep.Verify => "verify",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
