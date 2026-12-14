using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Organization.ApiKeys;

/// <summary>
/// Type of an API key.
/// </summary>
[JsonConverter(typeof(BetaApiKeyTypeConverter))]
public enum BetaApiKeyType
{
    LegacyAdmin = 1816625375,
    LegacyWorkspace = 1259647890,
    ServiceAccount = 1915688835,
    User = 415787312,
}

sealed class BetaApiKeyTypeConverter : JsonConverter<BetaApiKeyType>
{
    public override BetaApiKeyType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "legacy_admin" => BetaApiKeyType.LegacyAdmin,
            "legacy_workspace" => BetaApiKeyType.LegacyWorkspace,
            "service_account" => BetaApiKeyType.ServiceAccount,
            "user" => BetaApiKeyType.User,
            _ => (BetaApiKeyType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaApiKeyType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaApiKeyType.LegacyAdmin => "legacy_admin",
                BetaApiKeyType.LegacyWorkspace => "legacy_workspace",
                BetaApiKeyType.ServiceAccount => "service_account",
                BetaApiKeyType.User => "user",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
