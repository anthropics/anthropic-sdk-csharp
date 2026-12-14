using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Plugins;

[JsonConverter(typeof(PluginOwnerTypeConverter))]
public enum PluginOwnerType
{
    Organization = 766532004,
    User = 415787312,
}

sealed class PluginOwnerTypeConverter : JsonConverter<PluginOwnerType>
{
    public override PluginOwnerType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "organization" => PluginOwnerType.Organization,
            "user" => PluginOwnerType.User,
            _ => (PluginOwnerType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PluginOwnerType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PluginOwnerType.Organization => "organization",
                PluginOwnerType.User => "user",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
