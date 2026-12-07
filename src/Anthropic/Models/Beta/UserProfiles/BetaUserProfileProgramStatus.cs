using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.UserProfiles;

/// <summary>
/// A user profile's status in a program. Each program's `status` field says what
/// the values mean there.
/// </summary>
[JsonConverter(typeof(BetaUserProfileProgramStatusConverter))]
public enum BetaUserProfileProgramStatus
{
    /// <summary>
    /// The profile is in the program.
    /// </summary>
    Active = 1837619551,

    /// <summary>
    /// The profile is not in the program yet, and something is still awaited.
    /// </summary>
    Pending = 156685866,

    /// <summary>
    /// The profile is not in the program and nothing is awaited: Anthropic has declined,
    /// or has withdrawn an earlier approval.
    /// </summary>
    Rejected = 1792258102,
}

sealed class BetaUserProfileProgramStatusConverter : JsonConverter<BetaUserProfileProgramStatus>
{
    public override BetaUserProfileProgramStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "active" => BetaUserProfileProgramStatus.Active,
            "pending" => BetaUserProfileProgramStatus.Pending,
            "rejected" => BetaUserProfileProgramStatus.Rejected,
            _ => (BetaUserProfileProgramStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaUserProfileProgramStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaUserProfileProgramStatus.Active => "active",
                BetaUserProfileProgramStatus.Pending => "pending",
                BetaUserProfileProgramStatus.Rejected => "rejected",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
