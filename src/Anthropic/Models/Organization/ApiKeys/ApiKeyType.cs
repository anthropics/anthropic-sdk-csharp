using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Organization.ApiKeys;

/// <summary>
/// Type of an API key.
/// </summary>
[JsonConverter(typeof(ApiKeyTypeConverter))]
public enum ApiKeyType
{
    LegacyAdmin = 1816625375,
    LegacyWorkspace = 1259647890,
    ServiceAccount = 1915688835,
    User = 415787312,
}

sealed class ApiKeyTypeConverter : JsonConverter<ApiKeyType>
{
    public override ApiKeyType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "legacy_admin" => ApiKeyType.LegacyAdmin,
            "legacy_workspace" => ApiKeyType.LegacyWorkspace,
            "service_account" => ApiKeyType.ServiceAccount,
            "user" => ApiKeyType.User,
            _ => (ApiKeyType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ApiKeyType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ApiKeyType.LegacyAdmin => "legacy_admin",
                ApiKeyType.LegacyWorkspace => "legacy_workspace",
                ApiKeyType.ServiceAccount => "service_account",
                ApiKeyType.User => "user",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
